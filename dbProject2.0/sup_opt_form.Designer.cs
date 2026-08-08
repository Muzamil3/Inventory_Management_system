namespace dbProject2._0
{
    partial class sup_opt_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sup_opt_form));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.sup_add_btn = new System.Windows.Forms.Button();
            this.sup_edit_btn = new System.Windows.Forms.Button();
            this.sup_find_btn = new System.Windows.Forms.Button();
            this.supplier_panel_close_app_btn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(1, -2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(313, 453);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // sup_add_btn
            // 
            this.sup_add_btn.BackColor = System.Drawing.Color.Ivory;
            this.sup_add_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sup_add_btn.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sup_add_btn.ForeColor = System.Drawing.Color.Black;
            this.sup_add_btn.Location = new System.Drawing.Point(407, 123);
            this.sup_add_btn.Name = "sup_add_btn";
            this.sup_add_btn.Size = new System.Drawing.Size(169, 46);
            this.sup_add_btn.TabIndex = 1;
            this.sup_add_btn.Text = "Add New Supplier";
            this.sup_add_btn.UseVisualStyleBackColor = false;
            this.sup_add_btn.Click += new System.EventHandler(this.sup_add_btn_Click);
            // 
            // sup_edit_btn
            // 
            this.sup_edit_btn.BackColor = System.Drawing.Color.Ivory;
            this.sup_edit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sup_edit_btn.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sup_edit_btn.ForeColor = System.Drawing.Color.Black;
            this.sup_edit_btn.Location = new System.Drawing.Point(407, 204);
            this.sup_edit_btn.Name = "sup_edit_btn";
            this.sup_edit_btn.Size = new System.Drawing.Size(169, 49);
            this.sup_edit_btn.TabIndex = 2;
            this.sup_edit_btn.Text = "Edit Supplier Data";
            this.sup_edit_btn.UseVisualStyleBackColor = false;
            this.sup_edit_btn.Click += new System.EventHandler(this.sup_edit_btn_Click);
            // 
            // sup_find_btn
            // 
            this.sup_find_btn.BackColor = System.Drawing.Color.Ivory;
            this.sup_find_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sup_find_btn.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sup_find_btn.ForeColor = System.Drawing.Color.Black;
            this.sup_find_btn.Location = new System.Drawing.Point(407, 295);
            this.sup_find_btn.Name = "sup_find_btn";
            this.sup_find_btn.Size = new System.Drawing.Size(169, 45);
            this.sup_find_btn.TabIndex = 3;
            this.sup_find_btn.Text = "Find/View Supplier";
            this.sup_find_btn.UseVisualStyleBackColor = false;
            this.sup_find_btn.Click += new System.EventHandler(this.sup_find_btn_Click);
            // 
            // supplier_panel_close_app_btn
            // 
            this.supplier_panel_close_app_btn.BackColor = System.Drawing.Color.Red;
            this.supplier_panel_close_app_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supplier_panel_close_app_btn.Location = new System.Drawing.Point(588, 23);
            this.supplier_panel_close_app_btn.Name = "supplier_panel_close_app_btn";
            this.supplier_panel_close_app_btn.Size = new System.Drawing.Size(44, 32);
            this.supplier_panel_close_app_btn.TabIndex = 20;
            this.supplier_panel_close_app_btn.Text = "X";
            this.supplier_panel_close_app_btn.UseVisualStyleBackColor = false;
            this.supplier_panel_close_app_btn.Click += new System.EventHandler(this.supplier_panel_close_app_btn_Click);
            // 
            // sup_opt_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(672, 450);
            this.Controls.Add(this.supplier_panel_close_app_btn);
            this.Controls.Add(this.sup_find_btn);
            this.Controls.Add(this.sup_edit_btn);
            this.Controls.Add(this.sup_add_btn);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "sup_opt_form";
            this.Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button sup_add_btn;
        private System.Windows.Forms.Button sup_edit_btn;
        private System.Windows.Forms.Button sup_find_btn;
        private System.Windows.Forms.Button supplier_panel_close_app_btn;
    }
}