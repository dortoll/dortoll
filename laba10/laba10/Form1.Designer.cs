namespace laba10
{
    partial class Form1
    {

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rbBubbleSort = new RadioButton();
            rbQuickSort = new RadioButton();
            lblComparisons = new Label();
            lblSwaps = new Label();
            lblTime = new Label();
            btnGenerate = new Button();
            btnLoadFromFile = new Button();
            btnSaveToFile = new Button();
            btnSort = new Button();
            btnCompare = new Button();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            splitContainer1 = new SplitContainer();
            txtArray = new TextBox();
            listBoxSteps = new ListBox();
            trackBarSize = new TrackBar();
            lblTrackBarValue = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarSize).BeginInit();
            SuspendLayout();
            // 
            // rbBubbleSort
            // 
            rbBubbleSort.AutoSize = true;
            rbBubbleSort.CheckAlign = ContentAlignment.TopLeft;
            rbBubbleSort.Checked = true;
            rbBubbleSort.Location = new Point(690, 259);
            rbBubbleSort.Name = "rbBubbleSort";
            rbBubbleSort.Size = new Size(144, 19);
            rbBubbleSort.TabIndex = 3;
            rbBubbleSort.TabStop = true;
            rbBubbleSort.Text = "сортировка обменом";
            rbBubbleSort.UseVisualStyleBackColor = true;
            // 
            // rbQuickSort
            // 
            rbQuickSort.AutoSize = true;
            rbQuickSort.Location = new Point(690, 295);
            rbQuickSort.Name = "rbQuickSort";
            rbQuickSort.Size = new Size(138, 19);
            rbQuickSort.TabIndex = 4;
            rbQuickSort.Text = "быстрая сортировка";
            rbQuickSort.UseVisualStyleBackColor = true;
            // 
            // lblComparisons
            // 
            lblComparisons.AutoSize = true;
            lblComparisons.Location = new Point(796, 360);
            lblComparisons.Name = "lblComparisons";
            lblComparisons.Size = new Size(13, 15);
            lblComparisons.TabIndex = 5;
            lblComparisons.Text = "0";
            // 
            // lblSwaps
            // 
            lblSwaps.AutoSize = true;
            lblSwaps.Location = new Point(796, 395);
            lblSwaps.Name = "lblSwaps";
            lblSwaps.Size = new Size(16, 15);
            lblSwaps.TabIndex = 6;
            lblSwaps.Text = " 0";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(799, 433);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(13, 15);
            lblTime.TabIndex = 7;
            lblTime.Text = "0";
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(681, 42);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(136, 23);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Сгенерировать";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click_1;
            // 
            // btnLoadFromFile
            // 
            btnLoadFromFile.Location = new Point(681, 83);
            btnLoadFromFile.Name = "btnLoadFromFile";
            btnLoadFromFile.Size = new Size(136, 23);
            btnLoadFromFile.TabIndex = 9;
            btnLoadFromFile.Text = "Загрузить из файла";
            btnLoadFromFile.UseVisualStyleBackColor = true;
            btnLoadFromFile.Click += btnLoadFromFile_Click;
            // 
            // btnSaveToFile
            // 
            btnSaveToFile.Location = new Point(681, 121);
            btnSaveToFile.Name = "btnSaveToFile";
            btnSaveToFile.Size = new Size(136, 23);
            btnSaveToFile.TabIndex = 10;
            btnSaveToFile.Text = "Сохранить в файл";
            btnSaveToFile.UseVisualStyleBackColor = true;
            btnSaveToFile.Click += btnSaveToFile_Click;
            // 
            // btnSort
            // 
            btnSort.Location = new Point(681, 150);
            btnSort.Name = "btnSort";
            btnSort.Size = new Size(136, 23);
            btnSort.TabIndex = 11;
            btnSort.Text = "Сортировать";
            btnSort.UseVisualStyleBackColor = true;
            btnSort.Click += btnSort_Click_1;
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(681, 188);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(136, 23);
            btnCompare.TabIndex = 12;
            btnCompare.Text = "Сравнить методы";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click_1;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog";
            openFileDialog.FileOk += openFileDialog1_FileOk;
            // 
            // saveFileDialog
            // 
            saveFileDialog.FileName = "saveFileDialog";
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(46, 141);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(txtArray);
            splitContainer1.Panel1MinSize = 100;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(listBoxSteps);
            splitContainer1.Size = new Size(497, 401);
            splitContainer1.SplitterDistance = 197;
            splitContainer1.TabIndex = 13;
            // 
            // txtArray
            // 
            txtArray.Location = new Point(8, 32);
            txtArray.Multiline = true;
            txtArray.Name = "txtArray";
            txtArray.Size = new Size(429, 127);
            txtArray.TabIndex = 1;
            // 
            // listBoxSteps
            // 
            listBoxSteps.FormattingEnabled = true;
            listBoxSteps.ItemHeight = 15;
            listBoxSteps.Location = new Point(17, 20);
            listBoxSteps.Name = "listBoxSteps";
            listBoxSteps.Size = new Size(403, 154);
            listBoxSteps.TabIndex = 3;
            listBoxSteps.SelectedIndexChanged += listBoxSteps_SelectedIndexChanged;
            // 
            // trackBarSize
            // 
            trackBarSize.Location = new Point(216, 61);
            trackBarSize.Name = "trackBarSize";
            trackBarSize.Size = new Size(104, 45);
            trackBarSize.TabIndex = 19;
            // 
            // lblTrackBarValue
            // 
            lblTrackBarValue.AutoSize = true;
            lblTrackBarValue.Location = new Point(131, 76);
            lblTrackBarValue.Name = "lblTrackBarValue";
            lblTrackBarValue.Size = new Size(38, 15);
            lblTrackBarValue.TabIndex = 22;
            lblTrackBarValue.Text = "label4";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(680, 433);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 23;
            label4.Text = "Время: ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(681, 397);
            label5.Name = "label5";
            label5.Size = new Size(93, 15);
            label5.TabIndex = 24;
            label5.Text = "Перемещения: ";
            // 
            // button1
            // 
            button1.Location = new Point(682, 523);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 25;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(681, 360);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 26;
            label1.Text = "Операций:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(146, 33);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 27;
            label2.Text = "Размер массива:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 644);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblTrackBarValue);
            Controls.Add(trackBarSize);
            Controls.Add(splitContainer1);
            Controls.Add(btnCompare);
            Controls.Add(btnSort);
            Controls.Add(btnSaveToFile);
            Controls.Add(btnLoadFromFile);
            Controls.Add(btnGenerate);
            Controls.Add(lblTime);
            Controls.Add(lblSwaps);
            Controls.Add(lblComparisons);
            Controls.Add(rbQuickSort);
            Controls.Add(rbBubbleSort);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trackBarSize).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private RadioButton rbBubbleSort;
        private RadioButton rbQuickSort;
        private Label lblComparisons;
        private Label lblSwaps;
        private Label lblTime;
        private Button btnGenerate;
        private Button btnLoadFromFile;
        private Button btnSaveToFile;
        private Button btnSort;
        private Button btnCompare;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private SplitContainer splitContainer1;
        private TextBox txtArray;
        private ListBox listBoxSteps;
        private TrackBar trackBarSize;
        private Label lblTrackBarValue;
        private Label label4;
        private Label label5;
        private Button button1;
        private Label label1;
        private Label label2;
    }
}
