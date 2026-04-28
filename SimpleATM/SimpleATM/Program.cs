using System.Transactions;

class Program
{
    static void Main()
    {
        double balance = 1000;
        double withdrawAmount;

        Console.WriteLine("--- Simple ATM ---");
        Console.WriteLine($"Current Balance: R{balance}");

        Console.WriteLine($"Enter amount to withdraw from account: ");
        while (!double.TryParse(Console.ReadLine(), out withdrawAmount) || withdrawAmount <= 0)
        {
            Console.WriteLine("Invalid amount. Enter a Valid Number: ");
        }

        if (withdrawAmount > balance)
        {
            Console.WriteLine("Insufficient Funds");
        }
        else
        {
            DateTime transactionTime = DateTime.Now;

            Console.WriteLine("\n--- Transaction Successful ---");
            Console.WriteLine($"Withdrawn : R{withdrawAmount}");
            Console.WriteLine($"Remaining Balance: R{balance}");
            Console.WriteLine($"Time: {transactionTime}");
        }

        Console.ReadLine();
    }
}