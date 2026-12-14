
namespace NumberGuessingGame.Models;

public class GameRecord
{
    public int Round { get; set; }

    public int Attempts { get; set; }

    public DateTime PlayedDate { get; set; } = DateTime.Now;
}
