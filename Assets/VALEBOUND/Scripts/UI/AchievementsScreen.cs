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
/// <summary>Achievements list screen.</summary>
    public class AchievementsScreen : MonoBehaviour
    {
        /// <summary>Editor SceneBuilder injects the scroll content rect here.</summary>
        public void SetListContainer(RectTransform rt) => listContainer = rt;
        [SerializeField] private Transform listContainer;
        [SerializeField] private GameObject rowPrefab;

        private void OnEnable() => Refresh();

        public void Refresh()
        {
            if (listContainer == null || rowPrefab == null) return;
            foreach (Transform c in listContainer) Destroy(c.gameObject);
            var ach = Systems.AchievementSystem.Instance;
            if (ach == null || ach.Achievements == null) return;
            foreach (var a in ach.Achievements)
            {
                var row = Instantiate(rowPrefab, listContainer);
                var texts = row.GetComponentsInChildren<TMP_Text>();
                if (texts.Length > 0) texts[0].text = (a.unlocked ? "[OK] " : "[..] ") + a.title;
                if (texts.Length > 1) texts[1].text = a.description;
            }
        }
    }
}
