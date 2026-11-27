using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 10.1. ШИФРОВАНИЕ ===");

        ICipher cipherA = new ACipher();
        ICipher cipherB = new BCipher();

        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        string encodedA = cipherA.encode(text);
        Console.WriteLine("ACipher: " + encodedA);
        Console.WriteLine("Расшифровка: " + cipherA.decode(encodedA));

        string encodedB = cipherB.encode(text);
        Console.WriteLine("BCipher: " + encodedB);
        Console.WriteLine("Расшифровка: " + cipherB.decode(encodedB));

        Console.WriteLine();
        Console.WriteLine("=== ДОМАШНЕЕ ЗАДАНИЕ 10.1. ФИГУРЫ ===");

        Point point = new Point(2, 3, "Красный", true);
        Circle circle = new Circle(5, 5, 4, "Синий", true);
        Rectangle rectangle = new Rectangle(1, 2, 6, 4, "Зеленый", false);

        Console.WriteLine("\n--- ТОЧКА ---");
        point.MoveHorizontal(3);
        point.MoveVertical(2);
        point.PrintOnConsole();

        Console.WriteLine("\n--- ОКРУЖНОСТЬ ---");
        circle.ChangeColor("Желтый");
        circle.Move(2, 3);
        circle.PrintOnConsole();

        Console.WriteLine("\n--- ПРЯМОУГОЛЬНИК ---");
        rectangle.Show();
        rectangle.MoveHorizontal(5);
        rectangle.PrintOnConsole();

        Console.WriteLine("\n--- ПРОВЕРКА ВИДИМОСТИ ---");
        Console.WriteLine("Точка: " + point.IsVisible());
        Console.WriteLine("Окружность: " + circle.IsVisible());
        Console.WriteLine("Прямоугольник: " + rectangle.IsVisible());
    }
}