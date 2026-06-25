namespace ИС_Raffine
{
    partial class FormMainAdminMenu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainAdminMenu));
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelHeader = new System.Windows.Forms.TableLayoutPanel();
            this.buttonNavigation = new System.Windows.Forms.Button();
            this.icon = new System.Windows.Forms.PictureBox();
            this.headline = new System.Windows.Forms.Label();
            this.tableLayoutPanelFooter = new System.Windows.Forms.TableLayoutPanel();
            this.mailFooter = new System.Windows.Forms.Label();
            this.nameFooter = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.buttonChart = new System.Windows.Forms.Button();
            this.tableLayoutPanelMain.SuspendLayout();
            this.tableLayoutPanelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).BeginInit();
            this.tableLayoutPanelFooter.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 1;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Controls.Add(this.tableLayoutPanelHeader, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.tableLayoutPanelFooter, 0, 2);
            this.tableLayoutPanelMain.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.tableLayoutPanelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelMain.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanelMain.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            this.tableLayoutPanelMain.RowCount = 3;
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 107F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 37F));
            this.tableLayoutPanelMain.Size = new System.Drawing.Size(1110, 577);
            this.tableLayoutPanelMain.TabIndex = 0;
            // 
            // tableLayoutPanelHeader
            // 
            this.tableLayoutPanelHeader.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanelHeader.ColumnCount = 3;
            this.tableLayoutPanelHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 219F));
            this.tableLayoutPanelHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.85617F));
            this.tableLayoutPanelHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.14383F));
            this.tableLayoutPanelHeader.Controls.Add(this.buttonNavigation, 2, 0);
            this.tableLayoutPanelHeader.Controls.Add(this.icon, 0, 0);
            this.tableLayoutPanelHeader.Controls.Add(this.headline, 1, 0);
            this.tableLayoutPanelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelHeader.Location = new System.Drawing.Point(4, 3);
            this.tableLayoutPanelHeader.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tableLayoutPanelHeader.Name = "tableLayoutPanelHeader";
            this.tableLayoutPanelHeader.RowCount = 1;
            this.tableLayoutPanelHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelHeader.Size = new System.Drawing.Size(1102, 101);
            this.tableLayoutPanelHeader.TabIndex = 0;
            // 
            // buttonNavigation
            // 
            this.buttonNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.buttonNavigation.Font = new System.Drawing.Font("Montserrat", 14F);
            this.buttonNavigation.ForeColor = System.Drawing.Color.White;
            this.buttonNavigation.Location = new System.Drawing.Point(847, 15);
            this.buttonNavigation.Margin = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.buttonNavigation.Name = "buttonNavigation";
            this.buttonNavigation.Size = new System.Drawing.Size(235, 71);
            this.buttonNavigation.TabIndex = 0;
            this.buttonNavigation.Text = "К АВТОРИЗАЦИИ";
            this.buttonNavigation.UseVisualStyleBackColor = false;
            this.buttonNavigation.Click += new System.EventHandler(this.button1_Click);
            // 
            // icon
            // 
            this.icon.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("icon.BackgroundImage")));
            this.icon.Location = new System.Drawing.Point(4, 3);
            this.icon.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.icon.Name = "icon";
            this.icon.Size = new System.Drawing.Size(100, 89);
            this.icon.TabIndex = 1;
            this.icon.TabStop = false;
            // 
            // headline
            // 
            this.headline.AutoSize = true;
            this.headline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headline.Font = new System.Drawing.Font("Montserrat", 24F);
            this.headline.Location = new System.Drawing.Point(222, 0);
            this.headline.Name = "headline";
            this.headline.Size = new System.Drawing.Size(602, 101);
            this.headline.TabIndex = 2;
            this.headline.Text = "АДМИНИСТРАТОР";
            this.headline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanelFooter
            // 
            this.tableLayoutPanelFooter.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanelFooter.ColumnCount = 2;
            this.tableLayoutPanelFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFooter.Controls.Add(this.mailFooter, 1, 0);
            this.tableLayoutPanelFooter.Controls.Add(this.nameFooter, 0, 0);
            this.tableLayoutPanelFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelFooter.Location = new System.Drawing.Point(3, 543);
            this.tableLayoutPanelFooter.Name = "tableLayoutPanelFooter";
            this.tableLayoutPanelFooter.RowCount = 1;
            this.tableLayoutPanelFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanelFooter.Size = new System.Drawing.Size(1104, 31);
            this.tableLayoutPanelFooter.TabIndex = 1;
            // 
            // mailFooter
            // 
            this.mailFooter.AutoSize = true;
            this.mailFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mailFooter.Font = new System.Drawing.Font("Montserrat", 14F);
            this.mailFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.mailFooter.Location = new System.Drawing.Point(555, 0);
            this.mailFooter.Name = "mailFooter";
            this.mailFooter.Size = new System.Drawing.Size(546, 31);
            this.mailFooter.TabIndex = 1;
            this.mailFooter.Text = "E-mail: kalasnikova.dg@gmail.com";
            this.mailFooter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nameFooter
            // 
            this.nameFooter.AutoSize = true;
            this.nameFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameFooter.Font = new System.Drawing.Font("Montserrat", 14F);
            this.nameFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.nameFooter.Location = new System.Drawing.Point(3, 0);
            this.nameFooter.Name = "nameFooter";
            this.nameFooter.Size = new System.Drawing.Size(546, 31);
            this.nameFooter.TabIndex = 0;
            this.nameFooter.Text = "Daria_Kalashnikova";
            this.nameFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.buttonChart, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.button1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.button2, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.button3, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.button4, 1, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 110);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1104, 427);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Font = new System.Drawing.Font("Montserrat", 14F);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(220, 71);
            this.button1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(607, 51);
            this.button1.TabIndex = 0;
            this.button1.Text = "ВСЕ ЗАКАЗЫ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Font = new System.Drawing.Font("Montserrat", 14F);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(220, 132);
            this.button2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(607, 51);
            this.button2.TabIndex = 1;
            this.button2.Text = "ВСЕ КЛИЕНТЫ";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.Font = new System.Drawing.Font("Montserrat", 14F);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(220, 193);
            this.button3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(607, 51);
            this.button3.TabIndex = 2;
            this.button3.Text = "КАТАЛОГ МЕБЕЛИ";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.button4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button4.Font = new System.Drawing.Font("Montserrat", 14F);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(220, 254);
            this.button4.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(607, 51);
            this.button4.TabIndex = 3;
            this.button4.Text = "ВСЕ СОТРУДНИКИ";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // buttonChart
            // 
            this.buttonChart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.buttonChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonChart.Font = new System.Drawing.Font("Montserrat", 14F);
            this.buttonChart.ForeColor = System.Drawing.Color.White;
            this.buttonChart.Location = new System.Drawing.Point(220, 314);
            this.buttonChart.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
            this.buttonChart.Name = "buttonChart";
            this.buttonChart.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.buttonChart.Size = new System.Drawing.Size(607, 52);
            this.buttonChart.TabIndex = 26;
            this.buttonChart.Text = "СТАТИСТИКА ПО ТОВАРУ";
            this.buttonChart.UseVisualStyleBackColor = false;
            this.buttonChart.Click += new System.EventHandler(this.buttonChart_Click);
            // 
            // FormMainAdminMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 577);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.Font = new System.Drawing.Font("Montserrat", 8F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(1126, 616);
            this.Name = "FormMainAdminMenu";
            this.Text = "Raffine";
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelHeader.ResumeLayout(false);
            this.tableLayoutPanelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).EndInit();
            this.tableLayoutPanelFooter.ResumeLayout(false);
            this.tableLayoutPanelFooter.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelMain;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelHeader;
        private System.Windows.Forms.Button buttonNavigation;
        private System.Windows.Forms.PictureBox icon;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelFooter;
        private System.Windows.Forms.Label mailFooter;
        private System.Windows.Forms.Label nameFooter;
        private System.Windows.Forms.Label headline;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button buttonChart;
    }
}

