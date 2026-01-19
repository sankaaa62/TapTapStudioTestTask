using _Internal.Scripts.Configs;
using _Internal.Scripts.Core;
using _Internal.Scripts.Services;
using UnityEngine;

namespace _Internal.Scripts.Gameplay.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D playerRigidbody;
        [SerializeField] private InputProvider inputProvider;
        [SerializeField] private GameStateService gameStateService;
        [SerializeField] private BoundsProvider boundsProvider;
        [SerializeField] private PlayerConfig config;

        private Bounds _movementBounds;

        private void Start()
        {
            playerRigidbody.gravityScale = 0f;
            playerRigidbody.freezeRotation = true;
            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var screenBounds = boundsProvider.ScreenBounds;
            var margin = config.screenMargin;

            var min = new Vector3(screenBounds.min.x + margin, screenBounds.min.y + margin, 0f);
            var max = new Vector3(screenBounds.max.x - margin, screenBounds.max.y - margin, 0f);

            _movementBounds = new Bounds();
            _movementBounds.SetMinMax(min, max);
        }

        private void FixedUpdate()
        {
            if (gameStateService.CurrentState != GameState.Playing)
            {
                playerRigidbody.velocity = Vector2.zero;
                return;
            }

            var input = inputProvider.Movement.normalized;
            var currentVelocity = playerRigidbody.velocity;
            var targetVelocity = input * config.maxSpeed;

            Vector2 newVelocity;
            if (input.sqrMagnitude > 0.01f)
            {
                newVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, config.acceleration * Time.fixedDeltaTime);
            }
            else
            {
                newVelocity = Vector2.MoveTowards(currentVelocity, Vector2.zero, config.deceleration * Time.fixedDeltaTime);
            }

            playerRigidbody.velocity = newVelocity;
            ClampPosition();
        }

        private void ClampPosition()
        {
            var position = playerRigidbody.position;
            position.x = Mathf.Clamp(position.x, _movementBounds.min.x, _movementBounds.max.x);
            position.y = Mathf.Clamp(position.y, _movementBounds.min.y, _movementBounds.max.y);
            playerRigidbody.position = position;
        }
    }
}
