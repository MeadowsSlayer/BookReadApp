using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookReadApp.UserControls
{
    public partial class BookRowHome : UserControl
    {
        int book_id = 0;
        public BookRowHome()
        {
            InitializeComponent();
        }

        private void BookRowHome_Load(object sender, EventArgs e)
        {

        }

        private void more_button_Click(object sender, EventArgs e)
        {

        }

        public void set_row_data(int id, string book_name, string book_author, string book_desc, string book_cover)
        {
            book_id = id;
            book_name_label.Text   = book_name;
            book_author_label.Text = book_author;
            book_desc_label.Text   = book_desc;

            string path = AppDomain.CurrentDomain.BaseDirectory + "icons\\book_covers\\" + book_cover;
            if (System.IO.File.Exists(path))
            {
                book_cover_image.Image = Image.FromFile(path);
            }
        }
    }
}
