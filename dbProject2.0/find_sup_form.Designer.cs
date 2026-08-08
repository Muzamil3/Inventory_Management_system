namespace dbProject2._0
{
    partial class find_sup_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(find_sup_form));
            this.back_btn = new System.Windows.Forms.Button();
            this.supplier_panel = new System.Windows.Forms.Panel();
            this.sup_br_combo = new System.Windows.Forms.ComboBox();
            this.supplier_panel_close_app_btn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.view_btn = new System.Windows.Forms.Button();
            this.clear_btn = new System.Windows.Forms.Button();
            this.supview_list = new System.Windows.Forms.ListView();
            this.supplier_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // back_btn
            // 
            this.back_btn.BackColor = System.Drawing.Color.Teal;
            this.back_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_btn.ForeColor = System.Drawing.Color.Ivory;
            this.back_btn.Location = new System.Drawing.Point(505, 154);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(111, 37);
            this.back_btn.TabIndex = 1;
            this.back_btn.Text = "Back";
            this.back_btn.UseVisualStyleBackColor = false;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click);
            // 
            // supplier_panel
            // 
            this.supplier_panel.BackColor = System.Drawing.Color.Ivory;
            this.supplier_panel.Controls.Add(this.supview_list);
            this.supplier_panel.Controls.Add(this.clear_btn);
            this.supplier_panel.Controls.Add(this.view_btn);
            this.supplier_panel.Controls.Add(this.back_btn);
            this.supplier_panel.Controls.Add(this.sup_br_combo);
            this.supplier_panel.Controls.Add(this.supplier_panel_close_app_btn);
            this.supplier_panel.Controls.Add(this.pictureBox1);
            this.supplier_panel.Controls.Add(this.label7);
            this.supplier_panel.Controls.Add(this.label6);
            this.supplier_panel.Location = new System.Drawing.Point(0, 0);
            this.supplier_panel.Name = "supplier_panel";
            this.supplier_panel.Size = new System.Drawing.Size(654, 450);
            this.supplier_panel.TabIndex = 3;
            // 
            // sup_br_combo
            // 
            this.sup_br_combo.FormattingEnabled = true;
            this.sup_br_combo.Location = new System.Drawing.Point(122, 164);
            this.sup_br_combo.Name = "sup_br_combo";
            this.sup_br_combo.Size = new System.Drawing.Size(129, 21);
            this.sup_br_combo.TabIndex = 20;
            // 
            // supplier_panel_close_app_btn
            // 
            this.supplier_panel_close_app_btn.BackColor = System.Drawing.Color.Red;
            this.supplier_panel_close_app_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.supplier_panel_close_app_btn.Location = new System.Drawing.Point(595, 12);
            this.supplier_panel_close_app_btn.Name = "supplier_panel_close_app_btn";
            this.supplier_panel_close_app_btn.Size = new System.Drawing.Size(44, 32);
            this.supplier_panel_close_app_btn.TabIndex = 19;
            this.supplier_panel_close_app_btn.Text = "X";
            this.supplier_panel_close_app_btn.UseVisualStyleBackColor = false;
            this.supplier_panel_close_app_btn.Click += new System.EventHandler(this.supplier_panel_close_app_btn_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(95, 51);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(77, 74);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Teal;
            this.label7.Font = new System.Drawing.Font("NSimSun", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.label7.Location = new System.Drawing.Point(178, 69);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(376, 35);
            this.label7.TabIndex = 17;
            this.label7.Text = "Supplier Management";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(50, 172);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Brand Name";
            // 
            // view_btn
            // 
            this.view_btn.BackColor = System.Drawing.Color.Teal;
            this.view_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.view_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_btn.ForeColor = System.Drawing.Color.Ivory;
            this.view_btn.Location = new System.Drawing.Point(271, 154);
            this.view_btn.Name = "view_btn";
            this.view_btn.Size = new System.Drawing.Size(111, 37);
            this.view_btn.TabIndex = 23;
            this.view_btn.Text = "View";
            this.view_btn.UseVisualStyleBackColor = false;
            this.view_btn.Click += new System.EventHandler(this.view_btn_Click);
            // 
            // clear_btn
            // 
            this.clear_btn.BackColor = System.Drawing.Color.Teal;
            this.clear_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear_btn.ForeColor = System.Drawing.Color.Ivory;
            this.clear_btn.Location = new System.Drawing.Point(388, 154);
            this.clear_btn.Name = "clear_btn";
            this.clear_btn.Size = new System.Drawing.Size(111, 37);
            this.clear_btn.TabIndex = 24;
            this.clear_btn.Text = "Clear";
            this.clear_btn.UseVisualStyleBackColor = false;
            this.clear_btn.Click += new System.EventHandler(this.clear_btn_Click);
            // 
            // supview_list
            // 
            this.supview_list.HideSelection = false;
            this.supview_list.Location = new System.Drawing.Point(12, 223);
            this.supview_list.Name = "supview_list";
            this.supview_list.Size = new System.Drawing.Size(627, 215);
            this.supview_list.TabIndex = 25;
            this.supview_list.UseCompatibleStateImageBehavior = false;
            // 
            // find_sup_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(653, 450);
            this.Controls.Add(this.supplier_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "find_sup_form";
            this.Text = "find_sup_form";
            this.supplier_panel.ResumeLayout(false);
            this.supplier_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button back_btn;
        private System.Windows.Forms.Panel supplier_panel;
        private System.Windows.Forms.ComboBox sup_br_combo;
        private System.Windows.Forms.Button supplier_panel_close_app_btn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.Button view_btn;
        private System.Windows.Forms.ListView supview_list;
    }
}