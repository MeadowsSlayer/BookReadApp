namespace BookReadApp.UserControls
{
    partial class BookRowHome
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookRowHome));
            this.book_cover_image = new System.Windows.Forms.PictureBox();
            this.book_name_label = new System.Windows.Forms.Label();
            this.book_author_label = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.book_desc_label = new System.Windows.Forms.Label();
            this.more_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.book_cover_image)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // book_cover_image
            // 
            this.book_cover_image.Image = ((System.Drawing.Image)(resources.GetObject("book_cover_image.Image")));
            this.book_cover_image.Location = new System.Drawing.Point(8, 8);
            this.book_cover_image.Name = "book_cover_image";
            this.book_cover_image.Size = new System.Drawing.Size(156, 224);
            this.book_cover_image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.book_cover_image.TabIndex = 0;
            this.book_cover_image.TabStop = false;
            // 
            // book_name_label
            // 
            this.book_name_label.AutoSize = true;
            this.book_name_label.Font = new System.Drawing.Font("SimSun", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.book_name_label.Location = new System.Drawing.Point(3, 0);
            this.book_name_label.MaximumSize = new System.Drawing.Size(387, 0);
            this.book_name_label.Name = "book_name_label";
            this.book_name_label.Size = new System.Drawing.Size(387, 56);
            this.book_name_label.TabIndex = 2;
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
            this.book_author_label.TabIndex = 3;
            this.book_author_label.Text = "by Douglas Adams";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSize = true;
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.book_name_label, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.book_author_label, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.book_desc_label, 0, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(170, 16);
            this.tableLayoutPanel1.MaximumSize = new System.Drawing.Size(470, 225);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 69.23077F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.76923F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(470, 221);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // book_desc_label
            // 
            this.book_desc_label.AutoSize = true;
            this.book_desc_label.Font = new System.Drawing.Font("PT Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.book_desc_label.Location = new System.Drawing.Point(3, 94);
            this.book_desc_label.Name = "book_desc_label";
            this.book_desc_label.Size = new System.Drawing.Size(463, 115);
            this.book_desc_label.TabIndex = 4;
            this.book_desc_label.Text = resources.GetString("book_desc_label.Text");
            // 
            // more_button
            // 
            this.more_button.BackColor = System.Drawing.Color.Navy;
            this.more_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.more_button.Font = new System.Drawing.Font("SimSun", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.more_button.ForeColor = System.Drawing.Color.White;
            this.more_button.Location = new System.Drawing.Point(566, 16);
            this.more_button.Name = "more_button";
            this.more_button.Size = new System.Drawing.Size(94, 36);
            this.more_button.TabIndex = 5;
            this.more_button.Text = "More";
            this.more_button.UseVisualStyleBackColor = false;
            this.more_button.Click += new System.EventHandler(this.more_button_Click);
            // 
            // BookRowHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.more_button);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.book_cover_image);
            this.Name = "BookRowHome";
            this.Size = new System.Drawing.Size(660, 256);
            this.Load += new System.EventHandler(this.BookRowHome_Load);
            ((System.ComponentModel.ISupportInitialize)(this.book_cover_image)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox book_cover_image;
        private System.Windows.Forms.Label book_name_label;
        private System.Windows.Forms.Label book_author_label;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label book_desc_label;
        private System.Windows.Forms.Button more_button;
    }
}
