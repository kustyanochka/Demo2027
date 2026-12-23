using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Demo2027
{
    public partial class Form1 : Form
    {
        string conDB = "host = localhost; username=postgres;password=postgres;database= demka"; // подключение базы данных
        public List<int> IdProdSales = new List<int>(); //лист для id на которых скидка
        public List<TovarControl> products = new List<TovarControl>();
        public string Category; // переменная для категории
        public List<ClassSales> korzinka = new List<ClassSales>();
        public int IdUser;
        public void OutProd()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.SuspendLayout(); // позволяяет добавлять элементы и каждый раз не перерисовывать

            List<TovarControl> cards = Products(); // вызов метода продукт который загрузит товары из бд и положит их в переменную кард
            foreach (TovarControl product in cards) //перебор всех карточек 
            {
                flowLayoutPanel1.Controls.Add(product); // вывод их в панель
            }
            flowLayoutPanel1.ResumeLayout(); // перерисовка с обновленными данными
        }



        public List<TovarControl> Products()
        {

            using (var con = new NpgsqlConnection(conDB))
            {
                con.Open(); // открываеам БД
                string sql = @"SELECT id_product, cat, image, nametovar, proizv, sostav, cost, 
                                SUM (stock.kolvo) AS total_quantity, opis,podcat.podcat
                               	FROM public.product
	                            join public.category ON category.id_cat = product.cat_fk
	                            join public.proizv ON proizv.id_proizv = product.proizv_fk
								join podcat ON podcat.id_podcat = product.podcat_fk
	                            join public.stock ON stock.nametovar_fk = product.id_product
	                        group by id_product, cat, image, nametovar, proizv, sostav, cost, 
                                 opis,podcat.podcat";
                using (var cmd = new NpgsqlCommand(sql, con)) // отправка запроса в бд
                using (var reader = cmd.ExecuteReader()) // овтет от бд
                {
                    while (reader.Read()) // цикл, пока есть новый товар выпоолнять код ниже
                    {
                        var product = new TovarControl // создается новая карточка, в котрую берутся данные с колонок по индексации
                        {
                            IdProd = reader.GetInt32(0),
                            Category = reader.GetString(1),
                            Photo = reader.IsDBNull(2) ? "picture.png" : reader.GetString(2), // если картинки нет то ставится заглушка, если есть берутся данные из бд
                            NameProd = reader.GetString(3),
                            Proiz = reader.GetString(4),
                            Sostav = reader.GetString(5),
                            Cost = reader.GetDecimal(6),
                            TotalQuantity = reader.GetInt32(7),
                            Opis = reader.GetString(8),
                            Podcat = reader.GetString(9)
                        };

                        if (IdProdSales.Contains(product.IdProd)) // если товар по id есть в списке из метода sales, то
                        {
                            product.Cost *= 0.75M; // делается скидка 25%
                            product.OldCost = reader.GetDecimal(6);
                        }
                        product.SetLabels();
                        products.Add(product); // передача карточки в лист продукт
                    }
                }
            }
            return products;
        }


        public List<int> Sales()
        {
            IdProdSales.Clear(); // очищение списка
            using (var con = new NpgsqlConnection(conDB))
            {
                con.Open();
                string sql = @"SELECT nametov_fk
	FROM public.orders
	WHERE date_trunc('month', datazakaz) = (SELECT date_trunc ('month',MAX(datazakaz))  FROM public.orders)
	EXCEPT
	SELECT nametov_fk
	FROM public.orders
	WHERE date_trunc('month', datazakaz) = (SELECT date_trunc ('month', MAX(datazakaz)) - INTERVAL '1 month' FROM public.orders)";
                using (var cmd = new NpgsqlCommand(sql, con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        IdProdSales.Add(reader.GetInt32(0));
                    }
                }
            }
            return IdProdSales;
        }


        ///КОНЕЦ 2 МОДУЛЯ///


        public void SetSizeAndQuan(ClassSales sales)
        {
            korzinka.Add(sales);
        }


        public void CountSales()
        {
            if (korzinka.Count > 0)
            {
                labelCount.Visible = true;
                labelCount.Text = $"({korzinka.Count})";
            }
            else if (korzinka.Count == 0)
            {
                labelCount.Visible = false;
                buttonInsert.Visible = false;
            }
        }

        public void OutSales()
        {
            flowLayoutPanel1.Controls.Clear();
            List<TovarControl> cards = Products();
            for (int i = 0; i < korzinka.Count; i++)
            {
                foreach (TovarControl tovar in cards)
                {
                    if (tovar.IdProd == korzinka[i].IdProd)
                    {
                        TovarControl prodcardsales = new TovarControl()
                        {
                            IdProd = tovar.IdProd,
                            Category = tovar.Category,
                            Sostav = tovar.Sostav,
                            NameProd = tovar.NameProd,
                            Proiz = tovar.Proiz,
                            TotalQuantity = tovar.TotalQuantity,
                            Cost = tovar.Cost,
                            Photo = tovar.Photo
                        };
                        prodcardsales.SetSizeAndQuant(korzinka[i].Sizes, korzinka[i].Quant);
                        prodcardsales.SetLabels();
                        flowLayoutPanel1.Controls.Add(prodcardsales);
                        
                        break;
                    }
                }
            }
        }

      
        public Form1(string Role, string FIO, int IdUser)
        { 
            InitializeComponent();
            this.IdUser = IdUser;
            labelFIO.Text = FIO; 
            labelRole.Text = Role;
            labelCount.Visible = false;
           
            Sales();
            OutProd();
            buttonInsert.Visible = false;
        }
        

        

        private void SearchFiltersAndSorting() // метод поиска сортировки
        {
            string searchText = textBoxPoisk.Text.Trim().ToLower(); // берем текст из текстбокса, убираем пробелы и делаем независимо от регистра чтоб работал
            flowLayoutPanel1.SuspendLayout(); // заморозка панели грубо говоря
            foreach (Control control in flowLayoutPanel1.Controls) // переборв всех карточек в панели
            {
                if (control is TovarControl card)
                {
                    bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                    card.NameProd.ToLower().Contains(searchText) || card.Sostav.ToLower().Contains(searchText); // есди в посике пусто, то показывает все, еслси есть текст то проверяетя с названием товара

                    bool matchesCategory = string.IsNullOrEmpty(Category) ||
                                    card.Category.Equals(Category);          // если категория не выбрана - показываем все, если выбрана - сравниваем с категорией карточки
                    card.Visible = matchesSearch && matchesCategory; // показ картчоки только если подходит по условиям
                }
            }
            if (comboBoxCost.SelectedIndex >= 0) // проверка выбран ли режим сортирвоки
            {
                var allCards = flowLayoutPanel1.Controls.Cast<TovarControl>().ToList(); // сбор всех карточек в одну кучу
                if (comboBoxCost.SelectedIndex == 1) // если по убыванию
                {
                    allCards = allCards.OrderByDescending(c => c.Cost).ToList(); // берет каждую карточку смотрит цену, после сортировки превращаетв  в список
                }
                else
                {
                    allCards = allCards.OrderBy(c => c.Cost).ToList(); //сортировка по возрасанию
                }
                for (int i = 0; i < allCards.Count; i++) // цикл для перебора карточек 
                {
                    flowLayoutPanel1.Controls.SetChildIndex(allCards[i], i);
                }
            }
            flowLayoutPanel1.ResumeLayout(); // разморозка панели
        }

        private void buttonTovar_Click(object sender, EventArgs e)
        {
            buttonInsert.Visible = false;
            NpgsqlConnection.ClearAllPools(); // сбрасывает старые соединения с бд
            products.Clear();
            IdProdSales.Clear();
            Sales();
            OutProd();
        }

        private void textBoxPoisk_TextChanged(object sender, EventArgs e)
        {
            SearchFiltersAndSorting();
        }

        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxCategory.SelectedIndex == 0)
            {
                Category = "";
                textBoxPoisk.Clear();
                comboBoxCost.SelectedIndex = -1;
                SearchFiltersAndSorting();
            }
            else
            {
                Category = comboBoxCategory.SelectedItem?.ToString()?? "";
                SearchFiltersAndSorting();
            }
        }
        private void comboBoxCost_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchFiltersAndSorting();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OutSales(); //КОРЗИНА КНОПКА
            buttonInsert.Visible = true;
            CountSales();
        }

        public void InsertOrder()
        {
            try 
            { 
            int nomerzakaz = 0;
            NpgsqlConnection con = new NpgsqlConnection(conDB);
            con.Open();
            string sql = @"SELECT MAX(nomzakaz) 
	                       FROM public.orders;";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, con);
            nomerzakaz = (int)cmd.ExecuteScalar() + 1;
            con.Close();
            con.Open();
            NpgsqlTransaction tran = con.BeginTransaction();
            string insert = @"INSERT INTO public.orders(
	 nomzakaz, datazakaz, fio_fk, cat_fk, nametov_fk, proiz_fk, size_fk, kolvo, cost)
	VALUES (
	@nom, 
	@date_z, 
	@users, 
	(SELECT id_cat FROM public.category WHERE category.cat = @cat), 
	@prod,
	(select proizv.id_proizv from proizv where proizv.proizv = @proizv),
	(select sizes.id_size from sizes where sizes.size = @size),
	@kolvo,
	@price);";
            NpgsqlCommand cmdinsert = new NpgsqlCommand(insert, con, tran);
            foreach (TovarControl prod in flowLayoutPanel1.Controls)
            {
                cmdinsert.Parameters.Clear();
                cmdinsert.Parameters.AddWithValue("nom", nomerzakaz);
                cmdinsert.Parameters.AddWithValue("date_z", DateTime.UtcNow);
                cmdinsert.Parameters.AddWithValue("users", IdUser);
                cmdinsert.Parameters.AddWithValue("cat", prod.Category);
                cmdinsert.Parameters.AddWithValue("prod", prod.IdProd);
                cmdinsert.Parameters.AddWithValue("proizv", prod.Proiz);
                cmdinsert.Parameters.AddWithValue("size", prod.CurrentSize);
                cmdinsert.Parameters.AddWithValue("kolvo", prod.CurrentQuant);
                cmdinsert.Parameters.AddWithValue("price", prod.Cost * prod.CurrentQuant );
                cmdinsert.ExecuteNonQuery();
            }
            tran.Commit();
            MessageBox.Show($"Заказ успешно оформлен, Ваш номер заказа:   {nomerzakaz}  ", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (PostgresException pex)
            {
             MessageBox.Show($"Вы превысили допустимый лимит по количеству на складе {pex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
             korzinka.Clear();
             OutProd();
            }
        catch (Exception ex)
        {
         MessageBox.Show($"Ошибка покдлючения к БД {ex.Message}", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
      }

        private void buttonInsert_Click(object sender, EventArgs e)
        {
            InsertOrder();
            OutProd();
            korzinka.Clear();
            CountSales();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Autorizacia auth = new Autorizacia();
            auth.ShowDialog();
            this.Close();
        }
      
    }
  }

