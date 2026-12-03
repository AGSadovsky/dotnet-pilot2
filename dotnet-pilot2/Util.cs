namespace DotnetPilot2
{
    public sealed class Util(GameSettings gameSettings)
    {
        private GameSettings _gameSettings = gameSettings;
        private InputOutput _io = gameSettings.IO;

        public int GetNextPlayer(int currentPlayer)
        {
            if (currentPlayer < _gameSettings.PlayersNumber - 1)
                currentPlayer++;
            else
                currentPlayer = 0;

            return currentPlayer;
        }

        public int GetWinner(int loser)
        {
            return GetNextPlayer(loser);
        }

        public void ProcessUserCommand(string userCommand, HashSet<string> dictionary, List<GameResult> archivedGameResults, List<Player> players)
        {
            switch (userCommand)
            {
                case "/show-words":
                    PrintWords(dictionary);
                    break;
                case "/score":
                    PrintScore(archivedGameResults, players);
                    break;
                case "/total-score":
                    PrintTotalScore(archivedGameResults);
                    break;
                default:
                    _io.WriteLine(string.Format(Messages.UserCommandNotImplemented, userCommand));
                    break;
            }
        }

        private void PrintWords(HashSet<string> dictionary)
        {
            _io.WriteLine(Messages.CurrentGameWords);
            foreach (var word in dictionary)
                _io.WriteLine(word);
        }

        ///<summary>
        ///Prints number of wins for current game players
        ///</summary>
        private void PrintScore(List<GameResult> archivedGameResults, List<Player> players)
        {
            Dictionary<string, int> winners = new(2);

            string player1Name = players[0].GetName();
            string player2Name = players[1].GetName();

            foreach (var player in players)
            {
                winners.Add(player.GetName(), 0);
            }

            foreach (var result in archivedGameResults)
            {
                if ((result.Winner == player1Name) || (result.Winner == player2Name))
                {
                    winners[result.Winner]++;
                }
            }

            _io.WriteLine(Messages.CurrentPlayersStatistics);
            foreach (var winner in winners)
                _io.WriteLine(string.Format(Messages.TotalScore, winner.Key, winner.Value));
        }

        ///<summary>
        ///Prints leaderboard in descending order
        ///</summary>
        private void PrintTotalScore(List<GameResult> archivedGameResults)
        {
            Dictionary<string, int> winners = new(archivedGameResults.Count);
            foreach (var result in archivedGameResults)
            {
                if (!winners.TryAdd(result.Winner, 1))
                    winners[result.Winner]++;
            }

            _io.WriteLine(Messages.Leaderboard);
            foreach (var winner in winners.OrderByDescending(winner => winner.Value))
                _io.WriteLine($"{winner.Key}: {winner.Value}");
        }
    }
}