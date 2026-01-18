using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Obstacle : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private ObstaclePool _pool;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;
        }

        public void Initialize(ObstaclePool pool)
        {
            _pool = pool;
        }

        public void Activate(Vector2 position, float speed)
        {
            transform.position = position;
            _rigidbody.velocity = Vector2.down * speed;
        }

        public void ReturnToPool()
        {
            _rigidbody.velocity = Vector2.zero;
            _pool.Release(this);
        }
    }
}
