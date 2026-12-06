namespace WindowsFormsApp1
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.SearchTextBox = new System.Windows.Forms.TextBox();
            this.Categories = new System.Windows.Forms.Button();
            this.Products = new System.Windows.Forms.Button();
            this.Customers = new System.Windows.Forms.Button();
            this.Orders = new System.Windows.Forms.Button();
            this.OrderItems = new System.Windows.Forms.Button();
            this.ExitButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 224);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1919, 588);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // SearchTextBox
            // 
            this.SearchTextBox.Location = new System.Drawing.Point(566, 134);
            this.SearchTextBox.Name = "SearchTextBox";
            this.SearchTextBox.Size = new System.Drawing.Size(853, 20);
            this.SearchTextBox.TabIndex = 1;
            this.SearchTextBox.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Categories
            // 
            this.Categories.Location = new System.Drawing.Point(487, 12);
            this.Categories.Name = "Categories";
            this.Categories.Size = new System.Drawing.Size(176, 72);
            this.Categories.TabIndex = 2;
            this.Categories.Text = "Categories";
            this.Categories.UseVisualStyleBackColor = true;
            this.Categories.Click += new System.EventHandler(this.Categories_Click);
            // 
            // Products
            // 
            this.Products.Location = new System.Drawing.Point(669, 12);
            this.Products.Name = "Products";
            this.Products.Size = new System.Drawing.Size(176, 72);
            this.Products.TabIndex = 3;
            this.Products.Text = "Products";
            this.Products.UseVisualStyleBackColor = true;
            this.Products.Click += new System.EventHandler(this.Products_Click);
            // 
            // Customers
            // 
            this.Customers.Location = new System.Drawing.Point(851, 12);
            this.Customers.Name = "Customers";
            this.Customers.Size = new System.Drawing.Size(176, 72);
            this.Customers.TabIndex = 4;
            this.Customers.Text = "Customers";
            this.Customers.UseVisualStyleBackColor = true;
            this.Customers.Click += new System.EventHandler(this.Customers_Click);
            // 
            // Orders
            // 
            this.Orders.Location = new System.Drawing.Point(1033, 12);
            this.Orders.Name = "Orders";
            this.Orders.Size = new System.Drawing.Size(176, 72);
            this.Orders.TabIndex = 5;
            this.Orders.Text = "Orders";
            this.Orders.UseVisualStyleBackColor = true;
            this.Orders.Click += new System.EventHandler(this.Orders_Click);
            // 
            // OrderItems
            // 
            this.OrderItems.Location = new System.Drawing.Point(1215, 12);
            this.OrderItems.Name = "OrderItems";
            this.OrderItems.Size = new System.Drawing.Size(176, 72);
            this.OrderItems.TabIndex = 6;
            this.OrderItems.Text = "OrderItems";
            this.OrderItems.UseVisualStyleBackColor = true;
            this.OrderItems.Click += new System.EventHandler(this.button5_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.Location = new System.Drawing.Point(1769, 891);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(162, 63);
            this.ExitButton.TabIndex = 7;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2029, 966);
            this.Controls.Add(this.ExitButton);
            this.Controls.Add(this.OrderItems);
            this.Controls.Add(this.Orders);
            this.Controls.Add(this.Customers);
            this.Controls.Add(this.Products);
            this.Controls.Add(this.Categories);
            this.Controls.Add(this.SearchTextBox);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox SearchTextBox;
        private System.Windows.Forms.Button Categories;
        private System.Windows.Forms.Button Products;
        private System.Windows.Forms.Button Customers;
        private System.Windows.Forms.Button Orders;
        private System.Windows.Forms.Button OrderItems;
        private System.Windows.Forms.Button ExitButton;
    }
}

