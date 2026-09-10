using System;

namespace UnsafeCodeExample
{
    public class CreditAccount : AccountNumber
    {
        public decimal CreditLimit { get; set; }

        // Constructor
        public CreditAccount(string accountNumber, decimal initialBalance, decimal creditLimit)
            : base(accountNumber, initialBalance)
        {
            CreditLimit = creditLimit;
        }

        // Withdraw method with credit limit logic
        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return;
            }

            if (Balance - amount >= -CreditLimit) // Allow going negative up to the limit
            {
                base.Withdraw(amount);
                Console.WriteLine($"Account {AccountNumbers}: Withdrawal of {amount:C} successful. New balance: {Balance:C}");
            }
            else
            {
                Console.WriteLine($"Account {AccountNumbers}: Withdrawal denied. Credit limit of {CreditLimit:C} exceeded.");
            }
        }

        // Optional: Display account details
        public void DisplayAccountInfo()
        {
            Console.WriteLine($"Account Number: {AccountNumbers}");
            Console.WriteLine($"Balance: {Balance:C}");
            Console.WriteLine($"Credit Limit: {CreditLimit:C}");
        }
    }
}
