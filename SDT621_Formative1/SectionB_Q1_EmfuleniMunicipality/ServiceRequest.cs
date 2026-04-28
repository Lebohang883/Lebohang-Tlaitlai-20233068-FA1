using SectionB_Q1_EmfuleniMunicipality;
using System;

namespace EmafuleniMunicipality
{
    class  ServiceRequest
    {
        //Properties
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }
        public int SeverityLevel { get; set; }
        public int EstimatedResolutionHours { get; set; }
        public Resident AssignedResident { get; set; }
        public bool IsProcessed { get; set; }

        //Constructor
        public ServiceRequest(string requestType, int priorityLevel,
            int severityLevel, int estimatedResolutionHours,
            Resident assignedResident)
        {
            RequestType = requestType;
            PriorityLevel = priorityLevel;
            SeverityLevel = severityLevel;
            EstimatedResolutionHours = estimatedResolutionHours;
            AssignedResident = assignedResident;
            IsProcessed = false;
        }
    }
}