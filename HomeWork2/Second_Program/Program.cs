using Second_Program.Classes;

namespace Second_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            account.Deposit(1000);
            account.ShowBalance();

            account.Withdraw(300);
            account.ShowBalance();

            account.Withdraw(800);
            account.ShowBalance();
        }
    }
}
