using System;
using System.Collections.Generic;
using UnityEngine;

namespace Valebound.Systems
{
    public enum POIType { CityCenter, Landmark, Shop, MissionGiver, FastTravel, Vista, Shard, Garage }

    [Serializable]
    public class POI
    {
        public string poiId;
        public string displayName;
        public POIType type;
        public Vector3 worldPos;
        public bool discovered;
    }

    /// <summary>
    /// Registry of all points of interest, discovered flags, minimap icon
    /// providers, and fast travel logic. Data baked by WorldBuilder into a JSON
    /// asset loaded at boot (no runtime mesh generation).
    /// </summary>
    public class WorldMapSystem : MonoBehaviour
    {
        public static WorldMapSystem Instance { get; private set; }

        [Header("Data (baked)")]
        [SerializeField] private POI[] pois;

        public POI[] AllPOIs => pois;
        public event Action<POI> OnPOIDiscovered;

        private readonly HashSet<string> discovered = new HashSet<string>();
        private Systems.EconomyManager economy;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Update()
        {
            var player = GameManager.Instance != null ? GameManager.Instance.Player : null;
            if (player == null || pois == null) return;

            // discovery by proximity (cheap: every 15 frames)
            if (Time.frameCount % 15 != 0) return;
            Vector3 p = player.transform.position;
            foreach (var poi in pois)
            {
                if (poi.discovered) continue;
                float r = poi.type == POIType.CityCenter ? 60f : 26f;
                if ((poi.worldPos - p).sqrMagnitude <= r * r)
                {
                    poi.discovered = true;
                    discovered.Add(poi.poiId);
                    OnPOIDiscovered?.Invoke(poi);
                    GameEvents.RaisePOIDiscovered(poi.poiId);
                    UI.UIManager.Instance?.ShowNotification("Discovered",
                        poi.displayName, 2.5f);
                    Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/discover", 0.6f);
                }
            }
        }

        public POI FindPOI(string id)
        {
            if (pois == null) return null;
            foreach (var p in pois) if (p.poiId == id) return p;
            return null;
        }

        /// <summary>Editor WorldBuilder injects baked POI data here.</summary>
        public void SetPOIs(POI[] baked) => pois = baked;

        public List<POI> GetByType(POIType type)
        {
            var list = new List<POI>();
            if (pois == null) return list;
            foreach (var p in pois) if (p.type == type) list.Add(p);
            return list;
        }

        public void CaptureSaveData(SaveData d) => d.discoveredPois = new List<string>(discovered);

        public void ApplySaveData(SaveData d)
        {
            discovered.Clear();
            if (pois == null) return;
            foreach (var id in d.discoveredPois) discovered.Add(id);
            foreach (var p in pois) p.discovered = discovered.Contains(p.poiId);
        }
    }
}
