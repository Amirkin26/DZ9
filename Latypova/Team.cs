/// <summary>
/// Представляет команду участницу соревнований.
/// </summary>
class Team
{
    /// <summary>
    /// Название страны команды.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Количество участников команды.
    /// </summary>
    public int Members { get; set; }

    /// <summary>
    /// Создает команду с заданным названием и количеством участников.
    /// </summary>
    public Team(string name, int members)
    {
        Name = name;
        Members = members;
    }
}