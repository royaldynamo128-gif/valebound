using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valebound;

namespace Valebound.UI
{
    /// <summary>Vehicle pedals: throttle (up) and reverse/brake (down) as vertical sliders.</summary>
    [RequireComponent(typeof(Image))]
    public class VehiclePedal : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public enum Pedal { Throttle, Reverse }

        [SerializeField] private Pedal pedal;

        public void OnPointerDown(PointerEventData e)
        {
            var hub = TouchInputHub.Instance;
            if (hub == null) return;
            if (pedal == Pedal.Throttle) hub.SetVehiclePedal(1f);
            else hub.SetVehiclePedal(-1f);
        }

        public void OnPointerUp(PointerEventData e)
        {
            TouchInputHub.Instance?.SetVehiclePedal(0f);
        }
    }
}
