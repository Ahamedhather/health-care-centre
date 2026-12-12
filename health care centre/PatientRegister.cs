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
    public partial class PatientRegister : Form
    {
        /*private DBConnection dbConn;
         */
        private string connString = "Server=localhost;Database=db-hms;Uid=root;Pwd=;";
        public PatientRegister()
        {
            InitializeComponent();
            //dbConn = new DBConnection();  // Initialize DBConnection
            getData();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open(); // Open MySQL connection
                    string query = "INSERT INTO patientinfos (Name, Phone, Address, DiseaseName, RoomNo, RoomFloor) VALUES (@Name, @Phone, @Address, @DiseaseName, @RoomNo, @RoomFloor)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtPName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPPhone.Text);
                        cmd.Parameters.AddWithValue("@Address", txtPAddress.Text);
                        cmd.Parameters.AddWithValue("@DiseaseName", txtPDisease.Text);
                        cmd.Parameters.AddWithValue("@RoomNo", txtPRoomNo.Text);
                        cmd.Parameters.AddWithValue("@RoomFloor", txtPRoomFloor.Text);

                        cmd.ExecuteNonQuery(); // Execute the query
                        MessageBox.Show("Record added successfully.");
                    }
                }
                getData();  // Refresh the data in DataGridView
                clearFields();  // Clear the input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding data: " + ex.Message);
            }
        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtPatientID.Text);
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open(); // Open MySQL connection
                    string query = "UPDATE patientinfos SET Name=@Name, Phone=@Phone, Address=@Address, DiseaseName=@DiseaseName, RoomNo=@RoomNo, RoomFloor=@RoomFloor WHERE PatientID=@PatientID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", txtPName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPPhone.Text);
                        cmd.Parameters.AddWithValue("@Address", txtPAddress.Text);
                        cmd.Parameters.AddWithValue("@DiseaseName", txtPDisease.Text);
                        cmd.Parameters.AddWithValue("@RoomNo", txtPRoomNo.Text);
                        cmd.Parameters.AddWithValue("@RoomFloor", txtPRoomFloor.Text);
                        cmd.Parameters.AddWithValue("@PatientID", id);

                        cmd.ExecuteNonQuery(); // Execute the query
                        MessageBox.Show("Record updated successfully.");
                    }
                }
                getData();  // Refresh the data in DataGridView
                clearFields();  // Clear the input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating data: " + ex.Message);
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txtPatientID.Text);
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open(); // Open MySQL connection
                    string query = "DELETE FROM patientinfos WHERE PatientID=@PatientID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", id);

                        if (MessageBox.Show("Are you sure to delete this record?", "Delete Record", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            cmd.ExecuteNonQuery(); // Execute the query
                            MessageBox.Show("Record deleted successfully.");
                        }
                    }
                }
                getData();  // Refresh the data in DataGridView
                clearFields();  // Clear the input fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting data: " + ex.Message);
            }
        }
        void clearFields()
        {
            txtPatientID.Text = "";
            txtPName.Text = "";
            txtPPhone.Text = "";
            txtPAddress.Text = "";
            txtPDisease.Text = "";
            txtPRoomNo.Text = "";
            txtPRoomFloor.Text = "";
        }
        void getData()

        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open(); // Open MySQL connection
                    string query = "SELECT * FROM patientinfos";

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        gvPatientInfo.DataSource = dt;  // Set data source for DataGridView
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
            }
        }


        private void txtsharch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                getData();  // Reload all data when the search box is empty
            }
            else
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();  // Open MySQL connection
                        string searchName = txtSearch.Text;
                        string query = "SELECT * FROM patientinfos WHERE Name LIKE @Name"; // Search query using LIKE

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@Name", "%" + searchName + "%");  // Use parameterized query
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);  // Fill DataTable with search results
                            gvPatientInfo.DataSource = dt;  // Bind DataGridView to search results
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching data: " + ex.Message);  // Show error if search fails
                }
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Patient Information";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.gvPatientInfo);
        }

        private void gvPatientInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (gvPatientInfo.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                {
                    gvPatientInfo.CurrentRow.Selected = true;
                    txtPatientID.Text = gvPatientInfo.Rows[e.RowIndex].Cells["PatientID"].FormattedValue.ToString();
                    txtPName.Text = gvPatientInfo.Rows[e.RowIndex].Cells["Name"].FormattedValue.ToString();
                    txtPPhone.Text = gvPatientInfo.Rows[e.RowIndex].Cells["Phone"].FormattedValue.ToString();
                    txtPAddress.Text = gvPatientInfo.Rows[e.RowIndex].Cells["Address"].FormattedValue.ToString();
                    txtPDisease.Text = gvPatientInfo.Rows[e.RowIndex].Cells["DiseaseName"].FormattedValue.ToString();
                    txtPRoomNo.Text = gvPatientInfo.Rows[e.RowIndex].Cells["RoomNo"].FormattedValue.ToString();
                    txtPRoomFloor.Text = gvPatientInfo.Rows[e.RowIndex].Cells["RoomFloor"].FormattedValue.ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot display its data.");
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void txtPatientID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
