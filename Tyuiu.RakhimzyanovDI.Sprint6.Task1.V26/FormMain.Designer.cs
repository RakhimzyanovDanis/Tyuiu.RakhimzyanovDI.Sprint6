namespace Tyuiu.RakhimzyanovDI.Sprint6.Task1.V26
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
            InputLabel_RDI = new Label();
            startValue_RDI = new Label();
            textBoxStart_RDI = new TextBox();
            buttonHelp_RDI = new Button();
            stopValue_RDI = new Label();
            textBoxStop_RDI = new TextBox();
            ButtonResult_RDI = new Button();
            OutputLabel_RDI = new Label();
            LabelIf_RDI = new Label();
            ResultLabel_RDI = new Label();
            textBoxResult = new TextBox();
            SuspendLayout();
            // 
            // IfLabel_RDI
            // 
            IfLabel_RDI.Font = new Font("Segoe UI", 14F);
            IfLabel_RDI.Location = new Point(52, 41);
            IfLabel_RDI.Name = "IfLabel_RDI";
            IfLabel_RDI.Size = new Size(100, 23);
            IfLabel_RDI.TabIndex = 0;
            IfLabel_RDI.Text = "Условие:";
            IfLabel_RDI.Click += IfLabel_RDI_Click;
            // 
            // InputLabel_RDI
            // 
            InputLabel_RDI.Font = new Font("Segoe UI", 14F);
            InputLabel_RDI.Location = new Point(30, 289);
            InputLabel_RDI.Name = "InputLabel_RDI";
            InputLabel_RDI.Size = new Size(127, 23);
            InputLabel_RDI.TabIndex = 2;
            InputLabel_RDI.Text = "Ввод данных";
            InputLabel_RDI.Click += InputLabel_RDI_Click;
            // 
            // startValue_RDI
            // 
            startValue_RDI.Font = new Font("Segoe UI", 10F);
            startValue_RDI.Location = new Point(30, 329);
            startValue_RDI.Name = "startValue_RDI";
            startValue_RDI.Size = new Size(127, 19);
            startValue_RDI.TabIndex = 3;
            startValue_RDI.Text = "Старт шага";
            startValue_RDI.Click += startValue_RDI_Click;
            // 
            // textBoxStart_RDI
            // 
            textBoxStart_RDI.Location = new Point(43, 363);
            textBoxStart_RDI.Name = "textBoxStart_RDI";
            textBoxStart_RDI.Size = new Size(109, 23);
            textBoxStart_RDI.TabIndex = 4;
            textBoxStart_RDI.TextChanged += textBoxStart_RDI_TextChanged;
            // 
            // buttonHelp_RDI
            // 
            buttonHelp_RDI.BackColor = SystemColors.Highlight;
            buttonHelp_RDI.Location = new Point(356, 343);
            buttonHelp_RDI.Name = "buttonHelp_RDI";
            buttonHelp_RDI.Size = new Size(96, 61);
            buttonHelp_RDI.TabIndex = 5;
            buttonHelp_RDI.Text = "СПРАВКА";
            buttonHelp_RDI.UseVisualStyleBackColor = false;
            buttonHelp_RDI.Click += buttonHelp_RDI_Click;
            // 
            // stopValue_RDI
            // 
            stopValue_RDI.AutoSize = true;
            stopValue_RDI.Font = new Font("Segoe UI", 10F);
            stopValue_RDI.Location = new Point(195, 329);
            stopValue_RDI.Name = "stopValue_RDI";
            stopValue_RDI.Size = new Size(82, 19);
            stopValue_RDI.TabIndex = 6;
            stopValue_RDI.Text = "Конец шага";
            stopValue_RDI.Click += stopValue_RDI_Click;
            // 
            // textBoxStop_RDI
            // 
            textBoxStop_RDI.Location = new Point(216, 363);
            textBoxStop_RDI.Name = "textBoxStop_RDI";
            textBoxStop_RDI.Size = new Size(109, 23);
            textBoxStop_RDI.TabIndex = 7;
            textBoxStop_RDI.TextChanged += textBoxStop_RDI_TextChanged;
            // 
            // ButtonResult_RDI
            // 
            ButtonResult_RDI.BackColor = Color.MediumSeaGreen;
            ButtonResult_RDI.Location = new Point(458, 343);
            ButtonResult_RDI.Name = "ButtonResult_RDI";
            ButtonResult_RDI.Size = new Size(91, 61);
            ButtonResult_RDI.TabIndex = 8;
            ButtonResult_RDI.Text = "ВЫПОЛНИТЬ";
            ButtonResult_RDI.UseVisualStyleBackColor = false;
            ButtonResult_RDI.Click += ButtonResult_RDI_Click;
            // 
            // OutputLabel_RDI
            // 
            OutputLabel_RDI.Font = new Font("Segoe UI", 14F);
            OutputLabel_RDI.Location = new Point(555, 41);
            OutputLabel_RDI.Name = "OutputLabel_RDI";
            OutputLabel_RDI.Size = new Size(136, 23);
            OutputLabel_RDI.TabIndex = 9;
            OutputLabel_RDI.Text = "Вывод данных";
            OutputLabel_RDI.Click += OutputLabel_RDI_Click;
            // 
            // LabelIf_RDI
            // 
            LabelIf_RDI.Location = new Point(53, 75);
            LabelIf_RDI.Name = "LabelIf_RDI";
            LabelIf_RDI.Size = new Size(332, 153);
            LabelIf_RDI.TabIndex = 10;
            LabelIf_RDI.Text = "Протабулировать функцию sin(x) на заданном диапозоне. Результат вывести в виде таблицы. ";
            // 
            // ResultLabel_RDI
            // 
            ResultLabel_RDI.Font = new Font("Segoe UI", 10F);
            ResultLabel_RDI.Location = new Point(555, 64);
            ResultLabel_RDI.Name = "ResultLabel_RDI";
            ResultLabel_RDI.Size = new Size(100, 23);
            ResultLabel_RDI.TabIndex = 12;
            ResultLabel_RDI.Text = "Результат:";
            ResultLabel_RDI.Click += ResultLabel_RDI_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(555, 90);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(219, 314);
            textBoxResult.TabIndex = 13;
            textBoxResult.TextChanged += textBoxResult_TextChanged;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxResult);
            Controls.Add(ResultLabel_RDI);
            Controls.Add(LabelIf_RDI);
            Controls.Add(OutputLabel_RDI);
            Controls.Add(ButtonResult_RDI);
            Controls.Add(textBoxStop_RDI);
            Controls.Add(stopValue_RDI);
            Controls.Add(buttonHelp_RDI);
            Controls.Add(textBoxStart_RDI);
            Controls.Add(startValue_RDI);
            Controls.Add(InputLabel_RDI);
            Controls.Add(IfLabel_RDI);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 26 | Рахимзянов Д. И.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IfLabel_RDI;
        private Label InputLabel_RDI;
        private Label startValue_RDI;
        private TextBox textBoxStart_RDI;
        private Button buttonHelp_RDI;
        private Label stopValue_RDI;
        private TextBox textBoxStop_RDI;
        private Button ButtonResult_RDI;
        private Label OutputLabel_RDI;
        private Label LabelIf_RDI;
        private Label ResultLabel_RDI;
        private TextBox textBoxResult;
    }
}
