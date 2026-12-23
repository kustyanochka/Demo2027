using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace Demo2027
{
    public partial class Autorizacia : Form
    {
        string connectDB = "host = localhost; Username = postgres; Password = postgres; Port = 5432; Database = demka"; // подключение базы данных
        public Autorizacia()
        {
            InitializeComponent();
        }
        public void Aut() // метод авторизации
        {
            using (NpgsqlConnection con = new NpgsqlConnection(connectDB)) // использование бд
            {
                con.Open();
                var sql = $@"SELECT  concat(fam,' ', name,' ', otch), login, roless, id_user
	                        FROM public.userss                                          
	                        join roless ON roless.id_roles = userss.role_fk
	                        where login = @log";
                using (var cmd = new NpgsqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("log", textBoxLogin.Text);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MessageBox.Show("Успешный вход!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information); // при успешном входе сообдщение
                            this.Hide(); // скрытие
                            Form1 form = new Form1(reader.GetString(0), reader.GetString(2), reader.GetInt32(3)); 
                            form.ShowDialog(); // показ формы
                            this.Close(); // закрытие авторизации
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
        }
      
        private void buttonVhod_Click_1(object sender, EventArgs e)
        {
            Aut();
        }
    }
}
