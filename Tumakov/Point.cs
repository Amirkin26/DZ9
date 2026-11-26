class Point : Figure
{
    protected int _x;
    protected int _y;

    public Point(int x, int y, string color, bool isVisible)
        : base(color, isVisible)
    {
        _x = x;
        _y = y;
    }

    public override void MoveHorizontal(int x)
    {
        _x += x;
    }

    public override void MoveVertical(int y)
    {
        _y += y;
    }

    // Перегруженный метод
    public void Move(int x, int y)
    {
        _x += x;
        _y += y;
    }

    public override void PrintOnConsole()
    {
        Console.WriteLine("Точка:");
        Console.WriteLine("Координаты: " + _x + ", " + _y);
        Console.WriteLine("Цвет: " + _color);
        Console.WriteLine("Видимость: " + _isVisible);
    }
}