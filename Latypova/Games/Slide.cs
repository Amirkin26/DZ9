    /// <summary>
    /// Реализует игру «Горка».
    /// </summary>
class Slide : GameDecorator
{
    /// <summary>
    /// Создает игру «Горка».
    /// </summary>
    public Slide(IGame game) : base(game) { }

    /// <summary>
    /// Проводит испытание на горке.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} проходит испытание на горке!");
    }
}