using System;
 namespace ATMSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== CTU ATM SYSTEM ====");
            Console.WriteLine();

            //Ask for user name
            Console.WriteLine(" Hi , WHat is your name?");
            string userName = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine("Welcome " + userName.ToUpper() + "!");

            //Get account balance with validation
            double accountBalance = GetAmount("Enter account balance: ");

            //Get withdrawal amount 
            double withdrawalAmount = GetAmount("Enter withdrawal amount: ");

            Console.WriteLine();

            //Check if withdrawal is valid
            if (withdrawalAmount > accountBalance)
            {
                Console.WriteLine("Insuuficient funds!");
                Console.WriteLine("Your balance is: " + accountBalance.ToString("N2"));
            }
            else
            {
                // Process withdrawal

                double updatedBalance = accountBalance - withdrawalAmount;
                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine("Updated balance: " + updatedBalance.ToString("N2"));
                Console.WriteLine("Transaction time: " + DateTime.Now.ToString("dd MMM YYYY HH:mm:ss"));
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();

        }

        // Method to get and validate a numeric amount
        static double GetAmount(string prompt)
        {
            double amount;
            while(true)

            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out amount))
                {
                    return amount;
                }
                else
                {
                    Console.WriteLine("Imvalid input. Please enter a numeric value.");
                }
            }
        }
        }
    }
