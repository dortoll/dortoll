using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba10
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] sizes = { 10, 100, 1000, 10000, 100000 };
            var rand = new Random();
            dataGridView1.Rows.Clear();

            foreach (int size in sizes)
            {
                int[] original = Enumerable.Range(0, size)
                                           .Select(_ => rand.Next(0, 100000))
                                           .ToArray();

                int[] bubbleArray = (int[])original.Clone();
                int[] quickArray = (int[])original.Clone();
                SortMetrics bubble = Sorter.BubbleSort(bubbleArray);
                SortMetrics quick = Sorter.QuickSort(quickArray);

                dataGridView1.Rows.Add(
                    size,
                    bubble.Comparisons, bubble.Swaps, bubble.TimeMilliseconds,
                    quick.Comparisons, quick.Swaps, quick.TimeMilliseconds
                );
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
