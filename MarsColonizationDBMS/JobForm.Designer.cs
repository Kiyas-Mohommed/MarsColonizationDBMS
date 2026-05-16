namespace MarsColonizationDBMS
{
    partial class JobForm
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
            this.txtJobName = new System.Windows.Forms.TextBox();
            this.dgvJobs = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllJobs = new System.Windows.Forms.Button();
            this.btnSearchJobs = new System.Windows.Forms.Button();
            this.btnDeleteJobs = new System.Windows.Forms.Button();
            this.btnUpdateJobs = new System.Windows.Forms.Button();
            this.btnInsertJobs = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtJobID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).BeginInit();
            this.SuspendLayout();
            // 
            // txtJobName
            // 
            this.txtJobName.Location = new System.Drawing.Point(151, 276);
            this.txtJobName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJobName.Name = "txtJobName";
            this.txtJobName.Size = new System.Drawing.Size(252, 22);
            this.txtJobName.TabIndex = 125;
            // 
            // dgvJobs
            // 
            this.dgvJobs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvJobs.Location = new System.Drawing.Point(420, 120);
            this.dgvJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvJobs.Name = "dgvJobs";
            this.dgvJobs.RowTemplate.Height = 28;
            this.dgvJobs.Size = new System.Drawing.Size(613, 426);
            this.dgvJobs.TabIndex = 120;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Black;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(1142, 573);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(30, 17);
            this.lnkExit.TabIndex = 119;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(41, 559);
            this.btnBack.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 31);
            this.btnBack.TabIndex = 118;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllJobs
            // 
            this.btnViewAllJobs.Location = new System.Drawing.Point(1049, 303);
            this.btnViewAllJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnViewAllJobs.Name = "btnViewAllJobs";
            this.btnViewAllJobs.Size = new System.Drawing.Size(139, 66);
            this.btnViewAllJobs.TabIndex = 117;
            this.btnViewAllJobs.Text = "View All";
            this.btnViewAllJobs.UseVisualStyleBackColor = true;
            this.btnViewAllJobs.Click += new System.EventHandler(this.btnViewAllJobs_Click);
            // 
            // btnSearchJobs
            // 
            this.btnSearchJobs.Location = new System.Drawing.Point(269, 515);
            this.btnSearchJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSearchJobs.Name = "btnSearchJobs";
            this.btnSearchJobs.Size = new System.Drawing.Size(137, 31);
            this.btnSearchJobs.TabIndex = 116;
            this.btnSearchJobs.Text = "Search";
            this.btnSearchJobs.UseVisualStyleBackColor = true;
            this.btnSearchJobs.Click += new System.EventHandler(this.btnSearchJobs_Click);
            // 
            // btnDeleteJobs
            // 
            this.btnDeleteJobs.Location = new System.Drawing.Point(269, 480);
            this.btnDeleteJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDeleteJobs.Name = "btnDeleteJobs";
            this.btnDeleteJobs.Size = new System.Drawing.Size(137, 31);
            this.btnDeleteJobs.TabIndex = 115;
            this.btnDeleteJobs.Text = "Delete";
            this.btnDeleteJobs.UseVisualStyleBackColor = true;
            this.btnDeleteJobs.Click += new System.EventHandler(this.btnDeleteJobs_Click);
            // 
            // btnUpdateJobs
            // 
            this.btnUpdateJobs.Location = new System.Drawing.Point(269, 445);
            this.btnUpdateJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateJobs.Name = "btnUpdateJobs";
            this.btnUpdateJobs.Size = new System.Drawing.Size(137, 31);
            this.btnUpdateJobs.TabIndex = 114;
            this.btnUpdateJobs.Text = "Update";
            this.btnUpdateJobs.UseVisualStyleBackColor = true;
            this.btnUpdateJobs.Click += new System.EventHandler(this.btnUpdateJobs_Click);
            // 
            // btnInsertJobs
            // 
            this.btnInsertJobs.Location = new System.Drawing.Point(87, 321);
            this.btnInsertJobs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnInsertJobs.Name = "btnInsertJobs";
            this.btnInsertJobs.Size = new System.Drawing.Size(278, 31);
            this.btnInsertJobs.TabIndex = 113;
            this.btnInsertJobs.Text = "Add New Job";
            this.btnInsertJobs.UseVisualStyleBackColor = true;
            this.btnInsertJobs.Click += new System.EventHandler(this.btnInsertJobs_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(52, 279);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(80, 17);
            this.label9.TabIndex = 112;
            this.label9.Text = "Job Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(52, 251);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 17);
            this.label1.TabIndex = 111;
            this.label1.Text = "Job ID";
            // 
            // txtJobID
            // 
            this.txtJobID.Location = new System.Drawing.Point(151, 251);
            this.txtJobID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtJobID.Name = "txtJobID";
            this.txtJobID.Size = new System.Drawing.Size(252, 22);
            this.txtJobID.TabIndex = 110;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(144, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(166, 39);
            this.label3.TabIndex = 126;
            this.label3.Text = "Jobs Site";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(135, 487);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(109, 17);
            this.label14.TabIndex = 127;
            this.label14.Text = "Edit and Save";
            // 
            // JobForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = global::MarsColonizationDBMS.Properties.Resources.Capture;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1200, 624);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtJobName);
            this.Controls.Add(this.dgvJobs);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllJobs);
            this.Controls.Add(this.btnSearchJobs);
            this.Controls.Add(this.btnDeleteJobs);
            this.Controls.Add(this.btnUpdateJobs);
            this.Controls.Add(this.btnInsertJobs);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtJobID);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "JobForm";
            this.Text = "JobForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvJobs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtJobName;
        private System.Windows.Forms.DataGridView dgvJobs;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllJobs;
        private System.Windows.Forms.Button btnSearchJobs;
        private System.Windows.Forms.Button btnDeleteJobs;
        private System.Windows.Forms.Button btnUpdateJobs;
        private System.Windows.Forms.Button btnInsertJobs;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtJobID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label14;
    }
}