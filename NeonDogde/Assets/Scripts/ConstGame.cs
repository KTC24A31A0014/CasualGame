namespace KTC.Game
{
    public static class ConstGame
    {
        public const int MAX_RECORD_COUNT = 5;
        public const string SAVE_FILE_NAME = "score_records.json";
        public const string DATE_FORMAT = "yyyy/MM/dd HH:mm";

        public const string GAME_SCENE_NAME = "GameScene";
        public const string RANKING_SCENE_NAME = "RankingScene";

        public const string SCORE_FORMAT = "SCORE {0}";
        public const string RANKING_ROW_FORMAT = "{0}.  {1}  ({2})";
        public const string RANKING_EMPTY_TEXT = "記録がありません";

        public const int LANE_COUNT = 3;
        public const float LANE_WIDTH = 2f;
        public static readonly float[] LANE_POSITIONS = { -LANE_WIDTH, 0f, LANE_WIDTH };
    }
}