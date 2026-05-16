namespace MarsColonizationDBMS
{
    partial class PilotAssignmentForm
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
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllPilotAssignments = new System.Windows.Forms.Button();
            this.btnSearchPilotAssignment = new System.Windows.Forms.Button();
            this.btnDeletePilotAssignment = new System.Windows.Forms.Button();
            this.btnUpdatePilotAssignment = new System.Windows.Forms.Button();
            this.btnAssignPilot = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtJetCode = new System.Windows.Forms.TextBox();
            this.txtAstronomerID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView
            // 
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Location = new System.Drawing.Point(43, 176);
            this.dataGridView.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.RowTemplate.Height = 28;
            this.dataGridView.Size = new System.Drawing.Size(834, 306);
            this.dataGridView.TabIndex = 148;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(847, 539);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(30, 17);
            this.lnkExit.TabIndex = 147;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(26, 525);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 31);
            this.btnBack.TabIndex = 146;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllPilotAssignments
            // 
            this.btnViewAllPilotAssignments.Location = new System.Drawing.Point(321, 521);
            this.btnViewAllPilotAssignments.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewAllPilotAssignments.Name = "btnViewAllPilotAssignments";
            this.btnViewAllPilotAssignments.Size = new System.Drawing.Size(315, 31);
            this.btnViewAllPilotAssignments.TabIndex = 145;
            this.btnViewAllPilotAssignments.Text = "View All";
            this.btnViewAllPilotAssignments.UseVisualStyleBackColor = true;
            this.btnViewAllPilotAssignments.Click += new System.EventHandler(this.btnViewAllPilotAssignments_Click);
            // 
            // btnSearchPilotAssignment
            // 
            this.btnSearchPilotAssignment.Location = new System.Drawing.Point(584, 486);
            this.btnSearchPilotAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearchPilotAssignment.Name = "btnSearchPilotAssignment";
            this.btnSearchPilotAssignment.Size = new System.Drawing.Size(97, 31);
            this.btnSearchPilotAssignment.TabIndex = 144;
            this.btnSearchPilotAssignment.Text = "Search";
            this.btnSearchPilotAssignment.UseVisualStyleBackColor = true;
            this.btnSearchPilotAssignment.Click += new System.EventHandler(this.btnSearchPilotAssignment_Click);
            // 
            // btnDeletePilotAssignment
            // 
            this.btnDeletePilotAssignment.Location = new System.Drawing.Point(481, 486);
            this.btnDeletePilotAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDeletePilotAssignment.Name = "btnDeletePilotAssignment";
            this.btnDeletePilotAssignment.Size = new System.Drawing.Size(97, 31);
            this.btnDeletePilotAssignment.TabIndex = 143;
            this.btnDeletePilotAssignment.Text = "Delete";
            this.btnDeletePilotAssignment.UseVisualStyleBackColor = true;
            this.btnDeletePilotAssignment.Click += new System.EventHandler(this.btnDeletePilotAssignment_Click);
            // 
            // btnUpdatePilotAssignment
            // 
            this.btnUpdatePilotAssignment.Location = new System.Drawing.Point(378, 486);
            this.btnUpdatePilotAssignment.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdatePilotAssignment.Name = "btnUpdatePilotAssignment";
            this.btnUpdatePilotAssignment.Size = new System.Drawing.Size(97, 31);
            this.btnUpdatePilotAssignment.TabIndex = 142;
            this.btnUpdatePilotAssignment.Text = "Update";
            this.btnUpdatePilotAssignment.UseVisualStyleBackColor = true;
            this.btnUpdatePilotAssignment.Click += new System.EventHandler(this.btnUpdatePilotAssignment_Click);
            // 
            // btnAssignPilot
            // 
            this.btnAssignPilot.Location = new System.Drawing.Point(275, 486);
            this.btnAssignPilot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAssignPilot.Name = "btnAssignPilot";
            this.btnAssignPilot.Size = new System.Drawing.Size(97, 31);
            this.btnAssignPilot.TabIndex = 141;
            this.btnAssignPilot.Text = "Assign";
            this.btnAssignPilot.UseVisualStyleBackColor = true;
            this.btnAssignPilot.Click += new System.EventHandler(this.btnAssignPilot_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(40, 150);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 17);
            this.label9.TabIndex = 140;
            this.label9.Text = "Astronomer ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(40, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 17);
            this.label1.TabIndex = 139;
            this.label1.Text = "Jet Code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(295, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(382, 39);
            this.label3.TabIndex = 151;
            this.label3.Text = "Pilot - Assignment Site";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtJetCode
            // 
            this.txtJetCode.Location = new System.Drawing.Point(223, 122);
            this.txtJetCode.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJetCode.Name = "txtJetCode";
            this.txtJetCode.Size = new System.Drawing.Size(654, 22);
            this.txtJetCode.TabIndex = 152;
            // 
            // txtAstronomerID
            // 
            this.txtAstronomerID.Location = new System.Drawing.Point(223, 150);
            this.txtAstronomerID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtAstronomerID.Name = "txtAstronomerID";
            this.txtAstronomerID.Size = new System.Drawing.Size(654, 22);
            this.txtAstronomerID.TabIndex = 153;
            // 
            // PilotAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = global::MarsColonizationDBMS.Properties.Resources.Capture;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(915, 636);
            this.Controls.Add(this.txtAstronomerID);
            this.Controls.Add(this.txtJetCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllPilotAssignments);
            this.Controls.Add(this.btnSearchPilotAssignment);
            this.Controls.Add(this.btnDeletePilotAssignment);
            this.Controls.Add(this.btnUpdatePilotAssignment);
            this.Controls.Add(this.btnAssignPilot);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "PilotAssignmentForm";
            this.Text = "PilotAssignmentForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllPilotAssignments;
        private System.Windows.Forms.Button btnSearchPilotAssignment;
        private System.Windows.Forms.Button btnDeletePilotAssignment;
        private System.Windows.Forms.Button btnUpdatePilotAssignment;
        private System.Windows.Forms.Button btnAssignPilot;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtJetCode;
        private System.Windows.Forms.TextBox txtAstronomerID;
    }
}