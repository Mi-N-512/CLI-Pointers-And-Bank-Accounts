using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnsafeCodeExample
{
    //Dervived class
    public class SavingsAccount : AccountNumber
    {
        //Constructor
        public SavingsAccount(string accountNumber, decimal initalBalance) : base(accountNumber, initalBalance)
        {

        }
        public override void Withdraw(decimal amount)
        {
            if (Balance >= amount)
            {
                base.Withdraw(amount);
                Console.WriteLine($"Savings account {AccountNumbers}, {amount:C} withdraw completed");
            }
            else
            {
                Console.WriteLine($"Broke alert!!!!!!!!!!!!! {AccountNumbers} , {amount:C}");
            }
        }
    }
}
