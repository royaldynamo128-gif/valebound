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
/// <summary>Garage screen: owned/locked vehicles with buy buttons + paint swatches.</summary>
    public class GarageScreen : MonoBehaviour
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
            var garage = Systems.VehicleGarage.Instance;
            if (garage == null || garage.Entries == null) return;

            foreach (var e in garage.Entries)
            {
                var row = Instantiate(rowPrefab, listContainer);
                var texts = row.GetComponentsInChildren<TMP_Text>();
                string status = e.owned ? "Owned" : e.unlocked ? $"{e.def.price:N0} cr" : "Locked";
                if (texts.Length > 0) texts[0].text = e.def.displayName;
                if (texts.Length > 1) texts[1].text = status;
                var buy = row.transform.Find("BuyButton");
                if (buy != null)
                {
                    buy.gameObject.SetActive(e.unlocked && !e.owned);
                    buy.GetComponent<Button>()?.onClick.AddListener(() =>
                    {
                        garage.TryBuy(e.vehicleId, out _);
                        Refresh();
                    });
                }
                BuildPaintSwatches(row.transform, e, garage);
            }
        }

        /// <summary>Row of small color dots for owned vehicles; tap to repaint.</summary>
        private void BuildPaintSwatches(Transform row, Systems.VehicleGarage.GarageEntry e, Systems.VehicleGarage garage)
        {
            if (!e.owned) return;
            var paintsRoot = new GameObject("Paints", typeof(RectTransform));
            var rt = (RectTransform)paintsRoot.transform;
            rt.SetParent(row, false);
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.anchoredPosition = new Vector2(-10f, -34f);
            rt.sizeDelta = new Vector2(560f, 56f);

            var palette = Vehicle.VehicleSkin.EditorPalette;
            for (int i = 0; i < palette.Length; i++)
            {
                int idx = i;
                var dotGo = new GameObject("Paint_" + i, typeof(Image));
                var drt = (RectTransform)dotGo.transform;
                drt.SetParent(rt, false);
                drt.anchorMin = drt.anchorMax = new Vector2((i + 0.5f) / palette.Length, 0.5f);
                drt.sizeDelta = new Vector2(34f, 34f);
                var img = dotGo.GetComponent<Image>();
                img.color = palette[i].c;
                img.raycastTarget = true;
                var btn = dotGo.AddComponent<Button>();
                btn.onClick.AddListener(() =>
                {
                    garage.TryPaint(e.vehicleId, $"paint_{idx}", out string msg);
                    UI.UIManager.Instance?.ShowNotification("Paint Shop", msg, 2.5f);
                });
            }
        }
    }
}
