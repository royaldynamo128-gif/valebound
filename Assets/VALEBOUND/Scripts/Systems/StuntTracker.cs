using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;
using Valebound;

namespace Valebound.Systems
{
/// <summary>
    /// Watches the driven vehicle for air time and big jumps; awards stunt
    /// credits and feeds the airtime daily challenge + achievement.
    /// </summary>
    public class StuntTracker : MonoBehaviour
    {
        public static StuntTracker Instance { get; private set; }

        [Header("Rewards")]
        [SerializeField] private float minAirTimeForCredit = 0.45f;
        [SerializeField] private int creditsPerAirSecond = 60;
        [SerializeField] private float bigJumpMeters = 6f;

        private Vehicle.VehicleController watched;
        private bool airborne;
        private float airStartTime;
        private float airTimeTotal;
        private Vector3 jumpStartPos;
        private bool landNotified;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            var gm = GameManager.Instance;
            var v = gm != null && gm.CurrentVehicle != null ? gm.CurrentVehicle.Controller : null;
            if (v == null) { airborne = false; return; }

            // airborne = not grounded raycast (same test the controller uses)
            bool ground = Physics.Raycast(v.transform.position + v.transform.up * 0.3f,
                -v.transform.up, 0.65f, ~0, QueryTriggerInteraction.Ignore);
            if (!ground)
            {
                if (!airborne)
                {
                    airborne = true;
                    airStartTime = Time.time;
                    jumpStartPos = v.transform.position;
                    landNotified = false;
                }
            }
            else if (airborne)
            {
                float airTime = Time.time - airStartTime;
                float drop = jumpStartPos.y - v.transform.position.y;
                airborne = false;
                if (airTime >= minAirTimeForCredit)
                {
                    airTimeTotal += airTime;
                    int credits = Mathf.RoundToInt(airTime * creditsPerAirSecond);
                    EconomyManager.Instance?.AddCredits(credits);
                    EconomyManager.Instance?.AddXp(Mathf.RoundToInt(airTime * 25f));
                    DailyChallengeSystem.Instance?.Notify("airtime", Mathf.Max(1, Mathf.RoundToInt(airTime)));
                    if (drop > bigJumpMeters && !landNotified)
                    {
                        landNotified = true;
                        AchievementSystem.Instance?.Unlock("big_air");
                        UI.UIManager.Instance?.ShowNotification("Big Air!",
                            $"{airTime:F1}s airborne - +{credits} cr", 3f);
                    }
                    else
                    {
                        UI.UIManager.Instance?.ShowNotification("Air Time",
                            $"{airTime:F1}s - +{credits} cr", 2.2f);
                    }
                    if (airTimeTotal > 30f) AchievementSystem.Instance?.Unlock("airtime_30");
                }
            }
        }
    }
}
