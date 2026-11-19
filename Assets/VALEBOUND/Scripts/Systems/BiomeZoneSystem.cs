using System;
using System.Collections.Generic;
using UnityEngine;

namespace Valebound.Systems
{
/// <summary>
    /// Singleton tracker: which biome zone the player is inside; applies zone
    /// atmosphere and shows the zone banner once per entry.
    /// </summary>
    public class BiomeZoneSystem : MonoBehaviour
    {
        public static BiomeZoneSystem Instance { get; private set; }

        private readonly System.Collections.Generic.List<BiomeZone> inside = new System.Collections.Generic.List<BiomeZone>();
        private readonly System.Collections.Generic.HashSet<BiomeZone.Biome> visitedBiomes = new System.Collections.Generic.HashSet<BiomeZone.Biome>();
        private BiomeZone current;
        private float blend;
        private float blendTarget;
        private bool announced;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public void NotifyPlayerInZone(BiomeZone z)
        {
            if (!inside.Contains(z)) inside.Add(z);
            if (!visitedBiomes.Contains(z.biome))
            {
                visitedBiomes.Add(z.biome);
                if (visitedBiomes.Count >= 4)
                    AchievementSystem.Instance?.Unlock("biome_tourist");
            }
            if (current == null) SetCurrent(z);
        }

        public void NotifyPlayerLeftZone(BiomeZone z)
        {
            inside.Remove(z);
            if (current == z)
                SetCurrent(inside.Count > 0 ? inside[inside.Count - 1] : null);
        }

        private void SetCurrent(BiomeZone z)
        {
            current = z;
            blendTarget = z != null ? 1f : 0f;
            announced = false;
            if (z != null)
            {
                UI.UIManager.Instance?.ShowNotification(z.ZoneLabel, "Weather shifting with the terrain.", 3f);
                announced = true;
                // biome zones suspend global weather transitions while inside
                WeatherSystem.Instance?.ForceWeather(WeatherSystem.WeatherType.Clear);
            }
            else
            {
                RenderSettings.fogDensity = 0.0015f;
            }
        }

        private void Update()
        {
            if (current == null) return;
            blend = Mathf.MoveTowards(blend, blendTarget, Time.deltaTime * 0.5f);
            current.ApplyAtmosphere(blend);
            if (!announced && blend > 0.5f)
            {
                announced = true;
                GameEvents.RaisePOIDiscovered("biome_" + current.biome);
            }
        }
    }
}
