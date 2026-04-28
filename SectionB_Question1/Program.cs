using System;
using System.Collections.Generic;
using System.Linq;

namespace EmfuleniMunicipalityApp
{
    // Stores resident information
    public class Resident
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUsage { get; set; }

        public Resident(string name, string address, string accountNumber, double monthlyUsage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUsage = monthlyUsage;
        }
    }

    // Stores service request information
    public class ServiceRequest
    {
        public Resident Resident { get; set; }
        public string RequestType { get; set; }
        public int PriorityLevel { get; set; }      // 1–5
        public int SeverityLevel { get; set; }      // 1–10
        public int EstimatedHours { get; set; }
        public double UrgencyScore { get; set; }

        public ServiceRequest(Resident resident, string requestType, int priority, int severity, int hours)
        {
            Resident = resident;
            RequestType = requestType;
            PriorityLevel = priority;
            SeverityLevel = severity;
            EstimatedHours = hours;
        }
    }

    // Processes requests and generates reports
    public class UtilitiesManager
    {
        public List<ServiceRequest> PendingRequests = new List<ServiceRequest>();
        public List<ServiceRequest> ResolvedRequests = new List<ServiceRequest>();

        public double CalculateUrgency(ServiceRequest req)
        {
            // Example urgency formula
            req.UrgencyScore = (req.PriorityLevel * 2) + (req.SeverityLevel * 3) - (req.EstimatedHours * 0.5);
            return req.UrgencyScore;
        }

        public void AddRequest(ServiceRequest req)
        {
            CalculateUrgency(req);
            PendingRequests.Add(req);
        }

        public void ProcessRequest(int index)
        {
            if (index < 0 || index >= PendingRequests.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            var req = PendingRequests[index];
            PendingRequests.RemoveAt(index);
            ResolvedRequests.Add(req);

            Console.WriteLine("\n=== SERVICE REQUEST PROCESSED ===");
            Console.WriteLine($"Resident: {req.Resident.Name}");
            Console.WriteLine($"Address: {req.Resident.Address}");
            Console.WriteLine($"Account: {req.Resident.AccountNumber}");
            Console.WriteLine($"Request Type: {req.RequestType}");
            Console.WriteLine($"Priority: {req.PriorityLevel}");
            Console.WriteLine($"Severity: {req.SeverityLevel}");
            Console.WriteLine($"Estimated Hours: {req.EstimatedHours}");
            Console.WriteLine($"Urgency Score: {req.UrgencyScore:F2}");
            Console.WriteLine("=================================\n");
        }

        public ServiceRequest GetHighestUrgency()
        {
            return ResolvedRequests.OrderByDescending(r => r.UrgencyScore).FirstOrDefault();
        }
    }

    // Main program
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== EMFULENI MUNICIPALITY SERVICE SYSTEM =====");

            List<Resident> residents = new List<Resident>();
            UtilitiesManager manager = new UtilitiesManager();

            // 1. Capture residents
            Console.Write("Enter number of residents: ");
            int residentCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < residentCount; i++)
            {
                Console.WriteLine($"\n--- Resident {i + 1} ---");
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Address: ");
                string address = Console.ReadLine();

                Console.Write("Account Number: ");
                string account = Console.ReadLine();

                Console.Write("Monthly Utility Usage: ");
                double usage = double.Parse(Console.ReadLine());

                residents.Add(new Resident(name, address, account, usage));
            }

            // 2. Capture service requests
            Console.Write("\nEnter number of service requests: ");
            int requestCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < requestCount; i++)
            {
                Console.WriteLine($"\n--- Service Request {i + 1} ---");

                Console.Write("Select resident index (1 to " + residentCount + "): ");
                int resIndex = int.Parse(Console.ReadLine()) - 1;

                Console.Write("Request Type: ");
                string type = Console.ReadLine();

                Console.Write("Priority Level (1–5): ");
                int priority = int.Parse(Console.ReadLine());

                Console.Write("Severity Level (1–10): ");
                int severity = int.Parse(Console.ReadLine());

                Console.Write("Estimated Resolution Hours: ");
                int hours = int.Parse(Console.ReadLine());

                var req = new ServiceRequest(residents[resIndex], type, priority, severity, hours);
                manager.AddRequest(req);
            }

            // 3. Display queue
            Console.WriteLine("\n===== PENDING REQUESTS =====");
            for (int i = 0; i < manager.PendingRequests.Count; i++)
            {
                var r = manager.PendingRequests[i];
                Console.WriteLine($"{i + 1}. {r.RequestType} | Urgency: {r.UrgencyScore:F2} | Resident: {r.Resident.Name}");
            }

            // 4. Process interactively
            while (manager.PendingRequests.Count > 0)
            {
                Console.Write("\nSelect request number to process: ");
                int index = int.Parse(Console.ReadLine()) - 1;
                manager.ProcessRequest(index);
            }

            // 5. Summary
            Console.WriteLine("\n===== SUMMARY OF RESOLVED REQUESTS =====");
            foreach (var r in manager.ResolvedRequests)
            {
                Console.WriteLine($"{r.RequestType} | Urgency: {r.UrgencyScore:F2} | Resident: {r.Resident.Name}");
            }

            var highest = manager.GetHighestUrgency();
            if (highest != null)
            {
                Console.WriteLine("\nHighest Urgency Request:");
                Console.WriteLine($"{highest.RequestType} | Score: {highest.UrgencyScore:F2} | Resident: {highest.Resident.Name}");
            }

            Console.WriteLine("\nProcessing complete. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
