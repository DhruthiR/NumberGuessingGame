using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static string filePath = "gamehistory.json";

    static void Main(string[] args)
    {
        List<GameRecord> records = LoadRecords();

        int winningStreak = records.Count;

        Console.WriteLine("Welcome to Number Guessing Game");

        string choice = "yes";
        Random random = new Random();

        while (choice == "yes")
        {
            int secretNumber = random.Next(1, 11);
            int attempts = 0;
            int guess = 0;

            Console.WriteLine("\nGuess a number between 1 and 10");

            while (guess != secretNumber)
            {
                Console.Write("Enter your guess: ");

                if (int.TryParse(Console.ReadLine(), out guess))
                {
                    attempts++;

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
                        Console.WriteLine($"Correct! You guessed it in {attempts} attempts.");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter a valid number.");
                }
            }

            GameRecord record = new GameRecord
            {
                Round = records.Count + 1,
                Attempts = attempts,
                PlayedDate = DateTime.Now
            };

            records.Add(record);

            winningStreak++;

            int bestScore = records[0].Attempts;

            foreach (GameRecord game in records)
            {
                if (game.Attempts < bestScore)
                {
                    bestScore = game.Attempts;
                }
            }

            Console.WriteLine($"\nBest Score: {bestScore}");
            Console.WriteLine($"Winning Streak: {winningStreak}");

            SaveRecords(records);

            Console.Write("\nPlay again? (yes/no): ");
            choice = Console.ReadLine()?.ToLower() ?? "no";
        }

        Console.WriteLine("\nGame History");

        foreach (GameRecord game in records)
        {
            Console.WriteLine(
                $"Round {game.Round} | Attempts: {game.Attempts} | Date: {game.PlayedDate}"
            );
        }

        Console.WriteLine("Thank you for playing!");
    }

    static void SaveRecords(List<GameRecord> records)
    {
        string json = JsonSerializer.Serialize(records, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);
    }

    static List<GameRecord> LoadRecords()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            if (!string.IsNullOrWhiteSpace(json))
            {
                return JsonSerializer.Deserialize<List<GameRecord>>(json)
                    ?? new List<GameRecord>();
            }
        }

        return new List<GameRecord>();
    }
}