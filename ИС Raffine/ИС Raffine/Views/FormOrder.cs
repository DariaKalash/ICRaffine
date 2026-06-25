using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ИС_Raffine.Classes;
using Word = Microsoft.Office.Interop.Word;

namespace ИС_Raffine
{
    public partial class FormOrder: Form
    {
        int orderId = -1;

        public FormOrder()
        {
            InitializeComponent();
            this.Load += FormOrder_Load;
        }

        // отображение у менеджера только его заказов
        public FormOrder(int id)
        {
            InitializeComponent();
            orderId = id;
            this.Load += FormOrder_Load;
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Загрузка данных о заказе
        private void FormOrder_Load(object sender, EventArgs e)
        {
            dataGridViewItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewItems.MultiSelect = false;
            dataGridViewItems.ReadOnly = true;

            LoadStatuses();
            LoadOrderItems();
            LoadClients();
            LoadManagers();
            LoadStatuses();
            LoadProducts();

            if (orderId == -1)
            {
                labelTitle.Text = "Добавить заказ";
                labelIdValue.Text = "Будет создан автоматически";
                textBoxDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            }
            else
            {
                labelTitle.Text = "Редактировать заказ";
                LoadOrder();
            }
        }

        // Отображение составляющих заказа в таблице с мебелью
        private void LoadOrderItems()
        {
            string sql = @"
        SELECT 
            p.productId,
            p.productName,
            p.price,
            oi.quantity,
            (p.price * oi.quantity) AS total
        FROM OrderItem oi
        JOIN Product p ON oi.productId = p.productId
        WHERE oi.orderId = @id
    ";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", orderId);

            SqlDataReader reader = Helper.Command.ExecuteReader();

            dataGridViewItems.Rows.Clear();

            while (reader.Read())
            {
                dataGridViewItems.Rows.Add(
                    reader["productId"],
                    reader["productName"],
                    reader["price"],
                    reader["quantity"],
                    reader["total"]
                );
            }

            reader.Close();
        }

        // Загрузка данных о товаре, который учавствует в сделке
        private void LoadProducts()
        {
            string sql = "SELECT productId, productName FROM Product";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            SqlDataReader reader = Helper.Command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);
            reader.Close();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Нет товаров в базе");
            }

