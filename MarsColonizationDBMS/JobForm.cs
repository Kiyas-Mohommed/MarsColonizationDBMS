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
    public partial class JobForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public JobForm()
        {
            InitializeComponent();
        }

        private void btnInsertJobs_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Jobs (JobID, JobName) VALUES (@JobID, @JobName)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@JobID", txtJobID.Text);
                        command.Parameters.AddWithValue("@JobName", txtJobName.Text);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Job inserted successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting Job: " + ex.Message);
                }
            }
        }

        private void btnUpdateJobs_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE Jobs SET JobName = @JobName WHERE JobID = @JobID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@JobID", txtJobID.Text);
                        command.Parameters.AddWithValue("@JobName", txtJobName.Text);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Job updated successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating Job: " + ex.Message);
                }
            }
        }

        private void btnDeleteJobs_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Jobs WHERE JobID = @JobID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JobID", txtJobID.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("Job deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting Job: " + ex.Message);
            }
        }

        private void btnSearchJobs_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJobID.Text))
            {
                MessageBox.Show("Please enter a JobID to search.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Jobs WHERE JobID = @JobID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@JobID", txtJobID.Text);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        DataRow row = dataTable.Rows[0];
                        txtJobName.Text = row["JobName"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No Job found with the provided JobID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching Job: " + ex.Message);
            }
        }

        private void btnViewAllJobs_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Jobs";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvJobs.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Jobs: " + ex.Message);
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

        private bool ValidateInput()
        {
            if (string.IsNullOrEmpty(txtJobID.Text) ||
                string.IsNullOrEmpty(txtJobName.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }
            return true;
        }
    }
}