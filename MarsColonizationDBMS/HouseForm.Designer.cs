namespace MarsColonizationDBMS
{
    partial class HouseForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HouseForm));
            this.dgvHouses = new System.Windows.Forms.DataGridView();
            this.lnkExit = new System.Windows.Forms.LinkLabel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnViewAllHouse = new System.Windows.Forms.Button();
            this.btnSearchHouse = new System.Windows.Forms.Button();
            this.btnDeleteHouse = new System.Windows.Forms.Button();
            this.btnUpdateHouse = new System.Windows.Forms.Button();
            this.btnInsertHouse = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtLotNumber = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.nudNumberOfRooms = new System.Windows.Forms.NumericUpDown();
            this.chkIsFamilyHouse = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSquareFeet = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHouses
            // 
            this.dgvHouses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHouses.Location = new System.Drawing.Point(350, 51);
            this.dgvHouses.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvHouses.Name = "dgvHouses";
            this.dgvHouses.RowTemplate.Height = 28;
            this.dgvHouses.Size = new System.Drawing.Size(547, 292);
            this.dgvHouses.TabIndex = 103;
            // 
            // lnkExit
            // 
            this.lnkExit.AutoSize = true;
            this.lnkExit.BackColor = System.Drawing.Color.Transparent;
            this.lnkExit.LinkColor = System.Drawing.Color.White;
            this.lnkExit.Location = new System.Drawing.Point(875, 376);
            this.lnkExit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lnkExit.Name = "lnkExit";
            this.lnkExit.Size = new System.Drawing.Size(24, 13);
            this.lnkExit.TabIndex = 102;
            this.lnkExit.TabStop = true;
            this.lnkExit.Text = "Exit";
            this.lnkExit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkExit_LinkClicked);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(23, 353);
            this.btnBack.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 25);
            this.btnBack.TabIndex = 101;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnViewAllHouse
            // 
            this.btnViewAllHouse.Location = new System.Drawing.Point(531, 346);
            this.btnViewAllHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnViewAllHouse.Name = "btnViewAllHouse";
            this.btnViewAllHouse.Size = new System.Drawing.Size(236, 25);
            this.btnViewAllHouse.TabIndex = 100;
            this.btnViewAllHouse.Text = "View All";
            this.btnViewAllHouse.UseVisualStyleBackColor = true;
            this.btnViewAllHouse.Click += new System.EventHandler(this.btnViewAllHouse_Click);
            // 
            // btnSearchHouse
            // 
            this.btnSearchHouse.Location = new System.Drawing.Point(265, 309);
            this.btnSearchHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSearchHouse.Name = "btnSearchHouse";
            this.btnSearchHouse.Size = new System.Drawing.Size(73, 25);
            this.btnSearchHouse.TabIndex = 99;
            this.btnSearchHouse.Text = "Search";
            this.btnSearchHouse.UseVisualStyleBackColor = true;
            this.btnSearchHouse.Click += new System.EventHandler(this.btnSearchHouse_Click);
            // 
            // btnDeleteHouse
            // 
            this.btnDeleteHouse.Location = new System.Drawing.Point(188, 309);
            this.btnDeleteHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteHouse.Name = "btnDeleteHouse";
            this.btnDeleteHouse.Size = new System.Drawing.Size(73, 25);
            this.btnDeleteHouse.TabIndex = 98;
            this.btnDeleteHouse.Text = "Delete";
            this.btnDeleteHouse.UseVisualStyleBackColor = true;
            this.btnDeleteHouse.Click += new System.EventHandler(this.btnDeleteHouse_Click);
            // 
            // btnUpdateHouse
            // 
            this.btnUpdateHouse.Location = new System.Drawing.Point(110, 309);
            this.btnUpdateHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateHouse.Name = "btnUpdateHouse";
            this.btnUpdateHouse.Size = new System.Drawing.Size(73, 25);
            this.btnUpdateHouse.TabIndex = 97;
            this.btnUpdateHouse.Text = "Update";
            this.btnUpdateHouse.UseVisualStyleBackColor = true;
            this.btnUpdateHouse.Click += new System.EventHandler(this.btnUpdateHouse_Click);
            // 
            // btnInsertHouse
            // 
            this.btnInsertHouse.Location = new System.Drawing.Point(76, 243);
            this.btnInsertHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnInsertHouse.Name = "btnInsertHouse";
            this.btnInsertHouse.Size = new System.Drawing.Size(210, 25);
            this.btnInsertHouse.TabIndex = 96;
            this.btnInsertHouse.Text = "Add New House";
            this.btnInsertHouse.UseVisualStyleBackColor = true;
            this.btnInsertHouse.Click += new System.EventHandler(this.btnInsertHouse_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(30, 150);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 13);
            this.label1.TabIndex = 93;
            this.label1.Text = "Colony Lot Number";
            // 
            // txtLotNumber
            // 
            this.txtLotNumber.Location = new System.Drawing.Point(187, 150);
            this.txtLotNumber.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLotNumber.Name = "txtLotNumber";
            this.txtLotNumber.Size = new System.Drawing.Size(140, 20);
            this.txtLotNumber.TabIndex = 90;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(30, 214);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 105;
            this.label2.Text = "Check";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label9.Location = new System.Drawing.Point(30, 173);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 13);
            this.label9.TabIndex = 94;
            this.label9.Text = "Square Feet";
            // 
            // nudNumberOfRooms
            // 
            this.nudNumberOfRooms.Location = new System.Drawing.Point(187, 191);
            this.nudNumberOfRooms.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudNumberOfRooms.Name = "nudNumberOfRooms";
            this.nudNumberOfRooms.Size = new System.Drawing.Size(139, 20);
            this.nudNumberOfRooms.TabIndex = 106;
            // 
            // chkIsFamilyHouse
            // 
            this.chkIsFamilyHouse.AutoSize = true;
            this.chkIsFamilyHouse.BackColor = System.Drawing.Color.Transparent;
            this.chkIsFamilyHouse.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsFamilyHouse.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chkIsFamilyHouse.Location = new System.Drawing.Point(187, 215);
            this.chkIsFamilyHouse.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkIsFamilyHouse.Name = "chkIsFamilyHouse";
            this.chkIsFamilyHouse.Size = new System.Drawing.Size(147, 17);
            this.chkIsFamilyHouse.TabIndex = 107;
            this.chkIsFamilyHouse.Text = "if it is a Family House";
            this.chkIsFamilyHouse.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(30, 195);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 13);
            this.label3.TabIndex = 108;
            this.label3.Text = "Number of Rooms";
            // 
            // txtSquareFeet
            // 
            this.txtSquareFeet.Location = new System.Drawing.Point(187, 171);
            this.txtSquareFeet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSquareFeet.Name = "txtSquareFeet";
            this.txtSquareFeet.Size = new System.Drawing.Size(140, 20);
            this.txtSquareFeet.TabIndex = 109;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(121, 102);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 31);
            this.label4.TabIndex = 110;
            this.label4.Text = "Houses";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(22, 314);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 13);
            this.label14.TabIndex = 111;
            this.label14.Text = "Edit and Save";
            // 
            // HouseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(915, 421);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtSquareFeet);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.chkIsFamilyHouse);
            this.Controls.Add(this.nudNumberOfRooms);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvHouses);
            this.Controls.Add(this.lnkExit);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnViewAllHouse);
            this.Controls.Add(this.btnSearchHouse);
            this.Controls.Add(this.btnDeleteHouse);
            this.Controls.Add(this.btnUpdateHouse);
            this.Controls.Add(this.btnInsertHouse);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtLotNumber);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "HouseForm";
            this.Text = "HouseForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHouses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfRooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHouses;
        private System.Windows.Forms.LinkLabel lnkExit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnViewAllHouse;
        private System.Windows.Forms.Button btnSearchHouse;
        private System.Windows.Forms.Button btnDeleteHouse;
        private System.Windows.Forms.Button btnUpdateHouse;
        private System.Windows.Forms.Button btnInsertHouse;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLotNumber;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nudNumberOfRooms;
        private System.Windows.Forms.CheckBox chkIsFamilyHouse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSquareFeet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label14;
    }
}