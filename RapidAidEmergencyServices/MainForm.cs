using System;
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
    public partial class MainForm : Form
    {
        private IncidentManager incidentManager;
        private string operatorName;
        private IEmergencyIncident selectedIncident;
        public MainForm(string name)
        {
            InitializeComponent();
            operatorName = name;
            incidentManager = new IncidentManager();

            lblOperator.Text = "Operator: " + operatorName;

            cmbEmergencyType.Items.Add("Medical");
            cmbEmergencyType.Items.Add("Fire");
            cmbEmergencyType.SelectedIndex = 0;
        }

        private void grpIncidentDetails_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSearchIncident_Click(object sender, EventArgs e)
        {
           // Get the incident ID entered by the operator
            string searchID = txtSearchID.Text.Trim();

            // Validate the search field
            if (searchID == "")
            {
                MessageBox.Show("Please enter an Incident ID.","Missing Information",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // Reset the selected incident
            selectedIncident = null;

            // Search for the incident
            foreach (IEmergencyIncident incident in incidentManager.GetIncidents())
            {
                if (incident.IncidentID.Equals(searchID,StringComparison.OrdinalIgnoreCase))
                {
                    selectedIncident = incident;
                    break;
                }
            }

            // Check whether the incident was found
            if (selectedIncident != null)
            {
                MessageBox.Show(
                    "Incident Found!\n\n" +
                    "Incident ID: " + selectedIncident.IncidentID + "\n" +
                    "Emergency Type: " + selectedIncident.EmergencyType + "\n" +
                    "Location: " + selectedIncident.Location + "\n" +
                    "Priority Score: " + selectedIncident.PriorityScore.ToString("F2") + "\n" +
                    "Response Level: " + selectedIncident.ResponseLevel + "\n" +
                    "Assigned Units: " + selectedIncident.AssignedUnits + "\n" +
                    "Resource Status: " + selectedIncident.ResourceStatus,"Search Results",
                    MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Incident not found. Please check the Incident ID.","Search Results",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
          
        }
        private void btnUpdateUnits_Click(object sender, EventArgs e)
        {
            // Check whether an incident has been searched
            if (selectedIncident == null ||!selectedIncident.IncidentID.Equals(
                    txtSearchID.Text.Trim(),StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Please search for an incident first.","Search Required",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // Get the new number of assigned units
            int newUnits = (int)nudNewUnits.Value;

            // Update the assigned units
            incidentManager.UpdateAssignedUnits(selectedIncident.IncidentID,newUnits);

            // Update the incident display
            lstIncidents.Items.Clear();

            foreach (IEmergencyIncident incident in incidentManager.GetIncidents())
            {
                lstIncidents.Items.Add(
                    "ID: " + incident.IncidentID +
                    " | Type: " + incident.EmergencyType +
                    " | Location: " + incident.Location +
                    " | Priority: " + incident.PriorityScore.ToString("F2") +
                    " | Response: " + incident.ResponseLevel +
                    " | Resources: " + incident.ResourceStatus +
                    " | Additional Units: " + incident.AdditionalUnitsRequired);
            }

            // Message for confirmation
            MessageBox.Show(
                "Emergency units updated successfully!\n\n" +
                "Assigned Units: " + selectedIncident.AssignedUnits + "\n" +
                "Resource Status: " + selectedIncident.ResourceStatus + "\n" +
                "Additional Units Required: " + selectedIncident.AdditionalUnitsRequired,"Update Successful",
                MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void btnRegisterIncident_Click(object sender, EventArgs e)
        {
            // Get information entered by the operator
            string id = txtIncidentID.Text.Trim();
            string location = txtLocation.Text.Trim();
            string emergencyType = cmbEmergencyType.Text;

            // Validate required fields
            if (id == "" || location == "")
            {
                MessageBox.Show("Please enter the Incident ID and Location.","Missing Information",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            // Validate Incident ID format
            if (!id.StartsWith("INC", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Incident ID must start with INC.","Invalid Incident ID",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // Check that after INC, comes numbers(digits)
            string idNumbers = id.Substring(3);

            if (idNumbers == "")
            {
                MessageBox.Show("Please enter numbers after INC.","Invalid Incident ID",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            for (int i = 0; i < idNumbers.Length; i++)
            {
                if (!char.IsDigit(idNumbers[i]))
                {
                    MessageBox.Show("Incident ID must contain numbers after INC.","Invalid Incident ID",
                        MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
            }

            // Check for duplicate incident IDs
            foreach (IEmergencyIncident existingIncident in incidentManager.GetIncidents())
            {
                if (existingIncident.IncidentID.Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This Incident ID already exists.","Duplicate Incident",
                        MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    return;
                }
            }

            // Get numerical values
            int peopleAffected = (int)nudPeopleAffected.Value;
            int severity = (int)nudSeverity.Value;
            double responseTime = (double)nudResponseTime.Value;
            int assignedUnits = (int)nudAssignedUnits.Value;

            // Create the incident
            IEmergencyIncident incident;

            if (emergencyType == "Medical")
            {
                incident = new MedicalIncident(id, location, peopleAffected, severity, responseTime, assignedUnits);
                
            }
            else if (emergencyType == "Fire")
            {
                incident = new FireIncident(id, location, peopleAffected, severity, responseTime, assignedUnits);
               
            }
            else
            {
                MessageBox.Show("Please select an emergency type.");
                return;
            }

            incidentManager.AddIncident(incident);

            // Display the registered incident
            lstIncidents.Items.Add(
                "ID: " + incident.IncidentID +
                " | Type: " + incident.EmergencyType +
                " | Location: " + incident.Location +
                " | Priority: " + incident.PriorityScore.ToString("F2") +
                " | Response: " + incident.ResponseLevel +
                " | Resources: " + incident.ResourceStatus +
                " | Additional Units: " + incident.AdditionalUnitsRequired );

            // Confirmation
            MessageBox.Show("Incident registered successfully!","Success",
                MessageBoxButtons.OK,MessageBoxIcon.Information);

            // Clear input fields
            txtIncidentID.Clear();
            txtLocation.Clear();

            nudPeopleAffected.Value = 1;
            nudSeverity.Value = 1;
            nudResponseTime.Value = 0;
            nudAssignedUnits.Value = 0;

            cmbEmergencyType.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm(incidentManager);
            reportForm.ShowDialog();
        }
    }
}
