using UnityEngine;

namespace YavNav
{
    // Keep both formations visible while the clearing fills the screen.
    [RequireComponent(typeof(Camera))]
    public sealed class BattleFraming : MonoBehaviour
    {
        [SerializeField] SpriteRenderer clearing;
        [SerializeField] Vector2 minimumView = new Vector2(13.2f, 9f);
        Camera battleCamera;
        float lastAspect;

        void Awake()
        {
            battleCamera = GetComponent<Camera>();
        }

        void LateUpdate()
        {
            float aspect = battleCamera.aspect;
            if (aspect <= 0 || Mathf.Approximately(aspect, lastAspect)) return;

            lastAspect = aspect;
            float height = Mathf.Max(minimumView.y, minimumView.x / aspect);
            battleCamera.orthographicSize = height * 0.5f;
            Vector2 size = clearing.sprite.bounds.size;
            float scale = Mathf.Max(height * aspect / size.x, height / size.y);
            clearing.transform.localScale = new Vector3(scale, scale, 1);
        }
    }
}
