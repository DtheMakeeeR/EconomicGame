using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace YavNav
{
    // One canvas mesh for health bars, arrows and impact sparks.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BattleOverlay : MaskableGraphic
    {
        [SerializeField] Camera boardCamera;
        [SerializeField] Font damageFont;
        [SerializeField] BattleGrid grid;

        struct Arrow
        {
            public Vector3 start;
            public BattleUnit target;
            public double impact;
        }

        sealed class Number
        {
            public Text text;
            public Vector3 origin;
            public float age;
            public float drift;
            public bool critical;
        }

        readonly List<Arrow> arrows = new();
        readonly List<Number> numbers = new();
        BattleUnit[] units;
        float[] trailingHealth;
        const float Duration = .84f;
        static readonly Color32 Ink = new Color32(44, 21, 12, 255);
        static readonly Color32 Gold = new Color32(255, 207, 100, 255);

        protected override void OnEnable()
        {
            base.OnEnable();
            if (grid) Bind(grid.GetComponentsInChildren<BattleUnit>());
        }

        void Bind(BattleUnit[] fighters)
        {
            units = fighters;
            trailingHealth = new float[units.Length];
            for (int i = 0; i < units.Length; i++) trailingHealth[i] = 1;
            SetVerticesDirty();
        }

        internal void LaunchArrow(AttackHit hit)
        {
            Vector3 start = hit.Attacker.Visual.bounds.center;
            Vector3 aim = hit.Target.Visual.bounds.center - start;
            arrows.Add(new Arrow
            {
                start = start + aim.normalized * .44f,
                target = hit.Target,
                impact = hit.ImpactTime
            });
        }

        internal void ShowDamage(AttackHit hit)
        {
            Vector3 origin = hit.Target.Visual.bounds.center;
            Number number = null;
            int nearby = 0;
            foreach (var item in numbers)
            {
                if (!item.text.gameObject.activeSelf) number = item;
                else if (item.age < .38f && (item.origin - origin).sqrMagnitude < 1f) nearby++;
            }
            if (number == null)
            {
                number = new Number { text = CreateLabel() };
                numbers.Add(number);
            }
            number.age = 0;
            number.origin = origin;
            number.drift = nearby == 0 ? 0 : (nearby % 2 == 1 ? 1 : -1) * ((nearby + 1) / 2);
            number.critical = hit.Critical;
            number.text.fontSize = hit.Critical ? 38 : 30;
            number.text.color = hit.Critical ? Gold : new Color32(255, 247, 220, 255);
            number.text.text = $"-{hit.Damage:0}{(hit.Critical ? "!" : "")}";
            number.text.gameObject.SetActive(true);
        }

        Text CreateLabel()
        {
            var obj = new GameObject("Damage", typeof(RectTransform), typeof(CanvasRenderer));
            obj.layer = gameObject.layer;
            obj.transform.SetParent(transform, false);
            var label = obj.AddComponent<Text>();
            label.raycastTarget = false;
            label.font = damageFont;
            label.alignment = TextAnchor.MiddleCenter;
            label.alignByGeometry = true;
            label.rectTransform.sizeDelta = new Vector2(220, 65);
            var outline = obj.AddComponent<Outline>();
            outline.effectColor = Ink;
            outline.effectDistance = new Vector2(2, -2);
            return label;
        }

        Vector2 Project(Vector3 world)
        {
            Vector3 p = boardCamera.WorldToViewportPoint(world);
            var rect = rectTransform.rect;
            return rect.min + Vector2.Scale(rect.size, (Vector2)p);
        }

        void LateUpdate()
        {
            if (units == null) return;
            for (int i = arrows.Count - 1; i >= 0; i--)
            {
                var arrow = arrows[i];
                if (Time.timeAsDouble >= arrow.impact || !arrow.target || !arrow.target.IsAlive)
                    arrows.RemoveAt(i);
            }
            foreach (var number in numbers)
            {
                if (!number.text.gameObject.activeSelf) continue;
                number.age += Time.deltaTime;
                if (number.age >= Duration)
                {
                    number.text.gameObject.SetActive(false);
                    continue;
                }

                float t = number.age / Duration;
                Vector2 anchor = Project(number.origin);
                float rise = anchor.y > rectTransform.rect.yMax - 105 ? -1 : 1;
                Vector2 offset = new Vector2(number.drift * (50 + 25 * t), rise * (28 + 66 * t));
                number.text.rectTransform.anchoredPosition = anchor + offset;
                number.text.rectTransform.localScale = Vector3.one * (1 + .26f * (1 - Mathf.Clamp01(t * 4)));
                number.text.canvasRenderer.SetAlpha(1 - Mathf.SmoothStep(0, 1, (t - .55f) / .45f));
            }
            for (int i = 0; i < units.Length; i++)
            {
                if (!units[i] || !units[i].IsAlive) continue;
                var stats = units[i].Stats;
                trailingHealth[i] = Mathf.MoveTowards(trailingHealth[i],
                    stats.CurrentHealth / stats.MaxHealth, Time.deltaTime * .48f);
            }
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!boardCamera || !grid) return;
            if (units == null) return;
            float pixels = rectTransform.rect.height / (2 * boardCamera.orthographicSize);
            for (int i = 0; i < units.Length; i++)
            {
                var unit = units[i];
                if (!unit || (Application.isPlaying && !unit.IsAlive)) continue;
                float hp = unit.Stats == null ? 1 : unit.Stats.CurrentHealth / unit.Stats.MaxHealth;
                Vector2 center = Project(unit.transform.position + Vector3.up * 1.06f);
                DrawBar(mesh, center, pixels, unit.Team, hp, trailingHealth[i]);
            }
            foreach (var arrow in arrows)
                if (arrow.target) DrawArrow(mesh, arrow, pixels);
            foreach (var number in numbers)
                if (number.age < .16f && number.text.gameObject.activeSelf)
                    DrawSpark(mesh, Project(number.origin), number.age / .16f, number.critical);
        }

        static void DrawBar(VertexHelper mesh, Vector2 center, float pixels, BattleTeam team,
            float health, float trail)
        {
            float width = pixels * 1.16f;
            float height = pixels * .086f;
            Vector2 start = center - Vector2.right * width * .5f;
            Strip(mesh, center, Vector2.right, width + 10, height + 6, Ink);
            Strip(mesh, center, Vector2.right, width + 6, height + 2, new Color32(235, 186, 98, 255));
            Strip(mesh, center, Vector2.right, width + 4, height, new Color32(55, 24, 17, 255));
            Color32 fill = team == BattleTeam.Player
                ? new Color32(49, 205, 158, 255) : new Color32(230, 69, 43, 255);
            Strip(mesh, start + Vector2.right * (width * trail / 2), Vector2.right,
                width * trail, height, new Color32(255, 211, 131, 255));
            Vector2 middle = start + Vector2.right * (width * health / 2);
            Strip(mesh, middle, Vector2.right, width * health, height, fill);
            Strip(mesh, middle + Vector2.up * height * .32f, Vector2.right,
                width * health, height * .25f, new Color32(255, 248, 188, 135));
        }

        void DrawArrow(VertexHelper mesh, Arrow arrow, float pixels)
        {
            float t = Mathf.Clamp01(1 - (float)(arrow.impact - Time.timeAsDouble) / AttackHit.TravelTime);
            Vector2 start = Project(arrow.start);
            Vector2 end = Project(arrow.target.Visual.bounds.center);
            float arc = Mathf.Min(.45f * pixels, (end - start).magnitude * .15f);
            Vector2 tip = Vector2.Lerp(start, end, t) + Vector2.up * (4 * arc * t * (1 - t));
            Vector2 dir = (end - start + Vector2.up * (4 * arc * (1 - 2 * t))).normalized;
            Vector2 normal = new Vector2(-dir.y, dir.x);
            float length = .68f * pixels;
            Vector2 middle = tip - dir * (length / 2);
            Strip(mesh, middle, dir, length, 5, Ink);
            Strip(mesh, middle, dir, length, 2, Gold);
            foreach (int side in Sides)
            {
                Vector2 feather = (dir - side * normal * .55f).normalized;
                Strip(mesh, tip - dir * length + feather * 5, feather, 13, 5, Ink);
                Strip(mesh, tip - dir * length + feather * 5, feather, 11, 3, Gold);
            }
            Triangle(mesh, tip + dir * 4, tip - dir * 12 + normal * 7,
                tip - dir * 12 - normal * 7, Ink);
            Triangle(mesh, tip, tip - dir * 10 + normal * 4, tip - dir * 10 - normal * 4,
                new Color32(241, 252, 255, 255));
        }

        static readonly int[] Sides = { -1, 1 };

        static void DrawSpark(VertexHelper mesh, Vector2 center, float t, bool critical)
        {
            float radius = critical ? 44 : 30;
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4 + .25f;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float reach = radius * (i % 2 == 0 ? 1 : .65f);
                Strip(mesh, center + dir * (reach * (.35f + .65f * t)), dir,
                    reach * .6f * (1 - t), 4 * (1 - t), critical ? Gold : new Color32(255, 244, 191, 255));
            }
        }

        static void Strip(VertexHelper mesh, Vector2 center, Vector2 dir, float length,
            float width, Color32 tint)
        {
            Vector2 x = dir * (length / 2);
            Vector2 y = new Vector2(-dir.y, dir.x) * (width / 2);
            int i = mesh.currentVertCount;
            mesh.AddVert(center - x - y, tint, Vector2.zero);
            mesh.AddVert(center - x + y, tint, Vector2.zero);
            mesh.AddVert(center + x + y, tint, Vector2.zero);
            mesh.AddVert(center + x - y, tint, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i + 2, i + 3, i);
        }

        static void Triangle(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Color32 tint)
        {
            int i = mesh.currentVertCount;
            mesh.AddVert(a, tint, Vector2.zero);
            mesh.AddVert(b, tint, Vector2.zero);
            mesh.AddVert(c, tint, Vector2.zero);
            mesh.AddTriangle(i, i + 2, i + 1);
        }
    }
}
