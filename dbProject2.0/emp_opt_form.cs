using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class emp_opt_form : Form
    {
        public emp_opt_form()
        {
            InitializeComponent();
        }

        private void supplier_panel_close_app_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Get the admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                add_emp_form addForm = new add_emp_form();

                // Load add_emp_form into the panel
                admin.LoadFormInPanel(addForm);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                edit_emp_form editForm = new edit_emp_form();
                admin.LoadFormInPanel(editForm);

                // Populate emp_id_combo via public method
                editForm.LoadEmployeeIDs();
                editForm.PopulateStatusCombo();

            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            // Get the admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;
            

            if (admin != null)
            {
                find_emp_form findForm = new find_emp_form(); // or find_emp_panel if it's a Form
                admin.LoadFormInPanel(findForm);
            }
        }

    }
}
