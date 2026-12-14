
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using NumberGuessingGame.Models;

namespace NumberGuessingGame.Services;

public class ApiService
{
    // Reuse one HttpClient instead of creating a new one for every request.
    private static readonly HttpClient client = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    public async Task<ApiResponse<List<User>>> GetUsersAsync()
    {
        try
        {
            string url = "https://jsonplaceholder.typicode.com/users";

            List<User>? users =
                await client.GetFromJsonAsync<List<User>>(url);

            return new ApiResponse<List<User>>
            {
                Success = true,
                Message = "Users fetched successfully!",
                Data = users ?? new List<User>()
            };
        }
        catch (HttpRequestException ex)
        {
            string errorMessage = ex.InnerException != null
                ? ex.InnerException.Message
                : ex.Message;

            return new ApiResponse<List<User>>
            {
                Success = false,
                Message = $"API connection failed: {ex.Message}\nDetails: {errorMessage}"
            };
        }
        catch (TaskCanceledException ex)
        {
            return new ApiResponse<List<User>>
            {
                Success = false,
                Message = $"API request timed out or was cancelled: {ex.Message}"
            };
        }
        catch (JsonException ex)
        {
            return new ApiResponse<List<User>>
            {
                Success = false,
                Message = $"Invalid JSON response: {ex.Message}"
            };
        }
    }
}
