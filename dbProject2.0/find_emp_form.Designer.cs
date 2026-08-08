namespace dbProject2._0
{
    partial class find_emp_form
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(find_emp_form));
            this.supplier_panel = new System.Windows.Forms.Panel();
            this.leave_check = new System.Windows.Forms.CheckBox();
            this.join_check = new System.Windows.Forms.CheckBox();
            this.byleave_date = new System.Windows.Forms.DateTimePicker();
            this.byjoin_date = new System.Windows.Forms.DateTimePicker();
            this.back_btn = new System.Windows.Forms.Button();
            this.clear_btn = new System.Windows.Forms.Button();
            this.view_btn = new System.Windows.Forms.Button();
            this.bystatus_combo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bysalary_txt = new System.Windows.Forms.TextBox();
            this.byid_txt = new System.Windows.Forms.TextBox();
            this.emp_list = new System.Windows.Forms.ListView();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label7 = new System.Windows.Forms.Label();
            this.watchInventoryDataSet = new dbProject2._0.watchInventoryDataSet();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.employeeTableAdapter = new dbProject2._0.watchInventoryDataSetTableAdapters.EmployeeTableAdapter();
            this.watchInventoryDatabaseDataSet = new dbProject2._0.WatchInventoryDatabaseDataSet();
            this.watchInventoryDatabaseDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.watchInventoryDatabase = new dbProject2._0.WatchInventoryDatabase();
            this.watchInventoryDatabaseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.supplier_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // supplier_panel
            // 
            this.supplier_panel.BackColor = System.Drawing.Color.Ivory;
            this.supplier_panel.Controls.Add(this.leave_check);
            this.supplier_panel.Controls.Add(this.join_check);
            this.supplier_panel.Controls.Add(this.byleave_date);
            this.supplier_panel.Controls.Add(this.byjoin_date);
            this.supplier_panel.Controls.Add(this.back_btn);
            this.supplier_panel.Controls.Add(this.clear_btn);
            this.supplier_panel.Controls.Add(this.view_btn);
            this.supplier_panel.Controls.Add(this.bystatus_combo);
            this.supplier_panel.Controls.Add(this.label5);
            this.supplier_panel.Controls.Add(this.label4);
            this.supplier_panel.Controls.Add(this.label3);
            this.supplier_panel.Controls.Add(this.label2);
            this.supplier_panel.Controls.Add(this.label1);
            this.supplier_panel.Controls.Add(this.bysalary_txt);
            this.supplier_panel.Controls.Add(this.byid_txt);
            this.supplier_panel.Controls.Add(this.emp_list);
            this.supplier_panel.Controls.Add(this.button1);
            this.supplier_panel.Controls.Add(this.pictureBox1);
            this.supplier_panel.Controls.Add(this.label7);
            this.supplier_panel.Location = new System.Drawing.Point(-2, 0);
            this.supplier_panel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.supplier_panel.Name = "supplier_panel";
            this.supplier_panel.Size = new System.Drawing.Size(1074, 692);
            this.supplier_panel.TabIndex = 23;
            // 
            // leave_check
            // 
            this.leave_check.AutoSize = true;
            this.leave_check.Location = new System.Drawing.Point(936, 298);
            this.leave_check.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.leave_check.Name = "leave_check";
            this.leave_check.Size = new System.Drawing.Size(22, 21);
            this.leave_check.TabIndex = 40;
            this.leave_check.UseVisualStyleBackColor = true;
            // 
            // join_check
            // 
            this.join_check.AutoSize = true;
            this.join_check.Location = new System.Drawing.Point(466, 298);
            this.join_check.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.join_check.Name = "join_check";
            this.join_check.Size = new System.Drawing.Size(22, 21);
            this.join_check.TabIndex = 39;
            this.join_check.UseVisualStyleBackColor = true;
            // 
            // byleave_date
            // 
            this.byleave_date.Location = new System.Drawing.Point(657, 295);
            this.byleave_date.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.byleave_date.Name = "byleave_date";
            this.byleave_date.Size = new System.Drawing.Size(268, 26);
            this.byleave_date.TabIndex = 38;
            // 
            // byjoin_date
            // 
            this.byjoin_date.Location = new System.Drawing.Point(186, 295);
            this.byjoin_date.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.byjoin_date.Name = "byjoin_date";
            this.byjoin_date.Size = new System.Drawing.Size(270, 26);
            this.byjoin_date.TabIndex = 37;
            // 
            // back_btn
            // 
            this.back_btn.BackColor = System.Drawing.Color.Teal;
            this.back_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.back_btn.ForeColor = System.Drawing.Color.Ivory;
            this.back_btn.Location = new System.Drawing.Point(662, 365);
            this.back_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.back_btn.Name = "back_btn";
            this.back_btn.Size = new System.Drawing.Size(170, 63);
            this.back_btn.TabIndex = 36;
            this.back_btn.Text = "Back";
            this.back_btn.UseVisualStyleBackColor = false;
            this.back_btn.Click += new System.EventHandler(this.back_btn_Click_1);
            // 
            // clear_btn
            // 
            this.clear_btn.BackColor = System.Drawing.Color.Teal;
            this.clear_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clear_btn.ForeColor = System.Drawing.Color.Ivory;
            this.clear_btn.Location = new System.Drawing.Point(412, 365);
            this.clear_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.clear_btn.Name = "clear_btn";
            this.clear_btn.Size = new System.Drawing.Size(170, 63);
            this.clear_btn.TabIndex = 35;
            this.clear_btn.Text = "Clear Fields";
            this.clear_btn.UseVisualStyleBackColor = false;
            this.clear_btn.Click += new System.EventHandler(this.clear_btn_Click);
            // 
            // view_btn
            // 
            this.view_btn.BackColor = System.Drawing.Color.Teal;
            this.view_btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.view_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_btn.ForeColor = System.Drawing.Color.Ivory;
            this.view_btn.Location = new System.Drawing.Point(162, 365);
            this.view_btn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.view_btn.Name = "view_btn";
            this.view_btn.Size = new System.Drawing.Size(170, 63);
            this.view_btn.TabIndex = 34;
            this.view_btn.Text = "View";
            this.view_btn.UseVisualStyleBackColor = false;
            this.view_btn.Click += new System.EventHandler(this.view_btn_Click);
            // 
            // bystatus_combo
            // 
            this.bystatus_combo.AllowDrop = true;
            this.bystatus_combo.FormattingEnabled = true;
            this.bystatus_combo.Location = new System.Drawing.Point(446, 215);
            this.bystatus_combo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bystatus_combo.Name = "bystatus_combo";
            this.bystatus_combo.Size = new System.Drawing.Size(180, 28);
            this.bystatus_combo.TabIndex = 30;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(524, 300);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(125, 20);
            this.label5.TabIndex = 29;
            this.label5.Text = "By Leaving Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(56, 298);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 20);
            this.label4.TabIndex = 28;
            this.label4.Text = "By Joining Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(358, 228);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 20);
            this.label3.TabIndex = 27;
            this.label3.Text = "By Status";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(656, 222);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 20);
            this.label2.TabIndex = 26;
            this.label2.Text = "By Salary";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(104, 220);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 20);
            this.label1.TabIndex = 25;
            this.label1.Text = "By ID";
            // 
            // bysalary_txt
            // 
            this.bysalary_txt.Location = new System.Drawing.Point(741, 217);
            this.bysalary_txt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bysalary_txt.Name = "bysalary_txt";
            this.bysalary_txt.Size = new System.Drawing.Size(148, 26);
            this.bysalary_txt.TabIndex = 22;
            // 
            // byid_txt
            // 
            this.byid_txt.Location = new System.Drawing.Point(162, 217);
            this.byid_txt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.byid_txt.Name = "byid_txt";
            this.byid_txt.Size = new System.Drawing.Size(148, 26);
            this.byid_txt.TabIndex = 21;
            // 
            // emp_list
            // 
            this.emp_list.HideSelection = false;
            this.emp_list.Location = new System.Drawing.Point(20, 466);
            this.emp_list.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.emp_list.Name = "emp_list";
            this.emp_list.Size = new System.Drawing.Size(937, 206);
            this.emp_list.TabIndex = 20;
            this.emp_list.UseCompatibleStateImageBehavior = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Location = new System.Drawing.Point(892, 18);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(66, 49);
            this.button1.TabIndex = 19;
            this.button1.Text = "X";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(142, 45);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(114, 113);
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
            this.label7.Location = new System.Drawing.Point(277, 78);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(555, 53);
            this.label7.TabIndex = 17;
            this.label7.Text = "Employee Management";
            // 
            // watchInventoryDataSet
            // 
            this.watchInventoryDataSet.DataSetName = "watchInventoryDataSet";
            this.watchInventoryDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataMember = "Employee";
            this.employeeBindingSource.DataSource = this.watchInventoryDataSet;
            // 
            // employeeTableAdapter
            // 
            this.employeeTableAdapter.ClearBeforeFill = true;
            // 
            // watchInventoryDatabaseDataSet
            // 
            this.watchInventoryDatabaseDataSet.DataSetName = "WatchInventoryDatabaseDataSet";
            this.watchInventoryDatabaseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // watchInventoryDatabaseDataSetBindingSource
            // 
            this.watchInventoryDatabaseDataSetBindingSource.DataSource = this.watchInventoryDatabaseDataSet;
            this.watchInventoryDatabaseDataSetBindingSource.Position = 0;
            // 
            // watchInventoryDatabase
            // 
            this.watchInventoryDatabase.DataSetName = "WatchInventoryDatabase";
            this.watchInventoryDatabase.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // watchInventoryDatabaseBindingSource
            // 
            this.watchInventoryDatabaseBindingSource.DataSource = this.watchInventoryDatabase;
            this.watchInventoryDatabaseBindingSource.Position = 0;
            // 
            // find_emp_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 692);
            this.Controls.Add(this.supplier_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "find_emp_form";
            this.Text = "find_emp_form";
            this.Load += new System.EventHandler(this.find_emp_form_Load);
            this.supplier_panel.ResumeLayout(false);
            this.supplier_panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.watchInventoryDatabaseBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel supplier_panel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label7;
        private watchInventoryDataSet watchInventoryDataSet;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private watchInventoryDataSetTableAdapters.EmployeeTableAdapter employeeTableAdapter;
        private System.Windows.Forms.BindingSource watchInventoryDatabaseDataSetBindingSource;
        private WatchInventoryDatabaseDataSet watchInventoryDatabaseDataSet;
        private WatchInventoryDatabase watchInventoryDatabase;
        private System.Windows.Forms.BindingSource watchInventoryDatabaseBindingSource;
        private System.Windows.Forms.ListView emp_list;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox bysalary_txt;
        private System.Windows.Forms.TextBox byid_txt;
        private System.Windows.Forms.ComboBox bystatus_combo;
        private System.Windows.Forms.Button view_btn;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.Button back_btn;
        private System.Windows.Forms.CheckBox join_check;
        private System.Windows.Forms.DateTimePicker byleave_date;
        private System.Windows.Forms.DateTimePicker byjoin_date;
        private System.Windows.Forms.CheckBox leave_check;
    }
}