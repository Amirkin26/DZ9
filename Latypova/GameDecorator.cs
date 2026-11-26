/// <summary>
/// Базовый декоратор для расширения функциональности игр.
/// </summary>
abstract class GameDecorator : IGame
{
    /// <summary>
    /// Хранит игру, функциональность которой расширяется.
    /// </summary>
    protected IGame game;

    /// <summary>
    /// Создает декоратор для указанной игры.
    /// </summary>
    public GameDecorator(IGame game)
    {
        this.game = game;
    }

    /// <summary>
    /// Выполняет базовую игру.
    /// </summary>
    public virtual void Play(string teamName)
    {
        game.Play(teamName);
    }
}