using Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22.Lib;  

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            openFileDialog1.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialog1.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int colums;
        static string openFilePath;



        static int[,] arrayValues;

        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);
            rows = lines.Length;
            colums = lines[0].Split(';').Length;
            int[,] arrayValues = new int[rows, colums];
            for (int r = 0; r < rows; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < colums; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }
            return arrayValues;
        }

        private void buttonOPEN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1: обработчик вызван");

            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("2: диалог закрыт без выбора файла");
                return;
            }

            openFilePath = openFileDialog1.FileName;
            MessageBox.Show("3: файл выбран: " + openFilePath);

            try
            {
                arrayValues = LoadFromFileData(openFilePath);
                MessageBox.Show("4: файл прочитан, rows=" + rows + ", colums=" + colums);

                dataGridViewIn.ColumnCount = colums;
                dataGridViewIn.RowCount = rows;
                dataGridViewOut.ColumnCount = colums;
                dataGridViewOut.RowCount = rows;
                MessageBox.Show("5: размеры таблиц заданы");

                for (int i = 0; i < colums; i++)
                {
                    dataGridViewIn.Columns[i].Width = 35;
                    dataGridViewOut.Columns[i].Width = 35;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < colums; c++)
                    {
                        dataGridViewIn.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                int sum = 0;
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < colums; c++)
                        sum += arrayValues[r, c];

                MessageBox.Show("6: rows=" + dataGridViewIn.RowCount +
    ", cols=" + dataGridViewIn.ColumnCount +
    ", enabled=" + dataGridViewIn.Enabled +
    ", visible=" + dataGridViewIn.Visible +
    ", loc=" + dataGridViewIn.Location +
    ", size=" + dataGridViewIn.Size +
    ", cell[0,0]=" + dataGridViewIn.Rows[0].Cells[0].Value);

                arrayValues = ds.GetMatrix(openFilePath);
                buttonVIP.Enabled = true;
                MessageBox.Show("7: всё готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА: " + ex.Message + "\n\n" + ex.StackTrace);
            }
        }

        private void buttonVIP_Click(object sender, EventArgs e)
        {

            int[,] arrayValues = ds.GetMatrix(openFilePath);


            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < colums; c++)
                {
                    dataGridViewOut.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSave.Enabled = true;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            saveFileDialog1.FileName = "OutPutFileTask7.csv";
            saveFileDialog1.InitialDirectory = Directory.GetCurrentDirectory();
            saveFileDialog1.ShowDialog();

            string path = saveFileDialog1.FileName;

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(path);
            }

            int rows = dataGridViewOut.RowCount;    // количество строк
            int columns = dataGridViewOut.ColumnCount;  // количество столбцов

            string str = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + dataGridViewOut.Rows[i].Cells[j].Value + ";";
                    }
                    else
                    {
                        str = str + dataGridViewOut.Rows[i].Cells[j].Value;
                    }

                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHELP_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();

        }

        private void textBoxIN_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOUT_TextChanged(object sender, EventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void dataGridViewIn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void dataGridViewOut_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
