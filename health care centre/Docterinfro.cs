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
    public partial class Docterinfro : Form
    {
        //private DBConnection dbConn;
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;";  // MySQL connection string
        public Docterinfro()
        {
            InitializeComponent();
          //  dbConn = new DBConnection();  // Initialize DBConnection
            getData();
            DGVPrinter printer = new DGVPrinter();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtDID.Text);
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM doctorinfos WHERE DoctorID = @DoctorID";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DoctorID", id);
                        if (MessageBox.Show("Are you sure to delete this record?", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Record deleted successfully.");
                        }
                    }
                }
                getData();
                clearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting data: " + ex.Message);
            }
        }
        void clearFields()
        {
            txtDID.Text = "";
            txtDName.Text = "";
            txtDPhone.Text = "";
            txtDAddress.Text = "";
            txtDQualification.Text = "";
            txtDPosition.Text = "";
        }

        void getData()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM doctorinfos";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        gvDoctorInfo.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtDID.Text);
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE doctorinfos SET Name=@Name, Phone=@Phone, Address=@Address, Qualification=@Qualification, Position=@Position WHERE DoctorID=@DoctorID";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtDName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtDPhone.Text);
                        cmd.Parameters.AddWithValue("@Address", txtDAddress.Text);
                        cmd.Parameters.AddWithValue("@Qualification", txtDQualification.Text);
                        cmd.Parameters.AddWithValue("@Position", txtDPosition.Text);
                        cmd.Parameters.AddWithValue("@DoctorID", id);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record updated successfully.");
                    }
                }
                getData();
                clearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }
        }

        private void docterdvg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (gvDoctorInfo.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                {
                    gvDoctorInfo.CurrentRow.Selected = true;
                    txtDID.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["DoctorID"].FormattedValue.ToString();
                    txtDName.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["Name"].FormattedValue.ToString();
                    txtDPhone.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["Phone"].FormattedValue.ToString();
                    txtDAddress.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["Address"].FormattedValue.ToString();
                    txtDQualification.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["Qualification"].FormattedValue.ToString();
                    txtDPosition.Text = gvDoctorInfo.Rows[e.RowIndex].Cells["Position"].FormattedValue.ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot display its data.");
            }

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                getData();
            }
            else
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string searchName = txtSearch.Text;
                        string query = "SELECT * FROM doctorinfos WHERE Name LIKE @Name";
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@Name", "%" + searchName + "%");
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            gvDoctorInfo.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching data: " + ex.Message);
                }
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Doctors Information";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.gvDoctorInfo);
        }
    }
}
