namespace Tyuiu.RakhimzyanovDI.Sprint6.Task0.V23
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
            IfLabel_RDI = new Label();
            InputLabel_RDI = new Label();
            LabelIf_RDI = new Label();
            InputA_RDI = new Label();
            OutputLabel_RDI = new Label();
            ResultLabel_RDI = new Label();
            textBoxVarX = new TextBox();
            textBoxResult = new TextBox();
            ButtonResult_RDI = new Button();
            buttonHelp_RDI = new Button();
            PictureBox_RDI = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PictureBox_RDI).BeginInit();
            SuspendLayout();
            // 
            // IfLabel_RDI
            // 
            IfLabel_RDI.Font = new Font("Segoe UI", 12F);
            IfLabel_RDI.ForeColor = Color.Black;
            IfLabel_RDI.Location = new Point(61, 39);
            IfLabel_RDI.Name = "IfLabel_RDI";
            IfLabel_RDI.Size = new Size(110, 21);
            IfLabel_RDI.TabIndex = 2;
            IfLabel_RDI.Text = "Условие:";
            IfLabel_RDI.Click += IfLabel_RDI_Click;
            // 
            // InputLabel_RDI
            // 
            InputLabel_RDI.Font = new Font("Segoe UI", 15F);
            InputLabel_RDI.ForeColor = Color.Black;
            InputLabel_RDI.Location = new Point(61, 273);
            InputLabel_RDI.Name = "InputLabel_RDI";
            InputLabel_RDI.Size = new Size(191, 25);
            InputLabel_RDI.TabIndex = 3;
            InputLabel_RDI.Text = "Ввод данных:";
            // 
            // LabelIf_RDI
            // 
            LabelIf_RDI.AutoSize = true;
            LabelIf_RDI.ForeColor = Color.Black;
            LabelIf_RDI.Location = new Point(61, 69);
            LabelIf_RDI.Name = "LabelIf_RDI";
            LabelIf_RDI.Size = new Size(208, 15);
            LabelIf_RDI.TabIndex = 5;
            LabelIf_RDI.Text = "Вычислить выражение по формуле.";
            // 
            // InputA_RDI
            // 
            InputA_RDI.Font = new Font("Segoe UI", 12F);
            InputA_RDI.ForeColor = Color.Black;
            InputA_RDI.Location = new Point(129, 319);
            InputA_RDI.Name = "InputA_RDI";
            InputA_RDI.Size = new Size(160, 23);
            InputA_RDI.TabIndex = 6;
            InputA_RDI.Text = "Введите значение X:";
            // 
            // OutputLabel_RDI
            // 
            OutputLabel_RDI.Font = new Font("Segoe UI", 15F);
            OutputLabel_RDI.ForeColor = Color.Black;
            OutputLabel_RDI.Location = new Point(441, 273);
            OutputLabel_RDI.Name = "OutputLabel_RDI";
            OutputLabel_RDI.Size = new Size(166, 25);
            OutputLabel_RDI.TabIndex = 7;
            OutputLabel_RDI.Text = "Вывод данных:";
            // 
            // ResultLabel_RDI
            // 
            ResultLabel_RDI.Font = new Font("Segoe UI", 12F);
            ResultLabel_RDI.ForeColor = Color.Black;
            ResultLabel_RDI.Location = new Point(507, 319);
            ResultLabel_RDI.Name = "ResultLabel_RDI";
            ResultLabel_RDI.Size = new Size(100, 23);
            ResultLabel_RDI.TabIndex = 8;
            ResultLabel_RDI.Text = "Результат:";
            // 
            // textBoxVarX
            // 
            textBoxVarX.Location = new Point(129, 353);
            textBoxVarX.Name = "textBoxVarX";
            textBoxVarX.Size = new Size(160, 23);
            textBoxVarX.TabIndex = 9;
            textBoxVarX.TextChanged += textBoxVarX_TextChanged;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(517, 353);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(163, 23);
            textBoxResult.TabIndex = 10;
            textBoxResult.Click += ResultLabel_RDI_Click;
            textBoxResult.TextChanged += textBoxResult_TextChanged_1;
            // 
            // ButtonResult_RDI
            // 
            ButtonResult_RDI.Font = new Font("Segoe UI", 14F);
            ButtonResult_RDI.ForeColor = Color.Black;
            ButtonResult_RDI.Location = new Point(633, 403);
            ButtonResult_RDI.Name = "ButtonResult_RDI";
            ButtonResult_RDI.Size = new Size(141, 35);
            ButtonResult_RDI.TabIndex = 13;
            ButtonResult_RDI.Text = "Выполнить";
            ButtonResult_RDI.Click += ButtonResult_RDI_Click;
            // 
            // buttonHelp_RDI
            // 
            buttonHelp_RDI.Font = new Font("Segoe UI", 15F);
            buttonHelp_RDI.ForeColor = Color.Black;
            buttonHelp_RDI.Location = new Point(572, 403);
            buttonHelp_RDI.Name = "buttonHelp_RDI";
            buttonHelp_RDI.Size = new Size(35, 35);
            buttonHelp_RDI.TabIndex = 0;
            buttonHelp_RDI.Text = "?";
            buttonHelp_RDI.Click += buttonHelp_Click;
            // 
            // PictureBox_RDI
            // 
            PictureBox_RDI.Image = (Image)resources.GetObject("PictureBox_RDI.Image");
            PictureBox_RDI.Location = new Point(507, 69);
            PictureBox_RDI.Name = "PictureBox_RDI";
            PictureBox_RDI.Size = new Size(127, 61);
            PictureBox_RDI.TabIndex = 14;
            PictureBox_RDI.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(800, 450);
            Controls.Add(PictureBox_RDI);
            Controls.Add(buttonHelp_RDI);
            Controls.Add(ButtonResult_RDI);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxVarX);
            Controls.Add(ResultLabel_RDI);
            Controls.Add(OutputLabel_RDI);
            Controls.Add(InputA_RDI);
            Controls.Add(LabelIf_RDI);
            Controls.Add(InputLabel_RDI);
            Controls.Add(IfLabel_RDI);
            ForeColor = SystemColors.ControlLight;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormMain";
            Text = "Спринт 6 | Таск 0 | Вариант 23 | Рахимзянов Д. И.";
            ((System.ComponentModel.ISupportInitialize)PictureBox_RDI).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label IfLabel_RDI;
        private Label InputLabel_RDI;
        private Label LabelIf_RDI;
        private Label InputA_RDI;
        private Label OutputLabel_RDI;
        private Label ResultLabel_RDI;
        private TextBox textBoxVarX;
        private TextBox textBoxResult;
        private Button ButtonResult_RDI;
        private Button buttonHelp_RDI;
        private PictureBox PictureBox_RDI;
    }
}
