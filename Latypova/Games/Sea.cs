using System;

    /// <summary>
    /// Реализует игру «Море».
    ///— </summary>
class Sea : GameDecorator
{
    /// <summary>
    /// Создает игру «Море».
    /// </summary>
    public Sea(IGame game) : base(game) { }

    /// <summary>
    /// Проводит морское испытание.
    /// </summary>
    public override void Play(string teamName)
    {
        game.Play(teamName);
        Console.WriteLine($"{teamName} проходит водное испытание!");
    }
}