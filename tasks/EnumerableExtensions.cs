using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

namespace tasks;

/// <summary>
/// Here you should implement various extension methods for IEnumerable<T>.
/// </summary>
public static class EnumerableExtension
{
    public static R Fold<A, T, R>(this IEnumerable<T> enumerableObject, A seed, Func<A, T, A> func, Func<A, R> resultSelector)
    {
        A currentAccumulationValue = seed;
        IEnumerator<T> enumerator = enumerableObject.GetEnumerator(); // lub using IEnumerator<T> enumerator = enumerableObject.GetEnumerator(); wtedy nie trzeba Dispose()
        while (enumerator.MoveNext())
        {
            T newElement = enumerator.Current;
            currentAccumulationValue = func(currentAccumulationValue, newElement);
        }
        enumerator.Dispose();
        return resultSelector(currentAccumulationValue);
    }
    public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> enumerableObject, int size)
    {
        if (size < 1)
            throw new ArgumentOutOfRangeException(nameof(size), "Batch size must be at least 1.");
        T[] currentBatch = new T[size];
        int batchCount = 0;
        using IEnumerator<T> enumerator = enumerableObject.GetEnumerator();
        while (enumerator.MoveNext())
        {
            currentBatch[batchCount] = enumerator.Current;
            batchCount++;
            if (batchCount == size)
            {
                yield return currentBatch;
                currentBatch = new T[size];
                batchCount = 0;
            }
        }
        if (batchCount > 0)
        {
            yield return currentBatch[..batchCount];
        }
    }
    public static IEnumerable<IEnumerable<T>> SlidingWindow<T>(this IEnumerable<T> enumerableObject, int size)
    {
        if (size < 1)
            throw new ArgumentException("Window size must be at least 1.", nameof(size));

        T[] currentWindow = new T[size];
        List<T> asList = new List<T>();
        foreach (T item in enumerableObject) {
            asList.Add(item);
        }
        for (int i=0; i<asList.Count - size + 1; i++)
        {
            yield return asList[i..(i + size)];
        }
    }
    public static (int min, int max, double average, double standardDeviation) ComputeStatistics(this IEnumerable<int> source)
    {
        if (!source.Any())
            throw new ArgumentException("IEnumerable is empty", nameof(source));
        Func<int, int, int> calculateMin = (currentMin, newElement) => newElement < currentMin ? newElement : currentMin;
        Func<int, int, int> calculateMax = (currentMax, newElement) => newElement > currentMax ? newElement : currentMax;
        Func<int, int, int> calculateSum = (currentSum, newElement) => currentSum + newElement;
        int minElement = source.Fold(int.MaxValue, calculateMin, x => x);
        int maxElement = source.Fold(int.MinValue, calculateMax, x => x);
        int sumOfElements = source.Fold(0, calculateSum, x => x);
        double average = (double)sumOfElements / (double)source.Count();
        Console.WriteLine($"{sumOfElements}, {source.Count()}");
        Func<double, int, double> calcStandardDeviation = (currentSum, newElement) => currentSum + Math.Pow(newElement - average, 2);
        double standardDeviation = source.Fold(0.0, calcStandardDeviation, x => Math.Sqrt(x / source.Count()));
        return (minElement, maxElement, average, standardDeviation);
    }
    public static (int start, int end, int value) LongestSequence(this IEnumerable<int> enumerableObject)
    {
        int? prev = null;
        var (currentStart, currentEnd, currentValue) = (0, 0, 0);
        var (start, end, value) = (0, 0, 0);
        foreach (int item in enumerableObject)
        {
            if (prev == null || item == prev)
            {
                currentEnd++;
            }
            else
            {
                if (currentEnd - currentStart >= end - start)
                {
                    (start, end, value) = (currentStart, currentEnd, item);
                }
                currentEnd++;
                currentStart = currentEnd;
            }
        }
        return (start, end, value);
    }
    public static IEnumerable<IEnumerable<int>> FindSlidingWindowsWithRisingSum(this IEnumerable<int> enumerableObject)
    {
        Func<int, int, int> calculateSum = (currentSum, newElement) => currentSum + newElement;
        int previousSum = int.MinValue;
        bool firstWindow = true;
        foreach (IEnumerable<int> window in enumerableObject.SlidingWindow(5))
        {
            int sumOfWindow = window.Fold(0, calculateSum, x => x);
            if (sumOfWindow > previousSum)
            {
                if (firstWindow)
                    firstWindow = false;
                else yield return window;
            }
            previousSum = sumOfWindow;

        }
    }

    public static IEnumerable<IEnumerable<int>> FindSlidingWindowsWithDuplicates(this IEnumerable<int> enumerableObject)
    {
        List<int> windowList = new List<int>();
        foreach (IEnumerable<int> window in enumerableObject.SlidingWindow(4))
        {
            foreach (int item in window)
            {
                if (windowList.Contains(item))
                {
                    yield return window;
                    break;
                }
                windowList.Add(item);
            }
            windowList.Clear();
        }
    }

    public static IEnumerable<string> FindMostCommonTrigrams(this string text)
    {
        string[] words = text.ToLower().Split();
        string formattedText = string.Join("", words);
        Dictionary<string, int> trigramCounts = new Dictionary<string, int>();
        foreach (string trigram in formattedText.SlidingWindow(3).Select(window => string.Concat(window)))
        {
            if (trigramCounts.ContainsKey(trigram))
                trigramCounts[trigram]++;
            else
                trigramCounts[trigram] = 1;
        }
        return trigramCounts.Where(kv => kv.Value == trigramCounts.Values.Max()).Select(kv => kv.Key);
    }
}