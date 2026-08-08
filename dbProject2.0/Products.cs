
//using System;
//using System.Windows.Forms;

//namespace dbProject2._0
//{
//    public partial class Products : Form
//    {
//        private admin_form adminForm; // reference to admin_form

//        // Pass admin_form instance in constructor
//        public Products(admin_form admin)
//        {

//            InitializeComponent();
//            this.adminForm = admin;


//            //// Link the X label click event
//            //this.label1.Click += new EventHandler(label1_Click);

//            //// Optional: change cursor for label to look like a button
//            //this.label1.Cursor = Cursors.Hand;
//        }

//        private void Products_Load(object sender, EventArgs e)
//        {
//            // Form load placeholder (optional)
//        }

//        // X label click event to close application
//        private void label1_Click(object sender, EventArgs e)
//        {
//            Application.Exit(); // Closes the entire application
//        }

//        // Add Product button click
//        private void btnAddProduct_Click(object sender, EventArgs e)
//        {
//            // Open AddProduct form and hide admin + products
//            AddProduct addForm = new AddProduct(adminForm, this); // pass references
//            this.Hide();
//            adminForm.Hide();
//            addForm.Show();
//        }

//        // Delete Product button click
//        private void btnDeleteProduct_Click(object sender, EventArgs e)
//        {
//            DeleteProduct deleteProduct = new DeleteProduct(adminForm,this);
//            deleteProduct.Show();
//            this.Hide();
//            adminForm.Hide();
//        }

//        // Edit Product button click
//        private void btnEditProduct_Click(object sender, EventArgs e)
//        {
//            EditProduct editProduct = new EditProduct(adminForm,this);
//            editProduct.Show();
//            this.Hide();
//            adminForm.Hide();
//        }

//        // View Product button click
//        private void btnViewProduct_Click(object sender, EventArgs e)
//        {
//            ViewProducts viewProducts = new ViewProducts(adminForm,this);
//            viewProducts.Show();
//            this.Hide();
//            adminForm.Hide();
//        }

//        // Method to show this form again from AddProduct
//        public void ShowAgain()
//        {
//            this.Show();
//        }
//    }
//}
using System;
using System.Windows.Forms;

namespace dbProject2._0
{
    public partial class Products : Form
    {
        // Constructor with no parameters
        public Products()
        {
            InitializeComponent();
        }

        private void Products_Load(object sender, EventArgs e)
        {
            // Form load placeholder (optional)
        }

        // X label click event to close application
        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Closes the entire application
        }


        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProduct addForm = new AddProduct();
            addForm.FormClosed += (s, args) => this.Show(); // show Form1 when AddProduct closes
            addForm.Show();
           // this.Hide(); // hide Form1
        }



        // Delete Product button click
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            DeleteProduct deleteProduct = new DeleteProduct();
            deleteProduct.Show();
        }

        // Edit Product button click
        private void btnEditProduct_Click(object sender, EventArgs e)
        {
            EditProduct editProduct = new EditProduct();
            editProduct.Show();
        }

        // View Product button click
        private void btnViewProduct_Click(object sender, EventArgs e)
        {
            ViewProducts viewProducts = new ViewProducts();
            viewProducts.Show();
        }
        //private void btnAddProduct_Click(object sender, EventArgs e)
        //{
        //    // Get the already opened admin_form
        //    admin_form admin = this.ParentForm as admin_form;

        //    if (admin != null)
        //    {
        //        AddProduct addProduct = new AddProduct();
        //        admin.LoadFormInPanel(addProduct);
        //    }
        //}

        //private void btnDeleteProduct_Click(object sender, EventArgs e)
        //{
        //    admin_form admin = this.ParentForm as admin_form;

        //    if (admin != null)
        //    {
        //        DeleteProduct deleteProduct = new DeleteProduct();
        //        admin.LoadFormInPanel(deleteProduct);
        //    }
        //}

        //private void btnEditProduct_Click(object sender, EventArgs e)
        //{
        //    admin_form admin = this.ParentForm as admin_form;

        //    if (admin != null)
        //    {
        //        EditProduct editProduct = new EditProduct();
        //        admin.LoadFormInPanel(editProduct);
        //    }
        //}

        //private void btnViewProduct_Click(object sender, EventArgs e)
        //{
        //    admin_form admin = this.ParentForm as admin_form;

        //    if (admin != null)
        //    {
        //        ViewProducts viewProducts = new ViewProducts();
        //        admin.LoadFormInPanel(viewProducts);
        //    }
        //}
    }
}
