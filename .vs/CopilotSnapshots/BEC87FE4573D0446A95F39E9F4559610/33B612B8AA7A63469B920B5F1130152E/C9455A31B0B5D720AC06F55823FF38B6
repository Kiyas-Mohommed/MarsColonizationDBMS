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
    public partial class EJetForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public EJetForm()
        {
            InitializeComponent();
        }

        private void btnInsertJets_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO EJets (JetCode, NuclearEnginePower, Weight, PassengerSeats, YearMade, PowerSource) VALUES (@JetCode, @NuclearEnginePower, @Weight, @PassengerSeats, @YearMade, @PowerSource)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                        command.Parameters.AddWithValue("@NuclearEnginePower", txtNuclearEnginePower.Text);
                        command.Parameters.AddWithValue("@Weight", txtWeight.Text);
                        command.Parameters.AddWithValue("@PassengerSeats", nudPassengerSeats.Value);
                        command.Parameters.AddWithValue("@YearMade", dtpYearMade.Value);
                        command.Parameters.AddWithValue("@PowerSource", cmbPowerSource.SelectedItem.ToString());

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("E-Jet inserted successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting E-Jet: " + ex.Message);
                }
            }
        }

        private void btnUpdateJets_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE EJets SET NuclearEnginePower = @NuclearEnginePower, Weight = @Weight, PassengerSeats = @PassengerSeats, YearMade = @YearMade, PowerSource = @PowerSource WHERE JetCode = @JetCode";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                        command.Parameters.AddWithValue("@NuclearEnginePower", txtNuclearEnginePower.Text);
                        command.Parameters.AddWithValue("@Weight", txtWeight.Text);
                        command.Parameters.AddWithValue("@PassengerSeats", nudPassengerSeats.Value);
                        command.Parameters.AddWithValue("@YearMade", dtpYearMade.Value);
                        command.Parameters.AddWithValue("@PowerSource", cmbPowerSource.SelectedItem.ToString());

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("E-Jet updated successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating E-Jet: " + ex.Message);
                }
            }
        }

        private void btnDeleteJets_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM EJets WHERE JetCode = @JetCode";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@JetCode", txtJetCode.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("E-Jet deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting E-Jet: " + ex.Message);
            }
        }

        private void btnSearchJets_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtJetCode.Text))
            {
                MessageBox.Show("Please enter a JetCode to search.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM EJets WHERE JetCode = @JetCode";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@JetCode", txtJetCode.Text);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        DataRow row = dataTable.Rows[0];
                        txtNuclearEnginePower.Text = row["NuclearEnginePower"].ToString();
                        txtWeight.Text = row["Weight"].ToString();
                        nudPassengerSeats.Value = Convert.ToDecimal(row["PassengerSeats"]);
                        dtpYearMade.Value = Convert.ToDateTime(row["YearMade"]);
                        cmbPowerSource.SelectedItem = row["PowerSource"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No E-Jet found with the provided JetCode.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching E-Jet: " + ex.Message);
            }
        }

        private void btnViewAllJets_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM EJets";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvEJets.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading E-Jets: " + ex.Message);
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
            if (string.IsNullOrEmpty(txtJetCode.Text) ||
                string.IsNullOrEmpty(txtNuclearEnginePower.Text) ||
                string.IsNullOrEmpty(txtWeight.Text) ||
                cmbPowerSource.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }
            return true;
        }
    }
}