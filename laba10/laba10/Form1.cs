using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using laba10.Sorting;

namespace laba10
{
    public partial class Form1 : Form
    {
        private StringBuilder logBuilder = new StringBuilder();

        private int[] currentArray;
        private readonly BubbleSortStrategy bubbleSort = new BubbleSortStrategy();
        private readonly QuickSortStrategy quickSort = new QuickSortStrategy();


        public Form1()
        {
            InitializeComponent();



            // Настройка TrackBar
            trackBarSize.Minimum = 10;
            trackBarSize.Maximum = 100;
            trackBarSize.Value = 10;
            trackBarSize.TickFrequency = 100;
            lblTrackBarValue.Text = trackBarSize.Value.ToString();

            // Привязка событий
            trackBarSize.Scroll += (s, e) => lblTrackBarValue.Text = trackBarSize.Value.ToString();


        }
        private void LogStep(string message)
        {
            listBoxSteps.Items.Add(message);
            logBuilder.AppendLine(message);
        }
        private void UpdateButtonStates()
        {
            bool isSortSelected = rbBubbleSort.Checked || rbQuickSort.Checked;

            // Пример: блокируем остальные кнопки, если сортировка не выбрана
            btnGenerate.Enabled = isSortSelected;

            // Добавь другие кнопки по аналогии
        }
        private void rbBubbleSort_CheckedChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void rbQuickSort_CheckedChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateButtonStates();
            btnSaveToFile.Enabled = false;
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }






        private void btnGenerate_Click_1(object sender, EventArgs e)
        {
            try
            {
                int size = trackBarSize.Value; // Размер берём из TrackBar
                currentArray = ArrayHelper.GenerateRandomArray(size, -1000, 1000); // Любые числа от -1000 до 1000
                txtArray.Text = ArrayHelper.ArrayToString(currentArray);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Включаем кнопку "Сохранить"
            btnSaveToFile.Enabled = true;
        }

        private void btnLoadFromFile_Click(object sender, EventArgs e)
        {

            try
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    currentArray = FileHelper.LoadFromFile(openFileDialog.FileName);
                    txtArray.Text = ArrayHelper.ArrayToString(currentArray);
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Файл не найден", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат данных в файле", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                FileHelper.SaveToFile(currentArray, saveFileDialog.FileName);
            }
        }

        private void btnSort_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (currentArray == null || currentArray.Length == 0)
                {
                    MessageBox.Show("Массив не загружен или пуст", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                listBoxSteps.Items.Clear();
                logBuilder.Clear(); // Очищаем лог перед новой сортировкой

                var strategy = rbBubbleSort.Checked ? (SortStrategy)bubbleSort : quickSort;
                strategy.SetLogAction(LogStep); // Передаем метод для логирования

                LogStep("Начало сортировки...");
                Application.DoEvents();

                currentArray = strategy.Sort(currentArray);

                LogStep($"Отсортировано ({strategy.Name}):");
                LogStep(ArrayHelper.ArrayToString(currentArray));

                lblComparisons.Text = strategy.ComparisonCount.ToString();
                lblSwaps.Text = strategy.SwapCount.ToString();
                lblTime.Text = strategy.ExecutionTime.ToString(@"mm\:ss\.fff");

                // Запись лога в файл
                File.WriteAllText("sort_log.txt", logBuilder.ToString());
                LogStep("Лог сохранён в sort_log.txt");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сортировки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCompare_Click_1(object sender, EventArgs e)
        {
            if (currentArray == null) return;

            int[] arrCopy = (int[])currentArray.Clone();
            var bubbleResult = bubbleSort.Sort(arrCopy);

            arrCopy = (int[])currentArray.Clone();
            var quickResult = quickSort.Sort(arrCopy);

            MessageBox.Show($"Метод обмена: {bubbleSort.ComparisonCount} сравнений, {bubbleSort.SwapCount} перестановок\n" +
                          $"Быстрая сортировка: {quickSort.ComparisonCount} сравнений, {quickSort.SwapCount} перестановок",
                          "Результаты сравнения");
        }



        private void button1_Click(object sender, EventArgs e)
        {
            var compareForm = new Form2();
            compareForm.ShowDialog();
        }

        private void listBoxSteps_SelectedIndexChanged(object sender, EventArgs e)
        {
            Console.WriteLine("Результат (Метод выбора):");
            if (currentArray != null)
            {
                for (int i = 0; i < currentArray.Length; i++)
                {
                    Console.Write($"{currentArray[i],5}");
                    if ((i + 1) % 10 == 0) Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}
    

