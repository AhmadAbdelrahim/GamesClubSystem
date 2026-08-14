using GamesClubShared.Models;

namespace GamesClubShared.Session
{
    public static class PlayerSession
    {
        private static PlayerModel? _currentPlayer;

        public static PlayerModel? CurrentPlayer => _currentPlayer;

        public static void SetCurrentPlayer(PlayerModel player)
        {
            _currentPlayer = player ?? throw new ArgumentNullException(nameof(player));
        }

        public static void ClearCurrentPlayer() => _currentPlayer = null;

        public static bool IsPlayerSelected => _currentPlayer != null;
    }
}