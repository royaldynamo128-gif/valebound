using System;
using System.Collections.Generic;
using UnityEngine;

namespace Valebound.Systems
{
/// <summary>
    /// Traffic AI agent: follows the road graph, keeps distance from the car ahead,
    /// stops briefly at intersections, despawns when far from the player.
    /// Attached (pooled) to traffic vehicle prefabs by the TrafficSystem.
    /// </summary>
    public class TrafficAIAgent : MonoBehaviour
    {
        [Header("Driving")]
        [SerializeField] private float cruiseSpeedKph = 42f;
        [SerializeField] private float followDistance = 7f;
        [SerializeField] private float intersectionStopSeconds = 1.2f;

        [Header("Awareness")]
        [SerializeField] private float forwardSensorLength = 9f;
        [SerializeField] private LayerMask vehicleMask = ~0;

        public bool IsActive { get; private set; }
        public bool IsAudible => (transform.position - listenerPos).sqrMagnitude < 900f;

        private Vehicle.VehicleController vc;
        private RoadNetworkData net;
        private List<int> path = new List<int>();
        private int pathIndex;
        private float stopTimer;
        private Vector3 lastPos;
        private float stuckTimer;
        private static Vector3 listenerPos;
        private float repathTimer;

        public void Init(Vehicle.VehicleController controller, RoadNetworkData network)
        {
            vc = controller;
            net = network;
        }

        public void SpawnOnNetwork(Vector3 nearPos)
        {
            if (net == null) return;
            path.Clear();
            pathIndex = 0;
            int start = net.NearestNode(nearPos);
            if (start < 0) return;
            // pick a random destination node to give the car a route
            int goal = UnityEngine.Random.Range(0, net.nodes.Count);
            if (goal == start) goal = (goal + 1) % Mathf.Max(1, net.nodes.Count);
            if (!net.FindPath(start, goal, path) || path.Count < 2)
            {
                path.Clear();
                return;
            }
            transform.position = net.NodePos(start);
            transform.rotation = Quaternion.LookRotation(net.NodePos(path[1]) - net.NodePos(start));
            IsActive = true;
            stopTimer = 0f;
            stuckTimer = 0f;
            lastPos = transform.position;
        }

        private void Update()
        {
            if (!IsActive || vc == null || net == null) return;
            listenerPos = Camera.main != null ? Camera.main.transform.position : listenerPos;

            float dt = Time.deltaTime;

            // -------- advance path --------
            if (pathIndex >= path.Count)
            {
                // route finished: pick a new one
                int goal = UnityEngine.Random.Range(0, net.nodes.Count);
                net.FindPath(path.Count > 0 ? path[path.Count - 1] : net.NearestNode(transform.position), goal, path);
                pathIndex = 1;
                if (path.Count < 2) { IsActive = false; return; }
            }

            Vector3 target = net.NodePos(path[pathIndex]);
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;

            if (dist < 4f)
            {
                pathIndex++;
                return;
            }

            // -------- steering --------
            Vector3 fwd = transform.forward;
            float angle = Vector3.SignedAngle(fwd, toTarget.normalized, Vector3.up);
            float steer = Mathf.Clamp(angle / 35f, -1f, 1f);

            // -------- speed control --------
            float targetSpeed = cruiseSpeedKph / 3.6f;

            // intersection: stop before nodes flagged as intersections (simple timed stop)
            var node = net.nodes[path[pathIndex]];
            if (node.isIntersection && dist < 9f && stopTimer <= 0f && !node.isHighway)
            {
                stopTimer = intersectionStopSeconds * UnityEngine.Random.Range(0.6f, 1.4f);
            }
            if (stopTimer > 0f)
            {
                stopTimer -= dt;
                targetSpeed = 0f;
            }

            // forward sensor: slow for vehicles / player
            if (Physics.Raycast(transform.position + Vector3.up * 0.6f + fwd * 1.5f, fwd,
                    out RaycastHit hit, forwardSensorLength, vehicleMask, QueryTriggerInteraction.Ignore))
            {
                float distAhead = hit.distance;
                if (distAhead < followDistance)
                {
                    targetSpeed = Mathf.Min(targetSpeed,
                        (distAhead - 2.5f) / (followDistance - 2.5f) * cruiseSpeedKph / 3.6f);
                    if (distAhead < 3.2f) targetSpeed = 0f;
                }
            }

            float currentSpeed = Vector3.Dot(vc_rigidbody_velocity(), fwd);
            float throttle = Mathf.Clamp((targetSpeed - currentSpeed) * 0.6f, -1f, 1f);
            vc.SetDriveInput(steer, throttle, targetSpeed < 0.2f && currentSpeed > 0.5f);

            // -------- stuck detection --------
            if ((transform.position - lastPos).sqrMagnitude < 0.01f)
            {
                stuckTimer += dt;
                if (stuckTimer > 6f)
                {
                    SpawnOnNetwork(transform.position); // teleport-repath
                    stuckTimer = 0f;
                }
            }
            else stuckTimer = Mathf.Max(0f, stuckTimer - dt);
            lastPos = transform.position;
        }

        private Vector3 vc_rigidbody_velocity()
        {
            var rb = GetComponent<Rigidbody>();
            return rb != null ? rb.velocity : Vector3.zero;
        }

        public void OnVehicleDestroyed()
        {
            IsActive = false;
        }

        public void Deactivate()
        {
            IsActive = false;
        }
    }
}
