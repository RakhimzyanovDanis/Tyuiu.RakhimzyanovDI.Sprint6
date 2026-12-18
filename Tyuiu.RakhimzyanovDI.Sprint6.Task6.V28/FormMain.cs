using System.IO;
using Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28
{
    public partial class FormMain : Form
    {
        public string openFilePath;
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void LabelIF_Click(object sender, EventArgs e)
        {

        }

        private void IFLabel_Click(object sender, EventArgs e)
        {

        }


        private void OpenButton_Click(object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();
            openFilePath = openFileDialogTask.FileName;
            textBoxIn.Text = File.ReadAllText(openFilePath);
            groupBoxOut.Text = groupBoxOut.Text + "" + openFileDialogTask.FileName;
            VIPbutton.Enabled = true;
        }

        private void HelpButton_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void VIPbutton_Click(object sender, EventArgs e)
        {
            textBoxOut.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void openFileDialogTask_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void groupBoxIn_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxOut_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxIn_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOut_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    