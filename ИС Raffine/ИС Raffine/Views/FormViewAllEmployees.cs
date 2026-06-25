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
    public partial class FormViewAllEmployees : Form
    {
        public FormViewAllEmployees()
        {
            InitializeComponent();
            ShowEmployees();
        }

        // Отображение всех сотрудников с учетом фильтра
        private void ShowEmployees()
        {
            string sql =
        @"SELECT 
            e.employeeId,
            e.login,
            r.roleName,
            e.isBlocked
          FROM Employee e
          INNER JOIN EmployeeRole r ON e.roleId = r.roleId
          WHERE 1 = 1";

            Helper.Command.Parameters.Clear();

            if (textBoxId.Text.Trim() != "")
            {
                if (int.TryParse(textBoxId.Text.Trim(), out int id))
                {
                    sql += " AND e.employeeId = @id";
                    Helper.Command.Parameters.AddWithValue("@id", id);
                }
            }

            if (textBoxLogin.Text.Trim() != "")
            {
                sql += " AND e.login LIKE @login";
                Helper.Command.Parameters.AddWithValue("@login",
                    "%" + textBoxLogin.Text.Trim() + "%");
            }

            try
            {
                Helper.Command.CommandText = sql;

                SqlDataReader reader = Helper.Command.ExecuteReader();

                dataGridViewEmployees.Rows.Clear();
                int row = 0;

                while (reader.Read())
                {
                    dataGridViewEmployees.Rows.Add();
                    dataGridViewEmployees.Rows[row].Cells[0].Value = reader["employeeId"];
                    dataGridViewEmployees.Rows[row].Cells[1].Value = reader["login"];
                    dataGridViewEmployees.Rows[row].Cells[2].Value = reader["roleName"];
                    dataGridViewEmployees.Rows[row].Cells[3].Value =
                        (bool)reader["isBlocked"] ? "Заблокирован" : "Активен";
                    row++;
                }

                label5.Text = row.ToString();
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Загрузка данных о всех сотрудниках
        private void FormViewAllEmployees_Load(object sender, EventArgs e)
        {
            dataGridViewEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewEmployees.MultiSelect = false;
            dataGridViewEmployees.ReadOnly = true;

            ShowEmployees();
        }

        // При двойном нажатии в таблице откроется окно просмотра подброных данных без редактирования
        private void dataGridViewEmployees_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewEmployees.SelectedRows[0].Cells[0].Value);

                FormEmployeeAccount form = new FormEmployeeAccount(id, true);
                form.ShowDialog();

                ShowEmployees();
            }
        }

        // Открытие окна редактирования информации о сотруднике
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewEmployees.SelectedRows[0].Cells[0].Value);

                FormEmployeeAccount form = new FormEmployeeAccount(id);
                form.ShowDialog();

                ShowEmployees();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника");
            }
        }

        // Откртие окна добавления нового сотрудника
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormEmployeeAccount form = new FormEmployeeAccount();
            form.ShowDialog();
            ShowEmployees();
        }

        // Открытие окна просмотра информации о сотруднике
        private void buttonShow_Click(object sender, EventArgs e)
        {
            if (dataGridViewEmployees.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewEmployees.SelectedRows[0].Cells[0].Value);

                FormEmployeeAccount form = new FormEmployeeAccount(id, true);

                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите сотрудника");
            }
        }

        // Поиск по id
        private void textBoxId_TextChanged(object sender, EventArgs e)
        {
            ShowEmployees();
        }

        // Поиск по логину
        private void textBoxLogin_TextChanged(object sender, EventArgs e)
        {
            ShowEmployees();
        }
    }
}
