
using NumberGuessingGame.Models;

namespace NumberGuessingGame.Services;

public class UserService
{
    private readonly ApiService apiService;

    private List<User> users = new List<User>();

    public UserService(ApiService apiService)
    {
        this.apiService = apiService;
    }

    // Fetch users from the external API
    public async Task FetchUsersAsync()
    {
        ApiResponse<List<User>> response =
            await apiService.GetUsersAsync();

        Console.WriteLine(response.Message);

        if (response.Success && response.Data != null)
        {
            users = response.Data;

            Console.WriteLine("\n===== USER LIST =====");

            foreach (User user in users)
            {
                Console.WriteLine(
                    $"ID: {user.Id} | " +
                    $"Name: {user.Name} | " +
                    $"Email: {user.Email}");
            }
        }
    }

    // Search users by name using LINQ
    public void SearchUser()
    {
        if (!CheckUsersAvailable())
            return;

        Console.Write("Enter user name to search: ");

        string searchName =
            Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(searchName))
        {
            Console.WriteLine("Please enter a name.");
            return;
        }

        var searchResults = users
            .Where(u => u.Name.Contains(
                searchName,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (searchResults.Count == 0)
        {
            Console.WriteLine("No users found.");
            return;
        }

        Console.WriteLine("\n===== SEARCH RESULTS =====");

        foreach (User user in searchResults)
        {
            Console.WriteLine(
                $"ID: {user.Id} | Name: {user.Name}");
        }
    }

    // Sort users alphabetically using LINQ
    public void SortUsers()
    {
        if (!CheckUsersAvailable())
            return;

        var sortedUsers = users
            .OrderBy(u => u.Name)
            .ToList();

        Console.WriteLine("\n===== USERS SORTED BY NAME =====");

        foreach (User user in sortedUsers)
        {
            Console.WriteLine(user.Name);
        }
    }

    // Group users by their first name letter using LINQ
    public void GroupUsers()
    {
        if (!CheckUsersAvailable())
            return;

        var groupedUsers = users
            .Where(u => !string.IsNullOrWhiteSpace(u.Name))
            .GroupBy(u => char.ToUpperInvariant(u.Name[0]))
            .OrderBy(g => g.Key);

        Console.WriteLine("\n===== USERS GROUPED BY FIRST LETTER =====");

        foreach (var group in groupedUsers)
        {
            Console.WriteLine($"\nLetter: {group.Key}");

            foreach (User user in group.OrderBy(u => u.Name)){
                Console.WriteLine(user.Name);
            }
        }
    }

    // Display user statistics using LINQ
    public void ShowUserStatistics()
    {
        if (!CheckUsersAvailable())
            return;

        int totalUsers = users.Count;

        int gmailUsers = users.Count(
            u => !string.IsNullOrWhiteSpace(u.Email) &&
                 u.Email.EndsWith(
                     "@gmail.com",
                     StringComparison.OrdinalIgnoreCase));

        var userNames = users
            .Select(u => u.Name)
            .ToList();

        Console.WriteLine("\n===== USER STATISTICS =====");

        Console.WriteLine($"Total Users: {totalUsers}");

        Console.WriteLine(
            $"Users with Gmail addresses: {gmailUsers}");

        Console.WriteLine("\nUser Names:");

        foreach (string name in userNames)
        {
            Console.WriteLine(name);
        }
    }

    // Check whether users have been fetched
    private bool CheckUsersAvailable()
    {
        if (users.Count == 0)
        {
            Console.WriteLine(
                "Fetch users first using option 4.");

            return false;
        }

        return true;
    }
}
