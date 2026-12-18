namespace Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            labelIF = new Label();
            ifLabel = new Label();
            OutPutLabel = new Label();
            VIPbutton = new Button();
            OpenButton = new Button();
            HelpButton = new Button();
            ChartMain = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewMain = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)ChartMain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).BeginInit();
            SuspendLayout();
            // 
            // labelIF
            // 
            labelIF.AutoSize = true;
            labelIF.Font = new Font("Segoe UI", 10F);
            labelIF.Location = new Point(12, 9);
            labelIF.Name = "labelIF";
            labelIF.Size = new Size(63, 19);
            labelIF.TabIndex = 0;
            labelIF.Text = "Условие:";
            labelIF.Click += labelIF_Click;
            // 
            // ifLabel
            // 
            ifLabel.Font = new Font("Segoe UI", 9F);
            ifLabel.Location = new Point(12, 28);
            ifLabel.Name = "ifLabel";
            ifLabel.Size = new Size(406, 77);
            ifLabel.TabIndex = 1;
            ifLabel.Text = resources.GetString("ifLabel.Text");
            ifLabel.Click += ifLabel_Click;
            // 
            // OutPutLabel
            // 
            OutPutLabel.AutoSize = true;
            OutPutLabel.Location = new Point(12, 120);
            OutPutLabel.Name = "OutPutLabel";
            OutPutLabel.Size = new Size(88, 15);
            OutPutLabel.TabIndex = 2;
            OutPutLabel.Text = "Вывод данных:";
            OutPutLabel.Click += OutPutLabel_Click;
            // 
            // VIPbutton
            // 
            VIPbutton.BackColor = Color.DarkSeaGreen;
            VIPbutton.Location = new Point(413, 28);
            VIPbutton.Name = "VIPbutton";
            VIPbutton.Size = new Size(108, 75);
            VIPbutton.TabIndex = 4;
            VIPbutton.Text = "ВЫПОЛНИТЬ";
            VIPbutton.UseVisualStyleBackColor = false;
            VIPbutton.Click += VIPbutton_Click;
            // 
            // OpenButton
            // 
            OpenButton.BackColor = Color.CornflowerBlue;
            OpenButton.Location = new Point(527, 28);
            OpenButton.Name = "OpenButton";
            OpenButton.Size = new Size(105, 75);
            OpenButton.TabIndex = 5;
            OpenButton.Text = "ОТКРЫТЬ ФАЙЛ";
            OpenButton.UseVisualStyleBackColor = false;
            OpenButton.Click += OpenButton_Click;
            // 
            // HelpButton
            // 
            HelpButton.BackColor = Color.Coral;
            HelpButton.Location = new Point(696, 28);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new Size(92, 77);
            HelpButton.TabIndex = 6;
            HelpButton.Text = "СПРАВКА";
            HelpButton.UseVisualStyleBackColor = false;
            HelpButton.Click += HelpButton_Click;
            // 
            // ChartMain
            // 
            chartArea2.Name = "ChartArea1";
            ChartMain.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            ChartMain.Legends.Add(legend2);
            ChartMain.Location = new Point(214, 120);
            ChartMain.Name = "ChartMain";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            ChartMain.Series.Add(series2);
            ChartMain.Size = new Size(574, 303);
            ChartMain.TabIndex = 7;
            ChartMain.Text = "chart1";
            ChartMain.Click += ChartMain_Click;
            // 
            // dataGridViewMain
            // 
            dataGridViewMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMain.Location = new Point(15, 145);
            dataGridViewMain.Name = "dataGridViewMain";
            dataGridViewMain.ScrollBars = ScrollBars.Vertical;
            dataGridViewMain.Size = new Size(176, 278);
            dataGridViewMain.TabIndex = 8;
            dataGridViewMain.CellContentClick += dataGridViewMain_CellContentClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewMain);
            Controls.Add(ChartMain);
            Controls.Add(HelpButton);
            Controls.Add(OpenButton);
            Controls.Add(VIPbutton);
            Controls.Add(OutPutLabel);
            Controls.Add(ifLabel);
            Controls.Add(labelIF);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 8 | Рахимзянов Д. И.";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ChartMain).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMain).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelIF;
        private Label ifLabel;
        private Label OutPutLabel;
        private Button VIPbutton;
        private Button OpenButton;
        private Button HelpButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart ChartMain;
        private DataGridView dataGridViewMain;
    }
}
