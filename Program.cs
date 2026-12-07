using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

List<GameRecord> records = new();

Console.WriteLine("Welcome to Number Guessing & Streak Game!");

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

    Console.Write("\nPlay again? (yes/no): ");
    choice = Console.ReadLine()?.ToLower() ?? "no";
}

Console.WriteLine("Thank you for playing!");