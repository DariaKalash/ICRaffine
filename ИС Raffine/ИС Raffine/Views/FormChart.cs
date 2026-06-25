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
using System.Windows.Forms.DataVisualization.Charting;
using ИС_Raffine.Classes;

namespace ИС_Raffine
{
    public partial class FormChart : Form
    {
        public FormChart()
        {
            InitializeComponent();
        }

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Загрузка окна с круговой диаграммой популярности товара
        private void FormChart_Load(object sender, EventArgs e)
        {
            string sql = @"
                SELECT 
                    p.productName,
                    COUNT(oi.productId) AS CountProduct
                FROM OrderItem oi
                JOIN Product p ON oi.productId = p.productId
                GROUP BY p.productName
                ORDER BY CountProduct DESC";

            SqlDataAdapter adapter = new SqlDataAdapter(sql, Helper.Connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            chartProducts.Series[0].Points.Clear();

            // показывать значения на диаграмме
            chartProducts.Series[0].IsValueShownAsLabel = true;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];

                // значение (размер сектора)
                chartProducts.Series[0].Points.AddY(row["CountProduct"]);

                // подпись (название товара)
                chartProducts.Series[0].Points[i].LegendText =
                    row["productName"].ToString();
            }
        }
    }
}
