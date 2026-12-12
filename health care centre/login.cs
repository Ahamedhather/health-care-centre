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
    public partial class login : Form
    {
        private DBConnection dbConn;
        public login()
        {
            InitializeComponent();
            dbConn = new DBConnection();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                dbConn.OpenConnection();
                string query = "SELECT * FROM Logins WHERE Username=@Username AND Password=@Password";
                using (MySqlCommand cmd = new MySqlCommand(query, dbConn.GetConnection()))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        MessageBox.Show("Login successful!");
                        // Redirect to dashboard
                        this.Hide();  // Hide the login form
                        DashboardForm dashboard = new DashboardForm();
                        dashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                dbConn.CloseConnection();
            }
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
