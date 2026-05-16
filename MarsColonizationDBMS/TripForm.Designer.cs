namespace MarsColonizationDBMS
{
    partial class TripForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TripForm));
            this.dataGridViewTrips = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllTrips = new System.Windows.Forms.Button();
            this.btnSearchTrips = new System.Windows.Forms.Button();
            this.btnDeleteTrips = new System.Windows.Forms.Button();
            this.btnUpdateTrips = new System.Windows.Forms.Button();
            this.btnInsertTrips = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbJetCode = new System.Windows.Forms.ComboBox();
            this.dtpLaunchDate = new System.Windows.Forms.DateTimePicker();
            this.txtTripID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpReturnDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTrips)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewTrips
            // 
            this.dataGridViewTrips.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTrips.Location = new System.Drawing.Point(38, 163);
            this.dataGridViewTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewTrips.Name = "dataGridViewTrips";
            this.dataGridViewTrips.RowTemplate.Height = 28;
            this.dataGridViewTrips.Size = new System.Drawing.Size(625, 191);
            this.dataGridViewTrips.TabIndex = 87;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(658, 431);
            this.lnkExit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(24, 13);
            this.lnkExit.TabIndex = 86;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(25, 426);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 25);
            this.btnBack.TabIndex = 85;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllTrips
            // 
            this.btnViewAllTrips.Location = new System.Drawing.Point(426, 358);
            this.btnViewAllTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAllTrips.Name = "btnViewAllTrips";
            this.btnViewAllTrips.Size = new System.Drawing.Size(236, 25);
            this.btnViewAllTrips.TabIndex = 84;
            this.btnViewAllTrips.Text = "View All";
            this.btnViewAllTrips.UseVisualStyleBackColor = true;
            this.btnViewAllTrips.Click += new System.EventHandler(this.btnViewAllTrips_Click);
            // 
            // btnSearchTrips
            // 
            this.btnSearchTrips.Location = new System.Drawing.Point(586, 386);
            this.btnSearchTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearchTrips.Name = "btnSearchTrips";
            this.btnSearchTrips.Size = new System.Drawing.Size(73, 25);
            this.btnSearchTrips.TabIndex = 83;
            this.btnSearchTrips.Text = "Search";
            this.btnSearchTrips.UseVisualStyleBackColor = true;
            this.btnSearchTrips.Click += new System.EventHandler(this.btnSearchTrips_Click);
            // 
            // btnDeleteTrips
            // 
            this.btnDeleteTrips.Location = new System.Drawing.Point(509, 386);
            this.btnDeleteTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteTrips.Name = "btnDeleteTrips";
            this.btnDeleteTrips.Size = new System.Drawing.Size(73, 25);
            this.btnDeleteTrips.TabIndex = 82;
            this.btnDeleteTrips.Text = "Delete";
            this.btnDeleteTrips.UseVisualStyleBackColor = true;
            this.btnDeleteTrips.Click += new System.EventHandler(this.btnDeleteTrips_Click);
            // 
            // btnUpdateTrips
            // 
            this.btnUpdateTrips.Location = new System.Drawing.Point(431, 386);
            this.btnUpdateTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateTrips.Name = "btnUpdateTrips";
            this.btnUpdateTrips.Size = new System.Drawing.Size(73, 25);
            this.btnUpdateTrips.TabIndex = 81;
            this.btnUpdateTrips.Text = "Update";
            this.btnUpdateTrips.UseVisualStyleBackColor = true;
            this.btnUpdateTrips.Click += new System.EventHandler(this.btnUpdateTrips_Click);
            // 
            // btnInsertTrips
            // 
            this.btnInsertTrips.Location = new System.Drawing.Point(38, 358);
            this.btnInsertTrips.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInsertTrips.Name = "btnInsertTrips";
            this.btnInsertTrips.Size = new System.Drawing.Size(208, 25);
            this.btnInsertTrips.TabIndex = 80;
            this.btnInsertTrips.Text = "Add New Trip";
            this.btnInsertTrips.UseVisualStyleBackColor = true;
            this.btnInsertTrips.Click += new System.EventHandler(this.btnInsertTrips_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.Location = new System.Drawing.Point(36, 141);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(57, 13);
            this.label10.TabIndex = 78;
            this.label10.Text = "Jet Code";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(36, 98);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 13);
            this.label9.TabIndex = 77;
            this.label9.Text = "Launch Date";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(36, 78);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 74;
            this.label1.Text = "Trip ID";
            // 
            // cmbJetCode
            // 
            this.cmbJetCode.FormattingEnabled = true;
            this.cmbJetCode.Location = new System.Drawing.Point(193, 141);
            this.cmbJetCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbJetCode.Name = "cmbJetCode";
            this.cmbJetCode.Size = new System.Drawing.Size(470, 21);
            this.cmbJetCode.TabIndex = 72;
            // 
            // dtpLaunchDate
            // 
            this.dtpLaunchDate.Location = new System.Drawing.Point(193, 98);
            this.dtpLaunchDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpLaunchDate.Name = "dtpLaunchDate";
            this.dtpLaunchDate.Size = new System.Drawing.Size(470, 20);
            this.dtpLaunchDate.TabIndex = 71;
            // 
            // txtTripID
            // 
            this.txtTripID.Location = new System.Drawing.Point(193, 78);
            this.txtTripID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtTripID.Name = "txtTripID";
            this.txtTripID.Size = new System.Drawing.Size(470, 20);
            this.txtTripID.TabIndex = 68;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(36, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 89;
            this.label2.Text = "Return Date";
            // 
            // dtpReturnDate
            // 
            this.dtpReturnDate.Location = new System.Drawing.Point(193, 119);
            this.dtpReturnDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpReturnDate.Name = "dtpReturnDate";
            this.dtpReturnDate.Size = new System.Drawing.Size(470, 20);
            this.dtpReturnDate.TabIndex = 88;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(295, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 31);
            this.label3.TabIndex = 90;
            this.label3.Text = "Trips Site";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(341, 390);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 13);
            this.label14.TabIndex = 91;
            this.label14.Text = "Edit and Save";
            // 
            // TripForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(702, 473);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpReturnDate);
            this.Controls.Add(this.dataGridViewTrips);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllTrips);
            this.Controls.Add(this.btnSearchTrips);
            this.Controls.Add(this.btnDeleteTrips);
            this.Controls.Add(this.btnUpdateTrips);
            this.Controls.Add(this.btnInsertTrips);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbJetCode);
            this.Controls.Add(this.dtpLaunchDate);
            this.Controls.Add(this.txtTripID);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "TripForm";
            this.Text = "TripForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTrips)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewTrips;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllTrips;
        private System.Windows.Forms.Button btnSearchTrips;
        private System.Windows.Forms.Button btnDeleteTrips;
        private System.Windows.Forms.Button btnUpdateTrips;
        private System.Windows.Forms.Button btnInsertTrips;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbJetCode;
        private System.Windows.Forms.DateTimePicker dtpLaunchDate;
        private System.Windows.Forms.TextBox txtTripID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpReturnDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label14;
    }
}