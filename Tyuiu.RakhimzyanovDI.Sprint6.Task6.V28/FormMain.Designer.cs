namespace Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            IFLabel = new Label();
            LabelIF = new Label();
            OpenButton = new Button();
            VIPbutton = new Button();
            HelpButton = new Button();
            openFileDialogTask = new OpenFileDialog();
            toolTip1 = new ToolTip(components);
            groupBoxIn = new GroupBox();
            groupBoxOut = new GroupBox();
            textBoxIn = new TextBox();
            textBoxOut = new TextBox();
            groupBoxIn.SuspendLayout();
            groupBoxOut.SuspendLayout();
            SuspendLayout();
            // 
            // IFLabel
            // 
            IFLabel.AutoSize = true;
            IFLabel.Font = new Font("Segoe UI", 10F);
            IFLabel.Location = new Point(9, 98);
            IFLabel.Name = "IFLabel";
            IFLabel.Size = new Size(63, 19);
            IFLabel.TabIndex = 0;
            IFLabel.Text = "Условие:";
            IFLabel.Click += IFLabel_Click;
            // 
            // LabelIF
            // 
            LabelIF.Location = new Point(9, 117);
            LabelIF.Name = "LabelIF";
            LabelIF.Size = new Size(779, 50);
            LabelIF.TabIndex = 1;
            LabelIF.Text = resources.GetString("LabelIF.Text");
            LabelIF.Click += LabelIF_Click;
            // 
            // OpenButton
            // 
            OpenButton.BackColor = Color.CornflowerBlue;
            OpenButton.Location = new Point(13, 7);
            OpenButton.Name = "OpenButton";
            OpenButton.Size = new Size(108, 75);
            OpenButton.TabIndex = 6;
            OpenButton.Text = "Открыть файл";
            toolTip1.SetToolTip(OpenButton, "Открыть файл");
            OpenButton.UseVisualStyleBackColor = false;
            OpenButton.Click += OpenButton_Click;
            // 
            // VIPbutton
            // 
            VIPbutton.BackColor = Color.Coral;
            VIPbutton.Location = new Point(143, 9);
            VIPbutton.Name = "VIPbutton";
            VIPbutton.Size = new Size(122, 73);
            VIPbutton.TabIndex = 7;
            VIPbutton.Text = "Выполнить";
            VIPbutton.UseVisualStyleBackColor = false;
            VIPbutton.Click += VIPbutton_Click;
            // 
            // HelpButton
            // 
            HelpButton.BackColor = Color.Cyan;
            HelpButton.Location = new Point(673, 3);
            HelpButton.Name = "HelpButton";
            HelpButton.Size = new Size(115, 94);
            HelpButton.TabIndex = 8;
            HelpButton.Text = "СПРАВКА";
            HelpButton.UseVisualStyleBackColor = false;
            HelpButton.Click += HelpButton_Click;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialog1";
            openFileDialogTask.FileOk += openFileDialogTask_FileOk;
            // 
            // groupBoxIn
            // 
            groupBoxIn.Controls.Add(textBoxIn);
            groupBoxIn.Location = new Point(13, 152);
            groupBoxIn.Name = "groupBoxIn";
            groupBoxIn.Size = new Size(370, 270);
            groupBoxIn.TabIndex = 9;
            groupBoxIn.TabStop = false;
            groupBoxIn.Text = "Ввод";
            groupBoxIn.Enter += groupBoxIn_Enter;
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(textBoxOut);
            groupBoxOut.Location = new Point(403, 152);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(385, 270);
            groupBoxOut.TabIndex = 10;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод";
            groupBoxOut.Enter += groupBoxOut_Enter;
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(5, 17);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(359, 247);
            textBoxIn.TabIndex = 0;
            textBoxIn.TextChanged += textBoxIn_TextChanged;
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(6, 18);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(373, 247);
            textBoxOut.TabIndex = 1;
            textBoxOut.TextChanged += textBoxOut_TextChanged;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxOut);
            Controls.Add(groupBoxIn);
            Controls.Add(HelpButton);
            Controls.Add(VIPbutton);
            Controls.Add(OpenButton);
            Controls.Add(LabelIF);
            Controls.Add(IFLabel);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Спринт 6 | Таск 6 | Вариант 28 | Рахимзянов Д. И.";
            TopMost = true;
            Load += FormMain_Load;
            groupBoxIn.ResumeLayout(false);
            groupBoxIn.PerformLayout();
            groupBoxOut.ResumeLayout(false);
            groupBoxOut.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label IFLabel;
        private Label LabelIF;
        
        private Button OpenButton;
        private Button VIPbutton;
        private Button HelpButton;
        private OpenFileDialog openFileDialogTask;
        private ToolTip toolTip1;
        private GroupBox groupBoxIn;
        private GroupBox groupBoxOut;
        private TextBox textBoxIn;
        private TextBox textBoxOut;
    }
}
