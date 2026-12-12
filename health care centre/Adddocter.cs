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

namespace health_care_centre
{
    public partial class Adddocter : Form
    {
        //private DBConnection dbConn;
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;";  // Connection string
        public Adddocter()
        {
            InitializeComponent();
            //dbConn = new DBConnection();
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtQualification.Text = "";
            txtPosition.Text = "";
        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            // Open a direct MySqlConnection for insert operation
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();  // Open connection
                    string query = "INSERT INTO doctorinfos (Name, Phone, Address, Qualification, Position) VALUES (@Name, @Phone, @Address, @Qualification, @Position)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Add values to parameters to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Name", txtName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@Qualification", txtQualification.Text);
                        cmd.Parameters.AddWithValue("@Position", txtPosition.Text);

                        cmd.ExecuteNonQuery();  // Execute the insert command
                        MessageBox.Show("Doctor information added successfully!");

                        // Clear the fields after adding the record
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);  // Handle exceptions
                }
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            ClearFields(); // Call clear method
        }
    }
}
