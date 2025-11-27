using System;

namespace Task_1
{
    class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accNum, double initialBalance)
        {
            accountNumber = accNum;
            Balance = initialBalance;
        }

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                    balance = value;
            }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
                Balance = Balance + amount;
        }

        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
                Balance = Balance - amount;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount acc = new BankAccount("ACC12345", 500);

            Console.WriteLine("Account Number : "+acc.AccountNumber);

            acc.Deposit(200);
            acc.Withdraw(100);

            Console.WriteLine("Remaining Balance : " +acc.Balance);

        }
    }
}
