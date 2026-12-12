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
    public partial class PatientCheckout : Form
    {
        private string connectionString = "Server=localhost;Database=db-hms;Username=root;Password=;"; // Update with your MySQL connection string
       // private DBConnection dbConn;
        public PatientCheckout()
        {
            InitializeComponent();
           // dbConn = new DBConnection();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string insertCheckoutQuery = @"INSERT INTO patientcheckouts 
                        (PID, Name, Phone, Address, DiseaseName, RoomNo, RoomFloor, CheckoutBy, BillCleared, Checkout, DateCheckout) 
                        VALUES (@PID, @Name, @Phone, @Address, @DiseaseName, @RoomNo, @RoomFloor, @CheckoutBy, @BillCleared, @Checkout, @DateCheckout)";

                    using (MySqlCommand cmd = new MySqlCommand(insertCheckoutQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@PID", Convert.ToInt32(txtPID.Text));
                        cmd.Parameters.AddWithValue("@Name", txtPName.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPPhone.Text);
                        cmd.Parameters.AddWithValue("@Address", txtPAddress.Text);
                        cmd.Parameters.AddWithValue("@DiseaseName", txtPDisease.Text);
                        cmd.Parameters.AddWithValue("@RoomNo", Convert.ToInt32(txtPRoomNo.Text));
                        cmd.Parameters.AddWithValue("@RoomFloor", Convert.ToInt32(txtPRoomFloor.Text));
                        cmd.Parameters.AddWithValue("@CheckoutBy", txtCheckoutBy.Text);
                        cmd.Parameters.AddWithValue("@BillCleared", cbBillClear.Checked ? "Yes" : "No");
                        cmd.Parameters.AddWithValue("@Checkout", "Yes");
                        cmd.Parameters.AddWithValue("@DateCheckout", DateTime.Now.Date);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Patient checkout successful.");
                    clearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

            void clearFields()
            {
                txtPID.Text = "";
                txtPName.Text = "";
                txtPPhone.Text = "";
                txtPAddress.Text = "";
                txtPDisease.Text = "";
                txtCheckoutBy.Text = "";
                txtPRoomNo.Text = "";
                txtPRoomFloor.Text = "";
                txtSearch.Text = "";
                cbBillClear.Checked = false;
            }

            private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtSearch.Text, out id))
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string searchQuery = "SELECT * FROM patientinfos WHERE PatientID = @PatientID";
                        using (MySqlCommand cmd = new MySqlCommand(searchQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@PatientID", id);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    txtPID.Text = reader["PatientID"].ToString();
                                    txtPName.Text = reader["Name"].ToString();
                                    txtPPhone.Text = reader["Phone"].ToString();
                                    txtPAddress.Text = reader["Address"].ToString();
                                    txtPDisease.Text = reader["DiseaseName"].ToString();
                                    txtPRoomNo.Text = reader["RoomNo"].ToString();
                                    txtPRoomFloor.Text = reader["RoomFloor"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show("Patient not found.");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error searching patient: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid Patient ID.");
            }

        }
    }
}
