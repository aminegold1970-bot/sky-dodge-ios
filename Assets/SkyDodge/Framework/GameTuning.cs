using UnityEngine;

namespace SkyDodge.Framework
{
    // ScriptableObject asset: all gameplay numbers live in Resources/GameTuning.asset.
    [CreateAssetMenu(menuName = "Sky Dodge/Game Tuning", fileName = "GameTuning")]
    public sealed class GameTuning : ScriptableObject
    {
        [Header("Player")]
        public int startingLives = 3;
        public float invulnerabilitySeconds = 1.4f;

        [Header("Movement")]
        public float baseFallSpeed = 3.1f;
        public float speedPerPoint = 0.028f;
        public float maxSpeedBonus = 4.4f;

        [Header("Spawning")]
        public float baseSpawnInterval = 1.05f;
        public float minimumSpawnInterval = 0.42f;
        public float spawnIntervalReductionPerPoint = 0.0055f;
        [Range(0f, 1f)] public float gemChance = 0.24f;

        [Header("Scoring")]
        public int pointsPerSecond = 1;
        public int gemScore = 10;
        public string bestScoreKey = "skydodge.best";
    }
}
