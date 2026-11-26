/// <summary>
/// Определяет общий интерфейс для всех игр.
/// </summary>
interface IGame
{
    /// <summary>
    /// Запускает игру для указанной команды.
    /// </summary>
    void Play(string teamName);
}