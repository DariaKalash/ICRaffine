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
    public partial class FormClientAccount : Form
    {
        int clientId = -1;
        bool isViewMode = false;

        public FormClientAccount()
        {
            InitializeComponent();
            this.Load += FormClientAccount_Load;
        }

        public FormClientAccount(int id)
        {
            InitializeComponent();
            clientId = id;
            this.Load += FormClientAccount_Load;
        }

        public FormClientAccount(int id, bool viewMode)
        {
            InitializeComponent();
            clientId = id;
            isViewMode = viewMode;
            this.Load += FormClientAccount_Load;
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormClientAccount_Load(object sender, EventArgs e)
        {
            if (clientId == -1)
            {
                // Режим добавления
                labelTitle.Text = "Добавить клиента";
                labelIdValue.Text = "Будет создан автоматически";
            }
            else
            {
                LoadClient();
            }
            if (isViewMode)
            {
                // Режим просмотра клиента без редактирования
                labelTitle.Text = "Просмотр клиента";

                textBoxFullName.ReadOnly = true;
                textBoxPhone.ReadOnly = true;
                textBoxPhone.ReadOnly = true;
                textBoxEmail.ReadOnly = true;
                textBoxDate.ReadOnly = true;
                textBoxAddress.ReadOnly = true;

                buttonSave.Visible = false;
            }
            else
            {
                // Режим редактирования
                labelTitle.Text = "Редактировать аккаунт клиента";
                LoadClient();
            }
        }

        // Загрузка данных о клиенте в окне аккаунта клиента
        private void LoadClient()
        {
            string sql = "SELECT * FROM Client WHERE clientId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", clientId);

            SqlDataReader reader = Helper.Command.ExecuteReader();

            if (reader.Read())
            {
                labelIdValue.Text = reader["clientId"].ToString();
                textBoxDate.Text = Convert.ToDateTime(reader["registrationDate"]).ToString("yyyy-MM-dd");
                textBoxAddress.Text = reader["deliveryAddress"].ToString();
                textBoxFullName.Text = reader["fullName"].ToString();
                textBoxPhone.Text = reader["phone"].ToString();
                textBoxEmail.Text = reader["email"].ToString();
            }

            reader.Close();
        }


        // Сохранение данных о клиенте
        private void buttonSave_Click(object sender, EventArgs e)
        {
            // проверка на пустые поля
            if (textBoxPhone.Text.Trim() == "" ||
            textBoxEmail.Text.Trim() == "" ||
            textBoxFullName.Text.Trim() == "")
            {
                MessageBox.Show("Заполните обязательные поля");
                return;
            }

            // проверка даты
            if (!DateTime.TryParse(textBoxDate.Text, out DateTime date))
            {
                MessageBox.Show("Некорректная дата");
                return;
            }

            try
            {
                if (clientId == -1)
                    AddClient();
                else
                    UpdateClient();

                MessageBox.Show("Данные сохранены");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Добавление клиента
        private void AddClient()
        {
            // получаем максимальный ID
            string getIdSql = "SELECT ISNULL(MAX(clientId), 0) + 1 FROM Client";
            Helper.Command.CommandText = getIdSql;
            Helper.Command.Parameters.Clear();

            int newId = Convert.ToInt32(Helper.Command.ExecuteScalar());

            // вставляем клиента с этим ID
            string sql =
                @"INSERT INTO Client
        (clientId, registrationDate, deliveryAddress, fullName, phone, email)
        VALUES
        (@id, @registrationDate, @deliveryAddress, @fullName, @phone, @email, 0)";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", newId);
            Helper.Command.Parameters.AddWithValue("@registrationDate", textBoxDate.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@deliveryAddress", textBoxAddress.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@fullName", textBoxFullName.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@phone", textBoxPhone.Text.Trim());
            Helper.Command.Parameters.AddWithValue("@email", textBoxEmail.Text.Trim());

            Helper.Command.ExecuteNonQuery();
        }

        // Обновление данных о клиенте
        private void UpdateClient()
        {
            string sql =
                @"UPDATE Client SET
            registrationDate = @registrationDate,
            deliveryAddress = @deliveryAddress,
            fullName = @fullName,
            phone = @phone,
            email = @email,
          WHERE clientId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", clientId);
            Helper.Command.Parameters.AddWithValue("@registrationDate", textBoxDate.Text);
            Helper.Command.Parameters.AddWithValue("@deliveryAddress", textBoxAddress.Text);
            Helper.Command.Parameters.AddWithValue("@fullName", textBoxFullName.Text);
            Helper.Command.Parameters.AddWithValue("@phone", textBoxPhone.Text);
            Helper.Command.Parameters.AddWithValue("@email", textBoxEmail.Text);

            Helper.Command.ExecuteNonQuery();
        }
    }
}
