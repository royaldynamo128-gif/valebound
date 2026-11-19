using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Valebound;

namespace Valebound.UI
{
    /// <summary>Touch button firing one-shot actions (jump, interact, horn...).</summary>
    [RequireComponent(typeof(Image))]
    public class TapButton : MonoBehaviour, IPointerDownHandler
    {
        public enum TapAction { Jump, Interact, EnterExitVehicle, Horn, Camera, Map, Pause, Headlights, Radio }

        [SerializeField] private TapAction action;

        public void OnPointerDown(PointerEventData e)
        {
            var hub = TouchInputHub.Instance;
            var gm = GameManager.Instance;
            var ui = UIManager.Instance;
            switch (action)
            {
                case TapAction.Jump: hub?.QueueJump(); break;
                case TapAction.Interact:
                    gm?.Player?.GetComponent<PlayerInteraction>()?.TryInteract();
                    break;
                case TapAction.EnterExitVehicle:
                    var v = gm?.CurrentVehicle;
                    if (v != null) v.EjectOccupant();
                    else gm?.Player?.GetComponent<PlayerInteraction>()?.TryInteract();
                    break;
                case TapAction.Horn:
                    if (gm != null && gm.CurrentVehicle != null) gm.CurrentVehicle.Controller.PlayHorn();
                    break;
                case TapAction.Map: ui?.ToggleMap(); break;
                case TapAction.Pause: ui?.TogglePause(); break;
                case TapAction.Headlights:
                    if (gm != null && gm.CurrentVehicle != null) gm.CurrentVehicle.Controller.ToggleHeadlights();
                    break;
                case TapAction.Radio:
                    Systems.AudioManager.Instance?.PlayStation(UnityEngine.Random.value < 0.5f ? "lofi" : "calm");
                    break;
                case TapAction.Camera: break; // camera cycle reserved
            }
        }
    }
}
