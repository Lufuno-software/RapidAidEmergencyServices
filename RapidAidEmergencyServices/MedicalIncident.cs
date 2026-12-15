using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RapidAidEmergencyServices
{
    public class MedicalIncident : IEmergencyIncident
    {
        // These are private fields
        private string incidentID;
        private string location;
        private int peopleAffected;
        private int severity;
        private double responseTime;
        private int assignedUnits;
        private double priorityScore;

        // These are public properties
        public string IncidentID
        {
            get { return incidentID; }
            set { incidentID = value; }
        }

        public string Location
        {
            get { return location; }
            set { location = value; }
        }

        public string EmergencyType
        {
            get { return "Medical"; }
        }

        public int PeopleAffected
        {
            get { return peopleAffected; }
            set { peopleAffected = value; }
        }

        public int Severity
        {
            get { return severity; }
            set { severity = value; }
        }

        public double ResponseTime
        {
            get { return responseTime; }
            set { responseTime = value; }
        }

        public int AssignedUnits
        {
            get { return assignedUnits; }
            set { assignedUnits = value; }
        }

        public double PriorityScore
        {
            get { return priorityScore; }
        }

        public string ResponseLevel { get; private set; }

        public int RequiredUnits
        {
            get { return 2; }
        }

        public string ResourceStatus { get; private set; }

        public int AdditionalUnitsRequired { get; private set; }

        // Constructor
        public MedicalIncident(string id, string incidentLocation, int affected, int incidentSeverity, double time, int units)
        {
            incidentID = id;
            location = incidentLocation;
            peopleAffected = affected;
            severity = incidentSeverity;
            responseTime = time;
            assignedUnits = units;

            CalculatePriorityScore();
            DetermineResponseLevel();
            CheckResources();
        }

        // Calculate priority score
        public void CalculatePriorityScore()
        {
            priorityScore = (Severity * 20) + (PeopleAffected * 2) - (ResponseTime / 5);

            if (priorityScore < 0)
            {
                priorityScore = 0;
            }
        }

        // Determine response level
        public void DetermineResponseLevel()
        {
            if (PriorityScore < 40)
            {
                ResponseLevel = "Routine";
            }
            else if (PriorityScore < 70)
            {
                ResponseLevel = "Urgent";
            }
            else
            {
                ResponseLevel = "Critical";
            }
        }

        // Check available resources
        public void CheckResources()
        {
            if (AssignedUnits >= RequiredUnits)
            {
                ResourceStatus = "Sufficient Resources";
                AdditionalUnitsRequired = 0;
            }
            else
            {
                ResourceStatus = "Insufficient Resources";

                AdditionalUnitsRequired = RequiredUnits - AssignedUnits;
            }
        }
    }
}
