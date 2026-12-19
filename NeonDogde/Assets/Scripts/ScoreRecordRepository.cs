using UnityEngine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using UnityEditor.Overlays;

namespace KTC.Game
{
    public static IReadOnlyList<ScoreRecord> Load()
    {
        return LoadData().Records;
    }

    // スコアを追加 + 保存後のランキングを返す
    public static IReadOnlyList<ScoreRecord> Add(int score)
    {
        ScoreRecordData data = LoadData();

        string recordedAt = DataSetDateTime.Now.ToString(ConstGame.DATE_FORMAT, CultureInfo.InvariantCulture);
        data.Records.Add(new ScoreRecord(score, recordedAt));

        // 同点なら先に記録した方が上位
        List<ScoreRecord> ranking = data.Records.OrderByDescending(record => record.Score).Take(ConstGame.MAX_RECORD_COUNT).ToList();

        data.Records.Clear();
        data.Records.AddRange(ranking);

        SaveData(data);

        return ranking;
    }

    private static void SaveData(ScoreRecordData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetSavePath(), json);
        }
        catch (Exception exception) when (exception is IOExceptionn || exception is UnauthorizedAccessException)
        {
            Debug.LogException(exception);
        }
    }
}