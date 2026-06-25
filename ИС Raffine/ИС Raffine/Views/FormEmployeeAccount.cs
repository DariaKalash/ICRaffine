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
    public partial class FormEmployeeAccount : Form
    {
        int employeeId = -1;
        bool isBlocked = false;
        bool isViewMode = false;

        public FormEmployeeAccount()
        {
            InitializeComponent();
            this.Load += FormEmployeeAccount_Load;
        }

        public FormEmployeeAccount(int id)
        {
            InitializeComponent();
            employeeId = id;
            this.Load += FormEmployeeAccount_Load;
        }

        public FormEmployeeAccount(int id, bool viewMode)
        {
            InitializeComponent();
            employeeId = id;
            isViewMode = viewMode;
            this.Load += FormEmployeeAccount_Load;
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // При загрузке окна вызываются функции с тонкостями отображения
        private void FormEmployeeAccount_Load(object sender, EventArgs e)
        {
            textBoxPassword.UseSystemPasswordChar = true;

            LoadRoles();

            if (employeeId == -1)
            {
                // Режим добавления
                labelTitle.Text = "Добавить сотрудника";
                labelIdValue.Text = "Будет создан автоматически";
                labelBlockedStatus.Text = "Активен";
                buttonBlock.Visible = false; // при добавлении блокировки нет
            }
            else
            {
                LoadEmployee();
            }
            if (isViewMode)
            {
                labelTitle.Text = "Просмотр сотрудника";

                textBoxLogin.ReadOnly = true;
                textBoxPassword.ReadOnly = true;
                textBoxFullName.ReadOnly = true;
                textBoxPhone.ReadOnly = true;
                textBoxEmail.ReadOnly = true;
                comboBoxRole.Enabled = false;

                buttonSave.Visible = false;
                buttonBlock.Visible = false;
            }
            else
            {
                // Режим редактирования
                labelTitle.Text = "Редактировать аккаунт сотрудника";
                LoadEmployee();
            }
            textBoxPassword.UseSystemPasswordChar = true;
        }

        // Загрузка роли сотрудника (менеджер или админ)
        private void LoadRoles()
        {
            string sql = "SELECT roleId, roleName FROM EmployeeRole";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            SqlDataReader reader = Helper.Command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);
            reader.Close();

            comboBoxRole.DataSource = dt;
            comboBoxRole.DisplayMember = "roleName";
            comboBoxRole.ValueMember = "roleId";
        }

        // Загрузка данных конкретного сотрудника (по ID)
        private void LoadEmployee()
        {
            string sql = "SELECT * FROM Employee WHERE employeeId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", employeeId);

            SqlDataReader reader = Helper.Command.ExecuteReader();

            // загрузка данных в поля отображения
            if (reader.Read())
            {
                labelIdValue.Text = reader["employeeId"].ToString();
                textBoxLogin.Text = reader["login"].ToString();
                textBoxPassword.Text = reader["password"].ToString();
                textBoxFullName.Text = reader["fullName"].ToString();
                textBoxPhone.Text = reader["phone"].ToString();
                textBoxEmail.Text = reader["email"].ToString();

                comboBoxRole.SelectedValue = reader["roleId"];

                isBlocked = (bool)reader["isBlocked"];
                UpdateBlockStatusUI();
            }

            reader.Close();
        }

        // Проверка блокировки сотрудника при отображении статуса активности
        private void UpdateBlockStatusUI()
        {
            if (isBlocked)
            {
                labelBlockedStatus.Text = "Заблокирован";
                buttonBlock.Text = "Разблокировать";
            }
            else
            {
                labelBlockedStatus.Text = "Активен";
                buttonBlock.Text = "Заблокировать";
            }
        }

        // Обновление статуса при клике по кнопке смены статуса (заблокировать/разблокировать)
        private void buttonBlock_Click(object sender, EventArgs e)
        {
            isBlocked = !isBlocked;

            string sql = "UPDATE Employee SET isBlocked = @blocked WHERE employeeId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@blocked", isBlocked);
            Helper.Command.Parameters.AddWithValue("@id", employeeId);

            Helper.Command.ExecuteNonQuery();

            UpdateBlockStatusUI();
        }

        //Сохранение измененных данных сотрудника с проверкой пустый полей
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxLogin.Text.Trim() == "" ||
            textBoxPassword.Text.Trim() == "" ||
            textBoxFullName.Text.Trim() == "")
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            try
            {
                if (employeeId == -1)
                    AddEmployee();
                else
                    UpdateEmployee();

                MessageBox.Show("Данные сохранены");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Добавление сотрудника
        private void AddEmployee()
        {
            // получаем максимальный ID
            string getIdSql = "SELECT ISNULL(MAX(employeeId), 0) + 1 FROM Employee";
            Helper.Command.CommandText = getIdSql;
            Helper.Command.Parameters.Clear();

            int newId = Convert.ToInt32(Helper.Command.ExecuteScalar());

            // вставляем сотрудника с этим ID
            string sql =
                @"INSERT INTO Employee
        (employeeId, login, password, fullName, phone, email, roleId, isBlocked)
        VALUES
        (@id, @login, @password, @fullName, @phone, @email, @roleId, 0)";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", newId);
            Helper.Command.Parameters.AddWithValue("@login", textBoxLogin.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@password", textBoxPassword.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@fullName", textBoxFullName.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@phone", textBoxPhone.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@email", textBoxEmail.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@roleId", Convert.ToInt32(comboBoxRole.SelectedValue));

            Helper.Command.ExecuteNonQuery();
        }

        // Обновление данных о сотруднике
        private void UpdateEmployee()
        {
            string sql =
                @"UPDATE Employee SET
            login = @login,
            password = @password,
            fullName = @fullName,
            phone = @phone,
            email = @email,
            roleId = @roleId
          WHERE employeeId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", employeeId);
            Helper.Command.Parameters.AddWithValue("@login", textBoxLogin.Text);
            Helper.Command.Parameters.AddWithValue("@password", textBoxPassword.Text);
            Helper.Command.Parameters.AddWithValue("@fullName", textBoxFullName.Text);
            Helper.Command.Parameters.AddWithValue("@phone", textBoxPhone.Text);
            Helper.Command.Parameters.AddWithValue("@email", textBoxEmail.Text);
            Helper.Command.Parameters.AddWithValue("@roleId", comboBoxRole.SelectedValue);

            Helper.Command.ExecuteNonQuery();
        }
    }
}
