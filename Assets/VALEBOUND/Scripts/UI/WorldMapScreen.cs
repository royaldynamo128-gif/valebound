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
/// <summary>Full-world map screen: baked map texture, POI pins, fast travel.</summary>
    public class WorldMapScreen : MonoBehaviour
    {
        [SerializeField] private RawImage mapImage;
        [SerializeField] private RectTransform pinContainer;
        [SerializeField] private GameObject pinPrefab;
        [SerializeField] private GameObject fastTravelPanel;
        [SerializeField] private Transform fastTravelList;
        [SerializeField] private GameObject fastTravelButtonPrefab;
        [SerializeField] private float worldSize = 6144f;   // WorldBuilder.WorldSize - keep in sync
        [SerializeField] private Color pinColor = new Color(1f, 0.82f, 0.25f, 0.95f);

        private readonly List<GameObject> pins = new List<GameObject>();

        private void OnEnable() => Refresh();

        public void Refresh()
        {
            foreach (var p in pins) Destroy(p);
            pins.Clear();

            var mm = Systems.WorldMapSystem.Instance;
            if (mm == null || mm.AllPOIs == null || pinPrefab == null || pinContainer == null) return;

            foreach (var poi in mm.AllPOIs)
            {
                if (!poi.discovered && poi.type != POIType.CityCenter) continue;
                var pin = Instantiate(pinPrefab, pinContainer);
                pin.name = $"Pin_{poi.poiId}";
                var rt = (RectTransform)pin.transform;
                Vector2 uv = new Vector2(
                    (poi.worldPos.x + worldSize * 0.5f) / worldSize,
                    (poi.worldPos.z + worldSize * 0.5f) / worldSize);
                rt.anchorMin = rt.anchorMax = uv;
                rt.anchoredPosition = Vector2.zero;
                var label = pin.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = poi.displayName;
                pin.SetActive(true);
                pins.Add(pin);
            }

            // mission target pin
            var obj = MissionManager.Instance != null ? MissionManager.Instance.CurrentObjective : null;
            if (obj != null && pinPrefab != null)
            {
                var pin = Instantiate(pinPrefab, pinContainer);
                pin.name = "Pin_Mission";
                var rt = (RectTransform)pin.transform;
                Vector2 uv = new Vector2(
                    (obj.targetPos.x + worldSize * 0.5f) / worldSize,
                    (obj.targetPos.z + worldSize * 0.5f) / worldSize);
                rt.anchorMin = rt.anchorMax = uv;
                rt.anchoredPosition = Vector2.zero;
                var label = pin.GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = "[!] Mission";
                pins.Add(pin);
            }
        }

        /// <summary>Wired to Fast Travel mode button: lists unlocked stops.</summary>
        public void OpenFastTravel()
        {
            if (fastTravelPanel == null) return;
            fastTravelPanel.SetActive(true);
            foreach (Transform c in fastTravelList) Destroy(c.gameObject);

            var ft = Systems.FastTravelSystem.Instance;
            var mm = Systems.WorldMapSystem.Instance;
            if (ft == null || mm == null) return;

            foreach (var poi in mm.GetByType(POIType.FastTravel))
            {
                if (!ft.IsUnlocked(poi.poiId)) continue;
                var btn = Instantiate(fastTravelButtonPrefab, fastTravelList);
                var t = btn.GetComponentInChildren<TMP_Text>();
                var player = GameManager.Instance != null ? GameManager.Instance.Player : null;
                if (t != null)
                {
                    string price = player != null ? $"{ft.Price(player.transform.position, poi.worldPos)} cr" : "";
                    t.text = $"{poi.displayName}  ({price})";
                }
                btn.GetComponent<Button>()?.onClick.AddListener(() =>
                {
                    ft.Travel(poi.poiId);
                    fastTravelPanel.SetActive(false);
                    UIManager.Instance.ToggleMap();
                });
            }
        }

        public void CloseFastTravel()
        {
            if (fastTravelPanel != null) fastTravelPanel.SetActive(false);
        }
    }
}
