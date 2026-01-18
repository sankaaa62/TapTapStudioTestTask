using UnityEngine;

namespace _Internal.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Camera mainCamera;
        [SerializeField] private float maxSpeed = 8f;
        [SerializeField] private float acceleration = 50f;
        [SerializeField] private float deceleration = 40f;
        [SerializeField] private float screenMargin = 0.5f;

        private const string HorizontalAxisName = "Horizontal";
        private const string VerticalAxisName = "Vertical";
        
        private Rigidbody2D _rigidbody;
        private Bounds _movementBounds;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;

            CalculateBounds();
        }

        private void CalculateBounds()
        {
            var bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
            var topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 0f));

            var min = new Vector3(bottomLeft.x + screenMargin, bottomLeft.y + screenMargin, 0f);
            var max = new Vector3(topRight.x - screenMargin, topRight.y - screenMargin, 0f);

            _movementBounds = new Bounds();
            _movementBounds.SetMinMax(min, max);
        }

        private void FixedUpdate()
        {
            var horizontal = Input.GetAxisRaw(HorizontalAxisName);
            var vertical = Input.GetAxisRaw(VerticalAxisName);
            var input = new Vector2(horizontal, vertical).normalized;

            var currentVelocity = _rigidbody.velocity;
            var targetVelocity = input * maxSpeed;

            Vector2 newVelocity;
            if (input.sqrMagnitude > 0.01f)
            {
                newVelocity = Vector2.MoveTowards(
                    currentVelocity, 
                    targetVelocity, 
                    acceleration * Time.fixedDeltaTime);
            }
            else
            {
                newVelocity = Vector2.MoveTowards(
                    currentVelocity, 
                    Vector2.zero, 
                    deceleration * Time.fixedDeltaTime);
            }

            _rigidbody.velocity = newVelocity;

            ClampPosition();
        }

        private void ClampPosition()
        {
            var position = _rigidbody.position;
            position.x = Mathf.Clamp(position.x, _movementBounds.min.x, _movementBounds.max.x);
            position.y = Mathf.Clamp(position.y, _movementBounds.min.y, _movementBounds.max.y);
            _rigidbody.position = position;
        }
    }
}
