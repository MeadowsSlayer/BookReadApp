namespace BookReadApp
{
    partial class MainAppPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainAppPage));
            this.home_button = new System.Windows.Forms.Button();
            this.title_label = new System.Windows.Forms.Label();
            this.side_panel = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.log_out_label = new System.Windows.Forms.Label();
            this.your_list_button = new System.Windows.Forms.Button();
            this.profile_button = new System.Windows.Forms.Button();
            this.exit_label = new System.Windows.Forms.Label();
            this.top_panel = new System.Windows.Forms.Panel();
            this.main_panel = new System.Windows.Forms.Panel();
            this.side_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.top_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // home_button
            // 
            this.home_button.BackColor = System.Drawing.Color.Transparent;
            this.home_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.RoyalBlue;
            this.home_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.home_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.home_button.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.home_button.ForeColor = System.Drawing.Color.White;
            this.home_button.Location = new System.Drawing.Point(-2, 265);
            this.home_button.Name = "home_button";
            this.home_button.Size = new System.Drawing.Size(252, 68);
            this.home_button.TabIndex = 0;
            this.home_button.Text = "Home";
            this.home_button.UseVisualStyleBackColor = false;
            this.home_button.Click += new System.EventHandler(this.home_button_Click);
            // 
            // title_label
            // 
            this.title_label.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.title_label.AutoSize = true;
            this.title_label.Font = new System.Drawing.Font("SimSun", 28F, System.Drawing.FontStyle.Bold);
            this.title_label.ForeColor = System.Drawing.Color.White;
            this.title_label.Location = new System.Drawing.Point(4, 199);
            this.title_label.Name = "title_label";
            this.title_label.Size = new System.Drawing.Size(245, 47);
            this.title_label.TabIndex = 1;
            this.title_label.Text = "Books Log";
            // 
            // side_panel
            // 
            this.side_panel.BackColor = System.Drawing.Color.Navy;
            this.side_panel.Controls.Add(this.pictureBox1);
            this.side_panel.Controls.Add(this.title_label);
            this.side_panel.Controls.Add(this.home_button);
            this.side_panel.Controls.Add(this.log_out_label);
            this.side_panel.Controls.Add(this.your_list_button);
            this.side_panel.Controls.Add(this.profile_button);
            this.side_panel.Location = new System.Drawing.Point(0, 0);
            this.side_panel.Name = "side_panel";
            this.side_panel.Size = new System.Drawing.Size(249, 800);
            this.side_panel.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(32, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(180, 180);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // log_out_label
            // 
            this.log_out_label.AutoSize = true;
            this.log_out_label.Font = new System.Drawing.Font("SimSun", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.log_out_label.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.log_out_label.Location = new System.Drawing.Point(82, 760);
            this.log_out_label.Name = "log_out_label";
            this.log_out_label.Size = new System.Drawing.Size(86, 20);
            this.log_out_label.TabIndex = 9;
            this.log_out_label.Text = "Log out";
            this.log_out_label.Click += new System.EventHandler(this.log_out_label_Click);
            // 
            // your_list_button
            // 
            this.your_list_button.BackColor = System.Drawing.Color.Transparent;
            this.your_list_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.RoyalBlue;
            this.your_list_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.your_list_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.your_list_button.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.your_list_button.ForeColor = System.Drawing.Color.White;
            this.your_list_button.Location = new System.Drawing.Point(-1, 332);
            this.your_list_button.Name = "your_list_button";
            this.your_list_button.Size = new System.Drawing.Size(251, 68);
            this.your_list_button.TabIndex = 3;
            this.your_list_button.Text = "Your List";
            this.your_list_button.UseVisualStyleBackColor = false;
            this.your_list_button.Click += new System.EventHandler(this.your_list_button_Click);
            // 
            // profile_button
            // 
            this.profile_button.BackColor = System.Drawing.Color.Transparent;
            this.profile_button.FlatAppearance.MouseDownBackColor = System.Drawing.Color.RoyalBlue;
            this.profile_button.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue;
            this.profile_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.profile_button.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile_button.ForeColor = System.Drawing.Color.White;
            this.profile_button.Location = new System.Drawing.Point(-1, 399);
            this.profile_button.Name = "profile_button";
            this.profile_button.Size = new System.Drawing.Size(251, 68);
            this.profile_button.TabIndex = 4;
            this.profile_button.Text = "Profile";
            this.profile_button.UseVisualStyleBackColor = false;
            this.profile_button.Click += new System.EventHandler(this.profile_button_Click);
            // 
            // exit_label
            // 
            this.exit_label.AutoSize = true;
            this.exit_label.Font = new System.Drawing.Font("Candara", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exit_label.ForeColor = System.Drawing.Color.White;
            this.exit_label.Location = new System.Drawing.Point(671, 9);
            this.exit_label.Name = "exit_label";
            this.exit_label.Size = new System.Drawing.Size(31, 35);
            this.exit_label.TabIndex = 10;
            this.exit_label.Text = "X";
            this.exit_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.exit_label.Click += new System.EventHandler(this.exit_label_Click);
            // 
            // top_panel
            // 
            this.top_panel.BackColor = System.Drawing.Color.MidnightBlue;
            this.top_panel.Controls.Add(this.exit_label);
            this.top_panel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.top_panel.Location = new System.Drawing.Point(249, 0);
            this.top_panel.Name = "top_panel";
            this.top_panel.Size = new System.Drawing.Size(711, 53);
            this.top_panel.TabIndex = 12;
            // 
            // main_panel
            // 
            this.main_panel.Location = new System.Drawing.Point(249, 53);
            this.main_panel.Name = "main_panel";
            this.main_panel.Size = new System.Drawing.Size(711, 747);
            this.main_panel.TabIndex = 13;
            // 
            // MainAppPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(960, 800);
            this.Controls.Add(this.main_panel);
            this.Controls.Add(this.top_panel);
            this.Controls.Add(this.side_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MainAppPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BookReadApp";
            this.side_panel.ResumeLayout(false);
            this.side_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.top_panel.ResumeLayout(false);
            this.top_panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button home_button;
        private System.Windows.Forms.Label title_label;
        private System.Windows.Forms.Panel side_panel;
        private System.Windows.Forms.Button your_list_button;
        private System.Windows.Forms.Button profile_button;
        private System.Windows.Forms.Label log_out_label;
        private System.Windows.Forms.Label exit_label;
        private System.Windows.Forms.Panel top_panel;
        private System.Windows.Forms.Panel main_panel;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}