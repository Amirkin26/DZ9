
/// <summary>
/// Главный класс программы.
/// </summary>
class Program
{
    /// <summary>
    /// Точка входа в программу.
    /// Создает команды и запускает все испытания.
    /// </summary>
    static void Main()
    {
        // Создание телепередачи
        BigRaces show = new BigRaces();

        // Создание четырех команд
        show.AddTeam(new Team("Россия", 15));
        show.AddTeam(new Team("Франция", 15));
        show.AddTeam(new Team("Китай", 15));
        show.AddTeam(new Team("Казахстан", 15));

        // Создание шести основных игр
        IGame[] games =
        {
            new Beach(new BaseGame()),
            new Mousetrap(new BaseGame()),
            new Sea(new BaseGame()),
            new Fishing(new BaseGame()),
            new Postmen(new BaseGame()),
            new Slide(new BaseGame())
        };

        // Проведение всех шести испытаний
        for (int i = 0; i < games.Length; i++)
        {
            Console.WriteLine($"\nИспытание №{i + 1}");
            show.StartGame(games[i]);
        }

        // Добавление собственной игры
        Console.WriteLine("\nДополнительное испытание:");
        show.StartGame(new ObstacleCourse(new BaseGame()));
    }
}