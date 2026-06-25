using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ИС_Raffine.Classes;

namespace ИС_Raffine
{
    public partial class FormMainManagerMenu : Form
    {
        public FormMainManagerMenu()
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
            FormViewAllOrders formViewAllOrders = new FormViewAllOrders(Helper.CurrentEmployeeId);

            this.Hide();
            formViewAllOrders.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения клиентов
        private void button2_Click(object sender, EventArgs e)
        {
            FormViewAllClients formViewAllClients = new FormViewAllClients(Helper.CurrentEmployeeId);
            this.Hide();
            formViewAllClients.ShowDialog();
            this.Show();
        }

        // Переход к окну отображения товаров
        private void buttonCatalog_Click(object sender, EventArgs e)
        {
            FormViewAllProducts formViewAllProducts = new FormViewAllProducts();
            this.Hide();
            formViewAllProducts.ShowDialog();
            this.Show();
        }

        // Переход к окну с диаграммой
        private void buttonChart_Click(object sender, EventArgs e)
        {
            FormChart formChart = new FormChart();
            this.Hide();
            formChart.ShowDialog();
            this.Show();
        }
    }
}
