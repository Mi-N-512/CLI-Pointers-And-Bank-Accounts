using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnsafeCodeExample
{
    public class AccountNumber
    {
        public string AccountNumbers { get; set; }
        public decimal Balance { get; set; }

        //Account class constructor
        public AccountNumber(string accountNumber, decimal initalBalance)
        {
            AccountNumbers = accountNumber;
            Balance = initalBalance;
        }

        //withdraw method
        public virtual void Withdraw(decimal amount)
        {
            Balance -= amount;
        }
        public void CheckBalance()
        {
            Console.WriteLine($"Account: {AccountNumbers} , Balance {Balance:C}");
        }

       
    }
}
