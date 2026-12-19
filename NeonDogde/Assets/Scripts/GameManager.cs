using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using TMPro;

namespace KTC.Game
{
    public class GameManager : MonoBehaviour
    {
        private const float NORMAL_TIME_SCALE = 1f;
        private const float BASE_OBSTACLE_SPEED = 4f;
        private const float OBSTACLE_SPEED_INCREASE_PER_SECOND = 0.08f;
        private const float MAX_OBSTACLE_SPEED = 9f;
        private const float STOPPED_TIME_SCALE = 0f;

        public static GameManager Instance { get; private set; } = null;


        [Header("UI")]
        [FormerlySerializedAs("scoreText")]
        [SerializeField] private TMP_Text _scoreText = null;

        [FormerlySerializedAs("gameOverPanel")]
        [SerializeField] private GameObject _gameOverPanel = null;

        [FormerlySerializedAs("audioSource")]
        [SerializeField] private AudioSource _audioSource = null;
        [SerializeField] private AudioClip _moveClip = null;
        [SerializeField] private AudioClip _hitClip = null;

        [SerializeField] private RankingView _rankingView = null;


        public float ElapsedTime { get; private set; } = 0f;

        public bool IsGameOver { get; private set; } = false;

        public float ObstacleSpeed => Mathf.Min(BASE_OBSTACLE_SPEED + ElapsedTime * OBSTACLE_SPEED_INCREASE_PER_SECOND, MAX_OBSTACLE_SPEED);

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Time.timeScale = NORMAL_TIME_SCALE;
        }

        private void Start()
        {
            _gameOverPanel.SetActive(false);
        }

        private void Update()
        {
            if (IsGameOver) return;

            ElapsedTime += Time.deltaTime;

            _scoreText.text = FormatScore();
        }

        public void GameOver()
        {
            if (IsGameOver) return;

            IsGameOver = true;
            PlayHitSound();
            Time.timeScale = STOPPED_TIME_SCALE;
            _gameOverPanel.SetActive(true);

        }

        public void Restart()
        {
            Time.timeScale = NORMAL_TIME_SCALE;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private string FormatScore()
        {
            return string.Format(ConstGame.SCORE_FORMAT, Mathf.FloorToInt(ElapsedTime));
        }

        public void PlayMoveSound()
        {
            _audioSource.PlayOneShot(_moveClip);
        }

        public void PlayHitSound()
        {
            _audioSource.PlayOneShot(_hitClip);
        }
    }
}