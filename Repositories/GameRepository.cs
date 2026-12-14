
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using NumberGuessingGame.Interfaces;
using NumberGuessingGame.Models;

namespace NumberGuessingGame.Repositories;

public class GameRepository : IRepository<GameRecord>
{
    private readonly string filePath =
        Path.Combine("Data", "gamehistory.json");

    private readonly JsonSerializerOptions jsonOptions =
        new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new ReadableDateTimeConverter() }
        };

    // Load existing game records from JSON.
    public async Task<List<GameRecord>> GetAllAsync()
    {
        if (!File.Exists(filePath))
        {
            return new List<GameRecord>();
        }

        string json = await File.ReadAllTextAsync(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<GameRecord>();
        }

        try
        {
            List<GameRecord>? records =
                JsonSerializer.Deserialize<List<GameRecord>>(
                    json, jsonOptions);

            return records ?? new List<GameRecord>();
        }
        catch (JsonException ex)
        {
            // Do not create a backup or move the JSON file.
            throw new InvalidDataException(
                "Game history JSON is invalid. Please check Data/gamehistory.json.",
                ex);
        }
    }

    // Save a new game record to JSON.
    public async Task AddAsync(GameRecord record)
    {
        List<GameRecord> records = await GetAllAsync();

        records.Add(record);

        string? directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(
            records, jsonOptions);

        await File.WriteAllTextAsync(filePath, json);
    }
}

// Converts DateTime values to a readable JSON format.
public class ReadableDateTimeConverter : JsonConverter<DateTime>
{
    private const string DateFormat = "dd-MM-yyyy hh:mm:ss tt";

    public override DateTime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        string? dateValue = reader.GetString();

        if (DateTime.TryParseExact(
            dateValue,
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime date))
        {
            return date;
        }

        // Supports older ISO-formatted dates too.
        if (DateTime.TryParse(
            dateValue,
            CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind,
            out date))
        {
            return date;
        }

        throw new JsonException("Invalid date format.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateTime value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(
            value.ToString(
                DateFormat,
                CultureInfo.InvariantCulture));
    }
}
