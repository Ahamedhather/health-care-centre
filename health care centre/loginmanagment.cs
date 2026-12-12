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
    public partial class loginmanagment : Form
    {
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;"; // Update with your MySQL connection string
        //private DBConnection dbConn; // Assuming you have the DBConnection class
        public loginmanagment()
        {
            InitializeComponent();
            //dbConn = new DBConnection();
            LoadData(); // Load data into DataGridView on form load
        }

        private void btnAda_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = @"INSERT INTO logins (Username, Password, FirstName, LastName) 
                                           VALUES (@Username, @Password, @FirstName, @LastName)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // Hash password in production
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User added successfully.");
                    }
                }
                LoadData(); // Reload data after addition
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (dgvLogin.CurrentRow != null)
            {
                int loginId = Convert.ToInt32(dgvLogin.CurrentRow.Cells["LoginID"].Value); // Get selected LoginID
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string updateQuery = @"UPDATE logins SET 
                                               Username = @Username, 
                                               Password = @Password, 
                                               FirstName = @FirstName, 
                                               LastName = @LastName 
                                               WHERE LoginID = @LoginID";
                        using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@LoginID", loginId);
                            cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                            cmd.Parameters.AddWithValue("@Password", txtPassword.Text); // Hash password in production
                            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("User updated successfully.");
                        }
                    }
                    LoadData(); // Reload data after update
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a user to update.");
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvLogin.CurrentRow != null)
            {
                int loginId = Convert.ToInt32(dgvLogin.CurrentRow.Cells["LoginID"].Value); // Get selected LoginID
                if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                        {
                            conn.Open();
                            string deleteQuery = "DELETE FROM logins WHERE LoginID = @LoginID";
                            using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@LoginID", loginId);
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("User deleted successfully.");
                            }
                        }
                        LoadData(); // Reload data after deletion
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }
        private void LoadData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM logins";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvLogin.DataSource = dt; // Bind data to DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }

        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLogin.Rows[e.RowIndex];
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString(); // Consider hashing password in production
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
            }
        }
    }
}
