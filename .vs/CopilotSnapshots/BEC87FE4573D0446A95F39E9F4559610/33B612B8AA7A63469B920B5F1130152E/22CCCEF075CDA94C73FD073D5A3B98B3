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
    public partial class DependentForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public DependentForm()
        {
            InitializeComponent();
            LoadColonists();
        }

        private void LoadColonists()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT MarsID, FirstName + MiddleName + Surname AS FullName FROM Colonists";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    cmbColonistID.DisplayMember = "FullName";
                    cmbColonistID.ValueMember = "MarsID";
                    cmbColonistID.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading colonists: " + ex.Message);
            }
        }

        private void btnInsertDependent_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Dependents (DependentID, FirstName, LastName, Age, Relationship, DOB, Gender, ColonistID) VALUES (@DependentID, @FirstName, @LastName, @Age, @Relationship, @DOB, @Gender, @ColonistID)";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@DependentID", txtID.Text);
                        command.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        command.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        command.Parameters.AddWithValue("@Age", nudAge.Value);
                        command.Parameters.AddWithValue("@Relationship", txtRelationship.Text);
                        command.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                        command.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@ColonistID", cmbColonistID.SelectedValue.ToString());

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Dependent inserted successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inserting dependent: " + ex.Message);
                }
            }
        }

        private void btnUpdateDependent_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE Dependents SET FirstName = @FirstName, LastName = @LastName, Age = @Age, Relationship = @Relationship, DOB = @DOB, Gender = @Gender, ColonistID = @ColonistID WHERE DependentID = @DependentID";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@DependentID", txtID.Text);
                        command.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        command.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        command.Parameters.AddWithValue("@Age", nudAge.Value);
                        command.Parameters.AddWithValue("@Relationship", txtRelationship.Text);
                        command.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                        command.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@ColonistID", cmbColonistID.SelectedValue.ToString());

                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Dependent updated successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating dependent: " + ex.Message);
                }
            }
        }

        private void btnDeleteDependent_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Dependents WHERE DependentID = @DependentID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@DependentID", txtID.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("Dependent deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting dependent: " + ex.Message);
            }
        }

        private void btnSearchDependent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Please enter a DependentID to search.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Dependents WHERE DependentID = @DependentID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@DependentID", txtID.Text);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        DataRow row = dataTable.Rows[0];
                        txtFirstName.Text = row["FirstName"].ToString();
                        txtLastName.Text = row["LastName"].ToString();
                        nudAge.Value = Convert.ToDecimal(row["Age"]);
                        txtRelationship.Text = row["Relationship"].ToString();
                        dtpDOB.Value = Convert.ToDateTime(row["DOB"]);
                        cmbGender.SelectedItem = row["Gender"].ToString();
                        cmbColonistID.SelectedValue = row["ColonistID"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No dependent found with the provided ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching dependent: " + ex.Message);
            }
        }

        private void btnViewAllDependent_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Dependents";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dgvDependents.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dependents: " + ex.Message);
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
            if (string.IsNullOrEmpty(txtID.Text) ||
                string.IsNullOrEmpty(txtFirstName.Text) ||
                string.IsNullOrEmpty(txtLastName.Text) ||
                string.IsNullOrEmpty(txtRelationship.Text) ||
                cmbGender.SelectedItem == null ||
                cmbColonistID.SelectedItem == null)
            {
                MessageBox.Show("Please fill all required fields.");
                return false;
            }
            return true;
        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void DependentForm_Load(object sender, EventArgs e)
        {

        }
    }
}