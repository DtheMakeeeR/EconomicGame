using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace YavNav
{
    public sealed class BattleDeployment : MonoBehaviour
    {
        [SerializeField] Camera boardCamera;
        [SerializeField] BattleGrid grid;
        [SerializeField] Button startButton;

        public bool IsLocked { get; private set; }

        BattleUnit dragged;
        Vector3 grabPoint;
        Vector3 fighterOrigin;
        int originalOrder;
        SpriteRenderer highlighted;
        Color originalTint;

        void OnEnable() => startButton.onClick.AddListener(Confirm);

        void OnDisable()
        {
            startButton.onClick.RemoveListener(Confirm);
            FinishDrag(null);
        }

        void OnApplicationFocus(bool focused)
        {
            if (!focused) FinishDrag(null);
        }

        void Confirm()
        {
            if (IsLocked) return;
            FinishDrag(null);
            IsLocked = true;
            startButton.gameObject.SetActive(false);
        }

        void Update()
        {
            if (IsLocked) return;
            var mouse = Mouse.current;
            if (mouse == null || mouse.rightButton.wasPressedThisFrame ||
                Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                FinishDrag(null);
                return;
            }

            Vector2 screen = mouse.position.ReadValue();
            Vector3 point = boardCamera.ScreenToWorldPoint(screen);
            point.z = 0;
            if (dragged == null)
            {
                if (!mouse.leftButton.wasPressedThisFrame ||
                    RectTransformUtility.RectangleContainsScreenPoint(
                        (RectTransform)startButton.transform, screen)) return;
                var source = grid.GetCellAtPosition(point);
                var unit = source ? source.Occupant : null;
                if (!unit || unit.Team != BattleTeam.Player || !unit.Visual.bounds.Contains(point)) return;
                dragged = unit;
                grabPoint = point;
                fighterOrigin = unit.transform.position;
                originalOrder = unit.Visual.sortingOrder;
                unit.Visual.sortingOrder = originalOrder + 10;
            }

            var cell = grid.GetCellAtPosition(point);
            var target = cell && cell.Side == DeploymentSide.Player ? cell : null;
            if (mouse.leftButton.wasReleasedThisFrame || !mouse.leftButton.isPressed)
            {
                FinishDrag(target);
                return;
            }

            Vector3 offset = point - grabPoint;
            dragged.transform.position = fighterOrigin + offset;
            Highlight(target ? target.View : null);
        }

        void Highlight(SpriteRenderer cell)
        {
            if (highlighted == cell) return;
            if (highlighted) highlighted.color = originalTint;
            highlighted = cell;
            if (!cell) return;
            originalTint = cell.color;
            cell.color = new Color(.54f, 1f, .68f, 1f);
        }

        void FinishDrag(HexCell target)
        {
            if (dragged == null) return;
            Highlight(null);
            dragged.Visual.sortingOrder = originalOrder;
            dragged.transform.position = fighterOrigin;
            if (target) dragged.Deploy(target);
            dragged = null;
        }
    }
}
