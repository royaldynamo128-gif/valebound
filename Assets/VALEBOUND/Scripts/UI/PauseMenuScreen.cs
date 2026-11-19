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
/// <summary>Pause menu buttons.</summary>
    public class PauseMenuScreen : MonoBehaviour
    {
        public void OnResume() => UIManager.Instance?.TogglePause();
        public void OnSave()
        {
            var mm = MissionManager.Instance;
            if (mm != null) { SaveSystem.SaveAutosave(mm.CaptureCurrentState()); }
            UI.UIManager.Instance?.ShowNotification("Saved", "Progress saved.", 2f);
        }
        public void OnSettings() => UIManager.Instance?.ShowSettings(true);
        public void OnMap() => UIManager.Instance?.ToggleMap();
        public void OnMissions() => UIManager.Instance?.ToggleMissionBoard();
        public void OnGarage() => UIManager.Instance?.ToggleGarage();
        public void OnAchievements() => UIManager.Instance?.ToggleAchievements();
        public void OnMainMenu()
        {
            var mm = MissionManager.Instance;
            if (mm != null) SaveSystem.SaveAutosave(mm.CaptureCurrentState());
            GameManager.Instance?.ReturnToMainMenu();
        }
    }
}
