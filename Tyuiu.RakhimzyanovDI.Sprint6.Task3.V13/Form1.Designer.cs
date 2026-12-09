namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13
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
            IfLabel_RDI = new Label();
            InputLabel_RDI = new Label();
            ResultLabel_RDI = new Label();
            LabelIf_RDI = new Label();
            buttonHelp_RDI = new Button();
            ButtonResult_RDI = new Button();
            dataGridViewMatrix = new DataGridView();
            dataGridViewResult = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();
            // 
            // IfLabel_RDI
            // 
            IfLabel_RDI.Font = new Font("Segoe UI", 11F);
            IfLabel_RDI.Location = new Point(12, 37);
            IfLabel_RDI.Name = "IfLabel_RDI";
            IfLabel_RDI.Size = new Size(114, 23);
            IfLabel_RDI.TabIndex = 1;
            IfLabel_RDI.Text = "Условие:";
            IfLabel_RDI.Click += IfLabel_RDI_Click;
            // 
            // InputLabel_RDI
            // 
            InputLabel_RDI.Font = new Font("Segoe UI", 13F);
            InputLabel_RDI.Location = new Point(574, 37);
            InputLabel_RDI.Name = "InputLabel_RDI";
            InputLabel_RDI.Size = new Size(124, 23);
            InputLabel_RDI.TabIndex = 3;
            InputLabel_RDI.Text = "Ввод данных";
            InputLabel_RDI.Click += InputLabel_RDI_Click;
            // 
            // ResultLabel_RDI
            // 
            ResultLabel_RDI.AutoSize = true;
            ResultLabel_RDI.Font = new Font("Segoe UI", 10F);
            ResultLabel_RDI.Location = new Point(574, 60);
            ResultLabel_RDI.Name = "ResultLabel_RDI";
            ResultLabel_RDI.Size = new Size(73, 19);
            ResultLabel_RDI.TabIndex = 7;
            ResultLabel_RDI.Text = "Результат:";
            ResultLabel_RDI.Click += ResultLabel_RDI_Click;
            // 
            // LabelIf_RDI
            // 
            LabelIf_RDI.Font = new Font("Segoe UI", 10F);
            LabelIf_RDI.Location = new Point(12, 62);
            LabelIf_RDI.Name = "LabelIf_RDI";
            LabelIf_RDI.Size = new Size(259, 183);
            LabelIf_RDI.TabIndex = 8;
            LabelIf_RDI.Text = "Дана матрица 5 на 5\r\n -7  34  -2  25   5\r\n -16 -12  30  -3  17\r\n   3 -15  12   5  -5\r\n  17  22  -3  32 -11\r\n   9  28   1  -9  -2\r\nВыполнить сортировку по возрастанию во втором столбце.";
            LabelIf_RDI.Click += LabelIf_RDI_Click;
            // 
            // buttonHelp_RDI
            // 
            buttonHelp_RDI.Font = new Font("Segoe UI", 15F);
            buttonHelp_RDI.ForeColor = Color.Black;
            buttonHelp_RDI.Location = new Point(557, 403);
            buttonHelp_RDI.Name = "buttonHelp_RDI";
            buttonHelp_RDI.Size = new Size(35, 35);
            buttonHelp_RDI.TabIndex = 9;
            buttonHelp_RDI.Text = "?";
            buttonHelp_RDI.Click += buttonHelp_RDI_Click;
            // 
            // ButtonResult_RDI
            // 
            ButtonResult_RDI.Font = new Font("Segoe UI", 14F);
            ButtonResult_RDI.ForeColor = Color.Black;
            ButtonResult_RDI.Location = new Point(614, 403);
            ButtonResult_RDI.Name = "ButtonResult_RDI";
            ButtonResult_RDI.Size = new Size(141, 35);
            ButtonResult_RDI.TabIndex = 14;
            ButtonResult_RDI.Text = "Выполнить";
            ButtonResult_RDI.Click += ButtonResult_RDI_Click;
            // 
            // dataGridViewMatrix
            // 
            dataGridViewMatrix.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix.Location = new Point(252, 96);
            dataGridViewMatrix.Name = "dataGridViewMatrix";
            dataGridViewMatrix.Size = new Size(156, 185);
            dataGridViewMatrix.TabIndex = 16;
            dataGridViewMatrix.CellContentClick += dataGridViewMatrix_CellContentClick;
            dataGridViewMatrix.Click += Form1_Load;
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(574, 96);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.Size = new Size(156, 185);
            dataGridViewResult.TabIndex = 17;
            dataGridViewResult.CellContentClick += dataGridViewResult_CellContentClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewResult);
            Controls.Add(dataGridViewMatrix);
            Controls.Add(ButtonResult_RDI);
            Controls.Add(buttonHelp_RDI);
            Controls.Add(LabelIf_RDI);
            Controls.Add(ResultLabel_RDI);
            Controls.Add(InputLabel_RDI);
            Controls.Add(IfLabel_RDI);
            Name = "Form1";
            Text = "Спринт 6 | Таск 3 | Вариант 13 | Рахимзянов Д. И.";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IfLabel_RDI;
        private Label InputLabel_RDI;
        private Label ResultLabel_RDI;
        private Label LabelIf_RDI;
        private Button buttonHelp_RDI;
        private Button ButtonResult_RDI;
        private DataGridView dataGridViewMatrix;
        private DataGridView dataGridViewResult;
    }
}
