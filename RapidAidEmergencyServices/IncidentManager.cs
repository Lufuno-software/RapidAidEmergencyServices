using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RapidAidEmergencyServices
{
    public class IncidentManager
    {
        private ArrayList incidents;

        public IncidentManager()
        {
            incidents = new ArrayList();
        }

        public void AddIncident(IEmergencyIncident incident)
        {
            incidents.Add(incident);
        }

        public ArrayList GetIncidents()
        {
            return incidents;
        }

        public int GetTotalIncidents()
        {
            return incidents.Count;
        }

        public void UpdateAssignedUnits(string incidentID, int newUnits)
        {
            foreach (IEmergencyIncident incident in incidents)
            {
                if (incident.IncidentID == incidentID)
                {
                    incident.AssignedUnits = newUnits;
                    incident.CheckResources();
                    break;
                }
            }
        }
    }
}
