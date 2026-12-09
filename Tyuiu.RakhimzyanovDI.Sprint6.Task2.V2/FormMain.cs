using Tyuiu.RakhimzyanovDI.Sprint6.Task2.V2.Lib;


using System.Windows.Forms.DataVisualization.Charting;




namespace Tyuiu.RakhimzyanovDI.Sprint6.Task2.V2
{
    public partial class FormMain : Form
    {

        DataService ds = new DataService();
        Chart chartFunction;
        public FormMain()
        {
            InitializeComponent();
            chartFunction = new Chart();
            chartFunction.Location = new Point(300, 30);      // подвиньте под вашу форму
            chartFunction.Size = new Size(550, 380);

            // область построения и оси — настраиваем один раз здесь
            chartFunction.ChartAreas.Add(new ChartArea("Main"));
            chartFunction.ChartAreas[0].AxisX.Title = "Ось X";
            chartFunction.ChartAreas[0].AxisY.Title = "Ось Y";
            chartFunction.ChartAreas[0].AxisX.Minimum = 0;

            Series series = new Series("sin(x)");
            series.ChartType = SeriesChartType.Spline;
            series.Color = Color.RoyalBlue;
            series.BorderWidth = 2;
            chartFunction.Series.Add(series);

            this.Controls.Add(chartFunction);   
        }
        private void FormMain_Load(object sender, EventArgs e)
        {

        }
        private void LabelIf_RDI_Click(object sender, EventArgs e)
        {

        }
        private void InputLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void startValue_RDI_Click(object sender, EventArgs e)
        {

        }

        private void stopValue_RDI_Click(object sender, EventArgs e)
        {

        }

        private void OutputLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void ResultLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxStart_RDI_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxStop_RDI_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonHelp_RDI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void ButtonResult_RDI_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_RDI.Text);
                int stopStep = Convert.ToInt32(textBoxStop_RDI.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);



                for (int i = 0; i <= len - 1; i++)
                {
                    this.dataGridView_RDI.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));

                    this.chartFunction.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }


            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView_RDI_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}

