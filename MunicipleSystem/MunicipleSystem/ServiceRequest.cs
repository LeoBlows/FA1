using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipleSystem
{
    public class ServiceRequest
    {
        public string RequestType { get; set; }
        public int Priority { get; set; }
        public int Severity { get; set; }
        public int EstimatedHours { get; set; }
        public Resident Resident { get; set; }
        public int UrgencyScore { get; set; }

        public void CalculateUrgency()
        {
            UrgencyScore = Priority * Severity;
        }
        public void Display()
        {
            Console.WriteLine($"\nRequest: {RequestType}");
            Console.WriteLine($"Priority:c{Priority}, Severity: {Severity}");
            Console.WriteLine($"Estimated Hours: {EstimatedHours}");
            Console.WriteLine($"UrgencyScore: {UrgencyScore}");
            Console.WriteLine($"Resident Info");
            Resident.Display();
        }
    }
}
