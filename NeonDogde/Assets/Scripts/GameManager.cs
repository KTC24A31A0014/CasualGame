using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using TMPro;

    public class GameManager : MonoBehaviour
    {
        private const float NORMAL_TIME_SCALE = 1f;
        private const float BASE_OBSTACLE_SPEED = 4f;
        private const float OBSTACLE_SPEED_INCREASE_PER_SECOND = 0.08f;
        private const float MAX_OBSTACLE_SPEED = 9f;

        public static GameManager Instance { get; private set; } = null;


        [Header("UI")]
        [FormerlySerializedAs("scoreText")]
        [SerializeField] private TMP_Text _scoreText = null;

        [FormerlySerializedAs("gameOverPanel")]
        [SerializeField] private GameObject _gameOverPanel = null;

        [FormerlySerializedAs("audioSource")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _moveClip;
        [SerializeField] private AudioClip _hitClip;
        

        public float ElapsedTime { get; private set; } = 0f;

        public bool IsGameOver { get; private set; } = false;

        public float ObstacleSpeed => Mathf.Min(BASE_OBSTACLE_SPEED + ElapsedTime * OBSTACLE_SPEED_INCREASE_PER_SECOND, MAX_OBSTACLE_SPEED);

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;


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
            Time.timeScale = 0f;
            _gameOverPanel.SetActive(true);
            
        }

        public void Restart()
        {
            Time.timeScale = NORMAL_TIME_SCALE;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private string FormatScore()
        {
            return string.Format(GameTextConst.SCORE_FORMAT, Mathf.FloorToInt(ElapsedTime));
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