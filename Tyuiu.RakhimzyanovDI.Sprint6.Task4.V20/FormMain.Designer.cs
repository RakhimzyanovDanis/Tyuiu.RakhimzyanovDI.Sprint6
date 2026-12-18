namespace Tyuiu.RakhimzyanovDI.Sprint6.Task4.V20
{
    partial class FormMain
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            labelif = new Label();
            iflab = new Label();
            VivodLabel = new Label();
            textBox1 = new TextBox();
            inputLabel = new Label();
            startBox = new TextBox();
            startLabel = new Label();
            stopLabel = new Label();
            stopBox = new TextBox();
            VipButton = new Button();
            SaveButton = new Button();
            SpravkaButton = new Button();
            SinusChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)SinusChart).BeginInit();
            SuspendLayout();
            // 
            // labelif
            // 
            labelif.Font = new Font("Segoe UI", 10F);
            labelif.Location = new Point(12, 9);
            labelif.Name = "labelif";
            labelif.Size = new Size(113, 22);
            labelif.TabIndex = 0;
            labelif.Text = "Условие:";
            labelif.Click += labelif_Click;
            // 
            // iflab
            // 
            iflab.Location = new Point(12, 31);
            iflab.Name = "iflab";
            iflab.Size = new Size(239, 83);
            iflab.TabIndex = 1;
            iflab.Text = "Протабулировать функцию sin(x) на заданном промежутке -5 до 5.\r\nРезультат вывести в TextBox, построить график функции и сохранить файл OutPutFileTask.txt по нажатию кнопки\r\n \r\n\r\n";
            iflab.Click += iflab_Click;
            // 
            // VivodLabel
            // 
            VivodLabel.AutoSize = true;
            VivodLabel.Font = new Font("Segoe UI", 10F);
            VivodLabel.Location = new Point(12, 114);
            VivodLabel.Name = "VivodLabel";
            VivodLabel.Size = new Size(53, 19);
            VivodLabel.TabIndex = 2;
            VivodLabel.Text = "Вывод:";
            VivodLabel.Click += VivodLabel_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(16, 142);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(210, 296);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // inputLabel
            // 
            inputLabel.Font = new Font("Segoe UI", 10F);
            inputLabel.Location = new Point(274, 9);
            inputLabel.Name = "inputLabel";
            inputLabel.Size = new Size(113, 22);
            inputLabel.TabIndex = 4;
            inputLabel.Text = "Ввод данных:";
            inputLabel.Click += inputLabel_Click;
            // 
            // startBox
            // 
            startBox.Location = new Point(303, 56);
            startBox.Name = "startBox";
            startBox.Size = new Size(100, 23);
            startBox.TabIndex = 6;
            startBox.TextChanged += startBox_TextChanged;
            // 
            // startLabel
            // 
            startLabel.Font = new Font("Segoe UI", 9F);
            startLabel.Location = new Point(303, 31);
            startLabel.Name = "startLabel";
            startLabel.Size = new Size(113, 22);
            startLabel.TabIndex = 7;
            startLabel.Text = "Старт Шага:";
            startLabel.Click += startLabel_Click;
            // 
            // stopLabel
            // 
            stopLabel.Font = new Font("Segoe UI", 9F);
            stopLabel.Location = new Point(422, 31);
            stopLabel.Name = "stopLabel";
            stopLabel.Size = new Size(113, 22);
            stopLabel.TabIndex = 8;
            stopLabel.Text = "Конец Шага:";
            stopLabel.Click += stopLabel_Click;
            // 
            // stopBox
            // 
            stopBox.Location = new Point(435, 56);
            stopBox.Name = "stopBox";
            stopBox.Size = new Size(100, 23);
            stopBox.TabIndex = 9;
            stopBox.TextChanged += stopBox_TextChanged;
            // 
            // VipButton
            // 
            VipButton.BackColor = Color.SpringGreen;
            VipButton.Location = new Point(576, 28);
            VipButton.Name = "VipButton";
            VipButton.Size = new Size(90, 51);
            VipButton.TabIndex = 10;
            VipButton.Text = "ВЫПОЛНИТЬ";
            VipButton.UseVisualStyleBackColor = false;
            VipButton.Click += VipButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.BackColor = Color.Cyan;
            SaveButton.Location = new Point(686, 28);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(98, 51);
            SaveButton.TabIndex = 11;
            SaveButton.Text = "СОХРАНИТЬ";
            SaveButton.UseVisualStyleBackColor = false;
            SaveButton.Click += SaveButton_Click;
            // 
            // SpravkaButton
            // 
            SpravkaButton.BackColor = Color.CornflowerBlue;
            SpravkaButton.Location = new Point(936, 28);
            SpravkaButton.Name = "SpravkaButton";
            SpravkaButton.Size = new Size(98, 51);
            SpravkaButton.TabIndex = 12;
            SpravkaButton.Text = "СПРАВКА";
            SpravkaButton.UseVisualStyleBackColor = false;
            SpravkaButton.Click += SpravkaButton_Click;
            // 
            // SinusChart
            // 
            chartArea1.Name = "ChartArea1";
            SinusChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            SinusChart.Legends.Add(legend1);
            SinusChart.Location = new Point(280, 85);
            SinusChart.Name = "SinusChart";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            SinusChart.Series.Add(series1);
            SinusChart.Size = new Size(687, 339);
            SinusChart.TabIndex = 13;
            SinusChart.Text = "chart1";
            title1.Name = "Title1";
            title1.Text = "График функции sin(x)";
            SinusChart.Titles.Add(title1);
            SinusChart.Click += SinusChart_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1046, 452);
            Controls.Add(SinusChart);
            Controls.Add(SpravkaButton);
            Controls.Add(SaveButton);
            Controls.Add(VipButton);
            Controls.Add(stopBox);
            Controls.Add(stopLabel);
            Controls.Add(startLabel);
            Controls.Add(startBox);
            Controls.Add(inputLabel);
            Controls.Add(textBox1);
            Controls.Add(VivodLabel);
            Controls.Add(iflab);
            Controls.Add(labelif);
            MinimumSize = new Size(1062, 489);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 20 | Рахимзянов Д. И.";
            ((System.ComponentModel.ISupportInitialize)SinusChart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ifLabel;
        private Label labelif;
        private Label iflab;
        private Label VivodLabel;
        private TextBox textBox1;
        private Label inputLabel;
        private TextBox startBox;
        private Label startLabel;
        private Label stopLabel;
        private TextBox stopBox;
        private Button VipButton;
        private Button SaveButton;
        private Button SpravkaButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart SinusChart;
    }
}
