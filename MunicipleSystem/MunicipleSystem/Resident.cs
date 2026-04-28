using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipleSystem
{
    public class Resident
    {
        public string  Name { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public double MonthlyUsage { get; set; }

        public void Display()
        {
            Console.WriteLine($"Name: {Name} , Address: {Address}, Account: {AccountNumber}, Usage: {MonthlyUsage}");
        }
    }
}
