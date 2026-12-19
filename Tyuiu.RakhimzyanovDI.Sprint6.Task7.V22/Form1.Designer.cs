namespace Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            IfLabel = new Label();
            LabelIf = new Label();
            groupBoxIN = new GroupBox();
            dataGridViewIn = new DataGridView();
            textBoxIN = new TextBox();
            groupBoxOUT = new GroupBox();
            dataGridViewOut = new DataGridView();
            textBoxOUT = new TextBox();
            buttonOPEN = new Button();
            buttonVIP = new Button();
            buttonSave = new Button();
            buttonHELP = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            toolTip1 = new ToolTip(components);
            groupBoxIN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            groupBoxOUT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // IfLabel
            // 
            IfLabel.AutoSize = true;
            IfLabel.Location = new Point(12, 90);
            IfLabel.Name = "IfLabel";
            IfLabel.Size = new Size(53, 15);
            IfLabel.TabIndex = 0;
            IfLabel.Text = "Условие";
            // 
            // LabelIf
            // 
            LabelIf.Location = new Point(15, 110);
            LabelIf.Name = "LabelIf";
            LabelIf.Size = new Size(760, 48);
            LabelIf.TabIndex = 1;
            LabelIf.Text = resources.GetString("LabelIf.Text");
            // 
            // groupBoxIN
            // 
            groupBoxIN.Controls.Add(dataGridViewIn);
            groupBoxIN.Controls.Add(textBoxIN);
            groupBoxIN.ImeMode = ImeMode.NoControl;
            groupBoxIN.Location = new Point(17, 162);
            groupBoxIN.Name = "groupBoxIN";
            groupBoxIN.Size = new Size(373, 276);
            groupBoxIN.TabIndex = 2;
            groupBoxIN.TabStop = false;
            groupBoxIN.Text = "Ввод";
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Location = new Point(29, 43);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.Size = new Size(338, 252);
            dataGridViewIn.TabIndex = 1;
            dataGridViewIn.CellContentClick += dataGridViewIn_CellContentClick;
            // 
            // textBoxIN
            // 
            textBoxIN.Location = new Point(11, 17);
            textBoxIN.Multiline = true;
            textBoxIN.Name = "textBoxIN";
            textBoxIN.ScrollBars = ScrollBars.Vertical;
            textBoxIN.Size = new Size(356, 253);
            textBoxIN.TabIndex = 0;
            textBoxIN.TextChanged += textBoxIN_TextChanged;
            // 
            // groupBoxOUT
            // 
            groupBoxOUT.Controls.Add(dataGridViewOut);
            groupBoxOUT.Controls.Add(textBoxOUT);
            groupBoxOUT.Location = new Point(413, 168);
            groupBoxOUT.Name = "groupBoxOUT";
            groupBoxOUT.Size = new Size(362, 270);
            groupBoxOUT.TabIndex = 3;
            groupBoxOUT.TabStop = false;
            groupBoxOUT.Text = "Вывод";
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(37, 37);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.Size = new Size(338, 252);
            dataGridViewOut.TabIndex = 2;
            dataGridViewOut.CellContentClick += dataGridViewOut_CellContentClick_1;
            // 
            // textBoxOUT
            // 
            textBoxOUT.Location = new Point(6, 17);
            textBoxOUT.Multiline = true;
            textBoxOUT.Name = "textBoxOUT";
            textBoxOUT.ScrollBars = ScrollBars.Vertical;
            textBoxOUT.Size = new Size(356, 253);
            textBoxOUT.TabIndex = 1;
            textBoxOUT.TextChanged += textBoxOUT_TextChanged;
            // 
            // buttonOPEN
            // 
            buttonOPEN.Location = new Point(25, 11);
            buttonOPEN.Name = "buttonOPEN";
            buttonOPEN.Size = new Size(103, 76);
            buttonOPEN.TabIndex = 4;
            buttonOPEN.Text = "Открыть файл";
            buttonOPEN.UseVisualStyleBackColor = true;
            buttonOPEN.Click += buttonOPEN_Click;
            // 
            // buttonVIP
            // 
            buttonVIP.Location = new Point(150, 11);
            buttonVIP.Name = "buttonVIP";
            buttonVIP.Size = new Size(99, 76);
            buttonVIP.TabIndex = 5;
            buttonVIP.Text = "Выполнить";
            buttonVIP.UseVisualStyleBackColor = true;
            buttonVIP.Click += buttonVIP_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(268, 12);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(99, 76);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonHELP
            // 
            buttonHELP.Location = new Point(665, 12);
            buttonHELP.Name = "buttonHELP";
            buttonHELP.Size = new Size(110, 75);
            buttonHELP.TabIndex = 7;
            buttonHELP.Text = "СПРАВКА";
            buttonHELP.UseVisualStyleBackColor = true;
            buttonHELP.Click += buttonHELP_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.FileOk += saveFileDialog1_FileOk;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHELP);
            Controls.Add(buttonSave);
            Controls.Add(buttonVIP);
            Controls.Add(buttonOPEN);
            Controls.Add(groupBoxOUT);
            Controls.Add(groupBoxIN);
            Controls.Add(LabelIf);
            Controls.Add(IfLabel);
            Name = "Form1";
            Text = "Спринт 6 | Таск 7 | Вариант 22 | Рахимзянов Д. И.";
            groupBoxIN.ResumeLayout(false);
            groupBoxIN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            groupBoxOUT.ResumeLayout(false);
            groupBoxOUT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IfLabel;
        private Label LabelIf;
        private GroupBox groupBoxIN;
        private TextBox textBoxIN;
        private GroupBox groupBoxOUT;
        private TextBox textBoxOUT;
        private Button buttonOPEN;
        private Button buttonVIP;
        private Button buttonSave;
        private Button buttonHELP;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolTip toolTip1;
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;
    }
}
