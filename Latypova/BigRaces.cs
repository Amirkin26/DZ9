/// <summary>
/// Управляет командами и проведением игр телепередачи.
/// </summary>
class BigRaces
{
    /// <summary>
    /// Список команд, участвующих в соревнованиях.
    /// </summary>
    private List<Team> teams = new List<Team>();

    /// <summary>
    /// Добавляет команду в соревнования.
    /// </summary>
    public void AddTeam(Team team)
    {
        teams.Add(team);
    }

    /// <summary>
    /// Проводит указанную игру для всех команд.
    /// </summary>
    public void StartGame(IGame game)
    {
        foreach (Team team in teams)
        {
            game.Play(team.Name);
        }
    }
}