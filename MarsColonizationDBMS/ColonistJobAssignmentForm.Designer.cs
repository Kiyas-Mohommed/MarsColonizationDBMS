namespace MarsColonizationDBMS
{
    partial class ColonistJobAssignmentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvJobAssignments = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllJobAssignment = new System.Windows.Forms.Button();
            this.btnSearchJobAssignment = new System.Windows.Forms.Button();
            this.btnDeleteJobAssignment = new System.Windows.Forms.Button();
            this.btnUpdateJobAssignments = new System.Windows.Forms.Button();
            this.btnAssignJob = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtJobID = new System.Windows.Forms.TextBox();
            this.txtColonistID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobAssignments)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvJobAssignments
            // 
            this.dgvJobAssignments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobAssignments.Location = new System.Drawing.Point(155, 188);
            this.dgvJobAssignments.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvJobAssignments.Name = "dgvJobAssignments";
            this.dgvJobAssignments.RowTemplate.Height = 28;
            this.dgvJobAssignments.Size = new System.Drawing.Size(488, 274);
            this.dgvJobAssignments.TabIndex = 136;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(601, 549);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(30, 17);
            this.lnkExit.TabIndex = 135;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(124, 542);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 31);
            this.btnBack.TabIndex = 134;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllJobAssignment
            // 
            this.btnViewAllJobAssignment.Location = new System.Drawing.Point(241, 468);
            this.btnViewAllJobAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewAllJobAssignment.Name = "btnViewAllJobAssignment";
            this.btnViewAllJobAssignment.Size = new System.Drawing.Size(315, 31);
            this.btnViewAllJobAssignment.TabIndex = 133;
            this.btnViewAllJobAssignment.Text = "View All";
            this.btnViewAllJobAssignment.UseVisualStyleBackColor = true;
            this.btnViewAllJobAssignment.Click += new System.EventHandler(this.btnViewAllJobAssignment_Click);
            // 
            // btnSearchJobAssignment
            // 
            this.btnSearchJobAssignment.Location = new System.Drawing.Point(522, 503);
            this.btnSearchJobAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearchJobAssignment.Name = "btnSearchJobAssignment";
            this.btnSearchJobAssignment.Size = new System.Drawing.Size(97, 31);
            this.btnSearchJobAssignment.TabIndex = 132;
            this.btnSearchJobAssignment.Text = "Search";
            this.btnSearchJobAssignment.UseVisualStyleBackColor = true;
            this.btnSearchJobAssignment.Click += new System.EventHandler(this.btnSearchJobAssignment_Click);
            // 
            // btnDeleteJobAssignment
            // 
            this.btnDeleteJobAssignment.Location = new System.Drawing.Point(414, 503);
            this.btnDeleteJobAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDeleteJobAssignment.Name = "btnDeleteJobAssignment";
            this.btnDeleteJobAssignment.Size = new System.Drawing.Size(97, 31);
            this.btnDeleteJobAssignment.TabIndex = 131;
            this.btnDeleteJobAssignment.Text = "Delete";
            this.btnDeleteJobAssignment.UseVisualStyleBackColor = true;
            this.btnDeleteJobAssignment.Click += new System.EventHandler(this.btnDeleteJobAssignment_Click);
            // 
            // btnUpdateJobAssignments
            // 
            this.btnUpdateJobAssignments.Location = new System.Drawing.Point(300, 503);
            this.btnUpdateJobAssignments.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateJobAssignments.Name = "btnUpdateJobAssignments";
            this.btnUpdateJobAssignments.Size = new System.Drawing.Size(97, 31);
            this.btnUpdateJobAssignments.TabIndex = 130;
            this.btnUpdateJobAssignments.Text = "Update";
            this.btnUpdateJobAssignments.UseVisualStyleBackColor = true;
            this.btnUpdateJobAssignments.Click += new System.EventHandler(this.btnUpdateJobAssignments_Click);
            // 
            // btnAssignJob
            // 
            this.btnAssignJob.Location = new System.Drawing.Point(185, 503);
            this.btnAssignJob.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAssignJob.Name = "btnAssignJob";
            this.btnAssignJob.Size = new System.Drawing.Size(97, 31);
            this.btnAssignJob.TabIndex = 129;
            this.btnAssignJob.Text = "Assign";
            this.btnAssignJob.UseVisualStyleBackColor = true;
            this.btnAssignJob.Click += new System.EventHandler(this.btnAssignJob_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(153, 152);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 17);
            this.label9.TabIndex = 128;
            this.label9.Text = "Job ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(153, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 17);
            this.label1.TabIndex = 127;
            this.label1.Text = "Colonist ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(149, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(510, 39);
            this.label3.TabIndex = 139;
            this.label3.Text = "Colonist - Job Assignment Site";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtJobID
            // 
            this.txtJobID.Location = new System.Drawing.Point(310, 152);
            this.txtJobID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJobID.Name = "txtJobID";
            this.txtJobID.Size = new System.Drawing.Size(309, 22);
            this.txtJobID.TabIndex = 141;
            // 
            // txtColonistID
            // 
            this.txtColonistID.Location = new System.Drawing.Point(310, 119);
            this.txtColonistID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtColonistID.Name = "txtColonistID";
            this.txtColonistID.Size = new System.Drawing.Size(309, 22);
            this.txtColonistID.TabIndex = 140;
            // 
            // ColonistJobAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = global::MarsColonizationDBMS.Properties.Resources.Capture;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(793, 624);
            this.Controls.Add(this.txtJobID);
            this.Controls.Add(this.txtColonistID);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvJobAssignments);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllJobAssignment);
            this.Controls.Add(this.btnSearchJobAssignment);
            this.Controls.Add(this.btnDeleteJobAssignment);
            this.Controls.Add(this.btnUpdateJobAssignments);
            this.Controls.Add(this.btnAssignJob);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "ColonistJobAssignmentForm";
            this.Text = "ColonistJobAssignmentForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobAssignments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvJobAssignments;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllJobAssignment;
        private System.Windows.Forms.Button btnSearchJobAssignment;
        private System.Windows.Forms.Button btnDeleteJobAssignment;
        private System.Windows.Forms.Button btnUpdateJobAssignments;
        private System.Windows.Forms.Button btnAssignJob;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtJobID;
        private System.Windows.Forms.TextBox txtColonistID;
    }
}