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
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
     
        }

        public void loadform(object Form)
        {
            if (this.guna2Panel1.Controls.Count > 0)
                this.guna2Panel1.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.guna2Panel1.Controls.Add(f);
            this.guna2Panel1.Tag = f;
            f.Show();
        }

        private void btnpatiect_Click(object sender, EventArgs e)
        {
            loadform(new PatientRegister());
        }

        private void btnadddocter_Click(object sender, EventArgs e)
        {
            loadform(new Adddocter());
        }

        private void btndoctermanagment_Click(object sender, EventArgs e)
        {
            loadform(new Docterinfro());
        }

        private void btncheckout_Click(object sender, EventArgs e)
        {
            loadform(new PatientCheckout());
        }

        private void btucheckoutre_Click(object sender, EventArgs e)
        {
            loadform(new ViewPatientCheckout());
        }

        private void btnuser_Click(object sender, EventArgs e)
        {
            loadform(new loginmanagment());
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            login loginForm = new login();
            loginForm.Show();
            // Close the current dashboard form
            this.Close();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadform(new BillingForm());
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadform(new AppointmentForm());
        }
    }
}
