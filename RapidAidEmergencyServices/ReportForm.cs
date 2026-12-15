using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RapidAidEmergencyServices
{
    public partial class ReportForm : Form
    {
        private IncidentManager incidentManager;
        public ReportForm(IncidentManager manager)
        {
            InitializeComponent();
            incidentManager = manager;
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            // Get all registered incidents
            ArrayList incidents = incidentManager.GetIncidents();

            // Check for every incidents that have been registered
            if (incidents.Count == 0)
            {
                MessageBox.Show("No incidents have been registered yet.","Report Information",
                MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            // Declare report variables
            int totalIncidents = incidents.Count;

            double totalPriority = 0;
            double highestPriority = 0;
            double lowestPriority = double.MaxValue;

            int routineCount = 0;
            int urgentCount = 0;
            int criticalCount = 0;

            int medicalCount = 0;
            int fireCount = 0;

            foreach (IEmergencyIncident incident in incidents)
            {
                // Calculate total priority
                totalPriority += incident.PriorityScore;

                // Find highest priority
                if (incident.PriorityScore > highestPriority)
                {
                    highestPriority = incident.PriorityScore;
                }

                // Find lowest priority
                if (incident.PriorityScore < lowestPriority)
                {
                    lowestPriority = incident.PriorityScore;
                }

                // Count response levels
                if (incident.ResponseLevel == "Routine")
                {
                    routineCount++;
                }
                else if (incident.ResponseLevel == "Urgent")
                {
                    urgentCount++;
                }
                else if (incident.ResponseLevel == "Critical")
                {
                    criticalCount++;
                }

                // Count emergency types
                if (incident.EmergencyType == "Medical")
                {
                    medicalCount++;
                }
                else if (incident.EmergencyType == "Fire")
                {
                    fireCount++;
                }

            }

            // Calculate average priority
            double averagePriority = totalPriority / totalIncidents;

            // Display report results
            lblTotalIncidents.Text = "Total Incidents: " + totalIncidents;

            lblAveragePriority.Text = "Average Priority Score: " + averagePriority.ToString("F2");

            lblHighestPriority.Text = "Highest Priority Score: " + highestPriority.ToString("F2");

            lblLowestPriority.Text = "Lowest Priority Score: " + lowestPriority.ToString("F2");

            lblRoutineCount.Text = "Routine Incidents: " + routineCount;

            lblUrgentCount.Text = "Urgent Incidents: " + urgentCount;

            lblCriticalCount.Text = "Critical Incidents: " + criticalCount;

            lblMedicalCount.Text = "Medical Incidents: " + medicalCount;

            lblFireCount.Text = "Fire Incidents: " + fireCount;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
