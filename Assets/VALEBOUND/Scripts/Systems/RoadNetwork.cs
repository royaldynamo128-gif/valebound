using System;
using UnityEngine;

namespace Valebound.Systems
{
    /// <summary>
    /// Runtime singleton wrapper providing the baked RoadNetworkData to traffic and missions.
    /// </summary>
    public class RoadNetwork : MonoBehaviour
    {
        public static RoadNetwork Instance { get; private set; }
        [SerializeField] private RoadNetworkData data;
        public RoadNetworkData Data => data;
        public void SetData(RoadNetworkData d) => data = d;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
