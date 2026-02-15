using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Записная_книжка
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Hashtable Notebook = new Hashtable();
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            error1.ForeColor = Color.Red;
            error1.Text = "";
            if (textBox4.Text != string.Empty && textBox3.Text != string.Empty)
            {
                if (!(Notebook.ContainsKey(textBox3.Text) && Notebook.ContainsValue(textBox4.Text)))
                {
                    if (!Notebook.ContainsKey(textBox3.Text))
                    {
                        if (!Notebook.ContainsValue(textBox4.Text))
                        {
                            Notebook.Add(textBox3.Text, textBox4.Text);
                            MessageBox.Show(string.Format("Фамилия: {0}\nНомер телефона: {1}", textBox4.Text, textBox3.Text),
                                "Контакт добавлен!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            error1.Text = "такая фамилия уже записана";
                        }
                    }
                    else
                    {
                        error1.Text = "такой номер уже записан";
                    }
                }
                else
                {
                    MessageBox.Show("Этот контакт уже существует!", "Повтор", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            else
            {
                error1.Text = "заполните все поля";
            }
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            error4.ForeColor = Color.Red;
            error4.Text = "";
            if (textBox2.Text != string.Empty)
            {
                if (Notebook.ContainsKey(textBox2.Text))
                {
                    Notebook.Remove(textBox2.Text);
                    MessageBox.Show("Контакт удален!\nЧтоб получить обновленный список\nнажмите на кнопку вывода заново", "Очистка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    error4.Text = "такого номера в книжке нет";
                }
            }
            else
            {
                error4.Text = "введите номер";
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].HeaderCell.Value = "Номер\nтелефона";
            dataGridView1.Columns[1].HeaderCell.Value = "Фамилия";
            if (Notebook.Count > 0)
            {
                dataGridView1.RowCount = Notebook.Count;
                int count = 0;
                while (count < Notebook.Count)
                {
                    foreach (DictionaryEntry record in Notebook)
                    {
                        dataGridView1.Rows[count].HeaderCell.Value = "Контакт " + (count + 1);
                        dataGridView1[0, count].Value = record.Key;
                        dataGridView1[1, count].Value = record.Value;
                        count++;
                    }
                }
            }
            else
            {
                dataGridView1.RowCount = 1;
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            error2.ForeColor = Color.Red;
            error2.Text = "";
            if (textBox1.Text != string.Empty)
            {
                if (Notebook.ContainsKey(textBox1.Text))
                {
                    label3.Text = Notebook[textBox1.Text].ToString();
                    MessageBox.Show(string.Format("Фамилия: {0}\nНомер телефона: {1}", Notebook[textBox1.Text].ToString(), textBox1.Text), "Контакт найден!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    error2.Text = "такого номера в книжке нет";
                }
            }
            else
            {
                error2.Text = "введите номер";
            }
        }
        private void button5_Click_1(object sender, EventArgs e)
        {
            error3.ForeColor = Color.Red;
            error3.Text = "";
            if (textBox5.Text != string.Empty)
            {
                if (Notebook.ContainsValue(textBox5.Text))
                {
                    foreach (DictionaryEntry record in Notebook)
                    {
                        if (record.Value.ToString() == textBox5.Text)
                        {
                            label11.Text = record.Key.ToString();
                            MessageBox.Show(string.Format("Фамилия: {0}\nНомер телефона: {1}", record.Value.ToString(), record.Key.ToString()), "Контакт найден!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        }
                    }
                }
                else
                {
                    error3.Text = "такой фамилии в книжке нет";
                }
            }
            else
            {
                error3.Text = "введите фамилию";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
