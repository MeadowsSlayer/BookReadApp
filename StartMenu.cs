using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookReadApp
{
    public partial class StartMenu : Form
    {
        public StartMenu()
        {
            InitializeComponent();
        }

        private void exit_label_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void log_in_button_Click(object sender, EventArgs e)
        {
            string connectionString = "Host=localhost;Port=5433;Username=postgres;Password=bookapp1234;Database=bookreadapp";
            var connection = new NpgsqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "SELECT user_name, password FROM user_account";

                var command = new NpgsqlCommand(query, connection);
                var reader  = command.ExecuteReader();
                bool log_in = false;

                while (reader.Read())
                {
                    string login    = reader.GetString(0);
                    string password = reader.GetString(1);

                    if (login == user_name_textbox.Text && password == password_textbox.Text)
                    {
                        MainAppPage main_page = new MainAppPage();
                        this.Hide();
                        main_page.Show();
                        log_in = true;
                        break;
                    }
                }

                if (!log_in)
                {
                    wrong_label.Visible = true;
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                wrong_label.Visible = true;
            }
        }

        private void register_label_Click(object sender, EventArgs e)
        {

        }
    }
}
