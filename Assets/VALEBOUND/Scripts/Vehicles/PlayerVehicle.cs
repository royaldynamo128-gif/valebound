using System;
using UnityEngine;
using Valebound;
using Valebound.Core;
using Valebound;

namespace Valebound.Vehicle
{
/// <summary>
    /// Player-facing vehicle wrapper: enter/exit choreography, control binding,
    /// camera mode switch, HUD hookup. Bikes also show/hide their rider rig.
    /// </summary>
    public class PlayerVehicle : MonoBehaviour
    {
        private VehicleController vc;
        private PlayerController player;
        private bool occupied;
        private Transform riderSlot;
        private bool isBike;

        public bool IsOccupied => occupied;
        public VehicleController Controller => vc;
        public bool IsBike => isBike;

        private void Awake()
        {
            vc = GetComponent<VehicleController>();
        }

        /// <summary>Editor VehicleRosterBuilder injects the bike rider seat here.</summary>
        public void SetRiderSlot(Transform slot) => riderSlot = slot;
        public void SetIsBike(bool bike) => isBike = bike;

        public void Enter(PlayerController p)
        {
            if (occupied || vc == null) return;
            occupied = true;
            player = p;
            p.InVehicle = true;
            p.gameObject.SetActive(false);
            vc.SetPlayerDriven(true);
            // bike: rider model on (player capsule hidden anyway)
            if (riderSlot != null) riderSlot.gameObject.SetActive(true);
            GameManager.Instance?.NotifyVehicleEntered(this);
            if (player.CameraRig != null)
            {
                player.CameraRig.Bind(vc.transform);
                player.CameraRig.SetVehicleMode(true);
                player.CameraRig.SnapBehind(vc.transform.eulerAngles.y);
            }
            Systems.AudioManager.Instance?.PlayOneShot3D("sfx/vehicle/door", transform.position, 0.8f);
            if (MissionManager.Instance != null)
                MissionManager.Instance.NotifyVehicleEntered(vc.Def != null ? vc.Def.vehicleId : "");
        }

        public void EjectOccupant(bool silent = false)
        {
            if (!occupied || player == null) { occupied = false; return; }
            Vector3 exitPos = transform.position + transform.right * 1.9f + Vector3.up * 0.4f;
            // smarter exit: try sidewalk side, fall back to right, then behind
            if (Physics.Raycast(transform.position + Vector3.up * 0.6f, transform.right, 1.6f))
                exitPos = transform.position - transform.right * 1.9f + Vector3.up * 0.4f;
            player.gameObject.SetActive(true);
            player.Teleport(exitPos, false);
            player.InVehicle = false;
            vc.SetPlayerDriven(false);
            if (riderSlot != null) riderSlot.gameObject.SetActive(false);
            if (player.CameraRig != null)
            {
                player.CameraRig.Bind(player.transform);
                player.CameraRig.SetVehicleMode(false);
            }
            if (!silent)
            {
                Systems.AudioManager.Instance?.PlayOneShot3D("sfx/vehicle/door", transform.position, 0.8f);
            }
            GameManager.Instance?.NotifyVehicleExited(this);
            occupied = false;
            player = null;
        }

        private void Update()
        {
            if (!occupied || player == null) return;

            var hub = TouchInputHub.Instance;
            if (hub == null) return;

            // drive input: steering from joystick X, throttle from pedal (joystick Y as fallback)
            float steer = hub.MoveInput.x;
            float throttle = Mathf.Abs(hub.VehiclePedal) > 0.05f ? hub.VehiclePedal : hub.MoveInput.y;
            vc.SetDriveInput(steer, throttle, hub.SprintHeld);
        }
    }
}
