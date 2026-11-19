using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Valebound.UI
{
/// <summary>Fullscreen fade helper owned by UIManager.</summary>
    public class ScreenFadeOverlay : MonoBehaviour
    {
        private Image img;
        private Image Img
        {
            get
            {
                if (img == null && UIManager.Instance != null)
                    img = UIManager.Instance.fadeOverlayImage;
                return img;
            }
        }

        public IEnumerator FadeOut(float duration)
        {
            return Fade(1f, duration);
        }

        public IEnumerator FadeIn(float duration)
        {
            return Fade(0f, duration);
        }

        private IEnumerator Fade(float targetAlpha, float duration)
        {
            Image image = Img;
            if (image == null) yield break;
            float start = image.color.a;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(start, targetAlpha, t / duration);
                image.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            image.color = new Color(0f, 0f, 0f, targetAlpha);
        }
    }
}
