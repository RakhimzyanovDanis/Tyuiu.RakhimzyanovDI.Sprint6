using Tyuiu.RakhimzyanovDI.Sprint6.Task1.V26.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task1.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void InputLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void startValue_RDI_Click(object sender, EventArgs e)
        {

        }

        private void IfLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStart_RDI_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonHelp_RDI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void ButtonResult_RDI_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_RDI.Text);
                int stopStep = Convert.ToInt32(textBoxStop_RDI.Text);

                string strLine;

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult.Text = "";
                textBoxResult.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult.AppendText("|    X     |    f(x)  |" + Environment.NewLine);
                textBoxResult.AppendText("+----------+----------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}    |  {1, 5:f2}   |", startStep, valueArray[i]);
                    textBoxResult.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
        }

        private void ResultLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void stopValue_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void OutputLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStop_RDI_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
