using System;
using System.Diagnostics;

namespace laba10.Sorting
{
    public class QuickSortStrategy : SortStrategy
    {
        public int ComparisonCount { get; private set; }
        public int SwapCount { get; private set; }
        public TimeSpan ExecutionTime { get; private set; }
        public string Name => "Быстрая сортировка";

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

            QuickSort(result, 0, result.Length - 1, ascending);

            ExecutionTime = stopwatch.Elapsed;
            _logAction?.Invoke($"Сортировка завершена. Время: {ExecutionTime.TotalMilliseconds} мс");
            return result;
        }

        private void QuickSort(int[] array, int left, int right, bool ascending)
        {
            if (left < right)
            {
                int pivot = Partition(array, left, right, ascending);
                QuickSort(array, left, pivot - 1, ascending);
                QuickSort(array, pivot + 1, right, ascending);
            }
        }

        private int Partition(int[] array, int left, int right, bool ascending)
        {
            int pivot = array[right];
            int i = left - 1;

            _logAction?.Invoke($"Опорный элемент: {pivot} (индекс {right})");

            for (int j = left; j < right; j++)
            {
                ComparisonCount++;
                _logAction?.Invoke($"Сравнение [{j}]={array[j]} с опорным {pivot}");

                if (ascending ? array[j] < pivot : array[j] > pivot)
                {
                    i++;
                    if (i != j)
                    {
                        SwapCount++;
                        _logAction?.Invoke($"Перестановка [{i}]={array[i]} <-> [{j}]={array[j]}");

                        int temp = array[i];
                        array[i] = array[j];
                        array[j] = temp;

                        _logAction?.Invoke($"Массив после перестановки: {ArrayHelper.ArrayToString(array)}");
                    }
                }
            }

            if (i + 1 != right)
            {
                SwapCount++;
                _logAction?.Invoke($"Финальная перестановка [{i + 1}]={array[i + 1]} <-> [{right}]={array[right]}");

                int temp = array[i + 1];
                array[i + 1] = array[right];
                array[right] = temp;

                _logAction?.Invoke($"Массив после перестановки: {ArrayHelper.ArrayToString(array)}");
            }

            return i + 1;
        }
    }
}