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
/// <summary>Game over screen buttons.</summary>
    public class GameOverScreen : MonoBehaviour
    {
        public void OnRespawn() => GameManager.Instance?.RespawnPlayer();
        public void OnQuit() => GameManager.Instance?.ReturnToMainMenu();
    }
}
