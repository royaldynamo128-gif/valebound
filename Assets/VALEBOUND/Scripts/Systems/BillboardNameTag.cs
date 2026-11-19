using System;
using UnityEngine;

namespace Valebound.Systems
{
/// <summary>Minimal world-space name tag facing the camera (mission givers).</summary>
    public class BillboardNameTag : MonoBehaviour
    {
        [SerializeField] private TextMesh textMesh;
        private Transform camT;

        public void SetText(string text, bool highlight)
        {
            if (textMesh == null) return;
            textMesh.text = text;
            textMesh.color = highlight ? new Color(1f, 0.82f, 0.25f) : Color.white;
        }

        private void OnEnable()
        {
            var cam = Camera.main;
            camT = cam != null ? cam.transform : null;
        }

        private void LateUpdate()
        {
            if (camT == null)
            {
                var cam = Camera.main;
                camT = cam != null ? cam.transform : null;
            }
            if (camT != null)
                transform.rotation = Quaternion.LookRotation(transform.position - camT.position);
        }
    }
}
