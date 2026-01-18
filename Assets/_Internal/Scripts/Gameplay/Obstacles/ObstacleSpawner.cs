using UnityEngine;

namespace _Internal.Scripts.Gameplay.Obstacles
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Obstacle obstaclePrefab;
        [SerializeField] private float spawnInterval = 1f;
        [SerializeField] private float minSpeed = 3f;
        [SerializeField] private float maxSpeed = 6f;
        [SerializeField] private float spawnY = 6f;
        [SerializeField] private float spawnRangeX = 7f;
        [SerializeField] private int poolSize = 20;

        private ObstaclePool _pool;
        private float _timer;

        private void Start()
        {
            _pool = new ObstaclePool(obstaclePrefab, poolSize);
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer < spawnInterval) return;
            
            SpawnObstacle();
            _timer = 0f;
        }

        private void SpawnObstacle()
        {
            var obstacle = _pool.Get();

            var spawnX = Random.Range(-spawnRangeX, spawnRangeX);
            var position = new Vector2(spawnX, spawnY);
            var speed = Random.Range(minSpeed, maxSpeed);

            obstacle.Activate(position, speed);
        }

        private void OnDestroy()
        {
            _pool?.Dispose();
        }
    }
}
