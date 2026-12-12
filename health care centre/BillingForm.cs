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
    public partial class BillingForm : Form
    {
        //private DBConnection dbConn;
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;";  // MySQL connection string
        public BillingForm()
        {
            InitializeComponent();
            LoadBillingData();
            gvBilling.CellClick += gvBilling_CellClick;
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO bills (PatientID, Amount, PaymentStatus) VALUES (@PatientID, @Amount, @PaymentStatus)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@Amount", txtAmount.Text);
                    cmd.Parameters.AddWithValue("@PaymentStatus", txtPaymentStatus.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Billing record added.");
                    LoadBillingData();
                    clearFields();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE bills SET PatientID=@PatientID, Amount=@Amount, PaymentStatus=@PaymentStatus WHERE BillID=@BillID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillID", txtBillID.Text);
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@Amount", txtAmount.Text);
                    cmd.Parameters.AddWithValue("@PaymentStatus", txtPaymentStatus.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Billing record updated.");
                    LoadBillingData();
                    clearFields();
                }
            }
        }

        private void LoadBillingData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "SELECT * FROM bills";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvBilling.DataSource = dt;
            }
        }

        /* private void LoadBillingData()
         {
             using (MySqlConnection conn = new MySqlConnection(connectionString))
             {
                 try
                 {
                     conn.Open();
                     string query = "SELECT * FROM billing";
                     MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                     DataTable dt = new DataTable();
                     adapter.Fill(dt);
                     gvBilling.DataSource = dt;
                 }
                 catch (MySqlException ex)
                 {
                     if (ex.Number == 1146) // Error code for "Table doesn't exist"
                     {
                         MessageBox.Show("The 'billing' table does not exist in the database. Please check your database setup.",
                                         "Table Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     }
                     else
                     {
                         MessageBox.Show("An error occurred: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                     }
                 }
                 finally
                 {
                     conn.Close();
                 }
             }
         }*/


        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM bills WHERE BillID=@BillID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BillID", txtBillID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Billing record deleted.");
                    LoadBillingData();
                    clearFields();
                }
            }
        }
        void clearFields()
        {
            txtBillID.Text = "";
            txtPatientID.Text = "";
            txtAmount.Text = "";
            txtPaymentStatus.Text = "";
           
        }

        /*private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                LoadBillingData();
            }
            else
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string searchName = txtSearch.Text;
                        string query = "SELECT * FROM bills WHERE PatientID LIKE @PatientID";
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@Name", "%" + searchName + "%");
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvBilling.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching data: " + ex.Message);
                }
            }*/
        

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Bill Information";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.gvBilling);
        }

        private void gvBilling_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) // Ensure a row is selected
            {
                DataGridViewRow row = gvBilling.Rows[e.RowIndex];

                txtBillID.Text = row.Cells["BillID"].Value.ToString();
                txtPatientID.Text = row.Cells["PatientID"].Value.ToString();
                txtAmount.Text = row.Cells["Amount"].Value.ToString();
                txtPaymentStatus.Text = row.Cells["PaymentStatus"].Value.ToString();
            }
        }
    }
}
