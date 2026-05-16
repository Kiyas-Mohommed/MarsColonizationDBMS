namespace MarsColonizationDBMS
{
    partial class EJetForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EJetForm));
            this.dgvEJets = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllJets = new System.Windows.Forms.Button();
            this.btnSearchJets = new System.Windows.Forms.Button();
            this.btnDeleteJets = new System.Windows.Forms.Button();
            this.btnUpdateJets = new System.Windows.Forms.Button();
            this.btnInsertJets = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudPassengerSeats = new System.Windows.Forms.NumericUpDown();
            this.cmbPowerSource = new System.Windows.Forms.ComboBox();
            this.dtpYearMade = new System.Windows.Forms.DateTimePicker();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.txtNuclearEnginePower = new System.Windows.Forms.TextBox();
            this.txtJetCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEJets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPassengerSeats)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvEJets
            // 
            this.dgvEJets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEJets.Location = new System.Drawing.Point(30, 176);
            this.dgvEJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvEJets.Name = "dgvEJets";
            this.dgvEJets.RowTemplate.Height = 28;
            this.dgvEJets.Size = new System.Drawing.Size(981, 276);
            this.dgvEJets.TabIndex = 67;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(988, 540);
            this.lnkExit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(24, 13);
            this.lnkExit.TabIndex = 66;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(30, 529);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 25);
            this.btnBack.TabIndex = 65;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllJets
            // 
            this.btnViewAllJets.Location = new System.Drawing.Point(774, 472);
            this.btnViewAllJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAllJets.Name = "btnViewAllJets";
            this.btnViewAllJets.Size = new System.Drawing.Size(236, 25);
            this.btnViewAllJets.TabIndex = 64;
            this.btnViewAllJets.Text = "View All";
            this.btnViewAllJets.UseVisualStyleBackColor = true;
            this.btnViewAllJets.Click += new System.EventHandler(this.btnViewAllJets_Click);
            // 
            // btnSearchJets
            // 
            this.btnSearchJets.Location = new System.Drawing.Point(669, 472);
            this.btnSearchJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearchJets.Name = "btnSearchJets";
            this.btnSearchJets.Size = new System.Drawing.Size(73, 25);
            this.btnSearchJets.TabIndex = 63;
            this.btnSearchJets.Text = "Search";
            this.btnSearchJets.UseVisualStyleBackColor = true;
            this.btnSearchJets.Click += new System.EventHandler(this.btnSearchJets_Click);
            // 
            // btnDeleteJets
            // 
            this.btnDeleteJets.Location = new System.Drawing.Point(592, 472);
            this.btnDeleteJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteJets.Name = "btnDeleteJets";
            this.btnDeleteJets.Size = new System.Drawing.Size(73, 25);
            this.btnDeleteJets.TabIndex = 62;
            this.btnDeleteJets.Text = "Delete";
            this.btnDeleteJets.UseVisualStyleBackColor = true;
            this.btnDeleteJets.Click += new System.EventHandler(this.btnDeleteJets_Click);
            // 
            // btnUpdateJets
            // 
            this.btnUpdateJets.Location = new System.Drawing.Point(514, 472);
            this.btnUpdateJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateJets.Name = "btnUpdateJets";
            this.btnUpdateJets.Size = new System.Drawing.Size(73, 25);
            this.btnUpdateJets.TabIndex = 61;
            this.btnUpdateJets.Text = "Update";
            this.btnUpdateJets.UseVisualStyleBackColor = true;
            this.btnUpdateJets.Click += new System.EventHandler(this.btnUpdateJets_Click);
            // 
            // btnInsertJets
            // 
            this.btnInsertJets.Location = new System.Drawing.Point(30, 472);
            this.btnInsertJets.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInsertJets.Name = "btnInsertJets";
            this.btnInsertJets.Size = new System.Drawing.Size(188, 25);
            this.btnInsertJets.TabIndex = 60;
            this.btnInsertJets.Text = "Add New E-Jet";
            this.btnInsertJets.UseVisualStyleBackColor = true;
            this.btnInsertJets.Click += new System.EventHandler(this.btnInsertJets_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label13.Location = new System.Drawing.Point(648, 98);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(164, 13);
            this.label13.TabIndex = 59;
            this.label13.Text = "Number of Passenger Seats";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.Location = new System.Drawing.Point(650, 139);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(86, 13);
            this.label10.TabIndex = 56;
            this.label10.Text = "Power Source";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(650, 118);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 13);
            this.label9.TabIndex = 55;
            this.label9.Text = "Year Made";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(27, 139);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 13);
            this.label3.TabIndex = 49;
            this.label3.Text = "Weight";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(27, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 13);
            this.label2.TabIndex = 48;
            this.label2.Text = "Nuclear Engine Power";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(27, 97);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 47;
            this.label1.Text = "Jet Code";
            // 
            // nudPassengerSeats
            // 
            this.nudPassengerSeats.Location = new System.Drawing.Point(813, 98);
            this.nudPassengerSeats.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudPassengerSeats.Name = "nudPassengerSeats";
            this.nudPassengerSeats.Size = new System.Drawing.Size(197, 20);
            this.nudPassengerSeats.TabIndex = 46;
            // 
            // cmbPowerSource
            // 
            this.cmbPowerSource.FormattingEnabled = true;
            this.cmbPowerSource.Items.AddRange(new object[] {
            "Nuclear",
            "",
            "Solar",
            "",
            "Fusion",
            "",
            "Hydrogen Fuel Cell",
            "",
            "Plasma",
            "",
            "Anti-Matter",
            "",
            "Electric",
            "",
            "Chemical Propellant",
            "Ion Drive",
            "",
            "Quantum Battery",
            "",
            "Thermal",
            "",
            "Magnetic",
            "",
            "Bio-Energy",
            "",
            "Gravitational",
            "",
            "Electromagnetic",
            "",
            "Photovoltaic",
            "",
            "Kinetic",
            "",
            "Radiant",
            "",
            "Wave Energy",
            "",
            "Geothermal",
            "",
            "Hybrid"});
            this.cmbPowerSource.Location = new System.Drawing.Point(813, 139);
            this.cmbPowerSource.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbPowerSource.Name = "cmbPowerSource";
            this.cmbPowerSource.Size = new System.Drawing.Size(199, 21);
            this.cmbPowerSource.TabIndex = 43;
            // 
            // dtpYearMade
            // 
            this.dtpYearMade.Location = new System.Drawing.Point(813, 118);
            this.dtpYearMade.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpYearMade.Name = "dtpYearMade";
            this.dtpYearMade.Size = new System.Drawing.Size(199, 20);
            this.dtpYearMade.TabIndex = 42;
            // 
            // txtWeight
            // 
            this.txtWeight.Location = new System.Drawing.Point(190, 139);
            this.txtWeight.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(199, 20);
            this.txtWeight.TabIndex = 36;
            // 
            // txtNuclearEnginePower
            // 
            this.txtNuclearEnginePower.Location = new System.Drawing.Point(190, 119);
            this.txtNuclearEnginePower.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNuclearEnginePower.Name = "txtNuclearEnginePower";
            this.txtNuclearEnginePower.Size = new System.Drawing.Size(199, 20);
            this.txtNuclearEnginePower.TabIndex = 35;
            // 
            // txtJetCode
            // 
            this.txtJetCode.Location = new System.Drawing.Point(190, 97);
            this.txtJetCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtJetCode.Name = "txtJetCode";
            this.txtJetCode.Size = new System.Drawing.Size(199, 20);
            this.txtJetCode.TabIndex = 34;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(464, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 31);
            this.label4.TabIndex = 70;
            this.label4.Text = "E - Jets";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(421, 478);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 13);
            this.label14.TabIndex = 74;
            this.label14.Text = "Edit and Save";
            // 
            // EJetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1035, 592);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvEJets);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllJets);
            this.Controls.Add(this.btnSearchJets);
            this.Controls.Add(this.btnDeleteJets);
            this.Controls.Add(this.btnUpdateJets);
            this.Controls.Add(this.btnInsertJets);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudPassengerSeats);
            this.Controls.Add(this.cmbPowerSource);
            this.Controls.Add(this.dtpYearMade);
            this.Controls.Add(this.txtWeight);
            this.Controls.Add(this.txtNuclearEnginePower);
            this.Controls.Add(this.txtJetCode);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "EJetForm";
            this.Text = "EJetForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEJets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPassengerSeats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEJets;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllJets;
        private System.Windows.Forms.Button btnSearchJets;
        private System.Windows.Forms.Button btnDeleteJets;
        private System.Windows.Forms.Button btnUpdateJets;
        private System.Windows.Forms.Button btnInsertJets;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudPassengerSeats;
        private System.Windows.Forms.ComboBox cmbPowerSource;
        private System.Windows.Forms.DateTimePicker dtpYearMade;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.TextBox txtNuclearEnginePower;
        private System.Windows.Forms.TextBox txtJetCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label14;
    }
}