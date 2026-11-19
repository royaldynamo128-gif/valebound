using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valebound;

namespace Valebound.UI
{
    /// <summary>Simple held-button: sprint, brake, handbrake.</summary>
    [RequireComponent(typeof(Image))]
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum HoldAction { Sprint, Brake, Handbrake }

        [SerializeField] private HoldAction action;

        public void OnPointerDown(PointerEventData e)
        {
            var hub = TouchInputHub.Instance;
            if (hub == null) return;
            switch (action)
            {
                case HoldAction.Sprint: hub.SetSprint(true); break;
                case HoldAction.Brake: hub.SetSprint(true); break;       // brake maps to reverse pedal too
                case HoldAction.Handbrake: hub.SetSprint(true); break;
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            var hub = TouchInputHub.Instance;
            if (hub == null) return;
            switch (action)
            {
                case HoldAction.Sprint:
                case HoldAction.Brake:
                case HoldAction.Handbrake:
                    hub.SetSprint(false); break;
            }
        }
    }
}
