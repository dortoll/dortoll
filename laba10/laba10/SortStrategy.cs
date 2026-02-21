using System;

namespace laba10.Sorting
{
    public interface SortStrategy
    {
        int[] Sort(int[] array, bool ascending = true);
        int ComparisonCount { get; }
        int SwapCount { get; }
        TimeSpan ExecutionTime { get; }
        string Name { get; }
        void SetLogAction(Action<string> logAction); 
    }
}