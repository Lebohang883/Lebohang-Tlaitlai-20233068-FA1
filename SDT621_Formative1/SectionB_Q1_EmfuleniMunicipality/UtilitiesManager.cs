using EmafuleniMunicipality;
using System;
using System.Collections.Generic;

namespace SectionB_Q1_EmfuleniMunicipality
{
    class UtilitiesManager
    {
        // Calculate urgency score based on priority and severity
        public int CalculateUrgencyScore(ServiceRequest request)
        {
            return request.PriorityLevel * request.SeverityLevel;
        }

        // Calculate adjusted resolution hours
        public int CalculateAdjustedResolution(ServiceRequest request)
        {
            return request.EstimatedResolutionHours + request.PriorityLevel;
        }

        // Calculate household impact score
        public double CalculateHouseholdImpact(ServiceRequest request)
        {
            return request.AssignedResident.MonthlyUtilityUsage *
                   request.PriorityLevel;
        }

        // Generate a service report for one request
        public void GenerateServiceReport(ServiceRequest request)
        {
            Console.WriteLine("\n==== Service Report ====");
            Console.WriteLine("Resident: " + request.AssignedResident.Name);
            Console.WriteLine("Service Type: " + request.RequestType);
            Console.WriteLine("Urgency Score: " + CalculateUrgencyScore(request));
            Console.WriteLine("Adjusted Resolution: " +
                            CalculateAdjustedResolution(request) + " hours");
            Console.WriteLine("Household Impact Score: " +
                            CalculateHouseholdImpact(request).ToString("N2"));
        }

        // Generate final summary of all processed requests
        public void GenerateFinalSummary(List<ServiceRequest> processedRequests)
        {
            Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");

            ServiceRequest highestUrgency = null;
            int highestScore = 0;

            foreach (var request in processedRequests)
            {
                int score = CalculateUrgencyScore(request);
                if (score > highestScore)
                {
                    highestScore = score;
                    highestUrgency = request;
                }
            }

            Console.WriteLine("Resolved Requests:");
            foreach (var request in processedRequests)
            {
                Console.WriteLine("- " + request.RequestType +
                                " | Resident: " + request.AssignedResident.Name +
                                " | Urgency: " + CalculateUrgencyScore(request));
            }

            if (highestUrgency != null)
            {
                Console.WriteLine("\n==== Highest priority issue:");
                Console.WriteLine("Resident: " + highestUrgency.AssignedResident.Name);
                Console.WriteLine("Service Type: " + highestUrgency.RequestType);
                Console.WriteLine("Urgency Score: " + highestScore);
                Console.WriteLine("Adjusted Resolution: " +
                                CalculateAdjustedResolution(highestUrgency) + " hours");
                Console.WriteLine("Household Impact Score: " +
                                CalculateHouseholdImpact(highestUrgency).ToString("N2"));
            }
        }
    }
}