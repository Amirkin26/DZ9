/// <summary>
/// Представляет базовую реализацию игры.
/// </summary>
class BaseGame : IGame
{
    /// <summary>
    /// Выводит сообщение об участии команды.
    /// </summary>
    public void Play(string teamName)
    {
        Console.WriteLine($"{teamName} участвует в испытании!");
    }
}