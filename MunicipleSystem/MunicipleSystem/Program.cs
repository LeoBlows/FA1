using MunicipleSystem;

class Program
{
    static void Main(string[] args)
    {
        UtilitiesManager manager = new UtilitiesManager();
        List<Resident> residents = new List<Resident>();

        Console.Write("Enter number of residents: ");
        int residentCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < residentCount; i++)
        {
            Console.WriteLine($"\nResident {i + 1}");

            Resident r = new Resident();

            Console.Write("Name: ");
            r.Name = Console.ReadLine();

            Console.Write("Address: ");
            r.Address = Console.ReadLine();

            Console.Write("Account Number: ");
            r.AccountNumber = Console.ReadLine();

            Console.Write("Monthly Usage: ");
            r.MonthlyUsage = double.Parse(Console.ReadLine());

            residents.Add(r);
        }

        Console.Write("\nEnter number of service requests: ");
        int requestCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < requestCount; i++)
        {
            Console.WriteLine($"\nRequest {i + 1}");

            ServiceRequest req = new ServiceRequest();

            Console.Write("Request Type: ");
            req.RequestType = Console.ReadLine();

            Console.Write("Priority (1-5): ");
            req.Priority = int.Parse(Console.ReadLine());

            Console.Write("Severity (1-10): ");
            req.Severity = int.Parse(Console.ReadLine());

            Console.Write("Estimated Hours: ");
            req.EstimatedHours = int.Parse(Console.ReadLine());

            Console.WriteLine("Select Resident (index):");
            for (int j = 0; j < residents.Count; j++)
            {
                Console.WriteLine($"{j}: {residents[j].Name}");
            }

            int choice = int.Parse(Console.ReadLine());
            req.Resident = residents[choice];

            manager.AddRequest(req);
        }
        manager.DisplayQueue();
        manager.ProcessRequests();
        manager.ShowSummary();

        Console.ReadLine();
    }
}