using ClassicGames.Console;
using ClassicGames.Engine;
using ClassicGames.Games;

namespace ClassicGames.Console.TwentyThreeMatches;

class Program
{
    static void Main(string[] args)
    {
        System.Console.Write("Enter your name (or press Enter for 'Player 1'): ");
        var playerName = System.Console.ReadLine();
        if (string.IsNullOrWhiteSpace(playerName))
            playerName = "Player 1";

        System.Console.WriteLine();
        System.Console.Write("Play against computer? (Y/N): ");
        var vsComputer = System.Console.ReadKey().KeyChar;
        System.Console.WriteLine();
        System.Console.WriteLine();

        var playAgainstComputer = char.ToUpper(vsComputer) == 'Y';

        var runner = new TwentyThreeMatchesRunner(playerName, playAgainstComputer);
        runner.Run();
    }
}

class TwentyThreeMatchesRunner : ConsoleGameRunner
{
    private readonly string playerName;
    private readonly bool vsComputer;

    public TwentyThreeMatchesRunner(string playerName, bool vsComputer)
    {
        this.playerName = playerName;
        this.vsComputer = vsComputer;
    }

    protected override GameEngine CreateGame()
    {
        return TwentyThreeMatchesGame.CreateGame(playerName, vsComputer);
    }
}