            comboBoxProduct.DataSource = dt;
            comboBoxProduct.DisplayMember = "productName";
            comboBoxProduct.ValueMember = "productId";
        }


        // Загрурзка статуса заказа
        private void LoadStatuses()
        {
            string sql = "SELECT statusId, statusName FROM OrderStatus";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            SqlDataReader reader = Helper.Command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);
            reader.Close();

            comboBoxStatus.DataSource = dt;
            comboBoxStatus.DisplayMember = "statusName";
            comboBoxStatus.ValueMember = "statusId";
        }

        // Загрузка данных о самом заказе (в поля с данными заказа)
        private void LoadOrder()
        {
            string sql =
                @"SELECT 
            o.orderId,
            o.orderDate,
            o.totalAmount,
            o.clientId,
            o.employeeId,
            o.statusId
        FROM [Order] o
        JOIN Client c ON o.clientId = c.clientId
        JOIN Employee e ON o.employeeId = e.employeeId
        WHERE o.orderId = @id";

            LoadClients();
            LoadManagers();
            LoadStatuses();

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", orderId);

            SqlDataReader reader = Helper.Command.ExecuteReader();

            if (reader.Read())
            {
                labelIdValue.Text = reader["orderId"].ToString();
                textBoxDate.Text = Convert.ToDateTime(reader["orderDate"]).ToString("yyyy-MM-dd");
                textBoxAmount.Text = reader["totalAmount"].ToString();

                comboBoxClient.SelectedValue = reader["clientId"];
                comboBoxManager.SelectedValue = reader["employeeId"];

                comboBoxStatus.SelectedValue = reader["statusId"];
            }

            reader.Close();
        }

        // Сохранение всех изменений заказа с проверками
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(textBoxAmount.Text, out decimal amount))
            {
                MessageBox.Show("Некорректная сумма");
                return;
            }

            if (!DateTime.TryParse(textBoxDate.Text, out DateTime date))
            {
                MessageBox.Show("Некорректная дата");
                return;
            }

            if (orderId == -1)
                AddOrder(date, amount);
            else
                UpdateOrder(date, amount);

            this.Close();
        }
        
        // Загрузка клиентов мебельного салона в комбо бокс для отображения учавстия в сделке
        private void LoadClients()
        {
            string sql = "SELECT clientId, fullName FROM Client";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            SqlDataReader reader = Helper.Command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);
            reader.Close();

            comboBoxClient.DataSource = dt;
            comboBoxClient.DisplayMember = "fullName";
            comboBoxClient.ValueMember = "clientId";
        }

        // Загрузка менеджера заказа в соответсвии с активной ролью и аккаунтом
        private void LoadManagers()
        {
            string sql;

            if (Helper.CurrentRole == "Manager")
            {
                // менеджер видит только себя
                sql = @"SELECT employeeId, fullName 
                FROM Employee
                WHERE employeeId = @id";

                Helper.Command.Parameters.Clear();
                Helper.Command.CommandText = sql;
                Helper.Command.Parameters.AddWithValue("@id", Helper.CurrentEmployeeId);
            }
            else
            {
                // админ видит всех менеджеров
                sql = @"SELECT employeeId, fullName 
                FROM Employee
                WHERE roleId = 2";

                Helper.Command.Parameters.Clear();
                Helper.Command.CommandText = sql;
            }

            SqlDataReader reader = Helper.Command.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);
            reader.Close();

            comboBoxManager.DataSource = dt;
            comboBoxManager.DisplayMember = "fullName";
            comboBoxManager.ValueMember = "employeeId";
        }

        // Добавление заказа
        private void AddOrder(DateTime date, decimal amount)
        {
            int clientId = Convert.ToInt32(comboBoxClient.SelectedValue);
            int employeeId = Convert.ToInt32(comboBoxManager.SelectedValue);

            string getIdSql = "SELECT ISNULL(MAX(orderId),0)+1 FROM [Order]";
            Helper.Command.CommandText = getIdSql;
            Helper.Command.Parameters.Clear();

            int newId = Convert.ToInt32(Helper.Command.ExecuteScalar());

            string sql =
                @"INSERT INTO [Order]
        (orderId, orderDate, clientId, employeeId, totalAmount, statusId)
        VALUES
        (@id, @date, @client, @employee, @amount, @status)";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", newId);
            Helper.Command.Parameters.AddWithValue("@date", date);
            Helper.Command.Parameters.AddWithValue("@client", clientId);
            Helper.Command.Parameters.AddWithValue("@employee", employeeId);
            Helper.Command.Parameters.AddWithValue("@amount", amount);
            Helper.Command.Parameters.AddWithValue("@status", comboBoxStatus.SelectedValue);

            Helper.Command.ExecuteNonQuery();
        }

        //Обновление данных заказа
        private void UpdateOrder(DateTime date, decimal amount)
        {
            int clientId = Convert.ToInt32(comboBoxClient.SelectedValue);
            int employeeId = Convert.ToInt32(comboBoxManager.SelectedValue);

            string sql =
                @"UPDATE [Order]
          SET orderDate = @date,
              clientId = @client,
              employeeId = @employee,
              totalAmount = @amount,
              statusId = @status
          WHERE orderId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", orderId);
            Helper.Command.Parameters.AddWithValue("@date", date);
            Helper.Command.Parameters.AddWithValue("@client", clientId);
            Helper.Command.Parameters.AddWithValue("@employee", employeeId);
            Helper.Command.Parameters.AddWithValue("@amount", amount);
            Helper.Command.Parameters.AddWithValue("@status", comboBoxStatus.SelectedValue);

            Helper.Command.ExecuteNonQuery();
        }

        // Обнрвление цены (когда добавляют или удаляют товар, учавствующий в сбелке)
        private void UpdateOrderAmount()
        {
            string sql = @"
        SELECT SUM(p.price * oi.quantity)
        FROM OrderItem oi
        JOIN Product p ON oi.productId = p.productId
        WHERE oi.orderId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", orderId);

            object result = Helper.Command.ExecuteScalar();

            decimal total = result != DBNull.Value ? Convert.ToDecimal(result) : 0;

            textBoxAmount.Text = total.ToString();

            // обновим в БД
            string update = "UPDATE [Order] SET totalAmount = @sum WHERE orderId = @id";

            Helper.Command.CommandText = update;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@sum", total);
            Helper.Command.Parameters.AddWithValue("@id", orderId);

            Helper.Command.ExecuteNonQuery();
        }

        // Метод для работы с договором (вставка данных из заказа в шаблон)
        private void ReplaceSimple(Word.Document doc, string find, string replace)
        {
            foreach (Word.Range storyRange in doc.StoryRanges)
            {
                Word.Range range = storyRange;
                do
                {
                    range.Find.ClearFormatting();
                    range.Find.Replacement.ClearFormatting();

                    object findText = find;
                    object replaceWith = replace;
                    object replaceAll = Word.WdReplace.wdReplaceAll;

                    range.Find.Execute(ref findText,
                        ReplaceWith: ref replaceWith,
                        Replace: ref replaceAll);

                    range = range.NextStoryRange;
                }
                while (range != null);
            }
        }

        // Формирование таблицы с мебелью, учавствующей в сделке для ворд договора
        private void InsertTable(Word.Document doc)
        {
            string sql = @"
        SELECT p.productName, oi.quantity, p.price
        FROM OrderItem oi
        JOIN Product p ON oi.productId = p.productId
        WHERE oi.orderId = @id";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@id", orderId);

            SqlDataReader reader = Helper.Command.ExecuteReader();

            var items = new List<(string name, int qty, decimal price)>();

            while (reader.Read())
            {
                items.Add((
                    reader["productName"].ToString(),
                    Convert.ToInt32(reader["quantity"]),
                    Convert.ToDecimal(reader["price"])
                ));
            }
            reader.Close();

            // ищем {TABLE}
            Word.Range range = doc.Content;
            range.Find.Execute("{TABLE}");

            Word.Table table = doc.Tables.Add(range, items.Count + 1, 5);

            table.Borders.Enable = 1;

            // Заголовки
            table.Cell(1, 1).Range.Text = "№";
            table.Cell(1, 2).Range.Text = "Наименование";
            table.Cell(1, 3).Range.Text = "Кол-во";
            table.Cell(1, 4).Range.Text = "Цена";
            table.Cell(1, 5).Range.Text = "Сумма";

            // Данные
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                int row = i + 2;

                table.Cell(row, 1).Range.Text = (i + 1).ToString();
                table.Cell(row, 2).Range.Text = item.name;
                table.Cell(row, 3).Range.Text = item.qty.ToString();
                table.Cell(row, 4).Range.Text = item.price.ToString("F2");
                table.Cell(row, 5).Range.Text = (item.qty * item.price).ToString("F2");
            }
        }

        // Кнопка создания договора по заказу
        private void buttonContract_Click(object sender, EventArgs e)
        {
            try
            {
                if (orderId == -1)
                {
                    MessageBox.Show("Сначала сохраните заказ");
                    return;
                }

                Word.Application app = new Word.Application();
                app.Visible = false;

                string template = @"C:\Users\kalas\OneDrive\Рабочий стол\КУРСАЧ\Template\contract_template1.docx";
                string path = $@"C:\Users\kalas\OneDrive\Рабочий стол\КУРСАЧ\Contracts\contract_{orderId}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";

                Word.Document doc = app.Documents.Add(template);

                // Вставка таблицы
                InsertTable(doc);
                
                DateTime contractDate = DateTime.Now;
                DateTime orderDate = Convert.ToDateTime(textBoxDate.Text);

                DateTime date = DateTime.Now;

                ReplaceSimple(doc, "{OrderID}", orderId.ToString());
                ReplaceSimple(doc, "{ClientName}", comboBoxClient.Text);
                ReplaceSimple(doc, "{ManagerName}", comboBoxManager.Text);
                ReplaceSimple(doc, "{Total}", textBoxAmount.Text);

                // Дата заказа
                ReplaceSimple(doc, "{OrderDay}", orderDate.Day.ToString());
                ReplaceSimple(doc, "{OrderMonth}", orderDate.Month.ToString());
                ReplaceSimple(doc, "{OrderYear}", orderDate.Year.ToString());

                // Дата договора
                ReplaceSimple(doc, "{Day}", contractDate.Day.ToString());
                ReplaceSimple(doc, "{Month}", contractDate.Month.ToString());
                ReplaceSimple(doc, "{Year}", contractDate.Year.ToString());

                doc.SaveAs(path);
                doc.Close();
                app.Quit();

                MessageBox.Show("Договор создан!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // Добавление мебели для учавстия в сделке
        private void buttonAddItem_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Добавить товар?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            if (orderId == -1)
            {
                MessageBox.Show("Сначала сохраните заказ");
                return;
            }

            int productId = Convert.ToInt32(comboBoxProduct.SelectedValue);

            if (!int.TryParse(textBoxQuantity.Text, out int quantity))
            {
                MessageBox.Show("Некорректное количество");
                return;
            }

            if (comboBoxProduct.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            string getIdSql = "SELECT ISNULL(MAX(itemId),0)+1 FROM OrderItem";
            Helper.Command.CommandText = getIdSql;
            Helper.Command.Parameters.Clear();

            int newItemId = Convert.ToInt32(Helper.Command.ExecuteScalar());

            string sql = @"
        INSERT INTO OrderItem (itemId, orderId, productId, quantity)
        VALUES (@id, @orderId, @productId, @quantity)";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();

            Helper.Command.Parameters.AddWithValue("@id", newItemId);
            Helper.Command.Parameters.AddWithValue("@orderId", orderId);
            Helper.Command.Parameters.AddWithValue("@productId", productId);
            Helper.Command.Parameters.AddWithValue("@quantity", quantity);

            Helper.Command.ExecuteNonQuery();

            LoadOrderItems();

            string updateSql = @"
    UPDATE Product
    SET quantity = quantity - @qty
    WHERE productId = @id";

            Helper.Command.CommandText = updateSql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@qty", quantity);
            Helper.Command.Parameters.AddWithValue("@id", productId);

            Helper.Command.ExecuteNonQuery();

            LoadOrderItems();
            UpdateOrderAmount();
        }

        // Удаление мебели, учавствующей в сделке
        private void buttonDelItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Удалить товар?", "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            if (orderId == -1)
            {
                MessageBox.Show("Сначала сохраните заказ");
                return;
            }

            if (dataGridViewItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар");
                return;
            }

            int productId = Convert.ToInt32(
                dataGridViewItems.SelectedRows[0].Cells[0].Value);

            int quantity = Convert.ToInt32(
                dataGridViewItems.SelectedRows[0].Cells[3].Value);

            // удаляем из заказа
            string sql = @"
        DELETE FROM OrderItem
        WHERE orderId = @orderId AND productId = @productId
    ";

            Helper.Command.CommandText = sql;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@orderId", orderId);
            Helper.Command.Parameters.AddWithValue("@productId", productId);

            Helper.Command.ExecuteNonQuery();

            // возвращаем на склад
            string update = @"
        UPDATE Product
        SET quantity = quantity + @qty
        WHERE productId = @id
    ";

            Helper.Command.CommandText = update;
            Helper.Command.Parameters.Clear();
            Helper.Command.Parameters.AddWithValue("@qty", quantity);
            Helper.Command.Parameters.AddWithValue("@id", productId);

            Helper.Command.ExecuteNonQuery();

            // перезагрузка
            LoadOrderItems();
            UpdateOrderAmount();
        }
    }
}
