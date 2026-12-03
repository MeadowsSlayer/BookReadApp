namespace BookReadApp.Pages
{
    partial class HomePage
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
            this.app_title = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.search_button = new System.Windows.Forms.Button();
            this.table_panel = new System.Windows.Forms.TableLayoutPanel();
            this.wrong_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // app_title
            // 
            this.app_title.AutoSize = true;
            this.app_title.Font = new System.Drawing.Font("SimSun", 28F, System.Drawing.FontStyle.Bold);
            this.app_title.Location = new System.Drawing.Point(12, 9);
            this.app_title.Name = "app_title";
            this.app_title.Size = new System.Drawing.Size(120, 47);
            this.app_title.TabIndex = 2;
            this.app_title.Text = "Home";
            this.app_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("SimSun", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(20, 82);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(538, 34);
            this.textBox1.TabIndex = 3;
            // 
            // search_button
            // 
            this.search_button.BackColor = System.Drawing.Color.Navy;
            this.search_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.search_button.Font = new System.Drawing.Font("SimSun", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search_button.ForeColor = System.Drawing.Color.White;
            this.search_button.Location = new System.Drawing.Point(564, 82);
            this.search_button.Name = "search_button";
            this.search_button.Size = new System.Drawing.Size(117, 34);
            this.search_button.TabIndex = 4;
            this.search_button.Text = "Search";
            this.search_button.UseVisualStyleBackColor = false;
            // 
            // table_panel
            // 
            this.table_panel.AutoSize = true;
            this.table_panel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.table_panel.ColumnCount = 1;
            this.table_panel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table_panel.Location = new System.Drawing.Point(20, 137);
            this.table_panel.Name = "table_panel";
            this.table_panel.RowCount = 3;
            this.table_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.table_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.table_panel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 256F));
            this.table_panel.Size = new System.Drawing.Size(0, 768);
            this.table_panel.TabIndex = 5;
            // 
            // wrong_label
            // 
            this.wrong_label.AutoSize = true;
            this.wrong_label.ForeColor = System.Drawing.Color.IndianRed;
            this.wrong_label.Location = new System.Drawing.Point(507, 40);
            this.wrong_label.Name = "wrong_label";
            this.wrong_label.Size = new System.Drawing.Size(174, 16);
            this.wrong_label.TabIndex = 10;
            this.wrong_label.Text = "Can\'t load books. Try again.";
            this.wrong_label.Visible = false;
            // 
            // HomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(711, 747);
            this.Controls.Add(this.wrong_label);
            this.Controls.Add(this.table_panel);
            this.Controls.Add(this.search_button);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.app_title);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HomePage";
            this.Text = "HomePage";
            this.Load += new System.EventHandler(this.HomePage_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label app_title;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button search_button;
        private System.Windows.Forms.TableLayoutPanel table_panel;
        private System.Windows.Forms.Label wrong_label;
    }
}