using DotnetPilot2;
using System.Runtime.InteropServices;
using System.Text;

internal sealed class Program
{
    [DllImport("Kernel32")]
    private static extern bool SetConsoleCtrlHandler(ConsoleCtrlDelegate handler, bool add);

    private delegate bool ConsoleCtrlDelegate(CtrlTypes ctrlType);

    private enum CtrlTypes : uint
    {
        CTRL_C_EVENT = 0,
        CTRL_BREAK_EVENT = 1,
        CTRL_CLOSE_EVENT = 2,
        CTRL_LOGOFF_EVENT = 5,
        CTRL_SHUTDOWN_EVENT = 6
    }

    private static ConsoleCtrlDelegate? _consoleCtrlHandler;

    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        var gameSettings = new GameSettings();
        var players = gameSettings.players;
        var util = new Util(gameSettings);

        Console.WriteLine(string.Format(Messages.BaseWordEnter, gameSettings.MinWordLength, gameSettings.MaxWordLength));
        var baseWord = new BaseWord(Console.ReadLine() ?? string.Empty, gameSettings);

        if (baseWord.IsValid())
        {
            Console.WriteLine(string.Format(Messages.BaseWordInfo, baseWord.Get()));
            await StartGame(baseWord.Get());
        }
        else
            Console.WriteLine(Messages.InitialCriteriaError);

        async Task StartGame(string validBaseWord)
        {
            var dictionary = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { validBaseWord };
            var baseWordLetters = baseWord.SplitIntoLetters().ToList();
            var currentGameResult = new GameResult();
            var archivedGameResults = (await currentGameResult.LoadStatistics()).ToList();

            int currentPlayerId = 0;
            bool canContinueGame = true;

            bool isResultSaved = false;
            var saveLock = new SemaphoreSlim(1);

            void CheckUnexpectedApplicationShutDown()
            {
                _consoleCtrlHandler = ctrlType =>
                {
                    SaveGameResults(currentPlayerId).GetAwaiter().GetResult();
                    return false;
                };

                SetConsoleCtrlHandler(_consoleCtrlHandler, true);
            }

            async Task SaveGameResults(int loserId)
            {
                await saveLock.WaitAsync();

                try
                {
                    if (isResultSaved) return;
                    isResultSaved = true;

                    await currentGameResult.SaveStatistics(new GameResult(players, dictionary, players[util.GetWinner(loserId)].GetName()));
                }
                finally
                {
                    saveLock.Release();
                }
            }

            CheckUnexpectedApplicationShutDown();

            //play until a user enters an incorrect word or the timer is up
            while (canContinueGame)
            {
                Console.WriteLine(string.Format(Messages.PlayerTurn, players[currentPlayerId].GetName()));

                var consoleReader = new ConsoleReaderOnTimer(gameSettings.TimerDurationMs);
                string? input = consoleReader.ReadLine();

                if (input is null)
                {
                    canContinueGame = false;
                    Console.Write($"\n{Messages.TimeIsUp}");
                    continue;
                }

                var userInput = new UserWord(input);

                if (userInput.IsCommand())
                {
                    util.ProcessUserCommand(userInput.Get(), dictionary, archivedGameResults, players);
                }
                else
                {
                    canContinueGame = userInput.IsValid(dictionary, baseWordLetters, out string errorMessage);
                    Console.Write(errorMessage);

                    if (canContinueGame)
                        currentPlayerId = util.GetNextPlayer(currentPlayerId);
                }
            }

            await SaveGameResults(currentPlayerId);
            Console.Write($"\n{string.Format(Messages.PlayerLost, players[currentPlayerId].GetName())}");
        }
    }
}