
using System;

// Интерфейс с основными операциями над фигурами
interface IFigureOperations
{
    void MoveHorizontal(int distance);
    void MoveVertical(int distance);
    void ChangeColor(string color);
    bool IsVisible();
}

// Базовый абстрактный класс
abstract class Figure : IFigureOperations
{
    // Общие поля для всех фигур
    protected string color;
    protected bool visible;
    
    protected int x;
    protected int y;

    // Конструктор базового класса
    public Figure(string color, bool visible, int x, int y)
    {
        this.color = color;
        this.visible = visible;
        this.x = x;
        this.y = y;
    }

    // Перемещение по горизонтали
    public virtual void MoveHorizontal(int distance)
    {
        x += distance;
    }

    // Перегруженный метод: перемещение на одну единицу
    public void MoveHorizontal()
    {
        MoveHorizontal(1);
    }

    // Перемещение по вертикали
    public virtual void MoveVertical(int distance)
    {
        y += distance;
    }

    // Перегруженный метод: перемещение на одну единицу
    public void MoveVertical()
    {
        MoveVertical(1);
    }

    // Изменение цвета
    public virtual void ChangeColor(string color)
    {
        this.color = color;
    }

    // Проверка видимости
    public bool IsVisible()
    {
        return visible;
    }

    // Абстрактный метод получения названия фигуры
    public abstract string GetFigureType();

    // Вывод общей информации о фигуре
    public virtual void Print()
    {
        Console.WriteLine("Тип фигуры: " + GetFigureType());
        Console.WriteLine("Цвет: " + color);
        Console.WriteLine("Видимость: " + visible);
        Console.WriteLine("Координата X: " + x);
        Console.WriteLine("Координата Y: " + y);
    }
}

// Класс точки
class Point : Figure
{
    public Point(string color, bool visible, int x, int y)
        : base(color, visible, x, y)
    {
    }

    public override string GetFigureType()
    {
        return "Точка";
    }
}

// Класс окружности
class Circle : Point
{
    private double radius;

    public Circle(string color, bool visible, int x, int y, double radius)
        : base(color, visible, x, y)
    {
        this.radius = radius;
    }

    // Вычисление площади окружности
    public double CalculateArea()
    {
        return Math.PI * radius * radius;
    }

    // Переопределение вывода информации
    public override string GetFigureType()
    {
        return "Окружность";
    }

    public override void Print()
    {
        base.Print();

        Console.WriteLine("Радиус: " + radius);
        Console.WriteLine("Площадь: " + CalculateArea());
    }
}

// Класс прямоугольника
class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(string color, bool visible, int x, int y,
                     double width, double height)
        : base(color, visible, x, y)
    {
        this.width = width;
        this.height = height;
    }

    // Вычисление площади прямоугольника
    public double CalculateArea()
    {
        return width * height;
    }

    // Переопределение вывода информации
    public override string GetFigureType()
    {
        return "Прямоугольник";
    }

    public override void Print()
    {
        base.Print();

        Console.WriteLine("Ширина: " + width);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Площадь: " + CalculateArea());
    }
}

class Program
{
    static void Main(string[] args)
    {

        Point point = new Point("Красный", true, 5, 10);


        Circle circle = new Circle("Синий", true, 3, 4, 5);


        Rectangle rectangle = new Rectangle("Зеленый", false, 2, 6, 4, 8);


        Console.WriteLine("=== ТОЧКА ===");
        point.Print();


        Console.WriteLine("\n=== ОКРУЖНОСТЬ ===");
        circle.Print();


        Console.WriteLine("\n=== ПРЯМОУГОЛЬНИК ===");
        rectangle.Print();


        Console.WriteLine("\n=== ПЕРЕМЕЩЕНИЕ ===");

        circle.MoveHorizontal(5);
        circle.MoveVertical(3);
        circle.ChangeColor("Желтый");

        circle.Print();


        Console.WriteLine("\nВидимость прямоугольника: "
                          + rectangle.IsVisible());
    }
}
