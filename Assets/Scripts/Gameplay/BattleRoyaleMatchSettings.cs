namespace UltimaQueda.Gameplay
{
    /// <summary>
    /// Client-side match target. The authoritative server must enforce the same cap.
    /// </summary>
    public static class BattleRoyaleMatchSettings
    {
        public const int MaxPlayers = 30;
        public const int MinPlayersToStart = 2;
        public const string ModeName = "Battle Royale";
    }
}
