using System;
using System.Collections.Generic;
using UnityEngine;
using Valebound.Core;

namespace Valebound.Systems
{
/// <summary>
    /// Vehicle progression: which vehicles are unlocked / owned, spawn-on-demand
    /// at garage POIs, paint color selection & persistence.
    /// </summary>
    public class VehicleGarage : MonoBehaviour
    {
        public static VehicleGarage Instance { get; private set; }

        [Serializable]
        public class GarageEntry
        {
            public string vehicleId;
            public Vehicle.VehicleDef def;
            public bool unlocked;
            public bool owned;
        }

        [Header("All vehicles (populated at build from Data/ defs)")]
        [SerializeField] private GarageEntry[] entries;

        [Header("Spawn-on-demand")]
        [SerializeField] private Transform spawnRoot;
        [SerializeField] private float spawnClearance = 4f;

        public event Action<string> OnVehicleUnlocked;
        public event Action<string, string> OnPaintChanged;      // vehicleId, paintId

        public GarageEntry[] Entries => entries;

        private readonly HashSet<string> unlockedIds = new HashSet<string>();
        private readonly HashSet<string> ownedIds = new HashSet<string>();
        private readonly Dictionary<string, string> paints = new Dictionary<string, string>();
        private readonly Dictionary<string, Vehicle.VehicleDef> defsById = new Dictionary<string, Vehicle.VehicleDef>();
        private Vehicle.PlayerVehicle lastSpawned;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start()
        {
            // index defs for id lookups
            if (entries != null)
                foreach (var e in entries)
                    if (e != null && e.def != null) defsById[e.vehicleId] = e.def;
        }

        /// <summary>Editor DataAssetBuilder injects the roster here.</summary>
        public void SetEntries(GarageEntry[] baked) => entries = baked;

        public void Unlock(string vehicleId)
        {
            unlockedIds.Add(vehicleId);
            var e = Find(vehicleId);
            if (e != null) e.unlocked = true;
            OnVehicleUnlocked?.Invoke(vehicleId);
        }

        /// <summary>Force-unlock everything the player owns (used after load).</summary>
        public void UnlockAllOwned()
        {
            foreach (var id in ownedIds) Unlock(id);
        }

        public GarageEntry Find(string vehicleId)
        {
            if (entries == null) return null;
            foreach (var e in entries) if (e != null && e.vehicleId == vehicleId) return e;
            return null;
        }

        public bool TryBuy(string vehicleId, out string message)
        {
            var e = Find(vehicleId);
            if (e == null) { message = "Unknown vehicle."; return false; }
            if (e.owned) { message = "Already owned."; return false; }
            if (!e.unlocked) { message = "Locked — progress the story."; return false; }
            if (EconomyManager.Instance == null || !EconomyManager.Instance.TrySpend(e.def.price))
            { message = "Not enough credits."; return false; }
            e.owned = true;
            ownedIds.Add(vehicleId);
            message = $"{e.def.displayName} added to your garage!";
            UI.UIManager.Instance?.ShowNotification("Vehicle Purchased", message, 3.5f);
            return true;
        }

        // ---------------- paint ----------------

        /// <summary>Purchase & apply a paint to an owned vehicle (premium paints cost credits).</summary>
        public bool TryPaint(string vehicleId, string paintId, out string message)
        {
            var e = Find(vehicleId);
            if (e == null || !e.owned) { message = "You don't own that vehicle."; return false; }
            var target = lastSpawned != null && lastSpawned.Controller.Def.vehicleId == vehicleId
                ? lastSpawned : null;
            var skin = target != null ? target.GetComponent<Vehicle.VehicleSkin>() : null;
            if (skin == null || !skin.TryGetPaint(paintId, out var opt))
            { message = "Unknown paint."; return false; }
            if (opt.price > 0 && EconomyManager.Instance != null
                && !EconomyManager.Instance.TrySpend(opt.price))
            { message = "Not enough credits for that paint."; return false; }
            skin.ApplyPaint(paintId);
            paints[vehicleId] = paintId;
            message = $"{e.def.displayName} repainted {opt.displayName}.";
            OnPaintChanged?.Invoke(vehicleId, paintId);
            SaveSystem.SaveAutosave(MissionManager.Instance.CaptureCurrentState());
            return true;
        }

        /// <summary>Reapply stored paint when a vehicle spawns.</summary>
        public string GetStoredPaint(string vehicleId) =>
            paints.TryGetValue(vehicleId, out var p) ? p : null;

        // ---------------- spawn ----------------

        /// <summary>Spawn an owned vehicle at the garage pad facing the road.</summary>
        public Vehicle.PlayerVehicle SpawnOwned(string vehicleId, Vector3 pos, float heading)
        {
            var e = Find(vehicleId);
            if (e == null || !e.owned)
            {
                UI.UIManager.Instance?.ShowNotification("Garage",
                    e == null ? "Unknown vehicle." : "You don't own that vehicle yet.", 3f);
                return null;
            }
            var prefab = LoadVehiclePrefab(vehicleId);
            if (prefab == null) return null;
            if (spawnRoot == null)
            {
                spawnRoot = new GameObject("GarageSpawns").transform;
                DontDestroyOnLoad(spawnRoot.gameObject);
            }
            if (lastSpawned != null) Destroy(lastSpawned.gameObject);
            var go = Instantiate(prefab, pos, Quaternion.Euler(0f, heading, 0f), spawnRoot);
            var pv = go.GetComponent<Vehicle.PlayerVehicle>();
            lastSpawned = pv;
            // reapply saved paint
            var skin = go.GetComponent<Vehicle.VehicleSkin>();
            var paint = GetStoredPaint(vehicleId);
            if (skin != null && !string.IsNullOrEmpty(paint)) skin.ApplyPaint(paint);
            UI.UIManager.Instance?.ShowNotification("Garage",
                $"{e.def.displayName} delivered.", 2.5f);
            return pv;
        }

        private static GameObject LoadVehiclePrefab(string vehicleId)
        {
#if UNITY_EDITOR
            var path = $"Assets/VALEBOUND/Prefabs/Vehicles/Vehicle_{vehicleId}.prefab";
            return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
#else
            // runtime: resources folder copy built by BuildScript
            return UnityEngine.Resources.Load<GameObject>($"Vehicles/Vehicle_{vehicleId}");
#endif
        }

        public void CaptureSaveData(SaveData d)
        {
            d.unlockedVehicles = new List<string>(unlockedIds);
            d.ownedVehicleIds = new List<string>(ownedIds);
            d.vehiclePaints = new List<string>();
            foreach (var kv in paints)
            {
                d.vehiclePaints.Add(kv.Key);
                d.vehiclePaints.Add(kv.Value);
            }
        }

        public void ApplySaveData(SaveData d)
        {
            unlockedIds.Clear(); ownedIds.Clear(); paints.Clear();
            foreach (var id in d.unlockedVehicles) unlockedIds.Add(id);
            foreach (var id in d.ownedVehicleIds) ownedIds.Add(id);
            for (int i = 0; i + 1 < d.vehiclePaints.Count; i += 2)
                paints[d.vehiclePaints[i]] = d.vehiclePaints[i + 1];
            if (entries != null)
                foreach (var e in entries)
                {
                    if (e == null) continue;
                    e.unlocked = unlockedIds.Contains(e.vehicleId) || e.def != null && e.def.price == 0;
                    e.owned = ownedIds.Contains(e.vehicleId) || e.def != null && e.def.price == 0;
                }
        }
    }
}
