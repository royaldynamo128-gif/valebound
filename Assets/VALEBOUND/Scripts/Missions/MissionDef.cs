using System;
using UnityEngine;

namespace Valebound
{
public enum ObjectiveType { Goto, Deliver, EnterVehicle, DriveTo, Collect, SurviveTimer, Race, Photo, Meet }

    [Serializable]
    public class MissionObjective
    {
        public ObjectiveType type;
        public string description;
        public Vector3 targetPos;
        public float radius = 6f;
        public float timeLimit;          // 0 = none
        public string vehicleId;         // for EnterVehicle
        public int count = 1;            // for Collect
        public int collected;
        [NonSerialized] public bool complete;
    }

    [Serializable]
    public class MissionReward
    {
        public int credits;
        public int xp;
        public string unlockVehicleId;
        public string achievementId;
    }

    [CreateAssetMenu(fileName = "MissionDef", menuName = "VALEBOUND/Mission Definition")]
    public class MissionDef : ScriptableObject
    {
        [Header("Identity")]
        public string missionId;
        public string title;
        [TextArea(2, 6)] public string introText;
        [TextArea(2, 6)] public string completeText;
        public string giverNpcId;
        public int storyIndex = -1;          // -1 = side mission
        public bool isMainStory;

        [Header("Flow")]
        public MissionObjective[] objectives;
        public MissionReward reward = new MissionReward();

        [Header("Prereqs")]
        public string requiresMissionId;
        public int requiredPlayerLevel = 1;
    }
}
