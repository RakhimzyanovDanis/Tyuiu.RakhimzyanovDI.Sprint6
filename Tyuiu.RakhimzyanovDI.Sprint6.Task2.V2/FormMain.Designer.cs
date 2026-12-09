namespace Tyuiu.RakhimzyanovDI.Sprint6.Task2.V2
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
            IfLabel_RDI = new Label();
            LabelIf_RDI = new Label();
            InputLabel_RDI = new Label();
            startValue_RDI = new Label();
            stopValue_RDI = new Label();
            OutputLabel_RDI = new Label();
            ResultLabel_RDI = new Label();
            textBoxStart_RDI = new TextBox();
            textBoxStop_RDI = new TextBox();
            buttonHelp_RDI = new Button();
            ButtonResult_RDI = new Button();
            dataGridView_RDI = new DataGridView();
            X = new DataGridViewTextBoxColumn();
            f_x = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView_RDI).BeginInit();
            SuspendLayout();
            // 
            // IfLabel_RDI
            // 
            IfLabel_RDI.Font = new Font("Segoe UI", 11F);
            IfLabel_RDI.Location = new Point(48, 40);
            IfLabel_RDI.Name = "IfLabel_RDI";
            IfLabel_RDI.Size = new Size(114, 23);
            IfLabel_RDI.TabIndex = 0;
            IfLabel_RDI.Text = "Условие:";
            // 
            // LabelIf_RDI
            // 
            LabelIf_RDI.Font = new Font("Segoe UI", 10F);
            LabelIf_RDI.Location = new Point(48, 73);
            LabelIf_RDI.Name = "LabelIf_RDI";
            LabelIf_RDI.Size = new Size(297, 105);
            LabelIf_RDI.TabIndex = 1;
            LabelIf_RDI.Text = "Протабулировать функцию sin(x) на заданном диапозоне. Результат вывести в DataGridView и построить график функций. ";
            LabelIf_RDI.Click += LabelIf_RDI_Click;
            // 
            // InputLabel_RDI
            // 
            InputLabel_RDI.Font = new Font("Segoe UI", 13F);
            InputLabel_RDI.Location = new Point(48, 295);
            InputLabel_RDI.Name = "InputLabel_RDI";
            InputLabel_RDI.Size = new Size(124, 23);
            InputLabel_RDI.TabIndex = 2;
            InputLabel_RDI.Text = "Ввод данных";
            InputLabel_RDI.Click += InputLabel_RDI_Click;
            // 
            // startValue_RDI
            // 
            startValue_RDI.AutoSize = true;
            startValue_RDI.Font = new Font("Segoe UI", 10F);
            startValue_RDI.Location = new Point(48, 329);
            startValue_RDI.Name = "startValue_RDI";
            startValue_RDI.Size = new Size(82, 19);
            startValue_RDI.TabIndex = 3;
            startValue_RDI.Text = "Старт шага:";
            startValue_RDI.Click += startValue_RDI_Click;
            // 
            // stopValue_RDI
            // 
            stopValue_RDI.Font = new Font("Segoe UI", 10F);
            stopValue_RDI.Location = new Point(217, 329);
            stopValue_RDI.Name = "stopValue_RDI";
            stopValue_RDI.Size = new Size(100, 27);
            stopValue_RDI.TabIndex = 4;
            stopValue_RDI.Text = "Конец шага:";
            stopValue_RDI.Click += stopValue_RDI_Click;
            // 
            // OutputLabel_RDI
            // 
            OutputLabel_RDI.AutoSize = true;
            OutputLabel_RDI.Font = new Font("Segoe UI", 12F);
            OutputLabel_RDI.Location = new Point(541, 42);
            OutputLabel_RDI.Name = "OutputLabel_RDI";
            OutputLabel_RDI.Size = new Size(113, 21);
            OutputLabel_RDI.TabIndex = 5;
            OutputLabel_RDI.Text = "Вывод данных";
            OutputLabel_RDI.Click += OutputLabel_RDI_Click;
            // 
            // ResultLabel_RDI
            // 
            ResultLabel_RDI.AutoSize = true;
            ResultLabel_RDI.Font = new Font("Segoe UI", 10F);
            ResultLabel_RDI.Location = new Point(541, 63);
            ResultLabel_RDI.Name = "ResultLabel_RDI";
            ResultLabel_RDI.Size = new Size(73, 19);
            ResultLabel_RDI.TabIndex = 6;
            ResultLabel_RDI.Text = "Результат:";
            ResultLabel_RDI.Click += ResultLabel_RDI_Click;
            // 
            // textBoxStart_RDI
            // 
            textBoxStart_RDI.Location = new Point(48, 363);
            textBoxStart_RDI.Name = "textBoxStart_RDI";
            textBoxStart_RDI.Size = new Size(100, 23);
            textBoxStart_RDI.TabIndex = 7;
            textBoxStart_RDI.TextChanged += textBoxStart_RDI_TextChanged;
            // 
            // textBoxStop_RDI
            // 
            textBoxStop_RDI.Location = new Point(217, 363);
            textBoxStop_RDI.Name = "textBoxStop_RDI";
            textBoxStop_RDI.Size = new Size(100, 23);
            textBoxStop_RDI.TabIndex = 8;
            textBoxStop_RDI.TextChanged += textBoxStop_RDI_TextChanged;
            // 
            // buttonHelp_RDI
            // 
            buttonHelp_RDI.BackColor = SystemColors.MenuHighlight;
            buttonHelp_RDI.Location = new Point(346, 344);
            buttonHelp_RDI.Name = "buttonHelp_RDI";
            buttonHelp_RDI.Size = new Size(76, 59);
            buttonHelp_RDI.TabIndex = 9;
            buttonHelp_RDI.Text = "СПРАВКА";
            buttonHelp_RDI.UseVisualStyleBackColor = false;
            buttonHelp_RDI.Click += buttonHelp_RDI_Click;
            // 
            // ButtonResult_RDI
            // 
            ButtonResult_RDI.BackColor = Color.LimeGreen;
            ButtonResult_RDI.Location = new Point(428, 344);
            ButtonResult_RDI.Name = "ButtonResult_RDI";
            ButtonResult_RDI.Size = new Size(104, 59);
            ButtonResult_RDI.TabIndex = 10;
            ButtonResult_RDI.Text = "ВЫПОЛНИТЬ";
            ButtonResult_RDI.UseVisualStyleBackColor = false;
            ButtonResult_RDI.Click += ButtonResult_RDI_Click;
            // 
            // dataGridView_RDI
            // 
            dataGridView_RDI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_RDI.Columns.AddRange(new DataGridViewColumn[] { X, f_x });
            dataGridView_RDI.Location = new Point(541, 85);
            dataGridView_RDI.Name = "dataGridView_RDI";
            dataGridView_RDI.RowHeadersVisible = false;
            dataGridView_RDI.Size = new Size(113, 318);
            dataGridView_RDI.TabIndex = 11;
            dataGridView_RDI.CellContentClick += dataGridView_RDI_CellContentClick;
            // 
            // X
            // 
            X.HeaderText = "X ";
            X.Name = "X";
            X.Width = 50;
            // 
            // f_x
            // 
            f_x.HeaderText = "F(x)";
            f_x.Name = "f_x";
            f_x.Width = 50;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 450);
            Controls.Add(dataGridView_RDI);
            Controls.Add(ButtonResult_RDI);
            Controls.Add(buttonHelp_RDI);
            Controls.Add(textBoxStop_RDI);
            Controls.Add(textBoxStart_RDI);
            Controls.Add(ResultLabel_RDI);
            Controls.Add(OutputLabel_RDI);
            Controls.Add(stopValue_RDI);
            Controls.Add(startValue_RDI);
            Controls.Add(InputLabel_RDI);
            Controls.Add(LabelIf_RDI);
            Controls.Add(IfLabel_RDI);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 2 | Рахимзянов Д. И.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView_RDI).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IfLabel_RDI;
        private Label LabelIf_RDI;
        private Label InputLabel_RDI;
        private Label startValue_RDI;
        private Label stopValue_RDI;
        private Label OutputLabel_RDI;
        private Label ResultLabel_RDI;
        private TextBox textBoxStart_RDI;
        private TextBox textBoxStop_RDI;
        private Button buttonHelp_RDI;
        private Button ButtonResult_RDI;
        private DataGridView dataGridView_RDI;
        private DataGridViewTextBoxColumn X;
        private DataGridViewTextBoxColumn f_x;
    }
}
