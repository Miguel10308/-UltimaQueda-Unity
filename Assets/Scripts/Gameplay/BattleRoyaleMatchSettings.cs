namespace UltimaQueda.Gameplay
{
    public enum BattleRoyaleTeamMode
    {
        Solo = 1,
        Duo = 2,
        Squad = 4
    }

    /// <summary>
    /// Local match rules. Online matchmaking and the authoritative server must enforce these rules too.
    /// </summary>
    public static class BattleRoyaleMatchSettings
    {
        public const int MaxPlayers = 30;
        public const int MinPlayersToStart = 1;

        public static int GetTeamSize(BattleRoyaleTeamMode mode)
        {
            return (int)mode;
        }

        public static int GetTeamCount(int playerCount, BattleRoyaleTeamMode mode)
        {
            if (playerCount < 0 || playerCount > MaxPlayers)
                return 0;

            int teamSize = GetTeamSize(mode);
            return (playerCount + teamSize - 1) / teamSize;
        }

        public static bool CanStart(int playerCount)
        {
            return playerCount >= MinPlayersToStart && playerCount <= MaxPlayers;
        }
    }
}
