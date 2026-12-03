namespace BookReadApp
{
    partial class StartMenu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StartMenu));
            this.panel1 = new System.Windows.Forms.Panel();
            this.exit_label = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.app_title = new System.Windows.Forms.Label();
            this.book_icon_title = new System.Windows.Forms.PictureBox();
            this.user_name_textbox = new System.Windows.Forms.TextBox();
            this.user_name_label = new System.Windows.Forms.Label();
            this.password_label = new System.Windows.Forms.Label();
            this.password_textbox = new System.Windows.Forms.TextBox();
            this.log_in_button = new System.Windows.Forms.Button();
            this.register_label = new System.Windows.Forms.Label();
            this.wrong_label = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.book_icon_title)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.exit_label);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(350, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(450, 425);
            this.panel1.TabIndex = 0;
            // 
            // exit_label
            // 
            this.exit_label.AutoSize = true;
            this.exit_label.Font = new System.Drawing.Font("Candara", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.exit_label.ForeColor = System.Drawing.Color.White;
            this.exit_label.Location = new System.Drawing.Point(408, 9);
            this.exit_label.Name = "exit_label";
            this.exit_label.Size = new System.Drawing.Size(31, 35);
            this.exit_label.TabIndex = 4;
            this.exit_label.Text = "X";
            this.exit_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.exit_label.Click += new System.EventHandler(this.exit_label_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(114, 238);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "by MeadowsJinn";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(76, 184);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(297, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "Book cataloging app";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // app_title
            // 
            this.app_title.AutoSize = true;
            this.app_title.Font = new System.Drawing.Font("SimSun", 28F, System.Drawing.FontStyle.Bold);
            this.app_title.Location = new System.Drawing.Point(52, 32);
            this.app_title.Name = "app_title";
            this.app_title.Size = new System.Drawing.Size(245, 47);
            this.app_title.TabIndex = 1;
            this.app_title.Text = "Books Log";
            this.app_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // book_icon_title
            // 
            this.book_icon_title.BackColor = System.Drawing.Color.Transparent;
            this.book_icon_title.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.book_icon_title.Cursor = System.Windows.Forms.Cursors.Default;
            this.book_icon_title.Enabled = false;
            this.book_icon_title.Image = ((System.Drawing.Image)(resources.GetObject("book_icon_title.Image")));
            this.book_icon_title.InitialImage = ((System.Drawing.Image)(resources.GetObject("book_icon_title.InitialImage")));
            this.book_icon_title.Location = new System.Drawing.Point(140, 95);
            this.book_icon_title.Name = "book_icon_title";
            this.book_icon_title.Size = new System.Drawing.Size(64, 64);
            this.book_icon_title.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.book_icon_title.TabIndex = 2;
            this.book_icon_title.TabStop = false;
            // 
            // user_name_textbox
            // 
            this.user_name_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.user_name_textbox.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.user_name_textbox.Location = new System.Drawing.Point(165, 191);
            this.user_name_textbox.Name = "user_name_textbox";
            this.user_name_textbox.Size = new System.Drawing.Size(170, 30);
            this.user_name_textbox.TabIndex = 3;
            // 
            // user_name_label
            // 
            this.user_name_label.AutoSize = true;
            this.user_name_label.BackColor = System.Drawing.Color.Transparent;
            this.user_name_label.Font = new System.Drawing.Font("SimSun", 16F, System.Drawing.FontStyle.Bold);
            this.user_name_label.Location = new System.Drawing.Point(12, 191);
            this.user_name_label.Name = "user_name_label";
            this.user_name_label.Size = new System.Drawing.Size(147, 27);
            this.user_name_label.TabIndex = 4;
            this.user_name_label.Text = "User Name";
            // 
            // password_label
            // 
            this.password_label.AutoSize = true;
            this.password_label.BackColor = System.Drawing.Color.Transparent;
            this.password_label.Font = new System.Drawing.Font("SimSun", 16F, System.Drawing.FontStyle.Bold);
            this.password_label.Location = new System.Drawing.Point(12, 242);
            this.password_label.Name = "password_label";
            this.password_label.Size = new System.Drawing.Size(132, 27);
            this.password_label.TabIndex = 6;
            this.password_label.Text = "Password";
            // 
            // password_textbox
            // 
            this.password_textbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.password_textbox.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.password_textbox.Location = new System.Drawing.Point(165, 242);
            this.password_textbox.Name = "password_textbox";
            this.password_textbox.PasswordChar = '*';
            this.password_textbox.Size = new System.Drawing.Size(170, 30);
            this.password_textbox.TabIndex = 5;
            // 
            // log_in_button
            // 
            this.log_in_button.BackColor = System.Drawing.Color.Navy;
            this.log_in_button.FlatAppearance.BorderSize = 0;
            this.log_in_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.log_in_button.Font = new System.Drawing.Font("SimSun", 16F, System.Drawing.FontStyle.Bold);
            this.log_in_button.ForeColor = System.Drawing.Color.White;
            this.log_in_button.Location = new System.Drawing.Point(100, 315);
            this.log_in_button.Name = "log_in_button";
            this.log_in_button.Size = new System.Drawing.Size(150, 45);
            this.log_in_button.TabIndex = 7;
            this.log_in_button.Text = "Log In";
            this.log_in_button.UseVisualStyleBackColor = false;
            this.log_in_button.Click += new System.EventHandler(this.log_in_button_Click);
            // 
            // register_label
            // 
            this.register_label.AutoSize = true;
            this.register_label.Font = new System.Drawing.Font("SimSun", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register_label.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.register_label.Location = new System.Drawing.Point(126, 376);
            this.register_label.Name = "register_label";
            this.register_label.Size = new System.Drawing.Size(97, 20);
            this.register_label.TabIndex = 8;
            this.register_label.Text = "Register";
            this.register_label.Click += new System.EventHandler(this.register_label_Click);
            // 
            // wrong_label
            // 
            this.wrong_label.AutoSize = true;
            this.wrong_label.ForeColor = System.Drawing.Color.IndianRed;
            this.wrong_label.Location = new System.Drawing.Point(47, 286);
            this.wrong_label.Name = "wrong_label";
            this.wrong_label.Size = new System.Drawing.Size(256, 16);
            this.wrong_label.TabIndex = 9;
            this.wrong_label.Text = "Wrong user name or password. Try again.";
            this.wrong_label.Visible = false;
            // 
            // StartMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(800, 425);
            this.Controls.Add(this.wrong_label);
            this.Controls.Add(this.register_label);
            this.Controls.Add(this.log_in_button);
            this.Controls.Add(this.password_label);
            this.Controls.Add(this.password_textbox);
            this.Controls.Add(this.user_name_label);
            this.Controls.Add(this.user_name_textbox);
            this.Controls.Add(this.book_icon_title);
            this.Controls.Add(this.app_title);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "StartMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.book_icon_title)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label app_title;
        private System.Windows.Forms.TextBox user_name_textbox;
        private System.Windows.Forms.Label user_name_label;
        private System.Windows.Forms.Label password_label;
        private System.Windows.Forms.TextBox password_textbox;
        private System.Windows.Forms.Button log_in_button;
        private System.Windows.Forms.Label register_label;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label exit_label;
        private System.Windows.Forms.PictureBox book_icon_title;
        private System.Windows.Forms.Label wrong_label;
    }
}

