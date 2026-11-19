using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;
using Valebound;

namespace Valebound.Systems
{
/// <summary>
    /// Three rotating challenges per calendar day: one drive, one collect, one
    /// social/misc. Rewards credits + XP; completing all three grants a bonus.
    /// </summary>
    public class DailyChallengeSystem : MonoBehaviour
    {
        public static DailyChallengeSystem Instance { get; private set; }

        [Serializable]
        public class Challenge
        {
            public string id;
            public string title;
            public string description;
            public int target;          // e.g. km x10, shards, jobs
            public int progress;
            public int rewardCredits;
            public int rewardXp;
            public bool claimed;
        }

        public Challenge[] Today { get; private set; } = Array.Empty<Challenge>();
        private string currentDate = "";
        private bool allBonusClaimed;

        private readonly Dictionary<string, Action<int>> counters = new Dictionary<string, Action<int>>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start()
        {
            RollForToday();
        }

        private void RollForToday()
        {
            string today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            if (today == currentDate && Today.Length > 0) return;
            currentDate = today;

            // deterministic per-date pool
            int seed = today.GetHashCode();
            var rng = new System.Random(seed);
            var pool = new (string id, string title, string desc, int target, int credits, int xp)[]
            {
                ("drive_km",     "Road Trip",       "Drive 3 km in any vehicle",            30, 150, 60),
                ("shards",       "Signal Sweep",    "Collect 5 signal shards",              5,  180, 70),
                ("courier",      "Working Day",     "Complete 2 courier jobs",              2,  160, 60),
                ("airtime",      "Get Some Air",    "Bank 2 seconds of total air time",     2,  200, 80),
                ("races",        "Lap Dog",         "Finish 1 race",                        1,  220, 90),
                ("photos",       "Shutterbug",      "Photograph 1 vista",                   1,  120, 50),
                ("taxis",        "People Person",   "Complete 2 taxi passenger jobs",       2,  170, 70),
                ("biome_visit",  "Tourist",         "Visit any biome city",                 1,  150, 60),
                ("night_drive",  "Night Owl",       "Drive 1 km after 22:00",               10,  180, 70),
            };
            // pick 3 distinct
            var picked = new List<int>();
            while (picked.Count < 3) { int i = rng.Next(pool.Length); if (!picked.Contains(i)) picked.Add(i); }

            Today = new Challenge[3];
            for (int i = 0; i < 3; i++)
            {
                var p = pool[picked[i]];
                Today[i] = new Challenge
                {
                    id = p.id,
                    title = p.title,
                    description = p.desc,
                    target = p.target,
                    rewardCredits = p.credits,
                    rewardXp = p.xp,
                };
            }
            allBonusClaimed = false;
            UI.UIManager.Instance?.ShowNotification("Daily Challenges",
                $"{Today[0].title} - {Today[1].title} - {Today[2].title}", 4f);
        }

        /// <summary>Advance any challenge with this counter id (km stored x10).</summary>
        public void Notify(string counterId, int amount = 1)
        {
            if (Today == null) return;
            bool any = false;
            foreach (var c in Today)
            {
                if (c.id != counterId || c.claimed) continue;
                c.progress = Mathf.Min(c.target, c.progress + amount);
                any = true;
                if (c.progress >= c.target)
                {
                    EconomyManager.Instance?.AddCredits(c.rewardCredits);
                    EconomyManager.Instance?.AddXp(c.rewardXp);
                    c.claimed = true;
                    UI.UIManager.Instance?.ShowNotification("Challenge Done",
                        $"{c.title} - +{c.rewardCredits} cr", 3f);
                    Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/levelup", 0.7f);
                }
            }
            if (any) CheckAllBonus();
        }

        private void CheckAllBonus()
        {
            if (allBonusClaimed || Today.Length < 3) return;
            foreach (var c in Today) if (!c.claimed) return;
            allBonusClaimed = true;
            EconomyManager.Instance?.AddCredits(300);
            EconomyManager.Instance?.AddXp(120);
            AchievementSystem.Instance?.Unlock("daily_triple");
            UI.UIManager.Instance?.ShowNotification("Clean Sweep!",
                "All daily challenges complete. +300 cr bonus.", 4f);
        }

        public void CaptureSaveData(SaveData d)
        {
            d.dailyChallengeDate = currentDate;
            d.dailyChallengeIds = new List<string>();
            d.completedDailyIds = new List<string>();
            foreach (var c in Today)
            {
                d.dailyChallengeIds.Add(c.id);
                if (c.claimed) d.completedDailyIds.Add(c.id);
            }
        }

        public void ApplySaveData(SaveData d)
        {
            RollForToday();
            // mark same-day completions from the save
            if (d.dailyChallengeDate == currentDate && Today != null)
                foreach (var c in Today)
                    c.claimed = d.completedDailyIds.Contains(c.id);
        }
    }

    // =====================================================================
    // TAXI PASSENGER JOBS
    // =====================================================================
}
