using UnityEngine;
using KTC.Game;

namespace KTC.Obstacle
{
    public class Obstacle : MonoBehaviour
    {
        private const float DESTROY_Y = -6f;

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.IsGameOver) return;

            float speed = GameManager.Instance.ObstacleSpeed;

            transform.Translate(Vector3.down * speed * Time.deltaTime);

            if (transform.position.y < DESTROY_Y)
            {
                Destroy(gameObject);
            }
        }
    }
}