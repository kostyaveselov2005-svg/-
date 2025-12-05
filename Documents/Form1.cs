using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Documents
{
    public partial class Form1 : Form
    {
        DBhelper dbh = new DBhelper();

        public Form1()
        {
            InitializeComponent();
            SetupSearchComboBox();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dbh.GetGridView(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dbh.GetGridView(dataGridView1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());

            Rabotniki em = dbh.GetEmp(id);
            if (em == null) return;
            
            Form2 f2 = new Form2();
            f2.Edit(em);
            f2.ShowDialog();
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            dbh.GetGridView(dataGridView1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
            if (dataGridView1.SelectedRows.Count == 1)
            {
                DialogResult result = MessageBox.Show("Удалить?", "Удаление.", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    dbh.DeleteEmployee(id);
                    dbh.GetGridView(dataGridView1);
                }
            }
        }

        private void SetupSearchComboBox()
        {
            comboBox1.Items.AddRange(new string[]
            {
                "Поиск по...",
                "Все поля",
                "Фамилия",
                "Имя",
                "Отдел",
                "Почта",
                "Номер телефона",
                "Зарплата",
                "ID"
            });
            comboBox1.SelectedIndex = 0;
        }

        private void SearchEmployees()
        {
            string searchText = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || searchText == "Введите текст для поиска...")
            {
                dbh.GetGridView(dataGridView1);
                label1.Text = "Показаны все сотрудники";
                return;
            }

            string searchField = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(searchField) ||
                searchField == "Поиск по..." ||
                searchField == "Все поля")
            {
                searchField = "Все поля";
            }

            label1.Text = $"Поиск по полю: {searchField}";

            DataTable searchResult = dbh.SearchEmployees(searchText, searchField);

            if (searchResult != null && searchResult.Rows.Count > 0)
            {
                dataGridView1.DataSource = searchResult;
                label1.Text += $" | Найдено записей: {searchResult.Rows.Count}";

                dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            else
            {
                dataGridView1.DataSource = null;
                label1.Text = "Записи не найдены";

                if (searchField != "Все поля")
                {
                    DialogResult dialogResult = MessageBox.Show(
                        $"По запросу '{searchText}' в поле '{searchField}' ничего не найдено.\n\n" +
                        "Хотите выполнить поиск по всем полям?",
                        "Результат поиска",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        searchResult = dbh.SearchAllFields(searchText);
                        if (searchResult.Rows.Count > 0)
                        {
                            dataGridView1.DataSource = searchResult;
                            label1.Text = $"Найдено записей (по всем полям): {searchResult.Rows.Count}";
                        }
                    }
                }
                else
                {
                    MessageBox.Show("По вашему запросу ничего не найдено", "Результат поиска");
                }
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SearchEmployees();
                e.Handled = true;
            }
        }
    }
}
