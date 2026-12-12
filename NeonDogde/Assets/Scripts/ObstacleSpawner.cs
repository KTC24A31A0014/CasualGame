using UnityEngine;
using UnityEngine.Serialization;
using KTC.Game;

namespace KTC.Obstacle
{
    public class ObstacleSpawner : MonoBehaviour
    {
        private const float SPAWN_Y = 6f;
        private const float INTERVAL_DECREASE_PER_SECOND = 0.01f;

        private static readonly float[] LANE_POSITIONS = { -2f, 0f, 2f };

        [FormerlySerializedAs("obstaclePrefab")]
        [SerializeField] private GameObject _obstaclePrefab = null;

        [FormerlySerializedAs("initialInterval")]
        [SerializeField] private float _initialInterval = 1.4f;

        [FormerlySerializedAs("minimumInterval")]
        [SerializeField] private float _minInterval = 0.55f;


        private float _timer = 0f;

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.IsGameOver) return;

            _timer += Time.deltaTime;

            float elaspeed = GameManager.Instance.ElapsedTime;

            float interval = Mathf.Max(_minInterval, _initialInterval - elaspeed * INTERVAL_DECREASE_PER_SECOND);

            if (_timer >= interval)
            {
                SpawnObstacle();
                _timer = 0f;
            }
        }

        private void SpawnObstacle()
        {
            int lane = Random.Range(0, LANE_POSITIONS.Length);

            Vector3 spawnPosition = new Vector3(LANE_POSITIONS[lane], SPAWN_Y, 0f);
            Instantiate(_obstaclePrefab, spawnPosition, Quaternion.identity);
        }    
    }
}