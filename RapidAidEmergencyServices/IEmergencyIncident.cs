using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RapidAidEmergencyServices
{
    public interface IEmergencyIncident
    {
        string IncidentID { get; set; }
        string Location { get; set; }
        string EmergencyType { get; }
        int PeopleAffected { get; set; }
        int Severity { get; set; }
        double ResponseTime { get; set; }
        int AssignedUnits { get; set; }

        double PriorityScore { get; }
        string ResponseLevel { get; }
        int RequiredUnits { get; }
        string ResourceStatus { get; }
        int AdditionalUnitsRequired { get; }

        void CalculatePriorityScore();
        void DetermineResponseLevel();
        void CheckResources();
    }
}
