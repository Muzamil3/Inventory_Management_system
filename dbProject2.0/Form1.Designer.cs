namespace dbProject2._0
{
    partial class Form1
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
            this.Admin_btn = new System.Windows.Forms.Button();
            this.Employee_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Admin_btn
            // 
            this.Admin_btn.Location = new System.Drawing.Point(473, 142);
            this.Admin_btn.Name = "Admin_btn";
            this.Admin_btn.Size = new System.Drawing.Size(75, 23);
            this.Admin_btn.TabIndex = 0;
            this.Admin_btn.Text = "Admin";
            this.Admin_btn.UseVisualStyleBackColor = true;
            this.Admin_btn.Click += new System.EventHandler(this.Admin_btn_Click);
            // 
            // Employee_btn
            // 
            this.Employee_btn.Location = new System.Drawing.Point(164, 142);
            this.Employee_btn.Name = "Employee_btn";
            this.Employee_btn.Size = new System.Drawing.Size(75, 23);
            this.Employee_btn.TabIndex = 1;
            this.Employee_btn.Text = "Employee";
            this.Employee_btn.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Employee_btn);
            this.Controls.Add(this.Admin_btn);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Admin_btn;
        private System.Windows.Forms.Button Employee_btn;
    }
}

