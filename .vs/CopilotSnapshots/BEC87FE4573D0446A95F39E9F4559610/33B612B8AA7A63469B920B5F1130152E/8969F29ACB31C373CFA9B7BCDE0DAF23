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
    public partial class HouseForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public HouseForm()
        {
            InitializeComponent();
        }

        private void btnInsertHouse_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Houses (LotNumber, SquareFeet, NumberOfRooms, IsFamilyHouse) VALUES (@LotNumber, @SquareFeet, @NumberOfRooms, @IsFamilyHouse)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@LotNumber", txtLotNumber.Text);
                        command.Parameters.AddWithValue("@SquareFeet", txtSquareFeet.Text);
                        command.Parameters.AddWithValue("@NumberOfRooms", nudNumberOfRooms.Value);
                        command.Parameters.AddWithValue("@IsFamilyHouse", chkIsFamilyHouse.Checked);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("House inserted successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting House: " + ex.Message);
                }
            }
        }

        private void btnUpdateHouse_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE Houses SET SquareFeet = @SquareFeet, NumberOfRooms = @NumberOfRooms, IsFamilyHouse = @IsFamilyHouse WHERE LotNumber = @LotNumber";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@LotNumber", txtLotNumber.Text);
                        command.Parameters.AddWithValue("@SquareFeet", txtSquareFeet.Text);
                        command.Parameters.AddWithValue("@NumberOfRooms", nudNumberOfRooms.Value);
                        command.Parameters.AddWithValue("@IsFamilyHouse", chkIsFamilyHouse.Checked);

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("House updated successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating House: " + ex.Message);
                }
            }
        }

        private void btnDeleteHouse_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Houses WHERE LotNumber = @LotNumber";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LotNumber", txtLotNumber.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("House deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting House: " + ex.Message);
            }
        }

        private void btnSearchHouse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLotNumber.Text))
            {
                MessageBox.Show("Please enter a LotNumber to search.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Houses WHERE LotNumber = @LotNumber";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@LotNumber", txtLotNumber.Text);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        DataRow row = dataTable.Rows[0];
                        txtSquareFeet.Text = row["SquareFeet"].ToString();
                        nudNumberOfRooms.Value = Convert.ToDecimal(row["NumberOfRooms"]);
                        chkIsFamilyHouse.Checked = Convert.ToBoolean(row["IsFamilyHouse"]);
                    }
                    else
                    {
                        MessageBox.Show("No House found with the provided LotNumber.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching House: " + ex.Message);
            }
        }

        private void btnViewAllHouse_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Houses";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvHouses.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Houses: " + ex.Message);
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
            if (string.IsNullOrEmpty(txtLotNumber.Text) ||
                string.IsNullOrEmpty(txtSquareFeet.Text))
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }
            return true;
        }
    }
}