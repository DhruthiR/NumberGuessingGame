
using NumberGuessingGame.Interfaces;
using NumberGuessingGame.Models;
using NumberGuessingGame.Repositories;
using NumberGuessingGame.Services;

class Program
{
    static async Task Main(string[] args)
    {
        // Initialize repository
        IRepository<GameRecord> repository =
            new GameRepository();

        // Initialize game service
        IGameService gameService =
            new GameService(repository);

        // Initialize API and user services
        ApiService apiService = new ApiService();

        UserService userService =
            new UserService(apiService);

        // Load previously saved game records
        Console.WriteLine(
            "Welcome to Number Guessing & Streak Game!");

        try
        {
            List<GameRecord> savedRecords =
                await repository.GetAllAsync();

            Console.WriteLine(
                $"Successfully loaded {savedRecords.Count} previous game records.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"Unable to load game history: {ex.Message}");
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== MAIN MENU ==========");

            Console.WriteLine("1. Play Game");
            Console.WriteLine("2. View Game History");
            Console.WriteLine("3. View Game Statistics");
            Console.WriteLine("4. Fetch Users from API");
            Console.WriteLine("5. Search User");
            Console.WriteLine("6. Sort Users");
            Console.WriteLine("7. Group Users");
            Console.WriteLine("8. View User Statistics");
            Console.WriteLine("9. Exit");

            Console.Write("\nEnter your choice: ");

            string? choice = Console.ReadLine();
            if (choice == null)
            {
                Console.WriteLine("Input ended. Exiting application.");
                break;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        await gameService.PlayGameAsync();
                        break;

                    case "2":
                        await gameService.ShowHistoryAsync();
                        break;

                    case "3":
                        await gameService.ShowStatisticsAsync();
                        break;

                    case "4":
                        await userService.FetchUsersAsync();
                        break;

                    case "5":
                        userService.SearchUser();
                        break;

                    case "6":
                        userService.SortUsers();
                        break;

                    case "7":
                        userService.GroupUsers();
                        break;

                    case "8":
                        userService.ShowUserStatistics();
                        break;

                    case "9":
                        running = false;

                        Console.WriteLine(
                            "Thank you for playing!");

                        break;

                    default:
                        Console.WriteLine(
                            "Invalid choice. Please select 1-9.");

                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"An error occurred: {ex.Message}");
            }
        }
    }
}
