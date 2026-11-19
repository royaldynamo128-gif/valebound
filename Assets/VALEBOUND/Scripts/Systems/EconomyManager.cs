using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;

namespace Valebound.Systems
{
/// <summary>
    /// Credits, XP levels 1-30, perks. Single source of truth for progression.
    /// </summary>
    public class EconomyManager : MonoBehaviour
    {
        public static EconomyManager Instance { get; private set; }

        [Header("Leveling")]
        [SerializeField] private int xpBase = 120;
        [SerializeField] private float xpGrowth = 1.18f;
        [SerializeField] private int maxLevel = 30;

        public int Credits { get; private set; }
        public int Level { get; private set; } = 1;
        public int Xp { get; private set; }
        public int XpToNext => Mathf.CeilToInt(xpBase * Mathf.Pow(xpGrowth, Level - 1));

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void AddCredits(int amount)
        {
            if (amount <= 0) return;
            Credits += amount;
            GameEvents.RaiseCreditsChanged(Credits);
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Credits < amount) return false;
            Credits -= amount;
            GameEvents.RaiseCreditsChanged(Credits);
            return true;
        }

        public void AddXp(int amount)
        {
            if (amount <= 0) return;
            Xp += amount;
            while (Level < maxLevel && Xp >= XpToNext)
            {
                Xp -= XpToNext;
                Level++;
                GameEvents.RaiseLevelUp(Level, Xp);
                UI.UIManager.Instance?.ShowNotification(
                    $"Level {Level}", "New perks available in the pause menu.", 3f);
                Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/levelup", 0.85f);
            }
        }

        public void CaptureSaveData(SaveData d)
        {
            d.credits = Credits;
            d.level = Level;
            d.xp = Xp;
        }

        public void ApplySaveData(SaveData d)
        {
            Credits = d.credits;
            Level = Mathf.Clamp(d.level, 1, maxLevel);
            Xp = Mathf.Max(0, d.xp);
            GameEvents.RaiseCreditsChanged(Credits);
        }
    }
}
