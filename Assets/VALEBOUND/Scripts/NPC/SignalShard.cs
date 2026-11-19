using System;
using UnityEngine;
using Valebound;

namespace Valebound.NPC
{
/// <summary>
    /// Collectible signal shard: floats/spins, collected on interact or drive-through.
    /// </summary>
    public class SignalShard : MonoBehaviour, PlayerInteraction.IInteractable
    {
        [SerializeField] private int shardIndex = -1;
        [SerializeField] private float bobSpeed = 1.6f;
        [SerializeField] private float bobHeight = 0.25f;
        [SerializeField] private float spinSpeed = 90f;
        [SerializeField] private ParticleSystem collectPfx;

        public string Prompt => "Collect Signal Shard";

        /// <summary>Editor WorldBuilder sets the shard index at bake time.</summary>
        public void SetIndex(int index) => shardIndex = index;

        private Vector3 basePos;
        private bool collected;

        private void Awake() { basePos = transform.position; }

        private void Update()
        {
            if (collected) return;
            Vector3 p = basePos;
            p.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = p;
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        public bool CanInteract(PlayerController player) => !collected;

        public void Interact(PlayerController player) => Collect();

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;
            if (other.GetComponentInParent<PlayerController>() != null ||
                other.GetComponentInParent<Vehicle.PlayerVehicle>() != null)
                Collect();
        }

        private void Collect()
        {
            if (collected) return;
            collected = true;
            if (collectPfx != null) collectPfx.Play();
            Systems.CollectibleManager.Instance?.NotifyCollected(shardIndex);
            Systems.AudioManager.Instance?.PlayOneShot("sfx/ui/shard", 0.85f);
            Destroy(gameObject, 0.6f);
        }
    }
}
