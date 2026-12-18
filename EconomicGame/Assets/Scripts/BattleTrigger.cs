using UnityEngine;
using UnityEngine.SceneManagement;

namespace YavNav
{
    public sealed class BattleTrigger : MonoBehaviour
    {
        [SerializeField] Rigidbody2D squad;
        bool loading;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (loading || !squad || other.attachedRigidbody != squad) return;
            loading = true;
            // Both the camp and the squad use circle colliders. Leave one grid step of clearance.
            Bounds camp = GetComponent<Collider2D>().bounds;
            Vector2 away = (Vector2)(other.bounds.center - camp.center);
            Vector2 direction = away.sqrMagnitude > 0 ? away.normalized : Vector2.left;
            float radius = camp.extents.x + other.bounds.extents.x + FrontierMap.CellSize;
            FrontierMap.RememberReturnPosition((Vector2)camp.center + direction * radius);
            SceneManager.LoadSceneAsync("Battle");
        }
    }
}
