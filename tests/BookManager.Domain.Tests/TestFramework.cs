namespace BookManager.Domain.Tests;

public static class TestRunner
{
    private static int _passed = 0;
    private static int _failed = 0;
    private static readonly List<string> _failures = new();

    public static void Run(string testName, Action test)
    {
        try
        {
            test();
            _passed++;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ {testName}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            _failed++;
            _failures.Add($"{testName}: {ex.Message}");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ✗ {testName}");
            Console.WriteLine($"    → {ex.Message}");
            Console.ResetColor();
        }
    }

    public static void PrintSummary()
    {
        Console.WriteLine();
        Console.WriteLine(new string('─', 50));
        
        if (_failed == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ Todos os {_passed} testes passaram!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ {_failed} teste(s) falharam, {_passed} passaram");
        }
        
        Console.ResetColor();
    }

    public static void Section(string name)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"▶ {name}");
        Console.ResetColor();
    }
}

public static class Assert
{
    public static void True(bool condition, string message = "Expected true but was false")
    {
        if (!condition)
            throw new AssertionException(message);
    }

    public static void False(bool condition, string message = "Expected false but was true")
    {
        if (condition)
            throw new AssertionException(message);
    }

    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new AssertionException($"Expected '{expected}' but got '{actual}'");
    }

    public static void NotNull<T>(T? obj, string message = "Expected non-null value")
    {
        if (obj is null)
            throw new AssertionException(message);
    }

    public static void Null<T>(T? obj, string message = "Expected null value")
    {
        if (obj is not null)
            throw new AssertionException(message);
    }

    public static void Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            throw new AssertionException($"Expected {typeof(TException).Name} but no exception was thrown");
        }
        catch (TException)
        {

        }
        catch (Exception ex)
        {
            throw new AssertionException($"Expected {typeof(TException).Name} but got {ex.GetType().Name}: {ex.Message}");
        }
    }

    public static TException ThrowsAndReturns<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
            throw new AssertionException($"Expected {typeof(TException).Name} but no exception was thrown");
        }
        catch (TException ex)
        {
            return ex;
        }
        catch (Exception ex)
        {
            throw new AssertionException($"Expected {typeof(TException).Name} but got {ex.GetType().Name}: {ex.Message}");
        }
    }
}

public class AssertionException : Exception
{
    public AssertionException(string message) : base(message) { }
}
