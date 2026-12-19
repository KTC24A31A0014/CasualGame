using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

namespace KTC.Game
{
    public class RankingView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _rankingText = null;

        public void Show(IReadOnlyList<ScoreRecord>records)
        {
            if (records.Count == 0)
            {
                _rankingText.text = ConstGame.RANKING_EMPTY_TEXT;
                return;
            }

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < records.Count; i++)
            {
                int rank = i + 1;

                builder.AppendFormat(ConstGame.RANKING_ROW_FORMAT, rank records[i].Score, records[i].RecordedAt);
                builder.AppendLine();
            }

            _rankingText.text = builder.ToString();
        }
    }
}