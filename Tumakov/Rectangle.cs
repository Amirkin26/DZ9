class Rectangle : Point
{
    private double _width;
    private double _height;

    public Rectangle(int x, int y, double width, double height, string color, bool isVisible)
        : base(x, y, color, isVisible)
    {
        _width = width;
        _height = height;
    }

    public double GetArea()
    {
        return _width * _height;
    }

    public override void PrintOnConsole()
    {
        Console.WriteLine("Прямоугольник:");
        Console.WriteLine("Координаты: " + _x + ", " + _y);
        Console.WriteLine("Ширина: " + _width);
        Console.WriteLine("Высота: " + _height);
        Console.WriteLine("Площадь: " + GetArea());
        Console.WriteLine("Цвет: " + _color);
        Console.WriteLine("Видимость: " + _isVisible);
    }
}