public class Calculator
{
    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("Ошибка: Деление на ноль невозможно.");
        else
            return a / b;
    }
}

public class ProgramConfig
{
    public const string Version = "v1.0";

    public const string DeveloperName = "Ivan Ivanov";

    public static void ShowInfo()
    {
        Console.WriteLine($"Версия программы: {Version}");
        Console.WriteLine($"Разработчик: {DeveloperName}");
    }
}

public class ObjectCounter
{
    private static int objectCount = 0;

    public ObjectCounter()
    {
        objectCount++;
    }

    public static void PrintObjectCount()
    {
        Console.WriteLine($"Количество созданных объектов: {objectCount}");
    }
}

public class Boook
{
    private readonly string isbn;

    public string Title { get; set; }
    public string Author { get; set; }

    public Boook(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        this.isbn = isbn;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Название: {Title}\nАвтор: {Author}\nISBN: {isbn}");
    }
}

public class Settings
{
    private static readonly string filePath;

    static Settings()
    {
        filePath = @"C:\config\settings.json";
    }

    public static void ShowFilePath()
    {
        Console.WriteLine($"Файл конфигурации находится здесь: {filePath}");
    }
}

