    /// <summary>
    /// Реализует игру «Почтальоны».
    /// </summary>
class Postmen : GameDecorator
{
    /// <summary>
    /// Создает игру «Почтальоны».
    /// </summary>
    public Postmen(IGame game) : base(game) { }

    /// <summary>
    /// Проводит испытание по доставке почты.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} доставляет почту!");
    }
}