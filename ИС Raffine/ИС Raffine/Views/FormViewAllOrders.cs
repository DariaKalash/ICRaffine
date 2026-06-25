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
    public partial class FormViewAllOrders : Form
    {
        public FormViewAllOrders()
        {
            InitializeComponent();
            ShowOrders();
        }

        bool onlyMyOrders = false;
        int currentEmployeeId = -1;

        public FormViewAllOrders(int employeeId)
        {
            InitializeComponent();
            onlyMyOrders = true;
            currentEmployeeId = employeeId;
        }

        // Отображение всех заказов с учетом фильтра
        private void ShowOrders()
        {
            string sql =
                "SELECT O.orderId, O.orderDate, O.totalAmount, " +
                "C.fullName AS clientName, E.fullName AS employeeName, S.statusName " +
                "FROM [Order] O " +
                "INNER JOIN Client C ON O.clientId = C.clientId " +
                "INNER JOIN Employee E ON O.employeeId = E.employeeId " +
                "INNER JOIN OrderStatus S ON O.statusId = S.statusId " +
                "WHERE 1 = 1 ";
            if (onlyMyOrders)
            {
                sql += $" AND O.employeeId = {currentEmployeeId}";
            }

            // Фильтр по дате
            string dateFilter = textBoxDate.Text.Trim();
            if (dateFilter != "")
            {
                sql += $" AND CONVERT(VARCHAR(10), O.orderDate, 120) LIKE '%{dateFilter}%'";
            }

            // Фильтр по мин. цене
            if (textBoxMinPrice.Text.Trim() != "")
            {
                if (decimal.TryParse(textBoxMinPrice.Text, out decimal minPrice))
                {
                    sql += $" AND O.totalAmount >= {minPrice}";
                }
            }

            // Фильтр по макс. цене
            if (textBoxMaxPrice.Text.Trim() != "")
            {
                if (decimal.TryParse(textBoxMaxPrice.Text, out decimal maxPrice))
                {
                    sql += $" AND O.totalAmount <= {maxPrice}";
                }
            }

            try
            {
                Helper.Command.CommandText = sql;
                SqlDataReader reader = Helper.Command.ExecuteReader();

                dataGridViewOrders.Rows.Clear(); // очистить таблицу
                int row = 0;

                while (reader.Read())
                {
                    dataGridViewOrders.Rows.Add();
                    dataGridViewOrders.Rows[row].Cells[0].Value = reader["orderId"];
                    dataGridViewOrders.Rows[row].Cells[1].Value = reader["orderDate"];
                    dataGridViewOrders.Rows[row].Cells[2].Value = reader["clientName"];
                    dataGridViewOrders.Rows[row].Cells[3].Value = reader["employeeName"];
                    dataGridViewOrders.Rows[row].Cells[4].Value = reader["statusName"];
                    dataGridViewOrders.Rows[row].Cells[5].Value = reader["totalAmount"];
                    row++;
                }
                label6.Text = row.ToString();
                reader.Close();
            }
            catch
            {
                MessageBox.Show("Ошибка при загрузке данных.", "Ошибка", MessageBoxButtons.OK);
            }
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Поиск по дате
        private void textBoxDate_TextChanged(object sender, EventArgs e)
        {
            ShowOrders();
        }

        // Фильтр по мин цене
        private void textBoxMinPrice_TextChanged(object sender, EventArgs e)
        {
            if (textBoxMinPrice.Text == "")
                textBoxMinPrice.Text = "0";
            ShowOrders();
        }

        // Фильтр по макс цене
        private void textBoxMaxPrice_TextChanged(object sender, EventArgs e)
        {
            if (textBoxMaxPrice.Text == "")
                textBoxMaxPrice.Text = "0";
            ShowOrders();
        }

        private void textBoxMinPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void textBoxMaxPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsDigit(e.KeyChar) || e.KeyChar == 8)
                e.Handled = false;
            else
                e.Handled = true;
        }

        // Открытие окна редактирования заказа
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewOrders.SelectedRows[0].Cells[0].Value);

                FormOrder form = new FormOrder(id);
                form.ShowDialog();

                ShowOrders();
            }
            else
            {
                MessageBox.Show("Выберите заказ");
            }
        }

        // Открытие окна добавления заказа
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormOrder form = new FormOrder();
            form.ShowDialog();
            ShowOrders();
        }

        // При двойном клике в таблице открывается окно просмотра инфы о заказе
        private void dataGridViewOrders_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridViewOrders.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewOrders.SelectedRows[0].Cells[0].Value);

                FormOrder form = new FormOrder(id);
                form.ShowDialog();

                ShowOrders();
            }
        }

        // Загрузка всех данных о заказе
        private void FormViewAllOrders_Load(object sender, EventArgs e)
        {
            dataGridViewOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewOrders.MultiSelect = false;
            dataGridViewOrders.ReadOnly = true;

            if (onlyMyOrders)
            {
                headline.Text = "Мои заказы";
                label6.Visible = false; // скрываем счетчик
            }

            ShowOrders();
        }
    }
}
