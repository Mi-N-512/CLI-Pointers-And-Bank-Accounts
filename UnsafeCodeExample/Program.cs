namespace UnsafeCodeExample
{
    internal class Program
    {
       unsafe static void Main(string[] args)
        {
            //Add the unsafe keyword above
            //click on the application then properties , go to build and tick the unsafe code
            char myvhar = 'R';
            char* ptr = &myvhar;

            Console.WriteLine($"Chracter value is {myvhar}");
            Console.WriteLine($"Address of the chracter is: {(int)ptr}");

            int value = 10;
            int* ptr2 = &value;
            Console.WriteLine($"Interger value is {value}");
            Console.WriteLine($"Address of the Integer is: {(int)ptr2}");

            *ptr2 = 200;
            Console.WriteLine($"New value is {value}");

            AccountNumber savingsAccount = new AccountNumber("2120203", 200);
            CreditAccount creditAccount = new CreditAccount("2120204", 40, 200);

            creditAccount.Withdraw(400);
            savingsAccount.CheckBalance();
            savingsAccount.Withdraw(23);
            savingsAccount.CheckBalance();
            creditAccount.CheckBalance();
            savingsAccount.Withdraw(1964350);
            savingsAccount.CheckBalance();
            savingsAccount.Withdraw(1);
        }
    }
}
