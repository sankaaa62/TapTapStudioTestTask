using UnityEngine;

namespace _Internal.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float maxSpeed = 8f;
        [SerializeField] private float acceleration = 50f;
        [SerializeField] private float deceleration = 40f;

        private Rigidbody2D _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;
            _rigidbody.constraints = RigidbodyConstraints2D.FreezePositionY;
        }

        private void FixedUpdate()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var targetVelocityX = horizontal * maxSpeed;
            var currentVelocityX = _rigidbody.velocity.x;

            float newVelocityX;
            if (Mathf.Abs(horizontal) > 0.01f)
            {
                newVelocityX = Mathf.MoveTowards(currentVelocityX, targetVelocityX, acceleration * Time.fixedDeltaTime);
            }
            else
            {
                newVelocityX = Mathf.MoveTowards(currentVelocityX, 0f, deceleration * Time.fixedDeltaTime);
            }
            
            _rigidbody.velocity = new Vector2(newVelocityX, 0f);
        }
    }
}