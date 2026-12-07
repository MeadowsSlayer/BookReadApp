using BookReadApp.UserControls;
using Npgsql;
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

namespace BookReadApp.Pages
{
    public partial class BookPage : Form
    {
        public int book_id = 0;
        bool has_info = false;
        bool has_reviews = false;

        public BookPage()
        {
            InitializeComponent();
        }

        private void BookPage_Load(object sender, EventArgs e)
        {
            string connectionString = "Host=localhost;Port=5433;Username=postgres;Password=bookapp1234;Database=bookreadapp";
            var connection = new NpgsqlConnection(connectionString);

            try
            {
                connection.Open();

                fill_from_book_list(connection);

                try
                {
                    fill_from_book_reviews(connection);
                }
                catch
                {
                    rating_label.Text = "0";
                    ratings_num_label.Text = "0 reviews";
                    foreach (PictureBox star in stars_panel.Controls.OfType<PictureBox>())
                    {
                        star.Image = Image.FromFile("icons\\star_icon_empty.png");
                    }
                    has_reviews = false;
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                wrong_label.Visible = !has_info;
            }
        }

        private void fill_from_book_list(NpgsqlConnection connection)
        {
            string query = "SELECT * FROM book_list WHERE id = " + book_id.ToString();

            var command = new NpgsqlCommand(query, connection);
            var reader = command.ExecuteReader();
            reader.Read();

            string book_name = reader.GetString(1);
            string author = reader.GetString(2);
            string book_desc = reader.GetString(3);
            string cover = reader.GetString(4);

            book_name_label.Text = book_name;
            book_author_label.Text = author;
            book_desc_label.Text = book_desc;

            string path = AppDomain.CurrentDomain.BaseDirectory + "icons\\book_covers\\" + cover;
            if (System.IO.File.Exists(path))
            {
                book_cover_image.Image = Image.FromFile(path);
            }
            has_info = true;
        }

        private void fill_from_book_reviews(NpgsqlConnection connection)
        {
            int ratings_num = 0;
            int ratings_sum = 0;

            string query = "SELECT * FROM book_reviews WHERE book_id = " + book_id.ToString();

            var command = new NpgsqlCommand(query, connection);
            var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int review_id     = reader.GetInt32(0);
                int review_rating = reader.GetInt32(5);

                string review_author = reader.GetString(2);
                string review_text   = reader.GetString(4);

                DateTime date_time = reader.GetDateTime(6);

                ratings_sum += review_rating;
                ratings_num++;
            }

            has_reviews = true;

            float final_rating = ratings_sum / ratings_num;
            int star_id = 0;
            rating_label.Text = final_rating.ToString();
            ratings_num_label.Text = ratings_num.ToString() + " reviews";
            foreach (PictureBox star in stars_panel.Controls.OfType<PictureBox>())
            {
                star.Image = star_id <= final_rating ? Image.FromFile("icons\\star_icon_gold.png") : Image.FromFile("icons\\star_icon_empty.png");
                star_id++;
            }
        }
    }
}
