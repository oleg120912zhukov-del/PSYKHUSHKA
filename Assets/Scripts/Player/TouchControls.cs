using UnityEngine;
using UnityEngine.EventSystems;

namespace Psykkhushka {
    public class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler {
        public FirstPersonBlayer player; public RectTransform handle; public float radius = 70f;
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
        public void OnPointerUp(PointerEventData e) { if (handle) handle.anchoredPosition = Vector2.zero; if (player) player.SetMove(Vector2.zero); }
    }
    public class TouchLookArea : MonoBehav¥½ÕÈ°%A½¥¹Ñ•É½İ¹!…¹‘±•È°%É…!…¹‘±•È°%A½¥¹Ñ•ÉUÁ!…¹‘±•Èì(€€€€€€€ÁÕ‰±¥Œ¥ÉÍÑA•ÉÍ½¹A±…å•ÈÁ±…å•ÈìY•Ñ½ÈÈÁÉ•Ù¥½ÕÌì(€€€€€€€ÁÕ‰±¥ŒÙ½¥=¹A½¥¹Ñ•É½İ¸¡A½¥¹Ñ•ÉÙ•¹Ñ…Ñ„”¤ìÁÉ•Ù¥½ÕÌ€ô”¹Á½Í¥Ñ¥½¸ì¥˜€¡Á±…å•È¤Á±…å•È¹±•…É1½½¬ ¤ìô(€€€€€€€ÁÕ‰±¥ŒÙ½¥=¹É…œ¡A½¥¹Ñ•ÉÙ•¹Ñ…Ñ„”¤ì¥˜€ …Á±…å•È¤É•ÑÕÉ¸ìY•Ñ½ÈÈ€ô”¹Á½Í¥Ñ¥½¸€´ÁÉ•Ù¥½ÕÌìÁÉ•Ù¥½ÕÌ€ô”¹Á½Í¥Ñ¥½¸ìÁ±…å•È¹M•Ñ1½½¬¡¤ìô(€€€€€€€ÁÕ‰±¥ŒÙ½¥=¹A½¥¹Ñ•ÉUÀ¡A½¥¹Ñ•ÉÙ•¹Ñ…Ñ„”¤ì¥˜€¡Á±…å•È¤Á±…å•È¹±•…É1½½¬ ¤ìô(€€€ô)ô