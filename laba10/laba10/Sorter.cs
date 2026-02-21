using System;
using System.Diagnostics;
namespace laba10
{ 

public class SortMetrics
{
    public int Comparisons { get; set; }
    public int Swaps { get; set; }
    public long TimeMilliseconds { get; set; }
}

public static class Sorter
{
    public static SortMetrics BubbleSort(int[] array)
    {
        var metrics = new SortMetrics();
        var sw = Stopwatch.StartNew();

        int n = array.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                metrics.Comparisons++;
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                    metrics.Swaps++;
                }
            }
        }

        sw.Stop();
        metrics.TimeMilliseconds = sw.ElapsedMilliseconds;
        return metrics;
    }

    public static SortMetrics QuickSort(int[] array)
    {
        var metrics = new SortMetrics();
        var sw = Stopwatch.StartNew();

        QuickSortRecursive(array, 0, array.Length - 1, metrics);

        sw.Stop();
        metrics.TimeMilliseconds = sw.ElapsedMilliseconds;
        return metrics;
    }

    private static void QuickSortRecursive(int[] array, int low, int high, SortMetrics metrics)
    {
        if (low < high)
        {
            int pi = Partition(array, low, high, metrics);
            QuickSortRecursive(array, low, pi - 1, metrics);
            QuickSortRecursive(array, pi + 1, high, metrics);
        }
    }

    private static int Partition(int[] array, int low, int high, SortMetrics metrics)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            metrics.Comparisons++;
            if (array[j] < pivot)
            {
                i++;
                Swap(array, i, j);
                metrics.Swaps++;
            }
        }

        Swap(array, i + 1, high);
        metrics.Swaps++;
        return i + 1;
    }

    private static void Swap(int[] array, int i, int j)
    {
        int temp = array[i];
        array[i] = array[j];
        array[j] = temp;
    }
}
}