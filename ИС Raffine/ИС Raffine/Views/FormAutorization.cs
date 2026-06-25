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
    public partial class FormAutorization : Form
    {
        public FormAutorization()
        {
            InitializeComponent();
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            //Проверка, что соединение открыто
            if(Helper.Connection.State != ConnectionState.Closed)
            { 
                Helper.Connection.Close(); 
                //MessageBox.Show("Отключение от БД успешно", "Отключение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Close();
        }

        //Счетчик попыток
        private int loginAttempts = 0;
        private const int maxAttempts = 3;

        // Кнопка "Войти"
        private void buttonLogIn_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            StringBuilder errors = new StringBuilder();

            if (login == "")
                errors.AppendLine("Введите логин");
            if (password == "")
                errors.AppendLine("Введите пароль");

            if (errors.Length > 0)
            {
                MessageBox.Show(
                    errors.ToString(),
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            string sql = @"
                SELECT 
                    e.employeeId,
                    e.password,
                    e.isBlocked,
                    r.roleName
                FROM Employee e
                JOIN EmployeeRole r ON e.roleId = r.roleId
                WHERE e.login = @login
            ";

            Helper.Command.Parameters.Clear();
            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.AddWithValue("@login", login);

            try
            {
                SqlDataReader reader = Helper.Command.ExecuteReader();

                if (!reader.HasRows)
                {
                    reader.Close();
                    MessageBox.Show(
                        "Пользователь не найден",
                        "Ошибка входа",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                reader.Read();

                string passwordFromDb = reader["password"].ToString();
                bool isBlocked = Convert.ToBoolean(reader["isBlocked"]);
                string roleName = reader["roleName"].ToString();
                Helper.CurrentEmployeeId = Convert.ToInt32(reader["employeeId"]);
                Helper.CurrentRole = roleName;

                reader.Close();

                //проверка блокировки
                if (isBlocked)
                {
                    MessageBox.Show(
                        "Ваша учетная запись заблокирована.\nОбратитесь к администратору.",
                        "Доступ запрещён",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop
                    );
                    return;
                }

                //Проверка поля
                if (passwordFromDb != password)
                {
                    loginAttempts++;
                    int attemptsLeft = maxAttempts - loginAttempts;

                    if (attemptsLeft > 0)
                    {
                        MessageBox.Show(
                            $"Неверный пароль.\nОсталось попыток: {attemptsLeft}",
                            "Ошибка входа",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                    else
                    {
                        BlockEmployee(login);

                        MessageBox.Show(
                            "Вы ввели неверный пароль 3 раза.\nУчетная запись заблокирована.",
                            "Блокировка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Stop
                        );
                        loginAttempts = 0;
                    }

                    return;
                }

                //Успешный вход
                loginAttempts = 0;

                //MessageBox.Show(
                //    "Вход выполнен успешно",
                //    "Авторизация",
                //    MessageBoxButtons.OK,
                //    MessageBoxIcon.Information
                //);

                this.Hide();

                if (roleName == "Administrator")
                {
                    new FormMainAdminMenu().ShowDialog();
                }
                else if (roleName == "Manager")
                {
                    new FormMainManagerMenu().ShowDialog();
                }

                // После выхода из меню — очистка
                ResetAuthorizationFields();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при работе с БД:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Блокировка сотрудника
        private void BlockEmployee(string login)
        {
            string sql = "UPDATE Employee SET isBlocked = 1 WHERE login = @login";

            Helper.Command.Parameters.Clear();
            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.AddWithValue("@login", login);

            Helper.Command.ExecuteNonQuery();
        }

        // Очистка полей авторизации
        private void ResetAuthorizationFields()
        {
            textBoxLogin.Clear();
            textBoxPassword.Clear();

            // Скрываем пароль
            textBoxPassword.UseSystemPasswordChar = true;

            // Фокус на логин
            textBoxLogin.Focus();

            // Сброс попыток
            loginAttempts = 0;
        }

        private void FormAutorization_Load(object sender, EventArgs e)
        {
            //подключение к БД при загрузке окна
            Helper.Connection = new SqlConnection(Helper.ConnectionString);
            //проверка корректного подлючения
            try
            {
                Helper.Connection.Open();
                //MessageBox.Show("Подключение к БД успешно", "Подключение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Helper.Command = Helper.Connection.CreateCommand();

                textBoxPassword.UseSystemPasswordChar = true;
                textBoxPassword.Multiline = false;
                ResetAuthorizationFields();
            }
            catch (Exception ex)
            {
                //сбой
                MessageBox.Show($"{ex}", "Подключение", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
            ResetAuthorizationFields();
        }

        // очистка полей после прошлого входа
        private void FormAutorization_Shown(object sender, EventArgs e)
        {
            textBoxLogin.Clear();
            textBoxPassword.Clear();

            textBoxPassword.UseSystemPasswordChar = true;
            textBoxLogin.Focus();
        }
    }
}
