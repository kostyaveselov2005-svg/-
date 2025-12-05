using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Documents
{
    public partial class Form2 : Form
    {
        DBhelper dbh = new DBhelper();
        int id = 0;

        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void Edit(Rabotniki em)
        {
            if (em == null)
            {
                MessageBox.Show("Нет данных для редактирования");
                this.Close();
                return;
            }

            this.Text = "Изменить информацию о работнике";
            textBox1.Text = "" + em.FirstName;
            textBox2.Text = "" + em.SecondName;
            textBox3.Text = "" + em.Mail;
            textBox4.Text = "" + em.Phone;
            textBox5.Text = "" + em.Department;
            textBox6.Text = "" + em.Salary;

            id = em.ID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Rabotniki em = new Rabotniki();

            em.FirstName = textBox1.Text;
            em.SecondName = textBox2.Text;
            em.Mail = textBox3.Text;
            em.Phone = textBox4.Text;
            em.Department = textBox5.Text;
            em.Salary = textBox6.Text;

            if (id == 0)
            {
                dbh.AddEmployee(em);
                MessageBox.Show("Пользователь успешно добавлен!", "Успешно!", MessageBoxButtons.OK);
            }
            else
            {
                em.ID = id;
                dbh.UpdateEmployee(em);
                MessageBox.Show("Информация изменена!", "Успешно!", MessageBoxButtons.OK);
            }
        }
    }
}
