using UnityEngine;

namespace _Internal.Scripts.Configs
{
    [CreateAssetMenu(fileName = "ObstacleConfig", menuName = "Configs/Obstacle Config")]
    public class ObstacleConfig : ScriptableObject
    {
        public float spawnInterval = 1f;
        public float minSpeed = 3f;
        public float maxSpeed = 6f;
        public float spawnOffsetY = 1f;
        public float despawnOffsetY = 1f;
        public float spawnMarginX = 0.5f;
        public int poolSize = 20;
    }
}
