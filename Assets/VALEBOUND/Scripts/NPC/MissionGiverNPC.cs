using System;
using System.Collections.Generic;
using UnityEngine;

namespace Valebound.NPC
{
    /// <summary>
    /// Mission giver: stands at a fixed post, shows a name tag + marker, offers
    /// a dialogue tree with mission accept. Uses PlayerInteraction.IInteractable.
    /// </summary>
    public class MissionGiverNPC : MonoBehaviour, PlayerInteraction.IInteractable
    {
        [Serializable]
        public class DialogueLine
        {
            public string speaker;
            [TextArea(1, 4)] public string text;
        }

        [Header("Identity")]
        [SerializeField] private string npcId;
        [SerializeField] private string displayName;
        [SerializeField] private TextMesh nameTag;

        [Header("Dialogue")]
        [SerializeField] private DialogueLine[] greetingLines;
        [SerializeField] private DialogueLine[] busyLines;
        [SerializeField] private DialogueLine[] doneLines;

        [Header("Mission")]
        [SerializeField] private MissionDef[] offers;

        public string NpcId => npcId;
        public string Prompt => HasAvailableMission() ? $"Talk to {displayName}" : $"Chat with {displayName}";

        /// <summary>Editor WorldBuilder sets the display name at bake time.</summary>
        public void SetFields(string vistaName) => displayName = vistaName;

        private bool talked;

        private void Start()
        {
            if (nameTag != null)
            {
                nameTag.text = displayName;
                nameTag.color = new Color(1f, 0.84f, 0.3f);
            }
        }

        private bool HasAvailableMission()
        {
            if (offers == null) return false;
            var mm = MissionManager.Instance;
            if (mm == null) return false;
            foreach (var m in offers)
                if (mm.CanOffer(m) && !mm.OfferedMissions.Contains(m) && !mm.ActiveMissions.Contains(m))
                    return true;
            return false;
        }

        public bool CanInteract(PlayerController player) => true;

        public void Interact(PlayerController player)
        {
            var mm = MissionManager.Instance;
            var ui = UI.UIManager.Instance;
            if (mm == null || ui == null) return;

            // pick first offerable mission
            MissionDef offer = null;
            foreach (var m in offers)
                if (mm.CanOffer(m) && !mm.OfferedMissions.Contains(m) && !mm.ActiveMissions.Contains(m)) { offer = m; break; }

            if (offer != null)
            {
                ui.ShowDialogue(displayName, greetingLines, () =>
                {
                    mm.OfferMission(offer);
                    ui.ShowMissionOfferPanel(offer, accept: () => mm.AcceptMission(offer));
                });
            }
            else
            {
                var lines = talked ? doneLines : busyLines;
                if ((lines == null || lines.Length == 0) && greetingLines != null) lines = greetingLines;
                ui.ShowDialogue(displayName, lines, null);
                talked = true;
            }
        }
    }
}
