using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;


namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        

        public string TableCurrentName = "categories";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            webshop.console.Program.SQLupload();
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }
        public static DataTable SqlSelectTable(string TableName)
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection conn = new MySqlConnection())
                {
                    string sql = $"SELECT * FROM {TableName}";
                    
                    conn.ConnectionString = "server=localhost;user=root;database=WebshopDB;port=3306;password=;CharSet=utf8mb4;";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn))
                    {
                        try
                        {
                            adapter.Fill(dt);
                        }
                        catch (Exception)
                        {

                            throw;
                        }
                        
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            return dt;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            TableCurrentName = "orderitems";
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Categories_Click(object sender, EventArgs e)
        {
            TableCurrentName = "categories";
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }

        private void Products_Click(object sender, EventArgs e)
        {
            TableCurrentName = "products";
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }

        private void Customers_Click(object sender, EventArgs e)
        {
            TableCurrentName = "customers";
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }

        private void Orders_Click(object sender, EventArgs e)
        {
            TableCurrentName = "orders";
            dataGridView1.DataSource = SqlSelectTable(TableCurrentName);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
