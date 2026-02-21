using System;
using System.Diagnostics;

namespace laba10.Sorting
{
    public class BubbleSortStrategy : SortStrategy
    {
        public int ComparisonCount { get; private set; }
        public int SwapCount { get; private set; }
        public TimeSpan ExecutionTime { get; private set; }
        public string Name => "Метод обмена";

        private Action<string> _logAction;

        public void SetLogAction(Action<string> logAction)
        {
            _logAction = logAction;
        }

        public int[] Sort(int[] array, bool ascending = true)
        {
            var stopwatch = Stopwatch.StartNew();
            int[] result = (int[])array.Clone();

            _logAction?.Invoke($"Начало сортировки ({Name})...");
            _logAction?.Invoke($"Исходный массив: {ArrayHelper.ArrayToString(result)}");

            for (int i = 0; i < result.Length; i++)
            {
                for (int j = i + 1; j < result.Length; j++)
                {
                    ComparisonCount++;
                    _logAction?.Invoke($"Сравнение элементов [{i}]={result[i]} и [{j}]={result[j]}");

                    if (ascending ? result[i] > result[j] : result[i] < result[j])
                    {
                        SwapCount++;
                        _logAction?.Invoke($"Перестановка: {result[i]} <-> {result[j]}");

                        int temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;

                        _logAction?.Invoke($"Массив после перестановки: {ArrayHelper.ArrayToString(result)}");
                    }
                }
            }

            ExecutionTime = stopwatch.Elapsed;
            _logAction?.Invoke($"Сортировка завершена. Время: {ExecutionTime.TotalMilliseconds} мс");
            return result;
        }
    }
}