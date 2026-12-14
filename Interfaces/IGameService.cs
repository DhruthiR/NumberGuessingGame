namespace NumberGuessingGame.Interfaces;

public interface IGameService
{
    Task PlayGameAsync();

    Task ShowHistoryAsync();

    Task ShowStatisticsAsync();
}