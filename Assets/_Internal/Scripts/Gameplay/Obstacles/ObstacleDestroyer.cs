using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    [RequireComponent(typeof(Collider2D))]
    public class ObstacleDestroyer : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<Obstacle>(out var obstacle)) return;

            obstacle.ReturnToPool();
        }
    }
}