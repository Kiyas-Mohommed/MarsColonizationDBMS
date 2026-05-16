using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MarsColonizationDBMS
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        private void btnManageColonists_Click(object sender, EventArgs e)
        {
            ColonistForm colonistForm = new ColonistForm();
            colonistForm.Show();
        }

        private void btnManageJobs_Click(object sender, EventArgs e)
        {
            JobForm jobForm = new JobForm();
            jobForm.Show();
        }

        private void btnManageDependents_Click(object sender, EventArgs e)
        {
            DependentForm dependentForm = new DependentForm();
            dependentForm.Show();
        }

        private void btnAssignJobs_Click(object sender, EventArgs e)
        {
            ColonistJobAssignmentForm colonistJobAssignmentForm = new ColonistJobAssignmentForm();
            colonistJobAssignmentForm.Show();
        }

        private void btnManageEJets_Click(object sender, EventArgs e)
        {
            EJetForm eJetForm = new EJetForm();
            eJetForm.Show();
        }

        private void btnManageAstronomer_Click(object sender, EventArgs e)
        {
            AstronomerForm astronomerForm = new AstronomerForm();
            astronomerForm.Show();
        }

        private void btnManageTrips_Click(object sender, EventArgs e)
        {
            TripForm tripForm = new TripForm();
            tripForm.Show();
        }

        private void btnAssignPilots_Click(object sender, EventArgs e)
        {
            PilotAssignmentForm pilotAssignmentForm = new PilotAssignmentForm();
            pilotAssignmentForm.Show();
        }

        private void btnManageHouses_Click(object sender, EventArgs e)
        {
            HouseForm houseForm = new HouseForm();
            houseForm.Show();
        }

        private void btnDataViewer_Click(object sender, EventArgs e)
        {
            DataViewerForm dataViewerForm = new DataViewerForm();
            dataViewerForm.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

            this.Hide(); // Hide the current form
            LoginForm LoginForm = new LoginForm(); // Create a new instance of the previous form
            LoginForm.Show(); // Show the new instance
        }

        private void lnkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {



        }
    }
}