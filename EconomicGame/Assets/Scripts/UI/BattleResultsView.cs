using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace YavNav
{
    public sealed class BattleResultsView : MonoBehaviour
    {
        [SerializeField] Button buttonTemplate;
        static readonly Color32 Gold = new(255, 207, 114, 255);
        static readonly Color32 Bronze = new(173, 112, 52, 255);
        static readonly Color32 Ink = new(36, 20, 17, 255);
        static readonly Color32 Cream = new(255, 238, 199, 255);
        Font font;
        Button mapButton;

        public void Show(BattleResult result)
        {
            if (mapButton) return;
            font = buttonTemplate.GetComponentInChildren<Text>(true).font;
            var shade = Box(transform, "Results", 0, 0, 0, 0, new Color32(9, 8, 14, 158));
            shade.GetComponent<Image>().raycastTarget = true;
            shade.anchorMin = Vector2.zero;
            shade.anchorMax = Vector2.one;

            var panel = Box(shade, "Frame", 0, 0, 556, 408, Ink);
            Box(panel, "Gold rim", 0, 0, 548, 400, Gold);
            Box(panel, "Inset", 0, 0, 542, 394, Ink);
            Box(panel, "Inner rim", 0, 0, 526, 378, Bronze);
            Box(panel, "Background", 0, 0, 522, 374, new Color32(52, 30, 23, 255));

            for (int side = -1; side <= 1; side += 2)
            {
                Diamond(panel, 262 * side, 188, 12);
                Diamond(panel, 262 * side, -188, 12);
                Box(panel, "Rule", 119 * side, 70, 190, 2, Bronze);
                Diamond(panel, 17 * side, 70, 5);
            }
            Diamond(panel, 0, 70, 12);

            string title = result.Outcome switch
            {
                BattleOutcome.Victory => "Победа",
                BattleOutcome.Defeat => "Поражение",
                _ => "Ничья"
            };
            Color32 tint = result.Outcome == BattleOutcome.Defeat ? new Color32(255, 135, 101, 255) : Gold;
            Label(panel, title, 125, 62, TextAnchor.MiddleCenter, tint);
            int seconds = (int)System.Math.Ceiling(result.Duration);
            Row(panel, "Время боя", $"{seconds / 60:00}:{seconds % 60:00}", 31);
            Row(panel, "Выжило бойцов", $"{result.Survivors} из {result.PlayerCount}", -12);
            Row(panel, "Врагов повержено", $"{result.Defeated} из {result.EnemyCount}", -55);

            mapButton = Instantiate(buttonTemplate, panel, false);
            mapButton.name = "Return to map";
            var rect = (RectTransform)mapButton.transform;
            rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
            rect.anchoredPosition = new Vector2(0, -127);
            mapButton.GetComponentInChildren<Text>(true).text = "На карту";
            mapButton.onClick.AddListener(ReturnToMap);
            mapButton.gameObject.SetActive(true);
        }

        void ReturnToMap()
        {
            mapButton.interactable = false;
            SceneManager.LoadSceneAsync("Frontier");
        }

        void Row(Transform parent, string caption, string value, float y)
        {
            Label(parent, caption, y, 27, TextAnchor.MiddleLeft, Cream);
            Label(parent, value, y, 27, TextAnchor.MiddleRight, Gold);
        }

        void Label(Transform parent, string value, float y, int size, TextAnchor alignment, Color32 color)
        {
            var text = Create<Text>(parent, value, 0, y, 428, size * 1.5f, color);
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.alignByGeometry = true;
            text.text = value;
        }

        static void Diamond(Transform parent, float x, float y, float size)
        {
            Box(parent, "Diamond", x, y, size, size, Gold).localRotation = Quaternion.Euler(0, 0, 45);
        }

        static RectTransform Box(Transform parent, string name, float x, float y, float w, float h, Color32 color)
            => Create<Image>(parent, name, x, y, w, h, color).rectTransform;

        static T Create<T>(Transform parent, string name, float x, float y, float w, float h, Color32 color)
            where T : Graphic
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            obj.layer = parent.gameObject.layer;
            obj.transform.SetParent(parent, false);
            var graphic = obj.AddComponent<T>();
            graphic.raycastTarget = false;
            graphic.color = color;
            graphic.rectTransform.sizeDelta = new Vector2(w, h);
            graphic.rectTransform.anchoredPosition = new Vector2(x, y);
            return graphic;
        }
    }
}
