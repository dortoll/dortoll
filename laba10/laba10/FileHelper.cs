using System.IO;

namespace laba10.Sorting
{
    public static class FileHelper
    {
        public static void SaveToFile(int[] array, string path)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array), "Массив не может быть null");

            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Неверный путь к файлу", nameof(path));

            try
            {
                File.WriteAllText(path, ArrayHelper.ArrayToString(array));
            }
            catch (Exception ex)
            {
                throw new IOException("Ошибка сохранения файла", ex);
            }
        }
        public static string ArrayToString(int[] array)
        {
            if (array == null || array.Length == 0)
                return string.Empty;

            return string.Join(", ", array);
        }
        public static int[] LoadFromFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Неверный путь к файлу", nameof(path));

            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден", path);

            try
            {
                string content = File.ReadAllText(path);
                return ArrayHelper.StringToArray(content);
            }
            catch (Exception ex)
            {
                throw new IOException("Ошибка чтения файла", ex);
            }
        }
    }
}