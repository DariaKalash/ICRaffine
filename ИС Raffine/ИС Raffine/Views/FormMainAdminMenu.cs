using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ИС_Raffine
{
    public partial class FormMainAdminMenu : Form
    {
        public FormMainAdminMenu()
        {
            InitializeComponent();
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Переход к окну отображения всех заказов
        private void button1_Click_1(object sender, EventArgs e)
        {
            FormViewAllOrders formViewAllOrders = new FormViewAllOrders();
            this.Hide();
            formViewAllOrders.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения всех клиентов
        private void button2_Click(object sender, EventArgs e)
        {
            FormViewAllClients formViewAllClients = new FormViewAllClients();
            this.Hide();
            formViewAllClients.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения всех сотрудников
        private void button4_Click(object sender, EventArgs e)
        {
            FormViewAllEmployees formViewAllEmployees = new FormViewAllEmployees();
            this.Hide();
            formViewAllEmployees.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения всех товаров (мебели)
        private void button3_Click(object sender, EventArgs e)
        {
            FormViewAllProducts formViewAllProducts = new FormViewAllProducts();
            this.Hide();
            formViewAllProducts.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения диаграммы
        private void buttonChart_Click(object sender, EventArgs e)
        {
            FormChart formChart = new FormChart();
            this.Hide();
            formChart.ShowDialog();
            this.Show();
        }
    }
}
