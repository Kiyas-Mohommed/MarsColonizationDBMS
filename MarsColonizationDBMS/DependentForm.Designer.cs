namespace MarsColonizationDBMS
{
    partial class DependentForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DependentForm));
            this.dgvDependents = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllDependent = new System.Windows.Forms.Button();
            this.btnSearchDependent = new System.Windows.Forms.Button();
            this.btnDeleteDependent = new System.Windows.Forms.Button();
            this.btnUpdateDependent = new System.Windows.Forms.Button();
            this.btnInsertDependent = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.cmbColonistID = new System.Windows.Forms.ComboBox();
            this.dtpDOB = new System.Windows.Forms.DateTimePicker();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtID = new System.Windows.Forms.TextBox();
            this.nudAge = new System.Windows.Forms.NumericUpDown();
            this.txtRelationship = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDependents
            // 
            this.dgvDependents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDependents.Location = new System.Drawing.Point(33, 234);
            this.dgvDependents.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvDependents.Name = "dgvDependents";
            this.dgvDependents.RowTemplate.Height = 28;
            this.dgvDependents.Size = new System.Drawing.Size(982, 307);
            this.dgvDependents.TabIndex = 67;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(993, 600);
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
            this.btnBack.Location = new System.Drawing.Point(33, 589);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 25);
            this.btnBack.TabIndex = 65;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllDependent
            // 
            this.btnViewAllDependent.Location = new System.Drawing.Point(779, 557);
            this.btnViewAllDependent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAllDependent.Name = "btnViewAllDependent";
            this.btnViewAllDependent.Size = new System.Drawing.Size(236, 25);
            this.btnViewAllDependent.TabIndex = 64;
            this.btnViewAllDependent.Text = "View All";
            this.btnViewAllDependent.UseVisualStyleBackColor = true;
            this.btnViewAllDependent.Click += new System.EventHandler(this.btnViewAllDependent_Click);
            // 
            // btnSearchDependent
            // 
            this.btnSearchDependent.Location = new System.Drawing.Point(673, 557);
            this.btnSearchDependent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearchDependent.Name = "btnSearchDependent";
            this.btnSearchDependent.Size = new System.Drawing.Size(73, 25);
            this.btnSearchDependent.TabIndex = 63;
            this.btnSearchDependent.Text = "Search";
            this.btnSearchDependent.UseVisualStyleBackColor = true;
            this.btnSearchDependent.Click += new System.EventHandler(this.btnSearchDependent_Click);
            // 
            // btnDeleteDependent
            // 
            this.btnDeleteDependent.Location = new System.Drawing.Point(596, 557);
            this.btnDeleteDependent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteDependent.Name = "btnDeleteDependent";
            this.btnDeleteDependent.Size = new System.Drawing.Size(73, 25);
            this.btnDeleteDependent.TabIndex = 62;
            this.btnDeleteDependent.Text = "Delete";
            this.btnDeleteDependent.UseVisualStyleBackColor = true;
            this.btnDeleteDependent.Click += new System.EventHandler(this.btnDeleteDependent_Click);
            // 
            // btnUpdateDependent
            // 
            this.btnUpdateDependent.Location = new System.Drawing.Point(518, 557);
            this.btnUpdateDependent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateDependent.Name = "btnUpdateDependent";
            this.btnUpdateDependent.Size = new System.Drawing.Size(73, 25);
            this.btnUpdateDependent.TabIndex = 61;
            this.btnUpdateDependent.Text = "Update";
            this.btnUpdateDependent.UseVisualStyleBackColor = true;
            this.btnUpdateDependent.Click += new System.EventHandler(this.btnUpdateDependent_Click);
            // 
            // btnInsertDependent
            // 
            this.btnInsertDependent.Location = new System.Drawing.Point(32, 557);
            this.btnInsertDependent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInsertDependent.Name = "btnInsertDependent";
            this.btnInsertDependent.Size = new System.Drawing.Size(149, 25);
            this.btnInsertDependent.TabIndex = 60;
            this.btnInsertDependent.Text = "Add New Dependent";
            this.btnInsertDependent.UseVisualStyleBackColor = true;
            this.btnInsertDependent.Click += new System.EventHandler(this.btnInsertDependent_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label11.Location = new System.Drawing.Point(45, 163);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 13);
            this.label11.TabIndex = 57;
            this.label11.Text = "Gender";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label10.Location = new System.Drawing.Point(590, 163);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 13);
            this.label10.TabIndex = 56;
            this.label10.Text = "Colonist ID:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(45, 186);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 13);
            this.label9.TabIndex = 55;
            this.label9.Text = "Date of Birth";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(590, 143);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 13);
            this.label7.TabIndex = 53;
            this.label7.Text = "Relationship";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(44, 206);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 52;
            this.label6.Text = "Age";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(44, 143);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 50;
            this.label4.Text = "Last Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(44, 122);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 48;
            this.label2.Text = "First Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(44, 101);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 47;
            this.label1.Text = "Dependent ID:";
            // 
            // cmbGender
            // 
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "",
            "Female",
            "",
            "",
            "Prefer Not to Say",
            "",
            "Other"});
            this.cmbGender.Location = new System.Drawing.Point(188, 163);
            this.cmbGender.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(186, 21);
            this.cmbGender.TabIndex = 44;
            // 
            // cmbColonistID
            // 
            this.cmbColonistID.FormattingEnabled = true;
            this.cmbColonistID.Location = new System.Drawing.Point(733, 163);
            this.cmbColonistID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbColonistID.Name = "cmbColonistID";
            this.cmbColonistID.Size = new System.Drawing.Size(186, 21);
            this.cmbColonistID.TabIndex = 43;
            // 
            // dtpDOB
            // 
            this.dtpDOB.Location = new System.Drawing.Point(188, 186);
            this.dtpDOB.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpDOB.Name = "dtpDOB";
            this.dtpDOB.Size = new System.Drawing.Size(186, 20);
            this.dtpDOB.TabIndex = 42;
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(188, 143);
            this.txtLastName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(186, 20);
            this.txtLastName.TabIndex = 37;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(188, 122);
            this.txtFirstName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(186, 20);
            this.txtFirstName.TabIndex = 35;
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(188, 101);
            this.txtID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(186, 20);
            this.txtID.TabIndex = 34;
            // 
            // nudAge
            // 
            this.nudAge.Location = new System.Drawing.Point(188, 206);
            this.nudAge.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudAge.Name = "nudAge";
            this.nudAge.Size = new System.Drawing.Size(185, 20);
            this.nudAge.TabIndex = 68;
            // 
            // txtRelationship
            // 
            this.txtRelationship.Location = new System.Drawing.Point(733, 143);
            this.txtRelationship.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtRelationship.Name = "txtRelationship";
            this.txtRelationship.Size = new System.Drawing.Size(186, 20);
            this.txtRelationship.TabIndex = 40;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(443, 50);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(215, 31);
            this.label3.TabIndex = 70;
            this.label3.Text = "Dependent Site";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(432, 562);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 13);
            this.label14.TabIndex = 73;
            this.label14.Text = "Edit and Save";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // DependentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1043, 633);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudAge);
            this.Controls.Add(this.dgvDependents);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllDependent);
            this.Controls.Add(this.btnSearchDependent);
            this.Controls.Add(this.btnDeleteDependent);
            this.Controls.Add(this.btnUpdateDependent);
            this.Controls.Add(this.btnInsertDependent);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.cmbColonistID);
            this.Controls.Add(this.dtpDOB);
            this.Controls.Add(this.txtRelationship);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtID);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DependentForm";
            this.Text = "DependentForm";
            this.Load += new System.EventHandler(this.DependentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDependents;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllDependent;
        private System.Windows.Forms.Button btnSearchDependent;
        private System.Windows.Forms.Button btnDeleteDependent;
        private System.Windows.Forms.Button btnUpdateDependent;
        private System.Windows.Forms.Button btnInsertDependent;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.ComboBox cmbColonistID;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.NumericUpDown nudAge;
        private System.Windows.Forms.TextBox txtRelationship;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label14;
    }
}