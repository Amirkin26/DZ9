    /// <summary>
    /// Реализует игру «Рыбалка».
    /// </summary>
class Fishing : GameDecorator
{
    /// <summary>
    /// Создает игру «Рыбалка».
    /// </summary>
    public Fishing(IGame game) : base(game) { }

    /// <summary>
    /// Проводит рыболовное испытание.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} ловит рыбу!");
    }
}