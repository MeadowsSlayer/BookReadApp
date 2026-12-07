namespace BookReadApp.Pages
{
    partial class BookPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookPage));
            this.book_name_label = new System.Windows.Forms.Label();
            this.book_author_label = new System.Windows.Forms.Label();
            this.book_cover_image = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ratings_container = new System.Windows.Forms.SplitContainer();
            this.book_desc_label = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.rating_label = new System.Windows.Forms.Label();
            this.ratings_num_label = new System.Windows.Forms.Label();
            this.stars_panel = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.wrong_label = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.book_cover_image)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ratings_container)).BeginInit();
            this.ratings_container.Panel1.SuspendLayout();
            this.ratings_container.Panel2.SuspendLayout();
            this.ratings_container.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.stars_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // book_name_label
            // 
            this.book_name_label.AutoSize = true;
            this.book_name_label.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.book_name_label.Location = new System.Drawing.Point(3, 0);
            this.book_name_label.MaximumSize = new System.Drawing.Size(487, 0);
            this.book_name_label.Name = "book_name_label";
            this.book_name_label.Size = new System.Drawing.Size(462, 56);
            this.book_name_label.TabIndex = 5;
            this.book_name_label.Text = "The Hitchhiker\'s Guide to the Galaxy";
            // 
            // book_author_label
            // 
            this.book_author_label.AutoSize = true;
            this.book_author_label.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.book_author_label.Location = new System.Drawing.Point(3, 56);
            this.book_author_label.Name = "book_author_label";
            this.book_author_label.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.book_author_label.Size = new System.Drawing.Size(169, 24);
            this.book_author_label.TabIndex = 6;
            this.book_author_label.Text = "by Douglas Adams";
            // 
            // book_cover_image
            // 
            this.book_cover_image.Image = ((System.Drawing.Image)(resources.GetObject("book_cover_image.Image")));
            this.book_cover_image.Location = new System.Drawing.Point(12, 12);
            this.book_cover_image.Name = "book_cover_image";
            this.book_cover_image.Size = new System.Drawing.Size(156, 224);
            this.book_cover_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.book_cover_image.TabIndex = 4;
            this.book_cover_image.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.book_desc_label, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.book_name_label, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.book_author_label, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.ratings_container, 0, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.MaximumSize = new System.Drawing.Size(525, 0);
            this.tableLayoutPanel1.MinimumSize = new System.Drawing.Size(525, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(525, 222);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // ratings_container
            // 
            this.ratings_container.IsSplitterFixed = true;
            this.ratings_container.Location = new System.Drawing.Point(3, 83);
            this.ratings_container.MaximumSize = new System.Drawing.Size(515, 36);
            this.ratings_container.MinimumSize = new System.Drawing.Size(515, 36);
            this.ratings_container.Name = "ratings_container";
            // 
            // ratings_container.Panel1
            // 
            this.ratings_container.Panel1.Controls.Add(this.stars_panel);
            // 
            // ratings_container.Panel2
            // 
            this.ratings_container.Panel2.Controls.Add(this.flowLayoutPanel1);
            this.ratings_container.Size = new System.Drawing.Size(515, 36);
            this.ratings_container.SplitterDistance = 160;
            this.ratings_container.TabIndex = 8;
            // 
            // book_desc_label
            // 
            this.book_desc_label.AutoSize = true;
            this.book_desc_label.Font = new System.Drawing.Font("PT Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.book_desc_label.Location = new System.Drawing.Point(3, 122);
            this.book_desc_label.MaximumSize = new System.Drawing.Size(525, 0);
            this.book_desc_label.Name = "book_desc_label";
            this.book_desc_label.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.book_desc_label.Size = new System.Drawing.Size(495, 100);
            this.book_desc_label.TabIndex = 7;
            this.book_desc_label.Text = resources.GetString("book_desc_label.Text");
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rating_label);
            this.flowLayoutPanel1.Controls.Add(this.ratings_num_label);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.MinimumSize = new System.Drawing.Size(295, 32);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(351, 36);
            this.flowLayoutPanel1.TabIndex = 9;
            // 
            // rating_label
            // 
            this.rating_label.AutoSize = true;
            this.rating_label.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rating_label.Location = new System.Drawing.Point(3, 0);
            this.rating_label.MinimumSize = new System.Drawing.Size(0, 32);
            this.rating_label.Name = "rating_label";
            this.rating_label.Size = new System.Drawing.Size(53, 32);
            this.rating_label.TabIndex = 8;
            this.rating_label.Text = "4.06";
            this.rating_label.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // ratings_num_label
            // 
            this.ratings_num_label.AutoSize = true;
            this.ratings_num_label.Font = new System.Drawing.Font("SimSun", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ratings_num_label.Location = new System.Drawing.Point(62, 0);
            this.ratings_num_label.MinimumSize = new System.Drawing.Size(0, 32);
            this.ratings_num_label.Name = "ratings_num_label";
            this.ratings_num_label.Size = new System.Drawing.Size(70, 32);
            this.ratings_num_label.TabIndex = 9;
            this.ratings_num_label.Text = "4 reviews";
            this.ratings_num_label.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // stars_panel
            // 
            this.stars_panel.Controls.Add(this.pictureBox2);
            this.stars_panel.Controls.Add(this.pictureBox3);
            this.stars_panel.Controls.Add(this.pictureBox4);
            this.stars_panel.Controls.Add(this.pictureBox1);
            this.stars_panel.Controls.Add(this.pictureBox5);
            this.stars_panel.Location = new System.Drawing.Point(0, 4);
            this.stars_panel.Margin = new System.Windows.Forms.Padding(0);
            this.stars_panel.MinimumSize = new System.Drawing.Size(160, 32);
            this.stars_panel.Name = "stars_panel";
            this.stars_panel.Size = new System.Drawing.Size(160, 32);
            this.stars_panel.TabIndex = 0;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(32, 0);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 32);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 10;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(64, 0);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(32, 32);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 11;
            this.pictureBox4.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel2);
            this.panel1.Location = new System.Drawing.Point(174, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(539, 747);
            this.panel1.TabIndex = 8;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 12);
            this.tableLayoutPanel2.MinimumSize = new System.Drawing.Size(525, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(525, 710);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // wrong_label
            // 
            this.wrong_label.AutoSize = true;
            this.wrong_label.ForeColor = System.Drawing.Color.IndianRed;
            this.wrong_label.Location = new System.Drawing.Point(9, 252);
            this.wrong_label.Name = "wrong_label";
            this.wrong_label.Size = new System.Drawing.Size(167, 16);
            this.wrong_label.TabIndex = 11;
            this.wrong_label.Text = "Can\'t load book. Try again.";
            this.wrong_label.Visible = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(96, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(32, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.SystemColors.Control;
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(128, 0);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(32, 32);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 13;
            this.pictureBox5.TabStop = false;
            // 
            // BookPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 747);
            this.Controls.Add(this.wrong_label);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.book_cover_image);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "BookPage";
            this.Text = "BookPage";
            this.Load += new System.EventHandler(this.BookPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.book_cover_image)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ratings_container.Panel1.ResumeLayout(false);
            this.ratings_container.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ratings_container)).EndInit();
            this.ratings_container.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            this.stars_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label book_name_label;
        private System.Windows.Forms.Label book_author_label;
        private System.Windows.Forms.PictureBox book_cover_image;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label book_desc_label;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label rating_label;
        private System.Windows.Forms.Label ratings_num_label;
        private System.Windows.Forms.SplitContainer ratings_container;
        private System.Windows.Forms.FlowLayoutPanel stars_panel;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label wrong_label;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox5;
    }
}