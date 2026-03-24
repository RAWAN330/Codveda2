namespace Codveda2
{
    using System;

    class BankAccount
    {
        public double Balance { get; set; }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
                throw new Exception("Insufficient balance!");

            Balance -= amount;
        }
    }

    class Program
    {
        static void Main()
        {
            BankAccount acc = new BankAccount();
            acc.Balance = 1000;

            try
            {
                Console.Write("Enter amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                acc.Withdraw(amount);
                Console.WriteLine("Success! New Balance: " + acc.Balance);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction finished.");
            }
        }
    }
}
