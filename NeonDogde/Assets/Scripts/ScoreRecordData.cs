using UnityEngine;
using System;
using System.Collections.Generic;

namespace KTC.Game
{
    [Serializable] public class ScoreRecordData
    {
        [SerializeField] private List<ScoreRecord> _records = new List<ScoreRecord>();

        public List<ScoreRecord> Records => _records;
    }
}