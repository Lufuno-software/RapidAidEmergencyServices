namespace RapidAidEmergencyServices
{
    partial class ReportForm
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
            this.lblReportHeading = new System.Windows.Forms.Label();
            this.lblTotalIncidents = new System.Windows.Forms.Label();
            this.lblAveragePriority = new System.Windows.Forms.Label();
            this.lblHighestPriority = new System.Windows.Forms.Label();
            this.lblLowestPriority = new System.Windows.Forms.Label();
            this.lblRoutineCount = new System.Windows.Forms.Label();
            this.lblUrgentCount = new System.Windows.Forms.Label();
            this.lblCriticalCount = new System.Windows.Forms.Label();
            this.lblMedicalCount = new System.Windows.Forms.Label();
            this.lblFireCount = new System.Windows.Forms.Label();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblReportHeading
            // 
            this.lblReportHeading.AutoSize = true;
            this.lblReportHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportHeading.Location = new System.Drawing.Point(213, 9);
            this.lblReportHeading.Name = "lblReportHeading";
            this.lblReportHeading.Size = new System.Drawing.Size(308, 25);
            this.lblReportHeading.TabIndex = 0;
            this.lblReportHeading.Text = "RapidAid Emergency Report";
            // 
            // lblTotalIncidents
            // 
            this.lblTotalIncidents.AutoSize = true;
            this.lblTotalIncidents.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalIncidents.Location = new System.Drawing.Point(13, 44);
            this.lblTotalIncidents.Name = "lblTotalIncidents";
            this.lblTotalIncidents.Size = new System.Drawing.Size(96, 13);
            this.lblTotalIncidents.TabIndex = 1;
            this.lblTotalIncidents.Text = "Total Incidents:";
            // 
            // lblAveragePriority
            // 
            this.lblAveragePriority.AutoSize = true;
            this.lblAveragePriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAveragePriority.Location = new System.Drawing.Point(13, 73);
            this.lblAveragePriority.Name = "lblAveragePriority";
            this.lblAveragePriority.Size = new System.Drawing.Size(138, 13);
            this.lblAveragePriority.TabIndex = 2;
            this.lblAveragePriority.Text = "Average Priority Score:";
            // 
            // lblHighestPriority
            // 
            this.lblHighestPriority.AutoSize = true;
            this.lblHighestPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestPriority.Location = new System.Drawing.Point(16, 99);
            this.lblHighestPriority.Name = "lblHighestPriority";
            this.lblHighestPriority.Size = new System.Drawing.Size(134, 13);
            this.lblHighestPriority.TabIndex = 3;
            this.lblHighestPriority.Text = "Highest Priority Score:";
            // 
            // lblLowestPriority
            // 
            this.lblLowestPriority.AutoSize = true;
            this.lblLowestPriority.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowestPriority.Location = new System.Drawing.Point(16, 127);
            this.lblLowestPriority.Name = "lblLowestPriority";
            this.lblLowestPriority.Size = new System.Drawing.Size(131, 13);
            this.lblLowestPriority.TabIndex = 4;
            this.lblLowestPriority.Text = "Lowest Priority Score:";
            // 
            // lblRoutineCount
            // 
            this.lblRoutineCount.AutoSize = true;
            this.lblRoutineCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoutineCount.Location = new System.Drawing.Point(13, 155);
            this.lblRoutineCount.Name = "lblRoutineCount";
            this.lblRoutineCount.Size = new System.Drawing.Size(111, 13);
            this.lblRoutineCount.TabIndex = 5;
            this.lblRoutineCount.Text = "Routine Incidents:";
            // 
            // lblUrgentCount
            // 
            this.lblUrgentCount.AutoSize = true;
            this.lblUrgentCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUrgentCount.Location = new System.Drawing.Point(13, 184);
            this.lblUrgentCount.Name = "lblUrgentCount";
            this.lblUrgentCount.Size = new System.Drawing.Size(105, 13);
            this.lblUrgentCount.TabIndex = 6;
            this.lblUrgentCount.Text = "Urgent Incidents:";
            // 
            // lblCriticalCount
            // 
            this.lblCriticalCount.AutoSize = true;
            this.lblCriticalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCriticalCount.Location = new System.Drawing.Point(13, 214);
            this.lblCriticalCount.Name = "lblCriticalCount";
            this.lblCriticalCount.Size = new System.Drawing.Size(106, 13);
            this.lblCriticalCount.TabIndex = 7;
            this.lblCriticalCount.Text = "Critical Incidents:";
            // 
            // lblMedicalCount
            // 
            this.lblMedicalCount.AutoSize = true;
            this.lblMedicalCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMedicalCount.Location = new System.Drawing.Point(16, 240);
            this.lblMedicalCount.Name = "lblMedicalCount";
            this.lblMedicalCount.Size = new System.Drawing.Size(111, 13);
            this.lblMedicalCount.TabIndex = 8;
            this.lblMedicalCount.Text = "Medical Incidents:";
            // 
            // lblFireCount
            // 
            this.lblFireCount.AutoSize = true;
            this.lblFireCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFireCount.Location = new System.Drawing.Point(16, 268);
            this.lblFireCount.Name = "lblFireCount";
            this.lblFireCount.Size = new System.Drawing.Size(88, 13);
            this.lblFireCount.TabIndex = 9;
            this.lblFireCount.Text = "Fire Incidents:";
            // 
            // btnGenerateReport
            // 
            this.btnGenerateReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateReport.ForeColor = System.Drawing.Color.Crimson;
            this.btnGenerateReport.Location = new System.Drawing.Point(12, 302);
            this.btnGenerateReport.Name = "btnGenerateReport";
            this.btnGenerateReport.Size = new System.Drawing.Size(161, 23);
            this.btnGenerateReport.TabIndex = 10;
            this.btnGenerateReport.Text = "GENERATE REPORT";
            this.btnGenerateReport.UseVisualStyleBackColor = true;
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Crimson;
            this.btnClose.Location = new System.Drawing.Point(702, 302);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnGenerateReport);
            this.Controls.Add(this.lblFireCount);
            this.Controls.Add(this.lblMedicalCount);
            this.Controls.Add(this.lblCriticalCount);
            this.Controls.Add(this.lblUrgentCount);
            this.Controls.Add(this.lblRoutineCount);
            this.Controls.Add(this.lblLowestPriority);
            this.Controls.Add(this.lblHighestPriority);
            this.Controls.Add(this.lblAveragePriority);
            this.Controls.Add(this.lblTotalIncidents);
            this.Controls.Add(this.lblReportHeading);
            this.Name = "ReportForm";
            this.Text = "ReportForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReportHeading;
        private System.Windows.Forms.Label lblTotalIncidents;
        private System.Windows.Forms.Label lblAveragePriority;
        private System.Windows.Forms.Label lblHighestPriority;
        private System.Windows.Forms.Label lblLowestPriority;
        private System.Windows.Forms.Label lblRoutineCount;
        private System.Windows.Forms.Label lblUrgentCount;
        private System.Windows.Forms.Label lblCriticalCount;
        private System.Windows.Forms.Label lblMedicalCount;
        private System.Windows.Forms.Label lblFireCount;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.Button btnClose;
    }
}