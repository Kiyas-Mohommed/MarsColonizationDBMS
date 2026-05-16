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
    public partial class TripForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public TripForm()
        {
            InitializeComponent();
        }

        private void btnInsertTrips_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTripID.Text) || dtpLaunchDate.Value == null || dtpReturnDate.Value == null || string.IsNullOrEmpty(cmbJetCode.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Trips (TripID, LaunchDate, ReturnDate, JetCode) VALUES (@TripID, @LaunchDate, @ReturnDate, @JetCode)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TripID", txtTripID.Text);
                    command.Parameters.AddWithValue("@LaunchDate", dtpLaunchDate.Value);
                    command.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value);
                    command.Parameters.AddWithValue("@JetCode", cmbJetCode.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Trip inserted successfully.");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to insert trip.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting trip: " + ex.Message);
            }
        }

        private void btnUpdateTrips_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTripID.Text) || dtpLaunchDate.Value == null || dtpReturnDate.Value == null || string.IsNullOrEmpty(cmbJetCode.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Trips SET LaunchDate = @LaunchDate, ReturnDate = @ReturnDate, JetCode = @JetCode WHERE TripID = @TripID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TripID", txtTripID.Text);
                    command.Parameters.AddWithValue("@LaunchDate", dtpLaunchDate.Value);
                    command.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value);
                    command.Parameters.AddWithValue("@JetCode", cmbJetCode.Text);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Trip updated successfully.");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update trip.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating trip: " + ex.Message);
            }
        }

        private void btnDeleteTrips_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTripID.Text))
            {
                MessageBox.Show("Please enter the Trip ID.");
                return;
            }

            string tripIDToDelete = txtTripID.Text.Trim();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // SQL DELETE query to remove the trip by TripID
                    string query = "DELETE FROM Trips WHERE TripID = @TripID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TripID", tripIDToDelete);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Trip deleted successfully.");
                        ClearFields();
                        btnViewAllTrips_Click(sender, e); // Refresh the trips list
                    }
                    else
                    {
                        MessageBox.Show("No trip found with the given Trip ID or the trip could not be deleted.");
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("SQL Error deleting trip: " + sqlEx.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting trip: " + ex.Message);
            }
        }

        private void btnSearchTrips_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTripID.Text))
            {
                MessageBox.Show("Please enter the Trip ID.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Trips WHERE TripID = @TripID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@TripID", txtTripID.Text);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        dtpLaunchDate.Value = Convert.ToDateTime(row["LaunchDate"]);
                        dtpReturnDate.Value = Convert.ToDateTime(row["ReturnDate"]);
                        cmbJetCode.Text = row["JetCode"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No trip found with the given Trip ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching for trip: " + ex.Message);
            }
        }

        private void btnViewAllTrips_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Trips";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Display data in a DataGridView or similar control
                    dataGridViewTrips.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading trips: " + ex.Message);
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
            Application.Exit(); // Exit the application
        }

        private void ClearFields()
        {
            txtTripID.Clear();
            dtpLaunchDate.Value = DateTime.Now;
            dtpReturnDate.Value = DateTime.Now;
            cmbJetCode.SelectedIndex = -1;
        }
    }
}
