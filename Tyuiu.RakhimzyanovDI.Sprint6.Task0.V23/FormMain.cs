using Tyuiu.RakhimzyanovDI.Sprint6.Task0.V23.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task0.V23
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void textBoxVarX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ИИПб-26-1 Рахимзянов Данис Илдусович", "");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void ResultLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void TextIfLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void ButtonResult_RDI_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверныне данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IfLabel_RDI_Click(object sender, EventArgs e)
        {

        }

        private void textBoxResult_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textBoxVarX_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
