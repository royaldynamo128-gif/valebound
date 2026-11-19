using System;
using System.Collections.Generic;
using UnityEngine;

namespace Valebound.Systems
{
/// <summary>
    /// Spawns and recycles pooled traffic vehicles around the player using the
    /// road network. Density scales with PerformanceGovernor budget and time of day.
    /// </summary>
    public class TrafficSystem : MonoBehaviour
    {
        public static TrafficSystem Instance { get; private set; }

        [Header("Setup")]
        [SerializeField] private GameObject[] trafficPrefabs;
        [SerializeField] private Transform trafficRoot;

        [Header("Budget")]
        [SerializeField] private int maxTrafficHigh = 14;
        [SerializeField] private int maxTrafficMedium = 9;
        [SerializeField] private int maxTrafficLow = 5;
        [SerializeField] private float spawnRadius = 170f;
        [SerializeField] private float despawnRadius = 240f;
        [SerializeField] private float respawnInterval = 1.5f;

        private readonly List<GameObject> active = new List<GameObject>();
        private float spawnTimer;
        private RoadNetworkData net;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        private void Start()
        {
            net = RoadNetwork.Instance != null ? RoadNetwork.Instance.Data : null;
            if (trafficRoot == null) trafficRoot = transform;
        }

        private void Update()
        {
            if (net == null) return;
            var player = GameManager.Instance != null ? GameManager.Instance.Player : null;
            if (player == null) return;

            float budget = PerformanceGovernor.Instance != null
                ? PerformanceGovernor.Instance.SimulationBudget : 0.7f;
            var clock = WorldClock.Instance;
            // less traffic at night
            float todMult = clock != null ? clock.TrafficDensityMultiplier : 1f;
            int maxTraffic = Mathf.RoundToInt(
                (CurrentQualityIsLow() ? maxTrafficLow : CurrentQualityIsHigh() ? maxTrafficHigh : maxTrafficMedium)
                * budget * todMult);

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = respawnInterval;
                DespawnFar(player.transform.position);
                if (CountActive() < maxTraffic) TrySpawn(player.transform.position);
            }
        }

        private bool CurrentQualityIsLow() =>
            PerformanceGovernor.Instance != null && PerformanceGovernor.Instance.CurrentQuality == PerformanceGovernor.Tier.Low;
        private bool CurrentQualityIsHigh() =>
            PerformanceGovernor.Instance != null && PerformanceGovernor.Instance.CurrentQuality == PerformanceGovernor.Tier.High;

        private int CountActive()
        {
            active.RemoveAll(a => a == null || !a.activeSelf);
            return active.Count;
        }

        private void DespawnFar(Vector3 playerPos)
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                var a = active[i];
                if (a == null) { active.RemoveAt(i); continue; }
                if ((a.transform.position - playerPos).sqrMagnitude > despawnRadius * despawnRadius)
                {
                    var agent = a.GetComponent<TrafficAIAgent>();
                    if (agent != null) agent.Deactivate();
                    a.SetActive(false);
                    active.RemoveAt(i);
                }
            }
        }

        private void TrySpawn(Vector3 playerPos)
        {
            if (trafficPrefabs == null || trafficPrefabs.Length == 0) return;

            // choose a spawn node roughly in the ring [spawnRadius*0.55, spawnRadius] around the player
            int tries = 8;
            while (tries-- > 0)
            {
                Vector2 ring = UnityEngine.Random.insideUnitCircle;
                Vector3 offset = new Vector3(ring.x, 0f, ring.y).normalized * spawnRadius * UnityEngine.Random.Range(0.55f, 1f);
                int node = net.NearestNode(playerPos + offset);
                if (node < 0) return;
                Vector3 pos = net.NodePos(node);
                float d = (pos - playerPos).sqrMagnitude;
                if (d < spawnRadius * spawnRadius * 0.25f) continue; // too close
                if (d > despawnRadius * despawnRadius) continue;     // too far

                var prefab = trafficPrefabs[UnityEngine.Random.Range(0, trafficPrefabs.Length)];
                var pool = PoolManager.Instance != null
                    ? PoolManager.Instance.GetOrCreate(prefab.name, prefab, 2, maxTrafficHigh)
                    : null;
                GameObject go;
                if (pool != null) go = pool.Get(pos, Quaternion.identity);
                else go = Instantiate(prefab, pos, Quaternion.identity, trafficRoot);

                var agent = go.GetComponent<TrafficAIAgent>();
                var vc = go.GetComponent<Vehicle.VehicleController>();
                if (agent == null || vc == null)
                {
                    go.SetActive(false);
                    continue;
                }
                agent.Init(vc, net);
                agent.SpawnOnNetwork(pos);
                if (!agent.IsActive) { go.SetActive(false); continue; }
                active.Add(go);
                return;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (net == null) return;
            Gizmos.color = Color.cyan;
            foreach (var e in net.edges)
            {
                Vector3 a = net.NodePos(e.from), b = net.NodePos(e.to);
                Gizmos.DrawLine(a + Vector3.up, b + Vector3.up);
            }
        }
    }
}
