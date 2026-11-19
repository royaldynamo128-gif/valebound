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
/// <summary>Mission board: offered/active missions with accept & abandon.</summary>
    public class MissionBoardScreen : MonoBehaviour
    {
        /// <summary>Editor SceneBuilder injects the scroll content rect here.</summary>
        public void SetListContainer(RectTransform rt) => listContainer = rt;
        public static MissionDef PendingAccept;

        [SerializeField] private Transform listContainer;
        [SerializeField] private GameObject missionRowPrefab;

        private void OnEnable() => Refresh();

        public void Refresh()
        {
            if (listContainer == null) return;
            foreach (Transform c in listContainer) Destroy(c.gameObject);
            var mm = MissionManager.Instance;
            if (mm == null) return;

            foreach (var m in mm.ActiveMissions) AddRow(m, "Active", abandon: true);
            foreach (var m in mm.OfferedMissions) AddRow(m, "Offered", accept: true);
        }

        private void AddRow(MissionDef m, string tag, bool accept = false, bool abandon = false)
        {
            if (missionRowPrefab == null || listContainer == null) return;
            var row = Instantiate(missionRowPrefab, listContainer);
            var texts = row.GetComponentsInChildren<TMP_Text>();
            if (texts.Length > 0) texts[0].text = $"{m.title}  [{tag}]";
            if (texts.Length > 1) texts[1].text = m.isMainStory ? "Main Story" : "Side Job";
            var buttons = row.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                var b = buttons[i];
                string name = b.gameObject.name;
                if (name.Contains("Accept") && accept)
                {
                    b.gameObject.SetActive(true);
                    b.onClick.AddListener(() => { MissionManager.Instance.AcceptMission(m); Refresh(); });
                }
                else if (name.Contains("Abandon") && abandon)
                {
                    b.gameObject.SetActive(true);
                    b.onClick.AddListener(() => { MissionManager.Instance.AbandonMission(m); Refresh(); });
                }
                else if (name.Contains("Focus") && abandon)
                {
                    b.gameObject.SetActive(true);
                    b.onClick.AddListener(() => { MissionManager.Instance.SetFocus(m); Refresh(); });
                }
                else b.gameObject.SetActive(false);
            }
        }
    }
}
