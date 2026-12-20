using UnityEngine;
using UnityEngine.EventSystems;

namespace Psykhushka {
    public class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
        public FirstPersonPlayer player;
        public RectTransform handle;
        public float radius = 70f;
        RectTransform area;
        void Awake() { area = transform as RectTransform; }
        public void OnPointerDown(PointerEventData e) => OnDrag(e);
        public void OnDrag(PointerEventData e) {
            if (!area || !player) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out var p);
            Vector2 v = Vector2.ClampMagnitude(p / radius, 1);
            if (handle) handle.anchoredPosition = v * radius;
            player.SetMove(v);
        }
        public void OnPointerUp(PointerEventData e) {
            if (handle) handle.anchoredPosition = Vector2.zero;
            if (player) player.SetMove(Vector2.zero);
        }
    }

    public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
        public FirstPersonPlayer player;
        Vector2 previous;
        public void OnPointerDown(PointerEventData e) { previous = e.position; if (player) player.ClearLook(); }
        public void OnDrag(PointerEventData e) {
            if (!player) return;
            Vector2 delta = e.position - previous;
            previous = e.position;
            player.SetLook(delta);
        }
        public void OnPointerUp(PointerEventData e) { if (player) player.ClearLook(); }
    }
}
