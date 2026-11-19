using System;
using UnityEngine;
using UnityEngine.UI;

namespace Valebound.UI
{
    /// <summary>
    /// Per-frame HUD binding: health/stamina, clock/weather, speed, interaction
    /// prompt, vehicle panel visibility. Attached to the HUD root.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private RectTransform minimapRect;
        [SerializeField] private MinimapRenderer minimap;

        private PlayerController player;
        private PlayerInteraction interaction;
        private float updateTimer;
        private bool lastVehicleState;

        private void Start()
        {
            var gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnPlayerSpawned += p =>
                {
                    player = p;
                    interaction = p != null ? p.GetComponent<PlayerInteraction>() : null;
                    if (interaction != null) interaction.OnTargetChanged += _ => RefreshPrompt();
                    if (p != null)
                    {
                        p.OnHealthChanged += UIManager.Instance.SetHealth;
                        p.OnStaminaChanged += UIManager.Instance.SetStamina;
                    }
                };
                gm.OnVehicleEntered += v =>
                {
                    UIManager.Instance.SetVehicleHud(true);
                    SetControlsMode(true);
                };
                gm.OnVehicleExited += v =>
                {
                    UIManager.Instance.SetVehicleHud(false);
                    SetControlsMode(false);
                };
            }
            RefreshPrompt();
        }

        private void SetControlsMode(bool vehicle)
        {
            if (lastVehicleState == vehicle) return;
            lastVehicleState = vehicle;
            var footControls = transform.Find("FootControls");
            var vehicleControls = transform.Find("VehicleControls");
            if (footControls != null) footControls.gameObject.SetActive(!vehicle);
            if (vehicleControls != null) vehicleControls.gameObject.SetActive(vehicle);
            var vehiclePanel = transform.Find("VehiclePanel");   // speed readout: only in a vehicle
            if (vehiclePanel != null) vehiclePanel.gameObject.SetActive(vehicle);
        }

        private void RefreshPrompt()
        {
            if (interaction != null)
                UIManager.Instance.SetInteractionPrompt(interaction.CurrentPrompt);
        }

        private void Update()
        {
            if (player == null)
            {
                var gm = GameManager.Instance;
                if (gm != null && gm.Player != null)
                {
                    player = gm.Player;
                    interaction = player.GetComponent<PlayerInteraction>();
                }
                else return;
            }

            updateTimer += Time.unscaledDeltaTime;
            bool slowTick = updateTimer >= 0.25f;
            if (slowTick) updateTimer = 0f;

            var gm2 = GameManager.Instance;
            var veh = gm2 != null ? gm2.CurrentVehicle : null;
            if (veh != null && veh.Controller != null)
            {
                UIManager.Instance.UpdateSpeed(veh.Controller.SpeedKph);
                Systems.AchievementSystem.Instance?.NotifyDriving(
                    veh.Controller.GetComponent<Rigidbody>().velocity.magnitude * Time.deltaTime);
            }

            if (!slowTick) return;

            var clock = Systems.WorldClock.Instance;
            if (clock != null)
            {
                int h = Mathf.FloorToInt(clock.Hours);
                int m = Mathf.FloorToInt((clock.Hours - h) * 60f);
                UIManager.Instance.SetClock($"{h:00}:{m:00}");
            }
            var weather = Systems.WeatherSystem.Instance;
            if (weather != null)
                UIManager.Instance.SetWeather(WeatherLabel(weather.Current));

            if (interaction != null && gm2 != null && !player.InVehicle)
                UIManager.Instance.SetInteractionPrompt(interaction.CurrentPrompt);
            else
                UIManager.Instance.SetInteractionPrompt(null);
        }

        private string WeatherLabel(Systems.WeatherSystem.WeatherType w) => w switch
        {
            Systems.WeatherSystem.WeatherType.Clear => "Clear",
            Systems.WeatherSystem.WeatherType.Cloudy => "Cloudy",
            Systems.WeatherSystem.WeatherType.Rain => "Rain",
            Systems.WeatherSystem.WeatherType.Fog => "Fog",
            Systems.WeatherSystem.WeatherType.Storm => "Storm",
            _ => "",
        };
    }
}
