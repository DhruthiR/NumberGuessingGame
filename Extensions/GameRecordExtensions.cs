using NumberGuessingGame.Models;

namespace NumberGuessingGame.Extensions;

public static class GameRecordExtensions
{
    public static bool IsGoodScore(this GameRecord record)
    {
        return record.Attempts <= 3;
    }

    public static string GetScoreMessage(this GameRecord record)
    {
        if (record.IsGoodScore())
        {
            return "Excellent Score!";
        }

        return "Good Try!";
    }
}