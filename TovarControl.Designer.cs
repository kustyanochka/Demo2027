namespace Demo2027
{
    partial class TovarControl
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TovarControl));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelProizv = new System.Windows.Forms.Label();
            this.labelCategory = new System.Windows.Forms.Label();
            this.labelKolich = new System.Windows.Forms.Label();
            this.labelSostav = new System.Windows.Forms.Label();
            this.labelCost = new System.Windows.Forms.Label();
            this.buttonProsmotr = new System.Windows.Forms.Button();
            this.labelOldCost = new System.Windows.Forms.Label();
            this.labelRazmer = new System.Windows.Forms.Label();
            this.labelColvo = new System.Windows.Forms.Label();
            this.buttonDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(12, 18);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(155, 142);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // labelProizv
            // 
            this.labelProizv.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelProizv.Location = new System.Drawing.Point(256, 18);
            this.labelProizv.Name = "labelProizv";
            this.labelProizv.Size = new System.Drawing.Size(473, 22);
            this.labelProizv.TabIndex = 1;
            this.labelProizv.Text = "Производство     ||   Наименование";
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCategory.Location = new System.Drawing.Point(198, 51);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(83, 21);
            this.labelCategory.TabIndex = 3;
            this.labelCategory.Text = "Категория";
            // 
            // labelKolich
            // 
            this.labelKolich.AutoSize = true;
            this.labelKolich.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelKolich.Location = new System.Drawing.Point(198, 90);
            this.labelKolich.Name = "labelKolich";
            this.labelKolich.Size = new System.Drawing.Size(93, 21);
            this.labelKolich.TabIndex = 4;
            this.labelKolich.Text = "Количество";
            // 
            // labelSostav
            // 
            this.labelSostav.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSostav.Location = new System.Drawing.Point(195, 123);
            this.labelSostav.Name = "labelSostav";
            this.labelSostav.Size = new System.Drawing.Size(533, 37);
            this.labelSostav.TabIndex = 5;
            this.labelSostav.Text = "Состав";
            // 
            // labelCost
            // 
            this.labelCost.AutoSize = true;
            this.labelCost.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCost.Location = new System.Drawing.Point(738, 107);
            this.labelCost.Name = "labelCost";
            this.labelCost.Size = new System.Drawing.Size(47, 21);
            this.labelCost.TabIndex = 6;
            this.labelCost.Text = "Цена";
            this.labelCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonProsmotr
            // 
            this.buttonProsmotr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(178)))), ((int)(((byte)(175)))));
            this.buttonProsmotr.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonProsmotr.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonProsmotr.Location = new System.Drawing.Point(693, 3);
            this.buttonProsmotr.Name = "buttonProsmotr";
            this.buttonProsmotr.Size = new System.Drawing.Size(144, 30);
            this.buttonProsmotr.TabIndex = 7;
            this.buttonProsmotr.Text = "Просмотр";
            this.buttonProsmotr.UseVisualStyleBackColor = false;
            this.buttonProsmotr.Click += new System.EventHandler(this.buttonProsmotr_Click);
            // 
            // labelOldCost
            // 
            this.labelOldCost.AutoSize = true;
            this.labelOldCost.Font = new System.Drawing.Font("Calibri", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOldCost.ForeColor = System.Drawing.Color.Black;
            this.labelOldCost.Location = new System.Drawing.Point(738, 86);
            this.labelOldCost.Name = "labelOldCost";
            this.labelOldCost.Size = new System.Drawing.Size(47, 21);
            this.labelOldCost.TabIndex = 8;
            this.labelOldCost.Text = "Цена";
            this.labelOldCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelRazmer
            // 
            this.labelRazmer.AutoSize = true;
            this.labelRazmer.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRazmer.Location = new System.Drawing.Point(413, 90);
            this.labelRazmer.Name = "labelRazmer";
            this.labelRazmer.Size = new System.Drawing.Size(47, 21);
            this.labelRazmer.TabIndex = 9;
            this.labelRazmer.Text = "Цена";
            this.labelRazmer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelColvo
            // 
            this.labelColvo.AutoSize = true;
            this.labelColvo.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelColvo.Location = new System.Drawing.Point(558, 90);
            this.labelColvo.Name = "labelColvo";
            this.labelColvo.Size = new System.Drawing.Size(47, 21);
            this.labelColvo.TabIndex = 10;
            this.labelColvo.Text = "Цена";
            this.labelColvo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonDelete
            // 
            this.buttonDelete.BackColor = System.Drawing.Color.Red;
            this.buttonDelete.Font = new System.Drawing.Font("Calibri", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDelete.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonDelete.Location = new System.Drawing.Point(693, 39);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(144, 30);
            this.buttonDelete.TabIndex = 11;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // TovarControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.labelColvo);
            this.Controls.Add(this.labelRazmer);
            this.Controls.Add(this.labelOldCost);
            this.Controls.Add(this.labelCost);
            this.Controls.Add(this.buttonProsmotr);
            this.Controls.Add(this.labelProizv);
            this.Controls.Add(this.labelSostav);
            this.Controls.Add(this.labelKolich);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "TovarControl";
            this.Size = new System.Drawing.Size(840, 178);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelProizv;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Label labelKolich;
        private System.Windows.Forms.Label labelSostav;
        private System.Windows.Forms.Label labelCost;
        private System.Windows.Forms.Button buttonProsmotr;
        private System.Windows.Forms.Label labelOldCost;
        private System.Windows.Forms.Label labelRazmer;
        private System.Windows.Forms.Label labelColvo;
        private System.Windows.Forms.Button buttonDelete;
    }
}
