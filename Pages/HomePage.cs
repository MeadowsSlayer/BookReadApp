using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BookReadApp.UserControls;
using Npgsql;

namespace BookReadApp.Pages
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            this.table_panel.RowCount = 0;
            string connectionString = "Host=localhost;Port=5433;Username=postgres;Password=bookapp1234;Database=bookreadapp";
            var connection = new NpgsqlConnection(connectionString);

            try
            {
                connection.Open();

                string query = "SELECT * FROM book_list";

                var command = new NpgsqlCommand(query, connection);
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id           = reader.GetInt32(0);
                    string book_name = reader.GetString(1);
                    string author    = reader.GetString(2);
                    string book_desc = reader.GetString(3);
                    string cover     = reader.GetString(4);

                    BookRowHome new_row = new BookRowHome();
                    new_row.set_row_data(id, book_name, author, book_desc, cover);
                    new_row.Dock = DockStyle.Fill;
                    this.table_panel.RowCount++;
                    this.table_panel.Controls.Add(new_row, 0, this.table_panel.RowCount - 1);
                    new_row.Show();
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                wrong_label.Visible = true;
            }
        }
    }
}
