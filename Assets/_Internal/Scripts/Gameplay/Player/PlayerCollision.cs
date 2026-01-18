using _Internal.Scripts.Gameplay.Obstacles;
using UnityEngine;

namespace _Internal.Scripts.Gameplay.Player
{
    public class PlayerCollision : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.attachedRigidbody.TryGetComponent<Obstacle>(out _)) return;

            GameManager.Instance.GameOver();
        }
    }
}
