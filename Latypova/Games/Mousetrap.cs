    /// <summary>
    /// Реализует игру «Мышеловка».
    /// </summary>
class Mousetrap : GameDecorator
{
    /// <summary>
    /// Создает игру «Мышеловка».
    /// </summary>
    public Mousetrap(IGame game) : base(game) { }

    /// <summary>
    /// Проводит испытание «Мышеловка».
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} преодолевает мышеловку!");
    }
}