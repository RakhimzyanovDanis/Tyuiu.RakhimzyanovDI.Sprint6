using Tyuiu.RakhimzyanovDI.Sprint6.Task4.V20.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task4.V20
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void labelif_Click(object sender, EventArgs e)
        {

        }

        private void iflab_Click(object sender, EventArgs e)
        {

        }

        private void VivodLabel_Click(object sender, EventArgs e)
        {

        }

        private void inputLabel_Click(object sender, EventArgs e)
        {

        }

        private void startLabel_Click(object sender, EventArgs e)
        {

        }

        private void startBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void stopLabel_Click(object sender, EventArgs e)
        {

        }

        private void stopBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void VipButton_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(startBox.Text);
                int stopStep = Convert.ToInt32(stopBox.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.SinusChart.ChartAreas[0].AxisX.Title = "Ось X";
                this.SinusChart.ChartAreas[0].AxisY.Title = "Ось Y";

                textBox1.Text = "";

                SinusChart.Series[0].Points.Clear();
                for (int i = 0; i <= len - 1; i++)
                {
                    this.SinusChart.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBox1.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4.txt";
                File.WriteAllText(path, textBox1.Text);

                DialogResult dialogResult = MessageBox.Show("Файл" + path + "сохранен успешно!\n Открыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой сохранения файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SpravkaButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void SinusChart_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
