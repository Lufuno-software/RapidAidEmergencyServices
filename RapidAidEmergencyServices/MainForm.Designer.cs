namespace RapidAidEmergencyServices
{
    partial class MainForm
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
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblOperator = new System.Windows.Forms.Label();
            this.grpIncidentDetails = new System.Windows.Forms.GroupBox();
            this.btnRegisterIncident = new System.Windows.Forms.Button();
            this.nudAssignedUnits = new System.Windows.Forms.NumericUpDown();
            this.lblAssignedUnits = new System.Windows.Forms.Label();
            this.nudResponseTime = new System.Windows.Forms.NumericUpDown();
            this.lblResponseTime = new System.Windows.Forms.Label();
            this.nudSeverity = new System.Windows.Forms.NumericUpDown();
            this.lblSeverity = new System.Windows.Forms.Label();
            this.nudPeopleAffected = new System.Windows.Forms.NumericUpDown();
            this.lblPeopleAffected = new System.Windows.Forms.Label();
            this.cmbEmergencyType = new System.Windows.Forms.ComboBox();
            this.lblEmergencyType = new System.Windows.Forms.Label();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.txtIncidentID = new System.Windows.Forms.TextBox();
            this.lblIncidentID = new System.Windows.Forms.Label();
            this.grpIncidentDisplay = new System.Windows.Forms.GroupBox();
            this.lstIncidents = new System.Windows.Forms.ListBox();
            this.grpUpdateUnits = new System.Windows.Forms.GroupBox();
            this.btnUpdateUnits = new System.Windows.Forms.Button();
            this.btnSearchIncident = new System.Windows.Forms.Button();
            this.nudNewUnits = new System.Windows.Forms.NumericUpDown();
            this.lblNewUnits = new System.Windows.Forms.Label();
            this.txtSearchID = new System.Windows.Forms.TextBox();
            this.lblSearchID = new System.Windows.Forms.Label();
            this.btnOpenReport = new System.Windows.Forms.Button();
            this.grpIncidentDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAssignedUnits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudResponseTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeverity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeopleAffected)).BeginInit();
            this.grpIncidentDisplay.SuspendLayout();
            this.grpUpdateUnits.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewUnits)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblHeading.Location = new System.Drawing.Point(301, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(329, 25);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "RapidAid Emergency Services";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOperator.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblOperator.Location = new System.Drawing.Point(354, 57);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(85, 20);
            this.lblOperator.TabIndex = 1;
            this.lblOperator.Text = "Operator:";
            // 
            // grpIncidentDetails
            // 
            this.grpIncidentDetails.Controls.Add(this.btnRegisterIncident);
            this.grpIncidentDetails.Controls.Add(this.nudAssignedUnits);
            this.grpIncidentDetails.Controls.Add(this.lblAssignedUnits);
            this.grpIncidentDetails.Controls.Add(this.nudResponseTime);
            this.grpIncidentDetails.Controls.Add(this.lblResponseTime);
            this.grpIncidentDetails.Controls.Add(this.nudSeverity);
            this.grpIncidentDetails.Controls.Add(this.lblSeverity);
            this.grpIncidentDetails.Controls.Add(this.nudPeopleAffected);
            this.grpIncidentDetails.Controls.Add(this.lblPeopleAffected);
            this.grpIncidentDetails.Controls.Add(this.cmbEmergencyType);
            this.grpIncidentDetails.Controls.Add(this.lblEmergencyType);
            this.grpIncidentDetails.Controls.Add(this.lblLocation);
            this.grpIncidentDetails.Controls.Add(this.txtLocation);
            this.grpIncidentDetails.Controls.Add(this.txtIncidentID);
            this.grpIncidentDetails.Controls.Add(this.lblIncidentID);
            this.grpIncidentDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpIncidentDetails.ForeColor = System.Drawing.SystemColors.ControlText;
            this.grpIncidentDetails.Location = new System.Drawing.Point(23, 87);
            this.grpIncidentDetails.Name = "grpIncidentDetails";
            this.grpIncidentDetails.Size = new System.Drawing.Size(324, 254);
            this.grpIncidentDetails.TabIndex = 2;
            this.grpIncidentDetails.TabStop = false;
            this.grpIncidentDetails.Text = "Register New Emergency Incident";
            this.grpIncidentDetails.Enter += new System.EventHandler(this.grpIncidentDetails_Enter);
            // 
            // btnRegisterIncident
            // 
            this.btnRegisterIncident.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterIncident.ForeColor = System.Drawing.Color.Crimson;
            this.btnRegisterIncident.Location = new System.Drawing.Point(205, 225);
            this.btnRegisterIncident.Name = "btnRegisterIncident";
            this.btnRegisterIncident.Size = new System.Drawing.Size(113, 23);
            this.btnRegisterIncident.TabIndex = 3;
            this.btnRegisterIncident.Text = "Register Incident";
            this.btnRegisterIncident.UseVisualStyleBackColor = true;
            this.btnRegisterIncident.Click += new System.EventHandler(this.btnRegisterIncident_Click);
            // 
            // nudAssignedUnits
            // 
            this.nudAssignedUnits.Location = new System.Drawing.Point(118, 198);
            this.nudAssignedUnits.Name = "nudAssignedUnits";
            this.nudAssignedUnits.Size = new System.Drawing.Size(120, 20);
            this.nudAssignedUnits.TabIndex = 13;
            // 
            // lblAssignedUnits
            // 
            this.lblAssignedUnits.AutoSize = true;
            this.lblAssignedUnits.Location = new System.Drawing.Point(7, 198);
            this.lblAssignedUnits.Name = "lblAssignedUnits";
            this.lblAssignedUnits.Size = new System.Drawing.Size(95, 13);
            this.lblAssignedUnits.TabIndex = 12;
            this.lblAssignedUnits.Text = "Assigned Units:";
            // 
            // nudResponseTime
            // 
            this.nudResponseTime.DecimalPlaces = 1;
            this.nudResponseTime.Location = new System.Drawing.Point(119, 171);
            this.nudResponseTime.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudResponseTime.Name = "nudResponseTime";
            this.nudResponseTime.Size = new System.Drawing.Size(120, 20);
            this.nudResponseTime.TabIndex = 11;
            // 
            // lblResponseTime
            // 
            this.lblResponseTime.AutoSize = true;
            this.lblResponseTime.Location = new System.Drawing.Point(7, 173);
            this.lblResponseTime.Name = "lblResponseTime";
            this.lblResponseTime.Size = new System.Drawing.Size(98, 13);
            this.lblResponseTime.TabIndex = 10;
            this.lblResponseTime.Text = "Response Time:";
            this.lblResponseTime.Click += new System.EventHandler(this.label1_Click);
            // 
            // nudSeverity
            // 
            this.nudSeverity.Location = new System.Drawing.Point(119, 142);
            this.nudSeverity.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudSeverity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSeverity.Name = "nudSeverity";
            this.nudSeverity.Size = new System.Drawing.Size(120, 20);
            this.nudSeverity.TabIndex = 9;
            this.nudSeverity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblSeverity
            // 
            this.lblSeverity.AutoSize = true;
            this.lblSeverity.Location = new System.Drawing.Point(7, 144);
            this.lblSeverity.Name = "lblSeverity";
            this.lblSeverity.Size = new System.Drawing.Size(91, 13);
            this.lblSeverity.TabIndex = 8;
            this.lblSeverity.Text = "Severity(1 - 5):";
            // 
            // nudPeopleAffected
            // 
            this.nudPeopleAffected.Location = new System.Drawing.Point(119, 115);
            this.nudPeopleAffected.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPeopleAffected.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPeopleAffected.Name = "nudPeopleAffected";
            this.nudPeopleAffected.Size = new System.Drawing.Size(120, 20);
            this.nudPeopleAffected.TabIndex = 7;
            this.nudPeopleAffected.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblPeopleAffected
            // 
            this.lblPeopleAffected.AutoSize = true;
            this.lblPeopleAffected.Location = new System.Drawing.Point(7, 117);
            this.lblPeopleAffected.Name = "lblPeopleAffected";
            this.lblPeopleAffected.Size = new System.Drawing.Size(102, 13);
            this.lblPeopleAffected.TabIndex = 6;
            this.lblPeopleAffected.Text = "People Affected:";
            // 
            // cmbEmergencyType
            // 
            this.cmbEmergencyType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmergencyType.FormattingEnabled = true;
            this.cmbEmergencyType.Location = new System.Drawing.Point(118, 86);
            this.cmbEmergencyType.Name = "cmbEmergencyType";
            this.cmbEmergencyType.Size = new System.Drawing.Size(121, 21);
            this.cmbEmergencyType.TabIndex = 5;
            // 
            // lblEmergencyType
            // 
            this.lblEmergencyType.AutoSize = true;
            this.lblEmergencyType.Location = new System.Drawing.Point(7, 87);
            this.lblEmergencyType.Name = "lblEmergencyType";
            this.lblEmergencyType.Size = new System.Drawing.Size(105, 13);
            this.lblEmergencyType.TabIndex = 4;
            this.lblEmergencyType.Text = "Emergency Type:";
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(7, 59);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(60, 13);
            this.lblLocation.TabIndex = 3;
            this.lblLocation.Text = "Location:";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(118, 59);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(100, 20);
            this.txtLocation.TabIndex = 2;
            // 
            // txtIncidentID
            // 
            this.txtIncidentID.Location = new System.Drawing.Point(118, 32);
            this.txtIncidentID.Name = "txtIncidentID";
            this.txtIncidentID.Size = new System.Drawing.Size(100, 20);
            this.txtIncidentID.TabIndex = 1;
            // 
            // lblIncidentID
            // 
            this.lblIncidentID.AutoSize = true;
            this.lblIncidentID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIncidentID.Location = new System.Drawing.Point(7, 32);
            this.lblIncidentID.Name = "lblIncidentID";
            this.lblIncidentID.Size = new System.Drawing.Size(74, 13);
            this.lblIncidentID.TabIndex = 0;
            this.lblIncidentID.Text = "Incident ID:";
            // 
            // grpIncidentDisplay
            // 
            this.grpIncidentDisplay.Controls.Add(this.lstIncidents);
            this.grpIncidentDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpIncidentDisplay.Location = new System.Drawing.Point(23, 381);
            this.grpIncidentDisplay.Name = "grpIncidentDisplay";
            this.grpIncidentDisplay.Size = new System.Drawing.Size(907, 150);
            this.grpIncidentDisplay.TabIndex = 3;
            this.grpIncidentDisplay.TabStop = false;
            this.grpIncidentDisplay.Text = "Registered Emergency Incidents";
            // 
            // lstIncidents
            // 
            this.lstIncidents.Font = new System.Drawing.Font("MS Reference Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstIncidents.FormattingEnabled = true;
            this.lstIncidents.ItemHeight = 15;
            this.lstIncidents.Location = new System.Drawing.Point(10, 28);
            this.lstIncidents.Name = "lstIncidents";
            this.lstIncidents.Size = new System.Drawing.Size(890, 94);
            this.lstIncidents.TabIndex = 0;
            // 
            // grpUpdateUnits
            // 
            this.grpUpdateUnits.Controls.Add(this.btnUpdateUnits);
            this.grpUpdateUnits.Controls.Add(this.btnSearchIncident);
            this.grpUpdateUnits.Controls.Add(this.nudNewUnits);
            this.grpUpdateUnits.Controls.Add(this.lblNewUnits);
            this.grpUpdateUnits.Controls.Add(this.txtSearchID);
            this.grpUpdateUnits.Controls.Add(this.lblSearchID);
            this.grpUpdateUnits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpUpdateUnits.Location = new System.Drawing.Point(448, 96);
            this.grpUpdateUnits.Name = "grpUpdateUnits";
            this.grpUpdateUnits.Size = new System.Drawing.Size(330, 153);
            this.grpUpdateUnits.TabIndex = 4;
            this.grpUpdateUnits.TabStop = false;
            this.grpUpdateUnits.Text = "Search and Update Emergency Units";
            // 
            // btnUpdateUnits
            // 
            this.btnUpdateUnits.ForeColor = System.Drawing.Color.Crimson;
            this.btnUpdateUnits.Location = new System.Drawing.Point(153, 121);
            this.btnUpdateUnits.Name = "btnUpdateUnits";
            this.btnUpdateUnits.Size = new System.Drawing.Size(120, 23);
            this.btnUpdateUnits.TabIndex = 5;
            this.btnUpdateUnits.Text = "Update Units";
            this.btnUpdateUnits.UseVisualStyleBackColor = true;
            this.btnUpdateUnits.Click += new System.EventHandler(this.btnUpdateUnits_Click);
            // 
            // btnSearchIncident
            // 
            this.btnSearchIncident.ForeColor = System.Drawing.Color.Crimson;
            this.btnSearchIncident.Location = new System.Drawing.Point(10, 121);
            this.btnSearchIncident.Name = "btnSearchIncident";
            this.btnSearchIncident.Size = new System.Drawing.Size(120, 23);
            this.btnSearchIncident.TabIndex = 4;
            this.btnSearchIncident.Text = "Search Incident";
            this.btnSearchIncident.UseVisualStyleBackColor = true;
            this.btnSearchIncident.Click += new System.EventHandler(this.btnSearchIncident_Click);
            // 
            // nudNewUnits
            // 
            this.nudNewUnits.Location = new System.Drawing.Point(153, 75);
            this.nudNewUnits.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudNewUnits.Name = "nudNewUnits";
            this.nudNewUnits.Size = new System.Drawing.Size(120, 20);
            this.nudNewUnits.TabIndex = 3;
            // 
            // lblNewUnits
            // 
            this.lblNewUnits.AutoSize = true;
            this.lblNewUnits.Location = new System.Drawing.Point(10, 75);
            this.lblNewUnits.Name = "lblNewUnits";
            this.lblNewUnits.Size = new System.Drawing.Size(120, 13);
            this.lblNewUnits.TabIndex = 2;
            this.lblNewUnits.Text = "New Assigned Units";
            // 
            // txtSearchID
            // 
            this.txtSearchID.Location = new System.Drawing.Point(153, 36);
            this.txtSearchID.Name = "txtSearchID";
            this.txtSearchID.Size = new System.Drawing.Size(100, 20);
            this.txtSearchID.TabIndex = 1;
            // 
            // lblSearchID
            // 
            this.lblSearchID.AutoSize = true;
            this.lblSearchID.Location = new System.Drawing.Point(7, 36);
            this.lblSearchID.Name = "lblSearchID";
            this.lblSearchID.Size = new System.Drawing.Size(114, 13);
            this.lblSearchID.TabIndex = 0;
            this.lblSearchID.Text = "Search Incident ID";
            // 
            // btnOpenReport
            // 
            this.btnOpenReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenReport.ForeColor = System.Drawing.Color.Crimson;
            this.btnOpenReport.Location = new System.Drawing.Point(877, 13);
            this.btnOpenReport.Name = "btnOpenReport";
            this.btnOpenReport.Size = new System.Drawing.Size(100, 23);
            this.btnOpenReport.TabIndex = 5;
            this.btnOpenReport.Text = "View Report";
            this.btnOpenReport.UseVisualStyleBackColor = true;
            this.btnOpenReport.Click += new System.EventHandler(this.button1_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1032, 525);
            this.Controls.Add(this.btnOpenReport);
            this.Controls.Add(this.grpUpdateUnits);
            this.Controls.Add(this.grpIncidentDisplay);
            this.Controls.Add(this.grpIncidentDetails);
            this.Controls.Add(this.lblOperator);
            this.Controls.Add(this.lblHeading);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.grpIncidentDetails.ResumeLayout(false);
            this.grpIncidentDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAssignedUnits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudResponseTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSeverity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPeopleAffected)).EndInit();
            this.grpIncidentDisplay.ResumeLayout(false);
            this.grpUpdateUnits.ResumeLayout(false);
            this.grpUpdateUnits.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNewUnits)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.GroupBox grpIncidentDetails;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.TextBox txtIncidentID;
        private System.Windows.Forms.Label lblIncidentID;
        private System.Windows.Forms.Label lblEmergencyType;
        private System.Windows.Forms.ComboBox cmbEmergencyType;
        private System.Windows.Forms.NumericUpDown nudPeopleAffected;
        private System.Windows.Forms.Label lblPeopleAffected;
        private System.Windows.Forms.Label lblSeverity;
        private System.Windows.Forms.Label lblResponseTime;
        private System.Windows.Forms.NumericUpDown nudSeverity;
        private System.Windows.Forms.Label lblAssignedUnits;
        private System.Windows.Forms.NumericUpDown nudResponseTime;
        private System.Windows.Forms.NumericUpDown nudAssignedUnits;
        private System.Windows.Forms.Button btnRegisterIncident;
        private System.Windows.Forms.GroupBox grpIncidentDisplay;
        private System.Windows.Forms.ListBox lstIncidents;
        private System.Windows.Forms.GroupBox grpUpdateUnits;
        private System.Windows.Forms.Label lblSearchID;
        private System.Windows.Forms.Button btnUpdateUnits;
        private System.Windows.Forms.Button btnSearchIncident;
        private System.Windows.Forms.NumericUpDown nudNewUnits;
        private System.Windows.Forms.Label lblNewUnits;
        private System.Windows.Forms.TextBox txtSearchID;
        private System.Windows.Forms.Button btnOpenReport;
    }
}