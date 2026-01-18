using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Obstacle : MonoBehaviour
    {
        private Rigidbody2D _rigidbody;
        private ObstaclePool _pool;
        private float _despawnY;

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

        public void Activate(Vector2 position, float speed, float despawnY)
        {
            transform.position = position;
            _despawnY = despawnY;
            _rigidbody.velocity = Vector2.down * speed;
        }

        private void Update()
        {
            if (transform.position.y >= _despawnY) return;
            
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            _rigidbody.velocity = Vector2.zero;
            _pool.Release(this);
        }
    }
}
