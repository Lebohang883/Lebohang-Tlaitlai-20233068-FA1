using EmafuleniMunicipality;
using System;
using System.Collections.Generic;

namespace SectionB_Q1_EmfuleniMunicipality
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

            UtilitiesManager manager = new UtilitiesManager();
            List<Resident> residents = new List<Resident>();
            List<ServiceRequest> serviceRequests = new List<ServiceRequest>();
            List<ServiceRequest> processedRequests = new List<ServiceRequest>();

            // ── CAPTURE RESIDENTS ──────────────────────────────────
            int residentCount = GetValidInt("How many residents do you want to register? ");

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine("\n--- Resident " + (i + 1) + " ---");

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string accountNumber = Console.ReadLine();

                double usage = GetValidDouble("Monthly Utility Usage (kWh or litres): ");

                residents.Add(new Resident(name, address, accountNumber, usage));
            }

            // ── CAPTURE SERVICE REQUESTS ───────────────────────────
            int requestCount = GetValidInt("\nHow many service requests do you want to log? ");

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine("\n   Service Request " + (i + 1));

                // Show resident list for selection
                Console.WriteLine("Select resident by number (1 to " +
                                residents.Count + "): ");
                for (int r = 0; r < residents.Count; r++)
                {
                    Console.WriteLine("  " + (r + 1) + ". " + residents[r].Name);
                }

                int residentIndex = GetValidInt("", 1, residents.Count) - 1;
                Resident selectedResident = residents[residentIndex];

                Console.Write("Request Type (e.g., Water Outage, Burst Pipe): ");
                string requestType = Console.ReadLine();

                int priority = GetValidInt("Priority Level (1-5): ", 1, 5);
                int severity = GetValidInt("Severity Level (1-10): ", 1, 10);
                int hours = GetValidInt("Estimated Resolution Hours: ");

                serviceRequests.Add(new ServiceRequest(requestType, priority,
                                                      severity, hours,
                                                      selectedResident));
            }

            // ── DISPLAY QUEUE AND PROCESS ──────────────────────────
            while (serviceRequests.Count > 0)
            {
                // Display pending queue with urgency scores
                Console.WriteLine("\n==== Pending Service Requests Queue ====");
                for (int i = 0; i < serviceRequests.Count; i++)
                {
                    int urgency = manager.CalculateUrgencyScore(serviceRequests[i]);
                    Console.WriteLine((i + 1) + ". [" +
                                    serviceRequests[i].AssignedResident.Name + "] " +
                                    serviceRequests[i].RequestType +
                                    " | Urgency Score: " + urgency);
                }

                Console.Write("\nSelect a request number to process (or 0 to stop): ");
                int choice = GetValidInt("", 0, serviceRequests.Count);

                if (choice == 0)
                {
                    break;
                }

                // Process selected request
                ServiceRequest selected = serviceRequests[choice - 1];

                // Generate report immediately after selection
                manager.GenerateServiceReport(selected);

                selected.IsProcessed = true;
                processedRequests.Add(selected);
                serviceRequests.RemoveAt(choice - 1);
            }

            // ── FINAL SUMMARY ──────────────────────────────────────
            if (processedRequests.Count > 0)
            {
                manager.GenerateFinalSummary(processedRequests);
            }

            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Helper: Get valid integer with optional range
        static int GetValidInt(string prompt, int min = 0, int max = int.MaxValue)
        {
            int value;
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.Write(prompt);

                string input = Console.ReadLine();

                if (int.TryParse(input, out value) && value >= min && value <= max)
                    return value;

                Console.WriteLine("Invalid input. Please enter a number between "
                                + min + " and " + max + ".");
            }
        }

        // Helper: Get valid double
        static double GetValidDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out value) && value >= 0)
                    return value;
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }
    }
}