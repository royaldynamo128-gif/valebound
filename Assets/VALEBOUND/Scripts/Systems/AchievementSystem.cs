using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;

namespace Valebound.Systems
{
/// <summary>
    /// 18 achievements: story progress, exploration, economy, driving, collection.
    /// </summary>
    public class AchievementSystem : MonoBehaviour
    {
        public static AchievementSystem Instance { get; private set; }

        [Serializable]
        public class Achievement
        {
            public string id;
            public string title;
            [TextArea] public string description;
            public bool unlocked;
        }

        [SerializeField] private Achievement[] achievements;

        public Achievement[] Achievements => achievements;

        private readonly HashSet<string> unlocked = new HashSet<string>();
        private int courierCount;
        private float totalDriveMeters;
        private bool sub1, sub2, sub3; // race time thresholds

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void Unlock(string id)
        {
            if (unlocked.Contains(id)) return;
            unlocked.Add(id);
            if (achievements != null)
                foreach (var a in achievements)
                    if (a.id == id) a.unlocked = true;
            GameEvents.RaiseAchievementUnlocked(id);
            var a2 = Find(id);
            UI.UIManager.Instance?.ShowNotification("Achievement Unlocked",
                a2 != null ? a2.title : id, 3.5f);
            Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/achievement", 0.9f);
        }

        private Achievement Find(string id)
        {
            if (achievements == null) return null;
            foreach (var a in achievements) if (a.id == id) return a;
            return null;
        }

        // -------- notification hooks (called by other systems) --------

        public void NotifyCourierDone()
        {
            courierCount++;
            if (courierCount >= 5) Unlock("courier_5");
            if (courierCount >= 25) Unlock("courier_25");
            DailyChallengeSystem.Instance?.Notify("courier");
        }

        public void NotifyDriving(float metersThisFrame)
        {
            totalDriveMeters += metersThisFrame;
            if (totalDriveMeters > 42_195f) Unlock("drive_marathon"); // 42.2 km
            // daily challenges (km stored x10; night drive only after 22:00)
            DailyChallengeSystem.Instance?.Notify("drive_km", Mathf.RoundToInt(metersThisFrame * 10f));
            if (WorldClock.Instance != null && WorldClock.Instance.IsNight)
                DailyChallengeSystem.Instance?.Notify("night_drive", Mathf.RoundToInt(metersThisFrame * 10f));
        }

        public void NotifyRaceFinished(float seconds, bool firstPlace)
        {
            DailyChallengeSystem.Instance?.Notify("races");
            if (!firstPlace) return;
            if (seconds < 90f && !sub1) { Unlock("race_sub90"); sub1 = true; }
            if (seconds < 75f && !sub2) { Unlock("race_sub75"); sub2 = true; }
            if (seconds < 60f && !sub3) { Unlock("race_sub60"); sub3 = true; }
            Unlock("race_first");
        }

        private void Update()
        {
            // level & wealth achievements (cheap checks)
            if (EconomyManager.Instance != null)
            {
                if (EconomyManager.Instance.Level >= 10) Unlock("level_10");
                if (EconomyManager.Instance.Credits >= 10_000) Unlock("rich");
            }
        }

        public void NotifyPoiDiscovered(string poiId)
        {
            if (poiId != null && poiId.StartsWith("biome_")) DailyChallengeSystem.Instance?.Notify("biome_visit");
            if (WorldMapSystem.Instance == null) return;
            int discovered = 0;
            foreach (var p in WorldMapSystem.Instance.AllPOIs) if (p.discovered) discovered++;
            if (discovered >= 20) Unlock("explorer_20");
            if (discovered >= 45) Unlock("explorer_45");
        }

        public void CaptureSaveData(SaveData d) => d.achievements = new List<string>(unlocked);

        public void ApplySaveData(SaveData d)
        {
            unlocked.Clear();
            foreach (var id in d.achievements) { unlocked.Add(id); Unlock(id); }
        }
    }
}
