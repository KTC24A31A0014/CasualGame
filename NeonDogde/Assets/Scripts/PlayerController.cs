using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace KTC.Player
{
    public class PlayerController : MonoBehaviour
    {
        private const string OBSTACLE_TAG = "Obstacle";

        private const int DEFAULT_LANE_INDEX = 1;
        private const float PLAYER_Y = -3f;
        private const float LANE_WIDTH = 2f;

        private static readonly float[] LANE_POSITIONS = { -2f, 0f, 2f };

        [Header("Movement")]
        [SerializeField] private float _moveDuration = 0.12f;


        private int _currentLane = DEFAULT_LANE_INDEX;

        private float _targetX = 0f;

        private bool _isMoving = false;


        void Start()
        {
            _targetX = LANE_POSITIONS[_currentLane];
            transform.position = new Vector3(_targetX, PLAYER_Y, 0f);
        }

        // Update is called once per frame
        void Update()
        {
            HandleInput();
            MovePlayer();
        }

        private void HandleInput()
        {
            if (_isMoving) return;

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)
            {
                ChangeLane(-1);
                GameManager.Instance.PlayMoveSound();
            }

            if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)
            {
                ChangeLane(1);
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

            transform.position = position; ;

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
