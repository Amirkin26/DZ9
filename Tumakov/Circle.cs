using System;

class Circle : Point
{
    private double _radius;

    public Circle(int x, int y, double radius, string color, bool isVisible)
        : base(x, y, color, isVisible)
    {
        _radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * _radius * _radius;
    }

    public override void PrintOnConsole()
    {
        Console.WriteLine("Окружность:");
        Console.WriteLine("Координаты: " + _x + ", " + _y);
        Console.WriteLine("Радиус: " + _radius);
        Console.WriteLine("Площадь: " + GetArea());
        Console.WriteLine("Цвет: " + _color);
        Console.WriteLine("Видимость: " + _isVisible);
    }
}