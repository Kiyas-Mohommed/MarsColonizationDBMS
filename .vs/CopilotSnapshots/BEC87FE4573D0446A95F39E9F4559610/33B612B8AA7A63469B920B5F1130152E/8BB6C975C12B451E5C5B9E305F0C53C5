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
    public partial class PilotAssignmentForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public PilotAssignmentForm()
        {
            InitializeComponent();
        }

        private void btnAssignPilot_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJetCode.Text) || string.IsNullOrEmpty(txtAstronomerID.Text))
            {
                MessageBox.Show("Please select both Jet Code and Astronomer ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO PilotAssignments (JetCode, AstronomerID) VALUES (@JetCode, @AstronomerID)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                    command.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Pilot assigned successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Failed to assign pilot.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error assigning pilot: " + ex.Message);
            }
        }

        private void btnUpdatePilotAssignment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJetCode.Text) || string.IsNullOrEmpty(txtAstronomerID.Text))
            {
                MessageBox.Show("Please select both Jet Code and Astronomer ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE PilotAssignments SET AstronomerID = @AstronomerID WHERE JetCode = @JetCode";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                    command.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Pilot assignment updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Failed to update pilot assignment.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating pilot assignment: " + ex.Message);
            }
        }

        private void btnDeletePilotAssignment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJetCode.Text) || string.IsNullOrEmpty(txtAstronomerID.Text))
            {
                MessageBox.Show("Please select both Jet Code and Astronomer ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM PilotAssignments WHERE JetCode = @JetCode AND AstronomerID = @AstronomerID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                    command.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Pilot assignment deleted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete pilot assignment.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting pilot assignment: " + ex.Message);
            }
        }

        private void btnSearchPilotAssignment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJetCode.Text))
            {
                MessageBox.Show("Please select a Jet Code.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT AstronomerID FROM PilotAssignments WHERE JetCode = @JetCode";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        txtAstronomerID.Text = reader["AstronomerID"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No pilot assignment found for the selected Jet Code.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching pilot assignment: " + ex.Message);
            }
        }

        private void btnViewAllPilotAssignments_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM PilotAssignments";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dataGridView.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error viewing all pilot assignments: " + ex.Message);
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
    }
}