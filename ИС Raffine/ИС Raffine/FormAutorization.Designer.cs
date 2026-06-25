namespace ИС_Raffine
{
    partial class FormPattern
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPattern));
            this.tableLayoutPanelMain = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelHeader = new System.Windows.Forms.TableLayoutPanel();
            this.buttonNavigation = new System.Windows.Forms.Button();
            this.icon = new System.Windows.Forms.PictureBox();
            this.headline = new System.Windows.Forms.Label();
            this.tableLayoutPanelFooter = new System.Windows.Forms.TableLayoutPanel();
            this.mailFooter = new System.Windows.Forms.Label();
            this.nameFooter = new System.Windows.Forms.Label();
            this.tableLayoutPanelMain.SuspendLayout();
            this.tableLayoutPanelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).BeginInit();
            this.tableLayoutPanelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            this.tableLayoutPanelMain.ColumnCount = 1;
            this.tableLayoutPanelMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelMain.Controls.Add(this.tableLayoutPanelHeader, 0, 0);
            this.tableLayoutPanelMain.Controls.Add(this.tableLayoutPanelFooter, 0, 2);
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
            this.tableLayoutPanelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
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
            this.tableLayoutPanelHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanelFooter_Paint);
            // 
            // buttonNavigation
            // 
            this.buttonNavigation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.buttonNavigation.Font = new System.Drawing.Font("Montserrat", 14F);
            this.buttonNavigation.ForeColor = System.Drawing.Color.White;
            this.buttonNavigation.Location = new System.Drawing.Point(831, 3);
            this.buttonNavigation.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.buttonNavigation.Name = "buttonNavigation";
            this.buttonNavigation.Size = new System.Drawing.Size(267, 95);
            this.buttonNavigation.TabIndex = 0;
            this.buttonNavigation.Text = "НАВИГАЦИЯ";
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
            this.headline.Text = "АВТОРИЗАЦИЯ";
            this.headline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.headline.Click += new System.EventHandler(this.label4_Click);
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
            this.mailFooter.Font = new System.Drawing.Font("Montserrat", 14F);
            this.mailFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.mailFooter.Location = new System.Drawing.Point(555, 0);
            this.mailFooter.Name = "mailFooter";
            this.mailFooter.Size = new System.Drawing.Size(342, 26);
            this.mailFooter.TabIndex = 1;
            this.mailFooter.Text = "E-mail: kalasnikova.dg@gmail.com";
            // 
            // nameFooter
            // 
            this.nameFooter.AutoSize = true;
            this.nameFooter.Font = new System.Drawing.Font("Montserrat", 14F);
            this.nameFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(109)))), ((int)(((byte)(81)))));
            this.nameFooter.Location = new System.Drawing.Point(3, 0);
            this.nameFooter.Name = "nameFooter";
            this.nameFooter.Size = new System.Drawing.Size(198, 26);
            this.nameFooter.TabIndex = 0;
            this.nameFooter.Text = "Daria_Kalashnikova";
            // 
            // FormPattern
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 577);
            this.Controls.Add(this.tableLayoutPanelMain);
            this.Font = new System.Drawing.Font("Montserrat", 8F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MinimumSize = new System.Drawing.Size(1126, 616);
            this.Name = "FormPattern";
            this.Text = "Raffine";
            this.tableLayoutPanelMain.ResumeLayout(false);
            this.tableLayoutPanelHeader.ResumeLayout(false);
            this.tableLayoutPanelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).EndInit();
            this.tableLayoutPanelFooter.ResumeLayout(false);
            this.tableLayoutPanelFooter.PerformLayout();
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
    }
}

