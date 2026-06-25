using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ИС_Raffine.Classes;

namespace ИС_Raffine
{
    public partial class FormViewAllClients : Form
    {
        public FormViewAllClients()
        {
            InitializeComponent();
            ShowClients();
        }

        bool onlyMyClients = false;
        int currentEmployeeId = -1;

        public FormViewAllClients(int employeeId)
        {
            InitializeComponent();
            onlyMyClients = true;
            currentEmployeeId = employeeId;
        }

        // Отображение клиентов
        private void ShowClients()
        {
            string sql =
            @"SELECT DISTINCT
                c.clientId,
                c.fullName,
                c.phone,
                c.email,
                c.deliveryAddress,
                c.registrationDate
            FROM Client c
            INNER JOIN [Order] o ON c.clientId = o.clientId
            WHERE 1 = 1";

            Helper.Command.Parameters.Clear();

            if (onlyMyClients)
            {
                sql += " AND o.employeeId = @employeeId";
                Helper.Command.Parameters.AddWithValue("@employeeId", currentEmployeeId);
            }

            if (textBoxId.Text.Trim() != "")
            {
                if (int.TryParse(textBoxId.Text.Trim(), out int id))
                {
                    sql += " AND c.clientId = @id";
                    Helper.Command.Parameters.AddWithValue("@id", id);
                }
            }

            if (textBoxName.Text.Trim() != "")
            {
                sql += " AND c.fullName LIKE @fullName";
                Helper.Command.Parameters.AddWithValue("@fullName",
                    "%" + textBoxName.Text.Trim() + "%");
            }

            try
            {
                Helper.Command.CommandText = sql;

                SqlDataReader reader = Helper.Command.ExecuteReader();

                dataGridViewClients.Rows.Clear();
                int row = 0;

                while (reader.Read())
                {
                    dataGridViewClients.Rows.Add();
                    dataGridViewClients.Rows[row].Cells[0].Value = reader["clientId"];
                    dataGridViewClients.Rows[row].Cells[1].Value = reader["fullName"];
                    dataGridViewClients.Rows[row].Cells[2].Value = reader["phone"];
                    dataGridViewClients.Rows[row].Cells[3].Value = reader["email"];
                    dataGridViewClients.Rows[row].Cells[4].Value = reader["deliveryAddress"];
                    dataGridViewClients.Rows[row].Cells[5].Value = reader["registrationDate"];
                    row++;
                }

                label5.Text = row.ToString();
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Открытие окна редактирования конкретного клиента
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewClients.SelectedRows[0].Cells[0].Value);

                FormClientAccount form = new FormClientAccount(id);
                form.ShowDialog();

                ShowClients();
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }

        // Поиск по id
        private void textBoxId_TextChanged(object sender, EventArgs e)
        {
            ShowClients();
        }
        
        // Поиск по ФИО
        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            ShowClients();
        }

        // Загрузка окна с методами данных о клиентах
        private void FormViewAllClients_Load(object sender, EventArgs e)
        {
            dataGridViewClients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewClients.MultiSelect = false;
            dataGridViewClients.ReadOnly = true;

            ShowClients();
        }

        // Открытие окна добавления клиента
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormClientAccount form = new FormClientAccount();
            form.ShowDialog();
            ShowClients();
        }

        // Открытие окна просмотра данных о клиенте без редактирования
        private void buttonShow_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewClients.SelectedRows[0].Cells[0].Value);

                FormClientAccount form = new FormClientAccount(id, true);

                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }

        // Двойной клиек в таблице откроет окно с подробной информацией о клиенте
        private void dataGridViewClients_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridViewClients.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewClients.SelectedRows[0].Cells[0].Value);

                FormClientAccount form = new FormClientAccount(id, true);

                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите клиента");
            }
        }
    }
}
