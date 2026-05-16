using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MarsColonizationDBMS
{
    public partial class ColonistJobAssignmentForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public ColonistJobAssignmentForm()
        {
            InitializeComponent();
        }

        private void btnAssignJob_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO ColonistJobAssignments (MarsID, JobID) VALUES (@MarsID, @JobID)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtColonistID.Text.ToString());
                    cmd.Parameters.AddWithValue("@JobID", txtJobID.Text.ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Job assigned successfully.");
                }
            }
        }

        private void btnUpdateJobAssignments_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE ColonistJobAssignments SET JobID = @JobID WHERE MarsID = @MarsID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtColonistID.Text.ToString());
                    cmd.Parameters.AddWithValue("@JobID", txtJobID.Text.ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Job assignment updated successfully.");
                }
            }
        }

        private void btnDeleteJobAssignment_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM ColonistJobAssignments WHERE MarsID = @MarsID AND JobID = @JobID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtColonistID.Text.ToString());
                    cmd.Parameters.AddWithValue("@JobID", txtJobID.Text.ToString());

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Job assignment deleted successfully.");
                }
            }
        }

        private void btnSearchJobAssignment_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM ColonistJobAssignments WHERE MarsID = @MarsID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtColonistID.Text.ToString());

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    con.Open();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dgvJobAssignments.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("No job assignments found for the selected colonist.");
                    }
                }
            }
        }

        private void btnViewAllJobAssignment_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM ColonistJobAssignments";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    con.Open();
                    sda.Fill(dt);
                    dgvJobAssignments.DataSource = dt;
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            this.Hide(); // Hide the current form
            DashboardForm mainMenuForm = new DashboardForm(); // Create a new instance of the previous form
            mainMenuForm.Show(); // Show the new instance
        }

        private void lnkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}