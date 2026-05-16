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
    public partial class ColonistForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public ColonistForm()
        {
            InitializeComponent();
            LoadHouseIds();
        }

        private void LoadHouseIds()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT LotNumber FROM Houses", con))
                {
                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        cmbMarsHouseID.Items.Clear();
                        while (reader.Read())
                        {
                            cmbMarsHouseID.Items.Add(reader["LotNumber"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading house IDs: " + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMarsID.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(cmbMarsHouseID.Text))
            {
                MessageBox.Show("Please fill required fields, including House ID.");
                return false;
            }

            if (!cmbMarsHouseID.Items.Contains(cmbMarsHouseID.Text))
            {
                MessageBox.Show("Selected House ID does not exist.");
                return false;
            }

            return true;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Colonists (MarsID, FirstName, MiddleName, Surname, Qualification, Age, Address, ContactNumber, DOB, Gender, CivilStatus, HouseID, FamilyMembers) VALUES (@MarsID, @FirstName, @MiddleName, @Surname, @Qualification, @Age, @Address, @ContactNumber, @DOB, @Gender, @CivilStatus, @HouseID, @FamilyMembers)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtMarsID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text);
                    cmd.Parameters.AddWithValue("@Surname", txtSurname.Text);
                    cmd.Parameters.AddWithValue("@Qualification", txtQualification.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                    cmd.Parameters.AddWithValue("@Address", txtEarthAddress.Text);
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContactNo.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@CivilStatus", cmbCivilStatus.Text);
                    cmd.Parameters.AddWithValue("HouseID", cmbMarsHouseID.Text);
                    cmd.Parameters.AddWithValue("@FamilyMembers", (int)nudFamilyMembers.Value);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record inserted successfully.");
                    }
                    catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show($"Duplicate record detected. Mars ID '{txtMarsID.Text}' already exists.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error inserting record: " + ex.Message);
                    }
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Colonists SET FirstName = @FirstName, MiddleName = @MiddleName, Surname = @Surname, Qualification = @Qualification, Age = @Age, Address = @Address, ContactNumber = @ContactNumber, DOB = @DOB, Gender = @Gender, CivilStatus = @CivilStatus, HouseID = @HouseID, FamilyMembers = @FamilyMembers WHERE MarsID = @MarsID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtMarsID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text);
                    cmd.Parameters.AddWithValue("@Surname", txtSurname.Text);
                    cmd.Parameters.AddWithValue("@Qualification", txtQualification.Text);
                    cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                    cmd.Parameters.AddWithValue("@Address", txtEarthAddress.Text);
                    cmd.Parameters.AddWithValue("@ContactNumber", txtContactNo.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value);
                    cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
                    cmd.Parameters.AddWithValue("@CivilStatus", cmbCivilStatus.Text);
                    cmd.Parameters.AddWithValue("@HouseID", cmbMarsHouseID.Text);
                    cmd.Parameters.AddWithValue("@FamilyMembers", (int)nudFamilyMembers.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record updated successfully.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Colonists WHERE MarsID = @MarsID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtMarsID.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record deleted successfully.");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Colonists WHERE MarsID = @MarsID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@MarsID", txtMarsID.Text);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    con.Open();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        txtFirstName.Text = row["FirstName"].ToString();
                        txtMiddleName.Text = row["MiddleName"].ToString();
                        txtSurname.Text = row["Surname"].ToString();
                        txtQualification.Text = row["Qualification"].ToString();
                        txtAge.Text = row["Age"].ToString();
                        txtEarthAddress.Text = row["Address"].ToString();
                        txtContactNo.Text = row["ContactNumber"].ToString();
                        dtpDOB.Value = DateTime.Parse(row["DOB"].ToString());
                        cmbGender.Text = row["Gender"].ToString();
                        cmbCivilStatus.Text = row["CivilStatus"].ToString();
                        cmbMarsHouseID.Text = row["HouseID"].ToString();
                        nudFamilyMembers.Value = Convert.ToInt32(row["FamilyMembers"]);
                    }
                    else
                    {
                        MessageBox.Show("No record found.");
                    }
                }
            }
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Colonists";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    con.Open();
                    sda.Fill(dt);
                    dgvColonists.DataSource = dt;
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
    }
}