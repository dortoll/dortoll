namespace laba10
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            button1 = new Button();
            Размер = new DataGridViewTextBoxColumn();
            Сравнения = new DataGridViewTextBoxColumn();
            Перестановки = new DataGridViewTextBoxColumn();
            Время = new DataGridViewTextBoxColumn();
            Сравнениябыстр = new DataGridViewTextBoxColumn();
            Перестановкибс = new DataGridViewTextBoxColumn();
            Времябс = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Размер, Сравнения, Перестановки, Время, Сравнениябыстр, Перестановкибс, Времябс });
            dataGridView1.Location = new Point(236, 57);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(814, 296);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(68, 72);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Размер
            // 
            Размер.HeaderText = "Размер(СО)";
            Размер.Name = "Размер";
            // 
            // Сравнения
            // 
            Сравнения.HeaderText = "Сравнения(СО)";
            Сравнения.Name = "Сравнения";
            // 
            // Перестановки
            // 
            Перестановки.HeaderText = "Перестановки(СО)";
            Перестановки.Name = "Перестановки";
            // 
            // Время
            // 
            Время.HeaderText = "Время (мс)(СО)";
            Время.Name = "Время";
            // 
            // Сравнениябыстр
            // 
            Сравнениябыстр.HeaderText = "Сравнения(БС)";
            Сравнениябыстр.Name = "Сравнениябыстр";
            // 
            // Перестановкибс
            // 
            Перестановкибс.HeaderText = "Перестановки(БС)";
            Перестановкибс.Name = "Перестановкибс";
            // 
            // Времябс
            // 
            Времябс.HeaderText = "Время(мс) (БС)";
            Времябс.Name = "Времябс";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 450);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private DataGridViewTextBoxColumn Размер;
        private DataGridViewTextBoxColumn Сравнения;
        private DataGridViewTextBoxColumn Перестановки;
        private DataGridViewTextBoxColumn Время;
        private DataGridViewTextBoxColumn Сравнениябыстр;
        private DataGridViewTextBoxColumn Перестановкибс;
        private DataGridViewTextBoxColumn Времябс;
    }
}