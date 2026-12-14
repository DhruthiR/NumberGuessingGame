
using NumberGuessingGame.Interfaces;
using NumberGuessingGame.Models;
using NumberGuessingGame.Exceptions;
using NumberGuessingGame.Extensions;

namespace NumberGuessingGame.Services;

public class GameService : IGameService
{
    private readonly IRepository<GameRecord> repository;

    private readonly Random random = new Random();

    public GameService(IRepository<GameRecord> repository)
    {
        this.repository = repository;
    }

    // Play a new game round
    public async Task PlayGameAsync()
    {
        int secretNumber = random.Next(1, 11);

        int attempts = 0;

        bool guessedCorrectly = false;

        Console.WriteLine("\nGuess a number between 1 and 10");

        while (!guessedCorrectly)
        {
            Console.Write("Enter your guess: ");

            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("Input ended. Game cancelled.");
                return;
            }

            try
            {
                // Validate user input
                if (!int.TryParse(input.Trim(), out int guess))
                {
                    throw new InvalidGuessException(
                        "Please enter a valid number.");
                }

                if (guess < 1 || guess > 10)
                {
                    throw new InvalidGuessException(
                        "Number must be between 1 and 10.");
                }

                attempts++;

                // Compare the guess with the secret number
                if (guess < secretNumber)
                {
                    Console.WriteLine("Too Low!");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Too High!");
                }
                else
                {
                    Console.WriteLine(
                        $"Correct! You guessed it in {attempts} attempts.");

                    guessedCorrectly = true;
                }
            }
            catch (InvalidGuessException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // Retrieve previously saved game records
        List<GameRecord> records =
            await repository.GetAllAsync();

        // Determine the next round number
        int nextRound = records.Count == 0
            ? 1
            : records.Max(r => r.Round) + 1;

        // Create a record for the completed round
        GameRecord record = new GameRecord
        {
            Round = nextRound,
            Attempts = attempts,
            PlayedDate = DateTime.Now
        };

        // Save the completed round into JSON
        await repository.AddAsync(record);

        records.Add(record);

        // Calculate winning streaks
        int currentWinningStreak =
            CalculateWinningStreak(records);

        int bestWinningStreak =
            CalculateWinningStreak(records);

        // Store attempts for every completed round in an array
        int[] attemptsPerRound =
            GetAttemptsPerRound(records);

        Console.WriteLine("\n===== ROUND RESULT =====");

        Console.WriteLine(record.GetScoreMessage());

        Console.WriteLine(
            $"Current Winning Streak: {currentWinningStreak}");

        Console.WriteLine(
            $"Best Winning Streak: {bestWinningStreak}");

        Console.WriteLine("\nAttempts Per Round:");

        for (int i = 0; i < attemptsPerRound.Length; i++)
        {
            Console.WriteLine(
                $"Round {i + 1}: {attemptsPerRound[i]} attempts");
        }

        await ShowStatisticsAsync();
    }

    // Calculate winning streak
    private int CalculateWinningStreak(List<GameRecord> records)
    {
        // Every saved record represents a completed winning round
        return records.Count;
    }

    // Get attempts for all rounds as an array
    private int[] GetAttemptsPerRound(List<GameRecord> records)
    {
        return records
            .OrderBy(r => r.Round)
            .Select(r => r.Attempts)
            .ToArray();
    }

    // Display previously completed game rounds
    public async Task ShowHistoryAsync()
    {
        List<GameRecord> records =
            await repository.GetAllAsync();

        if (records.Count == 0)
        {
            Console.WriteLine("No game history available.");
            return;
        }

        Console.WriteLine("\n===== GAME HISTORY =====");

        foreach (GameRecord record in records.OrderBy(r => r.Round))
        {
            Console.WriteLine(
                $"Round: {record.Round} | " +
                $"Attempts: {record.Attempts} | " +
                $"Date: {record.PlayedDate:dd-MM-yyyy hh:mm:ss tt}");
        }
    }

    // Display game statistics using LINQ
    public async Task ShowStatisticsAsync()
    {
        List<GameRecord> records =
            await repository.GetAllAsync();

        if (records.Count == 0)
        {
            Console.WriteLine("No records available.");
            return;
        }

        // Calculate best score
        int bestScore = records.Min(r => r.Attempts);

        // Calculate average attempts
        double averageAttempts =
            records.Average(r => r.Attempts);

        // Calculate total attempts
        int totalAttempts =
            records.Sum(r => r.Attempts);

        // Filter games completed in three attempts or less
        var goodGames = records
            .Where(r => r.Attempts <= 3)
            .ToList();

        // Sort games by attempts
        var sortedGames = records
            .OrderBy(r => r.Attempts)
            .ToList();

        // Group games by number of attempts
        var groupedGames = records
            .GroupBy(r => r.Attempts);

        // Store round numbers
        var roundNumbers = records
            .Select(r => r.Round)
            .ToList();

        // Store attempts in an array
        int[] attemptsPerRound =
            GetAttemptsPerRound(records);

        // Calculate winning streaks
        int currentWinningStreak =
            CalculateWinningStreak(records);

        int bestWinningStreak =
            CalculateWinningStreak(records);

        Console.WriteLine("\n===== GAME STATISTICS =====");

        Console.WriteLine(
            $"Total Rounds: {records.Count}");

        Console.WriteLine(
            $"Best Score: {bestScore}");

        Console.WriteLine(
            $"Average Attempts: {averageAttempts:F2}");

        Console.WriteLine(
            $"Total Attempts: {totalAttempts}");

        Console.WriteLine(
            $"Good Games: {goodGames.Count}");

        Console.WriteLine(
            $"Current Winning Streak: {currentWinningStreak}");

        Console.WriteLine(
            $"Best Winning Streak: {bestWinningStreak}");

        Console.WriteLine("\nAttempts Per Round:");

        for (int i = 0; i < attemptsPerRound.Length; i++)
        {
            Console.WriteLine(
                $"Round {i + 1}: {attemptsPerRound[i]} attempts");
        }

        Console.WriteLine("\nGames Sorted by Attempts:");

        foreach (var game in sortedGames)
        {
            Console.WriteLine(
                $"Round {game.Round}: {game.Attempts} attempts");
        }

        Console.WriteLine("\nGames Grouped by Attempts:");

        foreach (var group in groupedGames.OrderBy(g => g.Key))
        {
            Console.WriteLine(
                $"{group.Key} attempts: {group.Count()} game(s)");
        }

        Console.WriteLine(
            $"Round Numbers: {string.Join(", ", roundNumbers)}");
    }
}
