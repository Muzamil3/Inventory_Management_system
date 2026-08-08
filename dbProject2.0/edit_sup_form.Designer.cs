namespace dbProject2._0
{
    partial class edit_sup_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(edit_sup_form));
            this.back_btn = new System.Windows.Forms.Button();
            this.supplier_panel = new System.Windows.Forms.Panel();
            this.supplier_panel_close_app_btn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.sup_email_txt = new System.Windows.Forms.TextBox();
            this.sup_phone_txt = new System.Windows.Forms.TextBox();
            this.sup_name_txt = new System.Windows.Forms.TextBox();
            this.sup_address_txt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.save_edit_btn = new System.Windows.Forms.Button();
            this.sup_br_combo = new System.Windows.Forms.ComboBox();
            this.sup_id_txt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.supplier_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // back_btn
            // 
            this.back_btn.BackColor = System.Drawing.Color.Teal;
            this.back_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_btn.ForeColor = System.Drawing.Color.Ivory;
            this.back_btn.Location = new System.Drawing.Point(379, 329);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(117, 41);
            this.back_btn.TabIndex = 0;
            this.back_btn.Text = "Back";
            this.back_btn.UseVisualStyleBackColor = false;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click);
            // 
            // supplier_panel
            // 
            this.supplier_panel.BackColor = System.Drawing.Color.Ivory;
            this.supplier_panel.Controls.Add(this.label1);
            this.supplier_panel.Controls.Add(this.sup_id_txt);
            this.supplier_panel.Controls.Add(this.sup_br_combo);
            this.supplier_panel.Controls.Add(this.back_btn);
            this.supplier_panel.Controls.Add(this.supplier_panel_close_app_btn);
            this.supplier_panel.Controls.Add(this.pictureBox1);
            this.supplier_panel.Controls.Add(this.label7);
            this.supplier_panel.Controls.Add(this.sup_email_txt);
            this.supplier_panel.Controls.Add(this.sup_phone_txt);
            this.supplier_panel.Controls.Add(this.sup_name_txt);
            this.supplier_panel.Controls.Add(this.sup_address_txt);
            this.supplier_panel.Controls.Add(this.label6);
            this.supplier_panel.Controls.Add(this.label5);
            this.supplier_panel.Controls.Add(this.label4);
            this.supplier_panel.Controls.Add(this.label3);
            this.supplier_panel.Controls.Add(this.label2);
            this.supplier_panel.Controls.Add(this.save_edit_btn);
            this.supplier_panel.Location = new System.Drawing.Point(1, 0);
            this.supplier_panel.Name = "supplier_panel";
            this.supplier_panel.Size = new System.Drawing.Size(657, 450);
            this.supplier_panel.TabIndex = 2;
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
            // sup_email_txt
            // 
            this.sup_email_txt.Location = new System.Drawing.Point(417, 253);
            this.sup_email_txt.Name = "sup_email_txt";
            this.sup_email_txt.Size = new System.Drawing.Size(129, 20);
            this.sup_email_txt.TabIndex = 15;
            // 
            // sup_phone_txt
            // 
            this.sup_phone_txt.Location = new System.Drawing.Point(417, 211);
            this.sup_phone_txt.Name = "sup_phone_txt";
            this.sup_phone_txt.Size = new System.Drawing.Size(129, 20);
            this.sup_phone_txt.TabIndex = 13;
            // 
            // sup_name_txt
            // 
            this.sup_name_txt.Location = new System.Drawing.Point(184, 207);
            this.sup_name_txt.Name = "sup_name_txt";
            this.sup_name_txt.Size = new System.Drawing.Size(129, 20);
            this.sup_name_txt.TabIndex = 12;
            // 
            // sup_address_txt
            // 
            this.sup_address_txt.Location = new System.Drawing.Point(417, 167);
            this.sup_address_txt.Name = "sup_address_txt";
            this.sup_address_txt.Size = new System.Drawing.Size(129, 20);
            this.sup_address_txt.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(92, 256);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Brand Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(346, 260);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Email";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(348, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Address";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(345, 214);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Phone #";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(106, 210);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Name";
            // 
            // save_edit_btn
            // 
            this.save_edit_btn.BackColor = System.Drawing.Color.Teal;
            this.save_edit_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save_edit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.save_edit_btn.ForeColor = System.Drawing.Color.Ivory;
            this.save_edit_btn.Location = new System.Drawing.Point(190, 329);
            this.save_edit_btn.Name = "save_edit_btn";
            this.save_edit_btn.Size = new System.Drawing.Size(117, 41);
            this.save_edit_btn.TabIndex = 0;
            this.save_edit_btn.Text = "Save Edit";
            this.save_edit_btn.UseVisualStyleBackColor = false;
            this.save_edit_btn.Click += new System.EventHandler(this.save_edit_btn_Click);
            // 
            // sup_br_combo
            // 
            this.sup_br_combo.FormattingEnabled = true;
            this.sup_br_combo.Location = new System.Drawing.Point(184, 252);
            this.sup_br_combo.Name = "sup_br_combo";
            this.sup_br_combo.Size = new System.Drawing.Size(129, 21);
            this.sup_br_combo.TabIndex = 20;
            this.sup_br_combo.SelectedIndexChanged += new System.EventHandler(this.sup_br_combo_SelectedIndexChanged);
            // 
            // sup_id_txt
            // 
            this.sup_id_txt.Location = new System.Drawing.Point(184, 167);
            this.sup_id_txt.Name = "sup_id_txt";
            this.sup_id_txt.Size = new System.Drawing.Size(129, 20);
            this.sup_id_txt.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(109, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(18, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "ID";
            // 
            // edit_sup_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(657, 450);
            this.Controls.Add(this.supplier_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "edit_sup_form";
            this.Text = "edit_sup_form";
            this.supplier_panel.ResumeLayout(false);
            this.supplier_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button back_btn;
        private System.Windows.Forms.Panel supplier_panel;
        private System.Windows.Forms.Button supplier_panel_close_app_btn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox sup_email_txt;
        private System.Windows.Forms.TextBox sup_phone_txt;
        private System.Windows.Forms.TextBox sup_name_txt;
        private System.Windows.Forms.TextBox sup_address_txt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button save_edit_btn;
        private System.Windows.Forms.ComboBox sup_br_combo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox sup_id_txt;
    }
}