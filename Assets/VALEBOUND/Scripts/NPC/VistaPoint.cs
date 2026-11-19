using System;
using UnityEngine;
using Valebound;

namespace Valebound.NPC
{
/// <summary>
    /// Vista photo point: on interact, frames a "photo" (notification + xp).
    /// </summary>
    public class VistaPoint : MonoBehaviour, PlayerInteraction.IInteractable
    {
        [SerializeField] private string vistaName = "Vista Point";
        [SerializeField] private int xpReward = 40;

        public string Prompt => $"Photograph {vistaName}";

        /// <summary>Editor WorldBuilder sets the display name at bake time.</summary>
        public void SetFields(string name) => vistaName = name;

        private bool used;

        public bool CanInteract(PlayerController player) => !used;

        public void Interact(PlayerController player)
        {
            if (used) return;
            used = true;
            Systems.EconomyManager.Instance?.AddXp(xpReward);
            Systems.AchievementSystem.Instance?.Unlock("photographer");
            UI.UIManager.Instance?.ShowNotification("Photo captured",
                $"{vistaName} saved to your journal. +{xpReward} XP", 3.5f);
            Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/camera", 0.8f);
            GetComponent<Collider>().enabled = false;
        }
    }
}
