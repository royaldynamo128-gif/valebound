using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valebound;

namespace Valebound.UI
{
    /// <summary>
    /// Virtual joystick: drag anywhere in its zone; knob follows within radius;
    /// outputs normalized direction to TouchInputHub. Left or right handed.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private RectTransform baseRing;
        [SerializeField] private float maxRadius = 72f;
        [SerializeField] private bool isVehicleSteering;

        public Vector2 Value { get; private set; }
        public bool IsHeld { get; private set; }

        private CanvasGroup canvasGroup;
        private Vector2 baseCenter;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (baseRing != null) baseCenter = baseRing.position;
        }

        private void Start()
        {
            ApplyHandedness();
        }

        private void ApplyHandedness()
        {
            var settings = SaveSystem.LoadSettings();
            if (!settings.leftHanded) return;
            var rt = transform as RectTransform;
            if (rt == null || rt.parent == null) return;
            // mirror across parent center
            Vector2 anchor = rt.anchorMin;
            rt.anchorMin = new Vector2(1f - anchor.x, anchor.y);
            rt.anchorMax = rt.anchorMin;
            rt.anchoredPosition = new Vector2(-rt.anchoredPosition.x, rt.anchoredPosition.y);
        }

        public void OnPointerDown(PointerEventData e)
        {
            IsHeld = true;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!IsHeld) return;
            Vector2 delta = e.position - (Vector2)baseRing.position;
            Vector2 clamped = Vector2.ClampMagnitude(delta, maxRadius);
            if (knob != null) knob.anchoredPosition = clamped;
            Value = clamped / maxRadius;
            if (TouchInputHub.Instance != null) TouchInputHub.Instance.SetMove(Value);
        }

        public void OnPointerUp(PointerEventData e)
        {
            IsHeld = false;
            Value = Vector2.zero;
            if (knob != null) knob.anchoredPosition = Vector2.zero;
            if (TouchInputHub.Instance != null) TouchInputHub.Instance.SetMove(Vector2.zero);
            if (canvasGroup != null) canvasGroup.alpha = 0.55f;
        }
    }
}
