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
/// <summary>Daily challenges panel (shown inside the pause menu).</summary>
    public class DailyChallengeScreen : MonoBehaviour
    {
        /// <summary>Editor SceneBuilder injects the container here.</summary>
        public void SetListContainer(RectTransform rt) => listContainer = rt;
        [SerializeField] private Transform listContainer;

        private void OnEnable() => Refresh();

        public void Refresh()
        {
            if (listContainer == null) return;
            foreach (Transform c in listContainer) Destroy(c.gameObject);
            var dc = Systems.DailyChallengeSystem.Instance;
            if (dc == null || dc.Today == null) return;
            foreach (var c in dc.Today)
            {
                var row = new GameObject("Challenge", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
                row.transform.SetParent(listContainer, false);
                var rrt = (RectTransform)row.transform;
                rrt.sizeDelta = new Vector2(0f, 54f);   // VLG stretches width; fixed row height
                var tmp = row.GetComponent<TMPro.TextMeshProUGUI>();
                string mark = c.claimed ? "[OK]" : "-";   // TMP-default-font-safe glyphs
                tmp.text = $"{mark} {c.title}: {c.description} ({c.progress}/{c.target})";
                tmp.fontSize = 24;
                tmp.enableWordWrapping = true;
                tmp.color = c.claimed ? new Color(0.55f, 0.9f, 0.6f) : Color.white;
            }
        }
    }
}
