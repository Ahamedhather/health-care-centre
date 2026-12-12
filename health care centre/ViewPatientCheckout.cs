using DGVPrinterHelper;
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
    public partial class ViewPatientCheckout : Form
    {
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;"; // Update with your MySQL connection string

        //private DBConnection dbConn; // Use the DBConnection class
        public ViewPatientCheckout()
        {
            InitializeComponent();
            //dbConn = new DBConnection(); // Initialize the DBConnection
            getData();  // Load initial data
        }
        void getData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM patientcheckouts";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    gvPatientsCheckout.DataSource = dt; // Bind data to the DataGridView
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }
    

    private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                getData(); // Reload data if search box is empty
            }
            else
            {
                string searchName = txtSearch.Text;
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string searchQuery = "SELECT * FROM patientcheckouts WHERE Name LIKE @Name";
                        using (MySqlCommand cmd = new MySqlCommand(searchQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", "%" + searchName + "%");
                            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvPatientsCheckout.DataSource = dt; // Bind search results to DataGridView
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error searching data: " + ex.Message);
                    }
                }
            }

        }

        private void bntprint_Click(object sender, EventArgs e)
        {

            try
            {
                DGVPrinter printer = new DGVPrinter
                {
                    Title = "Patients Report", // Header
                    SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy")),
                    SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip,
                    PageNumbers = true,
                    PageNumberInHeader = false,
                    PorportionalColumns = true,
                    HeaderCellAlignment = StringAlignment.Near,
                    FooterSpacing = 15
                };
                // Print in landscape mode
                printer.printDocument.DefaultPageSettings.Landscape = true;
                printer.PrintDataGridView(gvPatientsCheckout); // Print the DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error printing: " + ex.Message);
            }
        }
    }
}
