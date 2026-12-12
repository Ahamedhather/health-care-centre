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
    public partial class AppointmentForm : Form
    {
        //private DBConnection dbConn;
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;";  // MySQL connection string

        public AppointmentForm()
        {
            InitializeComponent();
            LoadAppointments();
        }



        private void LoadAppointments()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "SELECT * FROM appointments";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvAppointments.DataSource = dt;
            }
        }
        void clearFields()
        {
            txtPatientID.Text = "";
            txtPatientID.Text = "";
            txtDoctorID.Text = "";
            txtAppointmentID.Text = "";

        }




        private void btnadd_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO appointments (PatientID, DoctorID, AppointmentDate, AppointmentTime, Status) " +
                               "VALUES (@PatientID, @DoctorID, @AppointmentDate, @AppointmentTime, @Status)";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@DoctorID", txtDoctorID.Text);
                    cmd.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value.Date);
                    cmd.Parameters.AddWithValue("@AppointmentTime", dtpAppointmentTime.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@Status", "Scheduled");
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment scheduled successfully.");
                    LoadAppointments();
                    clearFields();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE appointments SET PatientID=@PatientID, DoctorID=@DoctorID, " +
                               "AppointmentDate=@AppointmentDate, AppointmentTime=@AppointmentTime, Status=@Status " +
                               "WHERE AppointmentID=@AppointmentID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AppointmentID", txtAppointmentID.Text);
                    cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text);
                    cmd.Parameters.AddWithValue("@DoctorID", txtDoctorID.Text);
                    cmd.Parameters.AddWithValue("@AppointmentDate", dtpAppointmentDate.Value.Date);
                    cmd.Parameters.AddWithValue("@AppointmentTime", dtpAppointmentTime.Value.TimeOfDay);
                    cmd.Parameters.AddWithValue("@Status", "Updated");
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment updated successfully.");
                    LoadAppointments();
                    clearFields();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM appointments WHERE AppointmentID=@AppointmentID";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AppointmentID", txtAppointmentID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment deleted.");
                    LoadAppointments();
                    clearFields();
                }
            }
        }

       

       


        

        private void gvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure the click is not on the header row
            {
                DataGridViewRow row = gvAppointments.Rows[e.RowIndex];

                // Populate the fields with values from the selected row
                txtAppointmentID.Text = row.Cells["AppointmentID"].Value.ToString();
                txtPatientID.Text = row.Cells["PatientID"].Value.ToString();
                txtDoctorID.Text = row.Cells["DoctorID"].Value.ToString();
                dtpAppointmentDate.Value = Convert.ToDateTime(row.Cells["AppointmentDate"].Value);
                dtpAppointmentTime.Value = DateTime.Today.Add((TimeSpan)row.Cells["AppointmentTime"].Value);

                // Optionally, set ComboBox selections based on PatientID and DoctorID
               /* cbPatient.SelectedValue = row.Cells["PatientID"].Value;
                cbDoctor.SelectedValue = row.Cells["DoctorID"].Value;*/

                // If you want to load the patient and doctor names when selecting:
                
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "Appointments Information";  // Header
            printer.SubTitle = string.Format("Date: {0}", DateTime.Now.Date.ToString("MM/dd/yyyy"));
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.FooterSpacing = 15;
            printer.printDocument.DefaultPageSettings.Landscape = true;  // Print landscape mode
            printer.PrintDataGridView(this.gvAppointments);
        }
    }
}
