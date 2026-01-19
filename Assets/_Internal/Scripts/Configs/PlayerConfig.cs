using UnityEngine;

namespace _Internal.Scripts.Configs
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        public float maxSpeed = 8f;
        public float acceleration = 50f;
        public float deceleration = 40f;
        public float screenMargin = 0.5f;
    }
}
