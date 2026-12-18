using UnityEngine;
using UnityEngine.InputSystem;

namespace YavNav
{
    [ExecuteAlways]
    public sealed class FrontierMap : MonoBehaviour
    {
        const int HalfWidth = 40, HalfHeight = 30;
        const int CellsPerUnit = 3;
        internal const float CellSize = 1f / CellsPerUnit;
        static Vector2? returnPosition;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetReturnPosition() => returnPosition = null;

        internal static void RememberReturnPosition(Vector2 position) => returnPosition = SnapToGrid(position);

        static Vector2 SnapToGrid(Vector2 point) =>
            new Vector2(Mathf.Round(point.x * CellsPerUnit), Mathf.Round(point.y * CellsPerUnit)) / CellsPerUnit;

        [SerializeField] Camera mapCamera;
        [SerializeField] SpriteRenderer squad;
        [SerializeField, Min(0.1f)] float speed = 4;
        Rigidbody2D body;
        Vector2 destination;
        bool follow = true;
        Texture2D ground;
        Sprite fieldSprite;
        GameObject visuals;

        void OnEnable()
        {
            if (!mapCamera || !squad) return;
            visuals = new GameObject("Map visuals") { hideFlags = HideFlags.HideAndDontSave };
            visuals.transform.SetParent(transform, false);
            ground = DrawGround();
            fieldSprite = MakeSprite(ground, 24);
            Layer("Meadow", fieldSprite, -10, Color.white);
            if (!Application.isPlaying) return;

            body = squad.GetComponent<Rigidbody2D>();
            if (returnPosition is Vector2 point)
            {
                returnPosition = null;
                body.position = point;
                mapCamera.transform.position = new Vector3(point.x, point.y, mapCamera.transform.position.z);
            }
            destination = body.position;
        }

        static Sprite MakeSprite(Texture2D texture, int pixels)
        {
            return Sprite.Create(texture, new Rect(0,0,texture.width,texture.height),
                Vector2.one * .5f, pixels, 0, SpriteMeshType.FullRect);
        }

        SpriteRenderer Layer(string label, Sprite sprite, int order, Color color)
        {
            var obj = new GameObject(label) { hideFlags = HideFlags.HideAndDontSave };
            obj.transform.SetParent(visuals.transform, false);
            var layer = obj.AddComponent<SpriteRenderer>();
            layer.sprite = sprite;
            layer.sortingOrder = order;
            layer.color = color;
            return layer;
        }

        // One texture for the whole grid, including the road and meadow tufts.
        static Texture2D DrawGround()
        {
            const int size = 24;
            int w = (2 * HalfWidth + 1) * size, h = (2 * HalfHeight + 1) * size;
            var tex = new Texture2D(w,h,TextureFormat.RGBA32,true);
            var pixels = new Color32[w*h];
            var random = new System.Random(87);
            Color green = new Color32(130,166,91,255), light = new Color32(190,201,114,255);
            for (int cy=-HalfHeight; cy<=HalfHeight; cy++)
            for (int cx=-HalfWidth; cx<=HalfWidth; cx++)
            {
                float shade = Mathf.PerlinNoise(31+cx*.14f,42+cy*.14f);
                Color grass = Color.Lerp(green,light,shade + (float)random.NextDouble()*.12f);
                int tuft = random.Next(3,20), row = random.Next(4,19);
                bool dotted = random.Next(4)==0;
                for (int x=0;x<size;x++)
                {
                    float worldX = cx + (x+.5f)/size - .5f;
                    float road = -1.65f * Mathf.Sin(worldX*.35f);
                    for (int y=0;y<size;y++)
                    {
                        float distance = Mathf.Abs(cy + (y+.5f)/size - .5f - road);
                        Color c = Color.Lerp(grass,new Color32(222,188,121,255),
                            1-Mathf.SmoothStep(0,1,(distance-.26f)*6));
                        if (dotted && distance>.5f && y>=row && y<=row+2 &&
                            (x==tuft || Mathf.Abs(x-tuft)==y-row+1)) c *= .82f;
                        const int cellPixels = size / CellsPerUnit;
                        if (x % cellPixels == 0 || y % cellPixels == 0) c *= .9f;
                        c.a = 1;
                        pixels[((cy+HalfHeight)*size+y)*w+(cx+HalfWidth)*size+x]=c;
                    }
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply(true,true);
            return tex;
        }

        void FixedUpdate()
        {
            if (!Application.isPlaying || !body || body.position == destination) return;
            body.MovePosition(Vector2.MoveTowards(body.position, destination, speed * Time.fixedDeltaTime));
        }

        void Update()
        {
            if (!Application.isPlaying || !body) return;
            var mouse = Mouse.current;
            Vector3 view = mapCamera.transform.position;
            if (mouse != null)
            {
                float limit = Mathf.Min(HalfHeight+.5f,(HalfWidth+.5f)/mapCamera.aspect);
                float scroll = mouse.scroll.y.ReadValue();
                float zoom = scroll == 0 ? 1f : Mathf.Pow(.86f, Mathf.Sign(scroll));
                mapCamera.orthographicSize = Mathf.Clamp(mapCamera.orthographicSize * zoom,
                    Mathf.Min(3,limit), Mathf.Min(18,limit));
                if (mouse.rightButton.isPressed)
                {
                    follow = false;
                    view -= (Vector3)mouse.delta.ReadValue() * (2*mapCamera.orthographicSize/Screen.height);
                }
                Vector2 cursor = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame && mapCamera.pixelRect.Contains(cursor))
                {
                    Vector3 world = mapCamera.ScreenToWorldPoint(cursor);
                    Vector2 cell = SnapToGrid(world);
                    if (Mathf.Abs(cell.x) > HalfWidth + .5f || Mathf.Abs(cell.y) > HalfHeight + .5f) return;
                    destination = cell;
                    follow = true;
                    if (cell.x != squad.transform.position.x) squad.flipX = cell.x < squad.transform.position.x;
                }
            }
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) follow = true;
            var unit = squad.transform;
            if (follow)
                view = Vector3.Lerp(view,new Vector3(unit.position.x,unit.position.y,view.z),
                    1-Mathf.Exp(-7*Time.deltaTime));
            float maxX = Mathf.Max(0,HalfWidth+.5f-mapCamera.orthographicSize*mapCamera.aspect);
            float maxY = Mathf.Max(0,HalfHeight+.5f-mapCamera.orthographicSize);
            mapCamera.transform.position = new Vector3(Mathf.Clamp(view.x,-maxX,maxX),
                Mathf.Clamp(view.y,-maxY,maxY),view.z);
        }

        void OnDisable()
        {
            Release(visuals);
            Release(fieldSprite);
            Release(ground);
        }

        static void Release(Object item)
        {
            if (!item) return;
            if (Application.isPlaying) Destroy(item);
            else DestroyImmediate(item);
        }
    }
}
