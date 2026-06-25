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

namespace ИС_Raffine
{
    public partial class FormProduct : Form
    {
        int productId = -1;
        bool isViewMode = false;

        public FormProduct()
        {
            InitializeComponent();
            this.Load += FormProduct_Load;
        }

        public FormProduct(int id)
        {
            InitializeComponent();
            productId = id;
            this.Load += FormProduct_Load;
        }

        public FormProduct(int id, bool viewMode)
        {
            InitializeComponent();
            productId = id;
            isViewMode = viewMode;
            this.Load += FormProduct_Load;
        }

        int mode;

        // галерея
        List<Image> listImage;
        int countPhoto, currentPhoto;

        byte[] photoBytes;
        Image bitPhoto;
        MemoryStream stream;

        // БД
        SqlDataAdapter adapterProduct;
        DataTable dtProduct;
        DataRow drProduct;
        int number;

        // Закрытие текущего окна
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Сохраныем данные по товару
        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveProduct();

            if (mode == 1)
            {
                // обновляем таблицу из БД, чтобы получить реальный ID
                dtProduct.Clear();
                adapterProduct.Fill(dtProduct);

                productId = Convert.ToInt32(
                    dtProduct.Rows[dtProduct.Rows.Count - 1]["productId"]);
            }

            SaveGallery();

            MessageBox.Show("Сохранено");
            this.Close();
        }

        // Удаляем фото товара
        private void buttonDeletePhoto_Click(object sender, EventArgs e)
        {
            if (countPhoto > 0)
            {
                listImage.RemoveAt(currentPhoto);
                countPhoto--;

                if (currentPhoto > 0) currentPhoto--;

                if (countPhoto == 0)
                {
                    pictureBoxGallery.Image = null;
                }
                else
                {
                    pictureBoxGallery.Image = listImage[currentPhoto];
                }

                labelGallery.Text = $"{currentPhoto + 1}/{countPhoto}";
            }
        }

        // Сдвигаемся влево по галереи
        private void buttonLeft_Click(object sender, EventArgs e)
        {
            if (currentPhoto > 0)
            {
                currentPhoto--;
                pictureBoxGallery.Image = listImage[currentPhoto];
            }

            labelGallery.Text = $"{currentPhoto + 1}/{countPhoto}";
        }

        // Сдвигаемся вправо по галереи
        private void buttonRight_Click(object sender, EventArgs e)
        {
            if (currentPhoto < countPhoto - 1)
            {
                currentPhoto++;
                pictureBoxGallery.Image = listImage[currentPhoto];
            }

            labelGallery.Text = $"{currentPhoto + 1}/{countPhoto}";
        }

        // Добавляем фото в галерею
        private void buttonAddPhoto_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string file = openFileDialog1.FileName;
                Image img = Bitmap.FromFile(file);

                pictureBoxGallery.Image = img;

                listImage.Add(img);
                countPhoto++;

                currentPhoto = countPhoto - 1;
                pictureBoxGallery.Image = img;

                labelGallery.Text = $"{currentPhoto + 1}/{countPhoto}";
            }
        }

        // Метод сохранения данных о товаре
        private void SaveProduct()
        {
            if (mode == 1)
            {
                drProduct = dtProduct.NewRow();
            }

            drProduct["productName"] = textBoxFullName.Text;
            drProduct["price"] = Convert.ToDecimal(textBoxPrice.Text);
            drProduct["quantity"] = Convert.ToInt32(textBoxQuantity.Text);

            if (mode == 1)
                dtProduct.Rows.Add(drProduct);
            else
                for (int i = 0; i < dtProduct.Columns.Count; i++)
                    dtProduct.Rows[number][i] = drProduct[i];

            SqlCommandBuilder builder = new SqlCommandBuilder(adapterProduct);
            adapterProduct.Update(dtProduct);
        }

        // Метод сохранения гарелеи в бд
        private void SaveGallery()
        {
            if (listImage == null)
                return;

            // удалить старые фото
            string delete = $"DELETE FROM ProductPhoto WHERE productId = {productId}";
            Helper.Command.CommandText = delete;
            Helper.Command.ExecuteNonQuery();

            string sql = "SELECT * FROM ProductPhoto";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, Helper.Connection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dt.Clear();

            foreach (Image img in listImage)
            {
                DataRow row = dt.NewRow();

                row["productId"] = productId;

                MemoryStream ms = new MemoryStream();
                // универсальный формат
                img.Save(ms, img.RawFormat);
                //img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                row["photo"] = ms.ToArray();

                dt.Rows.Add(row);
            }

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.Update(dt);
        }

        // Вызов методов и загрузка данных при загрузке окна
        private void FormProduct_Load(object sender, EventArgs e)
        {
            listImage = new List<Image>();
            currentPhoto = 0;
            countPhoto = 0;

            string sql = "SELECT * FROM Product";
            adapterProduct = new SqlDataAdapter(sql, Helper.Connection);

            dtProduct = new DataTable();
            adapterProduct.Fill(dtProduct);

            if (productId == -1)
            {
                // добавление
                mode = 1;
                labelTitle.Text = "Добавить товар";
                labelIdValue.Text = "Авто";
            }
            else
            {
                // поиск строки
                for (int i = 0; i < dtProduct.Rows.Count; i++)
                {
                    if ((int)dtProduct.Rows[i]["productId"] == productId)
                    {
                        number = i;
                        break;
                    }
                }

                drProduct = dtProduct.Rows[number];

                // заполнение
                labelIdValue.Text = drProduct["productId"].ToString();
                textBoxFullName.Text = drProduct["productName"].ToString();
                textBoxPrice.Text = drProduct["price"].ToString();
                textBoxQuantity.Text = drProduct["quantity"].ToString();

                LoadGallery();

                if (isViewMode)
                {
                    mode = 0;
                    labelTitle.Text = "Просмотр товара";

                    textBoxFullName.Enabled = false;
                    textBoxPrice.Enabled = false;
                    textBoxQuantity.Enabled = false;

                    buttonSave.Enabled = false;
                    buttonAddPhoto.Enabled = false;
                    buttonDeletePhoto.Enabled = false;
                }
                else
                {
                    mode = 2;
                    labelTitle.Text = "Редактировать товар";
                }
            }
        }

        // Загрузка галереи
        private void LoadGallery()
        {
            listImage = new List<Image>();

            string sql = $"SELECT * FROM ProductPhoto WHERE productId = {productId}";
            SqlDataAdapter adapter = new SqlDataAdapter(sql, Helper.Connection);

            DataTable dt = new DataTable();
            adapter.Fill(dt);

            countPhoto = dt.Rows.Count;
            //чтобы не падало, если нет фото
            if (countPhoto == 0)
            {
                pictureBoxGallery.Image = null;
                labelGallery.Text = "0/0";
                return;
            }

            for (int i = 0; i < countPhoto; i++)
            {
                byte[] bytes = (byte[])dt.Rows[i]["photo"];
                MemoryStream ms = new MemoryStream(bytes);
                Image img = Image.FromStream(ms);

                listImage.Add(img);
            }

            if (countPhoto > 0)
            {
                currentPhoto = 0;
                pictureBoxGallery.Image = listImage[0];
                labelGallery.Text = $"1/{countPhoto}";
            }
            else
            {
                pictureBoxGallery.Image = null;
                labelGallery.Text = "0/0";
            }
        }
    }
}
