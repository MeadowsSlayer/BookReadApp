using BookReadApp.Pages;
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
    public partial class MainAppPage : Form
    {
        public MainAppPage()
        {
            InitializeComponent();
            home_button_Click(null, null);

            Program.main_app_page = this;
        }

        public void loadform(Object Form)
        {
            if (this.main_panel.Controls.Count > 0)
            {
                this.main_panel.Controls.RemoveAt(0);
            }
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.main_panel.Controls.Add(f);
            this.main_panel.Tag = f;
            f.Show();
        }

        private void exit_label_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void log_out_label_Click(object sender, EventArgs e)
        {
            StartMenu start_menu = new StartMenu();
            this.Hide();
            start_menu.Show();
        }

        private void home_button_Click(object sender, EventArgs e)
        {
            loadform(new HomePage());
        }

        private void your_list_button_Click(object sender, EventArgs e)
        {
            loadform(new YourListPage());
        }

        private void profile_button_Click(object sender, EventArgs e)
        {
            loadform(new ProfilePage());
        }
    }
}
