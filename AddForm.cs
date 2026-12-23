using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Demo2027
{
    public partial class AddForm : Form
    {

        public int IdProd;
        List<int> Kolvo = new List<int>();
        public AddForm(TovarControl prod)
        {
            InitializeComponent();
            this.IdProd = prod.IdProd;
            labelPodcat.Text = "Подкатегория: " + prod.Podcat;
            labelCategory.Text = "Категория: " + prod.Category;
            labelNameProduct.Text = "Наименование: " + prod.NameProd;
            labelCost.Text = "Цена: " + prod.Cost.ToString();
            labelOpis.Text = "Описание: " + prod.Opis;
            labelSostav.Text = "Состав: " + prod.Sostav;
            labelProiz.Text = "Производитель: " + prod.Proiz;
            pictureBox1.ImageLocation = Path.Combine(Application.StartupPath, @"../../Properties", prod.Photo);
            SizesAndQuant();
            labelInfo.Visible = false;
        }
        string conDB = "host = localhost; username=postgres;password=postgres;database= demka";

       
        void SizesAndQuant()
        {
            var con = new NpgsqlConnection(conDB);
            con.Open();
            var sql = $@"SELECT sizes.size, kolvo
	FROM public.stock
	join public.sizes ON sizes.id_size = stock.size_fk
	where nametovar_fk = {IdProd}";
            var cmd = new NpgsqlCommand(sql,con);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                comboBoxSize.Items.Add(reader.GetDouble(0));
                Kolvo.Add(reader.GetInt32(1));
            }
        }

        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSize.SelectedIndex >= 0)
            {
                labelInfo.Visible = true;
                numericUpDown1.Maximum = Kolvo[comboBoxSize.SelectedIndex];
                numericUpDown1.Value = 0;
                labelInfo.Text = $"Остатки на складе доступное для заказа: {numericUpDown1.Maximum}";
            }
        }

        private void buttonProsmotr_Click(object sender, EventArgs e)
        {
            if (comboBoxSize.SelectedIndex == -1 || numericUpDown1.Value == 0)
            {
                MessageBox.Show("Пожалуйста, выберите размер и доступное количество по товару", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                ClassSales sales = new ClassSales(IdProd, Convert.ToDouble(comboBoxSize.SelectedItem), (int)numericUpDown1.Value);
                Form1 main = (Form1)Application.OpenForms["Form1"];
                main.SetSizeAndQuan(sales);
                main.CountSales();
                MessageBox.Show($"Успешно добавлен товар в корзинку в размере: {comboBoxSize.SelectedItem.ToString()}  в количестве: {numericUpDown1.Value.ToString()} шт.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information); ;
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
