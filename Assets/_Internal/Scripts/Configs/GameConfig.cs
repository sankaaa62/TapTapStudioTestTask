using UnityEngine;

namespace _Internal.Scripts.Configs
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/Game Config")]
    public class GameConfig : ScriptableObject
    {
        public int scorePerInterval = 10;
        public float scoreInterval = 1f;
    }
}
