using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Valebound.Systems;
using Valebound;
using Valebound.Vehicle;

namespace Valebound.UI
{
/// <summary>Loading screen with rotating tips.</summary>
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text tipText;
        [SerializeField] private float tipInterval = 4f;

        private static readonly string[] Tips =
        {
            "Hold SPRINT to run - watch your stamina bar.",
            "Tap the map button anytime to check Aurora Valley.",
            "Signal shards glow blue. 60 are hidden across the valley.",
            "Fast travel unlocks at level 3 - visit guild offices.",
            "Rain reduces grip. Brake earlier.",
            "The Bounders garage gets new stock as the story continues.",
            "Traffic is lighter at night - good for courier records.",
            "Tap the radio button for music while you drive.",
            "Photo vistas give bonus XP on first visit.",
            "Cass's races are replayable - beat your best time.",
        };

        private float timer;
        private int tipIndex;

        private void OnEnable()
        {
            tipIndex = UnityEngine.Random.Range(0, Tips.Length);
            ShowTip();
            timer = 0f;
        }

        private void Update()
        {
            timer += Time.unscaledDeltaTime;
            if (timer >= tipInterval)
            {
                timer = 0f;
                tipIndex = (tipIndex + 1) % Tips.Length;
                ShowTip();
            }
        }

        private void ShowTip()
        {
            if (tipText != null) tipText.text = Tips[tipIndex];
        }
    }
}
