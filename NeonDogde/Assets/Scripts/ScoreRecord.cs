using UnityEngine;
using System;

namespace KTC.Game
{
    [Serializable] public class ScoreRecord
    {
        [SerializeField] private int _score = 0;
        [SerializeField] private string _recordedAt = string.Empty;

        public int Score => _score;

        public string RecordedAt => _recordedAt;

        public ScoreRecord(int score, string recordedAt)
        {
            _score = score;
            _recordedAt = recordedAt;
        }
    }
}