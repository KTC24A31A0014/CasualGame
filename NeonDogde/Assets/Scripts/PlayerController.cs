using UnityEngine;
using UnityEngine.InputSystem;
using KTC.Game;

namespace KTC.Player
{
    public class PlayerController : MonoBehaviour
    {
        private const string OBSTACLE_TAG = "Obstacle";

        private const int DEFAULT_LANE_INDEX = 1;
        private const float PLAYER_Y = -3f;
        private const float LANE_WIDTH = 2f;
        private const int LANE_DIRECTION_LEFT = -1;
        private const int LANE_DIRECTION_RIGHT = 1;

        private static readonly float[] LANE_POSITIONS = { -2f, 0f, 2f };

        [Header("Movement")]
        [SerializeField] private float _moveDuration = 0.12f;


        private int _currentLane = DEFAULT_LANE_INDEX;

        private float _targetX = 0f;

        private bool _isMoving = false;


        private void Start()
        {
            _targetX = LANE_POSITIONS[_currentLane];
            transform.position = new Vector3(_targetX, PLAYER_Y, 0f);
        }

        private void Update()
        {
            HandleInput();
            MovePlayer();
        }

        private void HandleInput()
        {
            if (GameManager.Instance.IsGameOver) return;
            if (GameManager.Instance == null) return;
            if (_isMoving) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)
            {
                ChangeLane(LANE_DIRECTION_LEFT);
                GameManager.Instance.PlayMoveSound();
            }

            if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
            {
                ChangeLane(LANE_DIRECTION_RIGHT);
                GameManager.Instance.PlayMoveSound();
            }
        }

        private void ChangeLane(int direction)
        {
            int nextLane = _currentLane + direction;

            if (nextLane < 0 || nextLane >= LANE_POSITIONS.Length) return;

            _currentLane = nextLane;
            _targetX = LANE_POSITIONS[_currentLane];
            _isMoving = true;
        }

        private void MovePlayer()
        {
            Vector3 position = transform.position;

            position.x = Mathf.MoveTowards(position.x, _targetX, Time.deltaTime / _moveDuration * LANE_WIDTH);

            transform.position = position;

            if (Mathf.Approximately(position.x, _targetX))
            {
                _isMoving = false;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(OBSTACLE_TAG))
            {
                GameManager.Instance.GameOver();
            }
        }

    }
}
