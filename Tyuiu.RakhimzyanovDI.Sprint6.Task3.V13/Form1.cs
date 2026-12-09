using System.Drawing.Drawing2D;
using Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        int[,] mtrx = new int[5, 5] { {  -7,  34,  -2,  25,   5 },

                                        { -16, -12,  30,  -3,  17 },

                                        { 3, -15,  12,   5,  -5},

                                        { 17,  22,  -3,  32, -11},

                                        { 9,  28,   1,  -9,  -2} };
        private void IfLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void InputLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void ResultLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void LabelIf_RDI_Click(object sender, EventArgs e)
        {

        }

        private void buttonHelp_RDI_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void ButtonResult_RDI_Click(object sender, EventArgs e)
        {
            int[,] matrix = new int[5, 5]
            {{ -7, 34, -2, 25, 5 },
            { -16, -12, 30, -3, 17 },
            { 3, -15, 12, 5, -5 },
            { 17, 22, -3, 32, -11 },
            { 9, 28, 1, -9, -2 }};

            int[,] res = ds.Calculate(matrix);

            // настройка таблицы результата
            dataGridViewResult.ColumnCount = 5;
            dataGridViewResult.RowCount = 5;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    dataGridViewResult.Columns[j].Width = 25;  // одинаковые узкие ячейки, как в исходной
                    dataGridViewResult.Rows[i].Cells[j].Value = Convert.ToString(res[i, j]);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            int rows = mtrx.GetUpperBound(0) + 1;   // количество строк
            int columns = mtrx.Length / rows;       // количество столбцов

            dataGridViewMatrix.ColumnCount = columns;
            dataGridViewMatrix.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix.Columns[i].Width = 25;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void dataGridViewMatrix_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridViewResult_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
