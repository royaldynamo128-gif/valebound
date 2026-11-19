using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;

namespace Valebound.Systems
{
/// <summary>
    /// 60 collectible signal shards scattered by WorldBuilder. Grants credits, XP
    /// and achievement at milestones; spawns the pickup effect & sound.
    /// </summary>
    public class CollectibleManager : MonoBehaviour
    {
        public static CollectibleManager Instance { get; private set; }

        [Serializable]
        public class Shard
        {
            public int index;
            public Vector3 pos;
            public bool collected;
        }

        [Header("Baked shard positions")]
        [SerializeField] private Shard[] shards;

        public Shard[] Shards => shards;
        public int CollectedCount { get; private set; }

        private readonly HashSet<int> collected = new HashSet<int>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void NotifyCollected(int index)
        {
            if (collected.Contains(index)) return;
            collected.Add(index);
            CollectedCount++;
            GameEvents.RaiseShardCollected(index);

            int reward = 25 + CollectedCount * 2;
            EconomyManager.Instance?.AddCredits(reward);
            EconomyManager.Instance?.AddXp(20);

            if (CollectedCount == 10) AchievementSystem.Instance?.Unlock("shard_10");
            if (CollectedCount == 30) AchievementSystem.Instance?.Unlock("shard_30");
            if (CollectedCount == 60) AchievementSystem.Instance?.Unlock("shard_all");
            DailyChallengeSystem.Instance?.Notify("shards");

            if (CollectedCount % 10 == 0)
                UI.UIManager.Instance?.ShowNotification("Signal Shards",
                    $"{CollectedCount}/60 collected. +{reward} credits.", 3f);
        }

        /// <summary>Editor WorldBuilder injects baked shard data here.</summary>
        public void SetShards(Shard[] baked) => shards = baked;

        public void CaptureSaveData(SaveData d) => d.collectedShards = new List<int>(collected);

        public void ApplySaveData(SaveData d)
        {
            collected.Clear();
            CollectedCount = 0;
            foreach (var i in d.collectedShards) collected.Add(i);
            if (shards == null) return;
            foreach (var s in shards) s.collected = collected.Contains(s.index);
        }
    }
}
