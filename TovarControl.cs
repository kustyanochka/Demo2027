using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo2027
{
    public partial class TovarControl : UserControl
    {
        public int IdProd;
        public string NameProd; // обьявляем переменные чтоб дальше в них данные запихать
        public string Category;
        public decimal Cost;
        public decimal OldCost;
        public string Sostav;
        public int TotalSize;
        public int TotalQuantity;
        public string Proiz;
        public string Photo;
        public string Opis;
        public string Podcat;
      
        
        public TovarControl()
        {
            InitializeComponent();
            labelOldCost.Visible = false;
            buttonDelete.Visible = false;
            labelColvo.Visible = false;
            labelRazmer.Visible = false;
        }
        

        public double Razmer;
        public int Colvo;

        public int CurrentQuant;
        public double CurrentSize;
        public void SetSizeAndQuant(double razmer, int colvo)
        {
            buttonProsmotr.Visible = false;
            CurrentQuant = colvo;
            CurrentSize = razmer;
            buttonDelete.Visible = true;
            labelColvo.Visible = true;
            labelRazmer.Visible = true;
            this.Razmer = razmer;
            this.Colvo = colvo;
            labelColvo.Text = "Количество: " + colvo.ToString() + " шт.";
            labelRazmer.Text = "Размер: " +razmer.ToString();
        }
        public void SetLabels()  // метод заполнения данными лейблов
        {
            labelProizv.Text = $@"{Proiz} | {NameProd}"; // обращаемся к текстовой части лейбла и вставляем переменные 
            labelCategory.Text = $@" Категория :  {Category}";
            labelKolich.Text = TotalQuantity > 5 ? "Товаров на складе: много" : "Товаров на складе: мало"; // проверяется условие - если больше 5 - то много, если меньше - мало
            labelSostav.Text = "Состав: " + Sostav;
            if (OldCost != 0)
            {
                labelOldCost.Visible = true;
                labelCost.Text = "Цена: " + Decimal.Round(Cost, 2).ToString() + "\n Скидка 25%"; // округление числа до 2х знаков после запятой и перевод в строкове значение
                labelOldCost.Text = "Цена: " + Decimal.Round(OldCost, 2).ToString();
                labelCost.ForeColor = Color.Red;
            }
            else 
            {
                labelCost.Text = "Цена: " + Decimal.Round(Cost, 2).ToString();
                labelOldCost.Visible = false;
            }

                pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, @"../../Properties", Photo); 
            if (TotalQuantity <= 3)
            {
                this.BackColor = ColorTranslator.FromHtml("#FF8080");  // изменениие цвета карточки при выполнении условий
            }
        }

        private void buttonProsmotr_Click(object sender, EventArgs e)
        {
            AddForm addForm = new AddForm(this);
            addForm.ShowDialog();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            Form1 main = (Form1)Application.OpenForms["Form1"];
            main.korzinka.RemoveAt(this.Parent.Controls.IndexOf(this));

            this.Parent.Controls.Remove(this);
            main.CountSales();
        }
    }
}
