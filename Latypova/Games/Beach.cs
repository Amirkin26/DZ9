    /// <summary>
    /// Реализует игру «Пляж».
    /// </summary>
class Beach : GameDecorator
{
    /// <summary>
    /// Создает игру «Пляж».
    /// </summary>
    public Beach(IGame game) : base(game) { }

    /// <summary>
    /// Проводит пляжное испытание.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} проходит испытание «Пляж»!");
    }
}