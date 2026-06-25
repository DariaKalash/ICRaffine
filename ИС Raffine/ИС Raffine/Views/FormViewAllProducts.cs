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
    public partial class FormViewAllProducts : Form
    {
        public FormViewAllProducts()
        {
            InitializeComponent();
            ShowProducts();
        }

        // Отображение всех данных о товаре
        private void ShowProducts()
        {
            string sql =
            @"SELECT 
                productId,
                productName,
                price,
                quantity
              FROM Product
              WHERE 1 = 1";

            Helper.Command.Parameters.Clear();

            // Фильтр по ID
            if (textBoxId.Text.Trim() != "")
            {
                if (int.TryParse(textBoxId.Text.Trim(), out int id))
                {
                    sql += " AND productId = @id";
                    Helper.Command.Parameters.AddWithValue("@id", id);
                }
            }

            // Фильтр по названию
            if (textBoxName.Text.Trim() != "")
            {
                sql += " AND productName LIKE @name";
                Helper.Command.Parameters.AddWithValue("@name",
                    "%" + textBoxName.Text.Trim() + "%");
            }

            try
            {
                Helper.Command.CommandText = sql;

                SqlDataReader reader = Helper.Command.ExecuteReader();

                dataGridViewProducts.Rows.Clear();
                int row = 0;

                while (reader.Read())
                {
                    dataGridViewProducts.Rows.Add();
                    dataGridViewProducts.Rows[row].Cells[0].Value = reader["productId"];
                    dataGridViewProducts.Rows[row].Cells[1].Value = reader["productName"];
                    dataGridViewProducts.Rows[row].Cells[2].Value = reader["price"];
                    dataGridViewProducts.Rows[row].Cells[3].Value = reader["quantity"];
                    row++;
                }

                labelCount.Text = row.ToString();
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // вызов поиска по id
        private void textBoxId_TextChanged(object sender, EventArgs e)
        {
            ShowProducts();
        }
        
        // вызов поиска по названию
        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            ShowProducts();
        }

        // Загрузка окна с данными о товарах
        private void FormViewAllClients_Load(object sender, EventArgs e)
        {
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.MultiSelect = false;
            dataGridViewProducts.ReadOnly = true;

            ShowProducts();
        }

        // Открытие окна добавления товара
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormProduct form = new FormProduct();
            form.ShowDialog();
            ShowProducts();
        }

        // Открытие окна прсомотра товара
        private void buttonShow_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewProducts.SelectedRows[0].Cells[0].Value);

                FormProduct form = new FormProduct(id, true);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите товар");
            }
        }

        // Двойной клиек в таблице открывает окно с просмотром данных о товаре
        private void dataGridViewClients_DoubleClick(object sender, EventArgs e)
        {
            buttonShow_Click(sender, e);
        }

        // Открытие окна редактирования данных о товаре
        private void buttonEdit_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewProducts.SelectedRows[0].Cells[0].Value);

                FormProduct form = new FormProduct(id);
                form.ShowDialog();

                ShowProducts();
            }
            else
            {
                MessageBox.Show("Выберите товар");
            }
        }

        // Открытие окна просмотра даннных о товаре без редактирования
        private void buttonShow_Click_1(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(
                    dataGridViewProducts.SelectedRows[0].Cells[0].Value);

                FormProduct form = new FormProduct(id, true);
                form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите товар");
            }
        }
    }
}
