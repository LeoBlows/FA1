using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipleSystem
{
    public class UtilitiesManager
    {
        public List<ServiceRequest> Requests = new List<ServiceRequest>();

        public void AddRequest(ServiceRequest request)
        {
            request.CalculateUrgency();
            Requests.Add(request);
        }

        public void DisplayQueue()
        {
            Console.WriteLine("\n--- Pending Requests ---");
            foreach (var req in Requests)
            {
                Console.WriteLine($"{req.RequestType} - Urgency: {req.UrgencyScore}");
            }
        }

        public void ProcessRequests()
        {
            Console.WriteLine("\n--- Processing Requestings ---");
            foreach (var req in Requests.OrderByDescending(r => r.UrgencyScore))
            {
                req.Display();
            }
        }

        public void ShowSummary()
        {
            var highest = Requests.OrderByDescending(r => r.UrgencyScore).First();

            Console.WriteLine("\n--- Summary ---");
            Console.WriteLine($"Total Requessts: {Requests.Count}");
            Console.WriteLine($"Highest Urgency Request: {highest.RequestType} (Score: {highest.UrgencyScore}");
        }
    }
}
