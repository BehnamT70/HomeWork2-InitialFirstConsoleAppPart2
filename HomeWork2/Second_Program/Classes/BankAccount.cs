using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Second_Program.Classes
{
    public class BankAccount
    {
        // فیلد خصوصی برای نگهداری موجودی
        private int balance;

        // متد واریز
        public void Deposit(double amount)
        {
            balance += (int)amount;
        }

        // متد برداشت
        public void Withdraw(double amount)
        {
            if (balance >= amount)
            {
                balance -= (int)amount;
            }
            else
            {
                Console.WriteLine("موجودی کافی نیست");
            }
        }

        // نمایش موجودی
        public void ShowBalance()
        {
            Console.WriteLine($"Balance: {balance}");
        }
    }
}
