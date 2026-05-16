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
    public partial class AstronomerForm : Form
    {
        private string connectionString = @"Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=MarsColonizationDBMS;Data Source=KIYAS-MOHOMMED\SQLEXPRESS";

        public AstronomerForm()
        {
            InitializeComponent();
            LoadAstronomers();
        }

        private void btnInsertAstronomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Astronomers (AstronomerID, FirstName, LastName, DOB, Qualification, Rank, ExperienceHours) VALUES (@AstronomerID, @FirstName, @LastName, @DOB, @Qualification, @Rank, @ExperienceHours)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtAstronomerFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtAstronomerLastName.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpAstronomerDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@Qualification", txtAstronomerQualification.Text);
                    cmd.Parameters.AddWithValue("@Rank", txtAstronomerRank.Text);
                    cmd.Parameters.AddWithValue("@ExperienceHours", txtExperienceHours.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Astronomer added successfully.");
                        LoadAstronomers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnUpdateAstronomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Astronomers SET FirstName = @FirstName, LastName = @LastName, DOB = @DOB, Qualification = @Qualification, Rank = @Rank, ExperienceHours = @ExperienceHours WHERE AstronomerID = @AstronomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);
                    cmd.Parameters.AddWithValue("@FirstName", txtAstronomerFirstName.Text);
                    cmd.Parameters.AddWithValue("@LastName", txtAstronomerLastName.Text);
                    cmd.Parameters.AddWithValue("@DOB", dtpAstronomerDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@Qualification", txtAstronomerQualification.Text);
                    cmd.Parameters.AddWithValue("@Rank", txtAstronomerRank.Text);
                    cmd.Parameters.AddWithValue("@ExperienceHours", txtExperienceHours.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Astronomer updated successfully.");
                        LoadAstronomers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnDeleteAstronomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Astronomers WHERE AstronomerID = @AstronomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Astronomer deleted successfully.");
                        LoadAstronomers();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnSearchAstronomer_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Astronomers WHERE AstronomerID = @AstronomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AstronomerID", txtAstronomerID.Text);

                    try
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvAstronomers.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnViewAllAstronomers_Click(object sender, EventArgs e)
        {
            LoadAstronomers();
        }

        private void LoadAstronomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Astronomers";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvAstronomers.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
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

        private void txtExperienceHours_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dtpAstronomerDOB_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txtAstronomerRank_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAstronomerQualification_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAstronomerLastName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}