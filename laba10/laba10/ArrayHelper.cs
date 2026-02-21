using System;
using System.Linq;

namespace laba10.Sorting
{
    public static class ArrayHelper
    {
        private static readonly Random random = new Random();

        public static int[] GenerateRandomArray(int size, int minValue = -1000, int maxValue = 1000)
        {
            if (size > 100000) throw new ArgumentException("Слишком большой размер массива");

            Random rnd = new Random();
            int[] array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = rnd.Next(minValue, maxValue);
            }
            return array;
        }

        public static string ArrayToString(int[] array)
        {
            if (array == null || array.Length == 0)
                return string.Empty;

            return string.Join(" ", array);
        }

        public static int[] StringToArray(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Входная строка пуста");

            string[] parts = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int[] array = new int[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                if (!int.TryParse(parts[i], out array[i]))
                    throw new FormatException($"Неверный формат числа: {parts[i]}");
            }

            return array;
        }
    }
}