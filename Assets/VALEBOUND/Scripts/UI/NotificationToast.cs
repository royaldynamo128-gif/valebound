using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace Valebound.UI
{
public class NotificationToast : MonoBehaviour
    {
        [SerializeField] private TMPro.TextMeshProUGUI titleText;
        [SerializeField] private TMPro.TextMeshProUGUI bodyText;
        [SerializeField] private CanvasGroup canvasGroup;

        public void Show(string title, string body, float duration)
        {
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }
    }
}
