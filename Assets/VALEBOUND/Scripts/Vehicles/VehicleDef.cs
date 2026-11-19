using System;
using UnityEngine;

namespace Valebound.Vehicle
{
/// <summary>
    /// Data-only description of a vehicle class. Created as ScriptableObjects by
    /// the editor PrefabBuilder from real model names in the Car Kit.
    /// </summary>
    [CreateAssetMenu(fileName = "VehicleDef", menuName = "VALEBOUND/Vehicle Definition")]
    public class VehicleDef : ScriptableObject
    {
        [Header("Identity")]
        public string vehicleId = "sedan";
        public string displayName = "Sedan";
        public VehicleClass vehicleClass = VehicleClass.Sedan;
        public Sprite icon;

        [Header("Dynamics")]
        public float maxSpeedKph = 130f;
        public float reverseSpeedKph = 30f;
        public float acceleration = 9f;          // m/s^2
        public float braking = 16f;
        public float steeringDegPerSec = 75f;
        public float gripFactor = 0.92f;
        public float downforce = 1.2f;
        public float suspensionHeight = 0.28f;
        public float bodyTiltRoll = 4f;          // cosmetic body roll degrees

        [Header("Model")]
        public GameObject modelPrefab;
        public bool isBike;                    // bike dynamics: no reverse accel, stronger yaw, lighter grip

        [Header("Economy")]
        public int price = 0;
        public int unlockMissionIndex = -1;      // story mission that unlocks it (-1 = start)

        [Header("Audio")]
        public AudioClip engineStart;
        public AudioClip engineLoop;
        public AudioClip horn;
    }

    public enum VehicleClass { Sedan, Van, Sports, Pickup, Bus, Motorcycle }
}
