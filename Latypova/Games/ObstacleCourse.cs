    /// <summary>
    /// Реализует дополнительную игру «Полоса препятствий».
    /// </summary>
class ObstacleCourse : GameDecorator
{
    /// <summary>
    /// Создает дополнительную игру.
    /// </summary>
    public ObstacleCourse(IGame game) : base(game) { }

    /// <summary>
    /// Проводит испытание с полосой препятствий.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} преодолевает полосу препятствий!");
    }
}