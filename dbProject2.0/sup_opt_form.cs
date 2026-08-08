using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class sup_opt_form : Form
    {
        public sup_opt_form()
        {
            InitializeComponent();
        }

        private void supplier_panel_close_app_btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void sup_add_btn_Click(object sender, EventArgs e)
        {
            // Get the parent admin_form that is hosting this form
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                supplier_form supForm = new supplier_form();
                admin.LoadFormInPanel(supForm);
            }
        }

        private void sup_edit_btn_Click(object sender, EventArgs e)
        {
            // Get admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                edit_sup_form editForm = new edit_sup_form();

                // 🔥 IMPORTANT: Load ComboBox data BEFORE showing form
                editForm.LoadBrandNames();

                admin.LoadFormInPanel(editForm);
            }
        }


        private void sup_find_btn_Click(object sender, EventArgs e)
        {
            // Get the admin_form that owns load_panel
            admin_form admin = this.ParentForm as admin_form;

            if (admin != null)
            {
                find_sup_form findForm = new find_sup_form();

                // Load find_sup_form into the panel
                admin.LoadFormInPanel(findForm);

                // Populate sup_br_combo with brand names
                findForm.LoadBrandNames();
            }
        }


    }
}
