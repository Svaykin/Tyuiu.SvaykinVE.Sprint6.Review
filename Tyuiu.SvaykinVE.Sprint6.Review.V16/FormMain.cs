using System;
using Tyuiu.SvaykinVE.Sprint6.Review.V16.Lib;

namespace Tyuiu.SvaykinVE.Sprint6.Review.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void dataGridViewRes_SV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormAbout FA = new FormAbout();
            FA.ShowDialog();
        }

        private void buttonRes_SV_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = Convert.ToInt32(textBoxInputRows_SV.Text);
                int columns = Convert.ToInt32(textBoxInputColumns_SV.Text);
                int n1 = Convert.ToInt32(textBoxInputDiapStart_SV.Text);
                int n2 = Convert.ToInt32(textBoxInputDiapEnd_SV.Text);
                int c = Convert.ToInt32(textBoxInputC_SV.Text);
                int k = Convert.ToInt32(textBoxInputK_SV.Text);
                int l = Convert.ToInt32(textBoxInputL_SV.Text);
                dataGridViewRes_SV.Columns.Clear();
                dataGridViewRes_SV.Rows.Clear();
                dataGridViewRes_SV.RowCount = rows;
                dataGridViewRes_SV.ColumnCount = columns;
                int[,] array = new int[rows, columns];
                Random random = new Random();
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        array[i, j] = random.Next(Convert.ToInt32(textBoxInputDiapStart_SV.Text), Convert.ToInt32(textBoxInputDiapEnd_SV.Text) + 1);
                        dataGridViewRes_SV.Rows[i].Cells[j].Value = array[i, j];
                        if (j > 1)
                        {
                            array[i, j] = array[i, j - 2] * array[i, j - 1];
                            dataGridViewRes_SV.Rows[i].Cells[j].Value = array[i, j];
                        }
                    }
                }

            try
            {
                for (int i = 0; i < columns; i++)
                {
                    dataGridViewRes_SV.Columns[i].Width = 50;

                }
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        dataGridViewRes_SV.Rows[i].Cells[j].Value = Convert.ToString(array[i, j]);
                    }
                }
            }
            catch
                { MessageBox.Show("¬ведены неверные данные", "ќшибка"); }
                try
                { textBoxOutputRes_SV.Text = Convert.ToString(ds.GetMatrix(array, n1, n2, c, k, l)); }
                catch
                { MessageBox.Show("¬ведены неверные данные", "ќшибка");  }
            }
            catch { MessageBox.Show("¬ведены неверные данные", "ќшибка"); }
        }

        private void textBoxInputRows_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputColumns_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputDiapStart_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputDiapEnd_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputC_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputK_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxInputL_SV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxOutputRes_SV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
