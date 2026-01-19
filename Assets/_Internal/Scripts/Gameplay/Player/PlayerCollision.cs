using _Internal.Scripts.Gameplay.Obstacles;
using _Internal.Scripts.Services;
using UnityEngine;

namespace _Internal.Scripts.Gameplay.Player
{
    public class PlayerCollision : MonoBehaviour
    {
        [SerializeField] private GameStateService gameStateService;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.attachedRigidbody.TryGetComponent<Obstacle>(out _)) return;

            gameStateService.EndGame();
        }
    }
}
