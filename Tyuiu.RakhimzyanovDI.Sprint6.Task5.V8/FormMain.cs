using Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint6\Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8\bin\Debug\net8.0-windows\InPutFileTask5V8.txt";

        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ifLabel_Click(object sender, EventArgs e)
        {

        }

        private void labelIF_Click(object sender, EventArgs e)
        {

        }

        private void OutPutLabel_Click(object sender, EventArgs e)
        {

        }


        private void VIPbutton_Click(object sender, EventArgs e)
        {

            

            dataGridViewMain.ColumnCount = 2;
            dataGridViewMain.Columns[0].Width = 20;
            dataGridViewMain.Columns[1].Width = 50;

            this.ChartMain.ChartAreas[0].AxisX.Title = "Ось Х";
            this.ChartMain.ChartAreas[0].AxisY.Title = "Ось Y";

            ChartMain.Series[0].Points.Clear();

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден:\n" + path);
                return;
            }

            double[] numsMass = ds.LoadFromDataFile(path);
            MessageBox.Show("Прочитано чисел: " + numsMass.Length);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewMain.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                ChartMain.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }
        private void HelpButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void ChartMain_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
