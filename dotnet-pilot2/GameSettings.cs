using System.Globalization;

namespace DotnetPilot2
{
    public sealed class GameSettings
    {
        public int PlayersNumber { get; } = 2;
        public int TimerDurationMs { get; } = 5000;
        public int MinWordLength { get; } = 8;
        public int MaxWordLength { get; } = 30;
        public List<Player> players = [];
        public InputOutput IO;

        private static void ChangeLanguage(string cultureName)
        {
            var culture = new CultureInfo(cultureName);

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }

        public GameSettings(InputOutput io)
        {
            IO = io;

            bool isLanguageSelected = false;
            while (!isLanguageSelected)
            {
                IO.WriteLine(Messages.ChooseLang);
                IO.Write("> ");
                string? choice = IO.ReadLine();

                switch (choice)
                {
                    case "1":
                        ChangeLanguage("en-US");
                        isLanguageSelected = true;
                        break;
                    case "2":
                        ChangeLanguage("ru-RU");
                        isLanguageSelected = true;
                        break;
                    default:
                        IO.WriteLine("Invalid input\n");
                        continue;
                }

                InitializePlayers();

                IO.WriteLine("-----------------------------------------");
                IO.WriteLine(Messages.Greeting);
                IO.WriteLine(string.Format(Messages.GameRules, TimerDurationMs / 1000));
                IO.WriteLine("-----------------------------------------\n");
            }
        }

        private void InitializePlayers()
        {
            for (int playerNumber = 0; playerNumber < PlayersNumber; playerNumber++)
            {
                IO.Write(string.Format(Messages.PlayerIntroduce, playerNumber + 1));
                string? playerName = IO.ReadLine();

                if (string.IsNullOrEmpty(playerName))
                    playerName = Messages.Player + " " + (playerNumber + 1);

                players.Add(new Player(playerName));
            }
        }

    }
}