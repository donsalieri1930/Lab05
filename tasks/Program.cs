using tasks.Databases;

namespace tasks;

public sealed class Program
{
    static void Main(string[] args)
    {
        var source = new[] { 2, 5, 3, 9, 4 };
        var (min, max, average, std) = source.ComputeStatistics();

        Console.WriteLine($"Min = {min}");            // 2
        Console.WriteLine($"Max = {max}");            // 9
        Console.WriteLine($"Average = {average:F2}"); // 4.60
        Console.WriteLine($"StdDev = {std:F2}");      // 2.42

        List<int> test = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        foreach (var window in test.SlidingWindow(4))
        {
            Console.WriteLine(string.Join(", ", window));
        }

        var database = new SampleMovieDatabase();
        database.RunQueries();
        PressEnterToContinue();
    }

    private  static void PressEnterToContinue()
    {
        Console.WriteLine("Press ENTER key to continue...");
        Console.ReadLine();
    }
}