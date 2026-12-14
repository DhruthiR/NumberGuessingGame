namespace NumberGuessingGame.Interfaces;

public interface IRepository<T>
{
    Task<List<T>> GetAllAsync();

    Task AddAsync(T item);
}