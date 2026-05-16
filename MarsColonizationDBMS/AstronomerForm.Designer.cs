namespace MarsColonizationDBMS
{
    partial class AstronomerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AstronomerForm));
            this.dgvAstronomers = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllAstronomers = new System.Windows.Forms.Button();
            this.btnSearchAstronomer = new System.Windows.Forms.Button();
            this.btnDeleteAstronomer = new System.Windows.Forms.Button();
            this.btnUpdateAstronomer = new System.Windows.Forms.Button();
            this.btnInsertAstronomer = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpAstronomerDOB = new System.Windows.Forms.DateTimePicker();
            this.txtExperienceHours = new System.Windows.Forms.TextBox();
            this.txtAstronomerRank = new System.Windows.Forms.TextBox();
            this.txtAstronomerQualification = new System.Windows.Forms.TextBox();
            this.txtAstronomerLastName = new System.Windows.Forms.TextBox();
            this.txtAstronomerFirstName = new System.Windows.Forms.TextBox();
            this.txtAstronomerID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronomers)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAstronomers
            // 
            this.dgvAstronomers.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.dgvAstronomers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAstronomers.Location = new System.Drawing.Point(34, 181);
            this.dgvAstronomers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAstronomers.Name = "dgvAstronomers";
            this.dgvAstronomers.RowTemplate.Height = 28;
            this.dgvAstronomers.Size = new System.Drawing.Size(983, 201);
            this.dgvAstronomers.TabIndex = 67;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(992, 483);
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
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Location = new System.Drawing.Point(32, 461);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(70, 25);
            this.btnBack.TabIndex = 65;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllAstronomers
            // 
            this.btnViewAllAstronomers.BackColor = System.Drawing.Color.Transparent;
            this.btnViewAllAstronomers.Location = new System.Drawing.Point(32, 402);
            this.btnViewAllAstronomers.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAllAstronomers.Name = "btnViewAllAstronomers";
            this.btnViewAllAstronomers.Size = new System.Drawing.Size(209, 25);
            this.btnViewAllAstronomers.TabIndex = 64;
            this.btnViewAllAstronomers.Text = "View All";
            this.btnViewAllAstronomers.UseVisualStyleBackColor = false;
            this.btnViewAllAstronomers.Click += new System.EventHandler(this.btnViewAllAstronomers_Click);
            // 
            // btnSearchAstronomer
            // 
            this.btnSearchAstronomer.BackColor = System.Drawing.Color.Transparent;
            this.btnSearchAstronomer.Location = new System.Drawing.Point(941, 402);
            this.btnSearchAstronomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearchAstronomer.Name = "btnSearchAstronomer";
            this.btnSearchAstronomer.Size = new System.Drawing.Size(73, 25);
            this.btnSearchAstronomer.TabIndex = 63;
            this.btnSearchAstronomer.Text = "Search";
            this.btnSearchAstronomer.UseVisualStyleBackColor = false;
            this.btnSearchAstronomer.Click += new System.EventHandler(this.btnSearchAstronomer_Click);
            // 
            // btnDeleteAstronomer
            // 
            this.btnDeleteAstronomer.BackColor = System.Drawing.Color.Transparent;
            this.btnDeleteAstronomer.Location = new System.Drawing.Point(787, 402);
            this.btnDeleteAstronomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteAstronomer.Name = "btnDeleteAstronomer";
            this.btnDeleteAstronomer.Size = new System.Drawing.Size(73, 25);
            this.btnDeleteAstronomer.TabIndex = 62;
            this.btnDeleteAstronomer.Text = "Delete";
            this.btnDeleteAstronomer.UseVisualStyleBackColor = false;
            this.btnDeleteAstronomer.Click += new System.EventHandler(this.btnDeleteAstronomer_Click);
            // 
            // btnUpdateAstronomer
            // 
            this.btnUpdateAstronomer.BackColor = System.Drawing.Color.Transparent;
            this.btnUpdateAstronomer.Location = new System.Drawing.Point(864, 402);
            this.btnUpdateAstronomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateAstronomer.Name = "btnUpdateAstronomer";
            this.btnUpdateAstronomer.Size = new System.Drawing.Size(73, 25);
            this.btnUpdateAstronomer.TabIndex = 61;
            this.btnUpdateAstronomer.Text = "Update";
            this.btnUpdateAstronomer.UseVisualStyleBackColor = false;
            this.btnUpdateAstronomer.Click += new System.EventHandler(this.btnUpdateAstronomer_Click);
            // 
            // btnInsertAstronomer
            // 
            this.btnInsertAstronomer.BackColor = System.Drawing.Color.Transparent;
            this.btnInsertAstronomer.Location = new System.Drawing.Point(446, 402);
            this.btnInsertAstronomer.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInsertAstronomer.Name = "btnInsertAstronomer";
            this.btnInsertAstronomer.Size = new System.Drawing.Size(169, 25);
            this.btnInsertAstronomer.TabIndex = 60;
            this.btnInsertAstronomer.Text = "Add New Astronomer";
            this.btnInsertAstronomer.UseVisualStyleBackColor = false;
            this.btnInsertAstronomer.Click += new System.EventHandler(this.btnInsertAstronomer_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(530, 150);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(79, 13);
            this.label9.TabIndex = 55;
            this.label9.Text = "Date of Birth";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(528, 128);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 13);
            this.label7.TabIndex = 53;
            this.label7.Text = "Experience Hours";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(528, 107);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 52;
            this.label6.Text = "Rank";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(38, 153);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 13);
            this.label5.TabIndex = 51;
            this.label5.Text = "Qualification";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(38, 132);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 50;
            this.label4.Text = "Last Name";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(38, 111);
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
            this.label1.Location = new System.Drawing.Point(38, 89);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 47;
            this.label1.Text = "Astronomer ID:";
            // 
            // dtpAstronomerDOB
            // 
            this.dtpAstronomerDOB.Location = new System.Drawing.Point(688, 150);
            this.dtpAstronomerDOB.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dtpAstronomerDOB.Name = "dtpAstronomerDOB";
            this.dtpAstronomerDOB.Size = new System.Drawing.Size(293, 20);
            this.dtpAstronomerDOB.TabIndex = 42;
            this.dtpAstronomerDOB.ValueChanged += new System.EventHandler(this.dtpAstronomerDOB_ValueChanged);
            // 
            // txtExperienceHours
            // 
            this.txtExperienceHours.Location = new System.Drawing.Point(688, 128);
            this.txtExperienceHours.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtExperienceHours.Name = "txtExperienceHours";
            this.txtExperienceHours.Size = new System.Drawing.Size(293, 20);
            this.txtExperienceHours.TabIndex = 40;
            this.txtExperienceHours.TextChanged += new System.EventHandler(this.txtExperienceHours_TextChanged);
            // 
            // txtAstronomerRank
            // 
            this.txtAstronomerRank.Location = new System.Drawing.Point(688, 107);
            this.txtAstronomerRank.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAstronomerRank.Name = "txtAstronomerRank";
            this.txtAstronomerRank.Size = new System.Drawing.Size(293, 20);
            this.txtAstronomerRank.TabIndex = 39;
            this.txtAstronomerRank.TextChanged += new System.EventHandler(this.txtAstronomerRank_TextChanged);
            // 
            // txtAstronomerQualification
            // 
            this.txtAstronomerQualification.Location = new System.Drawing.Point(187, 153);
            this.txtAstronomerQualification.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAstronomerQualification.Name = "txtAstronomerQualification";
            this.txtAstronomerQualification.Size = new System.Drawing.Size(293, 20);
            this.txtAstronomerQualification.TabIndex = 38;
            this.txtAstronomerQualification.TextChanged += new System.EventHandler(this.txtAstronomerQualification_TextChanged);
            // 
            // txtAstronomerLastName
            // 
            this.txtAstronomerLastName.Location = new System.Drawing.Point(187, 132);
            this.txtAstronomerLastName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAstronomerLastName.Name = "txtAstronomerLastName";
            this.txtAstronomerLastName.Size = new System.Drawing.Size(293, 20);
            this.txtAstronomerLastName.TabIndex = 37;
            this.txtAstronomerLastName.TextChanged += new System.EventHandler(this.txtAstronomerLastName_TextChanged);
            // 
            // txtAstronomerFirstName
            // 
            this.txtAstronomerFirstName.Location = new System.Drawing.Point(186, 111);
            this.txtAstronomerFirstName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAstronomerFirstName.Name = "txtAstronomerFirstName";
            this.txtAstronomerFirstName.Size = new System.Drawing.Size(293, 20);
            this.txtAstronomerFirstName.TabIndex = 35;
            // 
            // txtAstronomerID
            // 
            this.txtAstronomerID.Location = new System.Drawing.Point(186, 89);
            this.txtAstronomerID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAstronomerID.Name = "txtAstronomerID";
            this.txtAstronomerID.Size = new System.Drawing.Size(293, 20);
            this.txtAstronomerID.TabIndex = 34;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(441, 43);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(223, 31);
            this.label3.TabIndex = 68;
            this.label3.Text = "Astronomer Site";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(686, 408);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 13);
            this.label14.TabIndex = 92;
            this.label14.Text = "Edit and Save";
            // 
            // AstronomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1047, 522);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvAstronomers);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllAstronomers);
            this.Controls.Add(this.btnSearchAstronomer);
            this.Controls.Add(this.btnDeleteAstronomer);
            this.Controls.Add(this.btnUpdateAstronomer);
            this.Controls.Add(this.btnInsertAstronomer);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpAstronomerDOB);
            this.Controls.Add(this.txtExperienceHours);
            this.Controls.Add(this.txtAstronomerRank);
            this.Controls.Add(this.txtAstronomerQualification);
            this.Controls.Add(this.txtAstronomerLastName);
            this.Controls.Add(this.txtAstronomerFirstName);
            this.Controls.Add(this.txtAstronomerID);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AstronomerForm";
            this.Text = "AstronomerForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAstronomers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAstronomers;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllAstronomers;
        private System.Windows.Forms.Button btnSearchAstronomer;
        private System.Windows.Forms.Button btnDeleteAstronomer;
        private System.Windows.Forms.Button btnUpdateAstronomer;
        private System.Windows.Forms.Button btnInsertAstronomer;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpAstronomerDOB;
        private System.Windows.Forms.TextBox txtExperienceHours;
        private System.Windows.Forms.TextBox txtAstronomerRank;
        private System.Windows.Forms.TextBox txtAstronomerQualification;
        private System.Windows.Forms.TextBox txtAstronomerLastName;
        private System.Windows.Forms.TextBox txtAstronomerFirstName;
        private System.Windows.Forms.TextBox txtAstronomerID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label14;
    }
}