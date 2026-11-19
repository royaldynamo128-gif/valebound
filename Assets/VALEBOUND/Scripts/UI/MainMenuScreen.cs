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
/// <summary>Main menu: New Game / Continue / Settings / Quit.</summary>
    public class MainMenuScreen : MonoBehaviour
    {
        /// <summary>Editor SceneBuilder wires the Continue button reference here.</summary>
        public void SetContinueButton(GameObject go) => continueButton = go;

        [SerializeField] private GameObject continueButton; // disabled when no save
        [SerializeField] private TMP_Text versionText;

        private void Start()
        {
            if (continueButton != null)
                continueButton.SetActive(SaveSystem.AutosaveExists() || SaveSystem.SlotExists(0));
            if (versionText != null) versionText.text = Application.version;
        }

        public void OnNewGame() => GameManager.Instance?.StartNewGame();
        public void OnContinue() => GameManager.Instance?.ContinueGame();
        public void OnSettings() => UIManager.Instance?.ShowSettings(true);
        public void OnQuit() => GameManager.Instance?.QuitGame();
    }
}
