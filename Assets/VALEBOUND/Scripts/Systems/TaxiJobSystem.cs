using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;
using Valebound;

namespace Valebound.Systems
{
/// <summary>
    /// Hop-in taxi jobs: pedestrians with a "Taxi?" prompt ride with you to a
    /// destination POI. Fare scales with distance; tipping for smooth driving.
    /// </summary>
    public class TaxiJobSystem : MonoBehaviour
    {
        public static TaxiJobSystem Instance { get; private set; }

        [Header("Fares")]
        [SerializeField] private int baseFare = 40;
        [SerializeField] private int perKm = 22;
        [SerializeField] private float smoothTipMultiplier = 1.4f;

        public class ActiveFare
        {
            public GameObject passenger;
            public string destName;
            public Vector3 destPos;
            public float distanceMeters;
            public bool inTransit;
        }

        public ActiveFare Current { get; private set; }
        private int jobsDone;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>Called by TaxiPassengerNPC when the player picks them up.</summary>
        public bool BeginFare(GameObject passenger, out string destName, out Vector3 destPos)
        {
            destName = null; destPos = default;
            if (Current != null) return false;
            var map = WorldMapSystem.Instance;
            if (map == null || map.AllPOIs == null || map.AllPOIs.Length == 0) return false;

            // pick a POI 250-1200 m away
            var player = GameManager.Instance != null ? GameManager.Instance.Player : null;
            Vector3 ppos = player != null ? player.transform.position : Vector3.zero;
            var candidates = new List<POI>();
            foreach (var poi in map.AllPOIs)
            {
                float d = Vector3.Distance(poi.worldPos, ppos);
                if (d > 250f && d < 1200f) candidates.Add(poi);
            }
            if (candidates.Count == 0) return false;
            var dest = candidates[UnityEngine.Random.Range(0, candidates.Count)];

            Current = new ActiveFare
            {
                passenger = passenger,
                destName = dest.displayName,
                destPos = dest.worldPos,
                distanceMeters = Vector3.Distance(dest.worldPos, ppos),
                inTransit = true,
            };
            destName = dest.displayName;
            destPos = dest.worldPos;
            UI.UIManager.Instance?.ShowNotification("Fare Accepted",
                $"Take the passenger to {dest.displayName}.", 3.5f);
            return true;
        }

        private void Update()
        {
            if (Current == null || !Current.inTransit) return;
            var gm = GameManager.Instance;
            if (gm == null) return;
            // dropped off at destination while in a vehicle
            var v = gm.CurrentVehicle;
            if (v == null) return;
            if ((v.transform.position - Current.destPos).sqrMagnitude < 14f * 14f)
            {
                CompleteFare();
            }
        }

        private void CompleteFare()
        {
            int fare = baseFare + Mathf.RoundToInt(Current.distanceMeters / 1000f * perKm);
            // smooth driving tip: durability of the vehicle as proxy
            var v = GameManager.Instance != null ? GameManager.Instance.CurrentVehicle : null;
            if (v != null && v.Controller.Durability01 > 0.9f) fare = Mathf.RoundToInt(fare * smoothTipMultiplier);
            EconomyManager.Instance?.AddCredits(fare);
            EconomyManager.Instance?.AddXp(40 + (int)(Current.distanceMeters / 100f));
            jobsDone++;
            DailyChallengeSystem.Instance?.Notify("taxis");
            if (jobsDone >= 10) AchievementSystem.Instance?.Unlock("taxi_10");
            UI.UIManager.Instance?.ShowNotification("Fare Complete",
                $"+{fare} cr{(v != null && v.Controller.Durability01 > 0.9f ? " (smooth ride tip!)" : "")}", 3.5f);
            Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/mission_complete", 0.7f);

            // passenger hops out
            if (Current.passenger != null)
            {
                Current.passenger.GetComponent<NPC.TaxiPassengerNPC>()?.DropOff(v != null ? v.transform.position : Current.destPos);
            }
            Current = null;
        }

        public void CancelFare()
        {
            if (Current == null) return;
            UI.UIManager.Instance?.ShowNotification("Fare Lost",
                "The passenger gave up and walked.", 3f);
            Current.passenger?.GetComponent<NPC.TaxiPassengerNPC>()?.DropOff(Current.destPos);
            Current = null;
        }
    }

    // =====================================================================
    // STUNT TRACKER
    // =====================================================================
}
