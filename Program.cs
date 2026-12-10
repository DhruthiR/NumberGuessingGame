
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();

        int[] attemptsArray = new int[10];

        int totalRounds = 0;
        int bestScore = 1000;
        int streak = 0;

        string choice = "yes";

        while (choice == "yes")
        {
            totalRounds++;

            int secretNumber = random.Next(1, 11);
            int guess = 0;
            int attempts = 0;

            Console.WriteLine("\nGuess a number between 1 and 10");

            while (guess != secretNumber)
            {
                Console.Write("Enter your guess: ");
                guess = Convert.ToInt32(Console.ReadLine());

                attempts++;

                if (guess > secretNumber)
                {
                    Console.WriteLine("Too High!");
                }
                else if (guess < secretNumber)
                {
                    Console.WriteLine("Too Low!");
                }
                else
                {
                    Console.WriteLine("Correct!");
                    Console.WriteLine("Attempts: " + attempts);
                }
            }

            attemptsArray[totalRounds - 1] = attempts;

            if (attempts < bestScore)
            {
                bestScore = attempts;
            }

            streak++;

            Console.WriteLine("\nDo you want to play again? (yes/no)");
            choice = Console.ReadLine().ToLower();
        }

        Console.WriteLine("\n--- FINAL RESULTS ---");

        Console.WriteLine("Total Rounds: " + totalRounds);

        for (int i = 0; i < totalRounds; i++)
        {
            Console.WriteLine("Round " + (i + 1) +
                              ": " + attemptsArray[i] + " attempts");
        }

        Console.WriteLine("Best Score: " + bestScore);
        Console.WriteLine("Winning Streak: " + streak);

        Console.WriteLine("Thank you for playing!");
    }
}


