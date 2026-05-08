using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProject
{
    internal class Account
    {
        protected int accountNumber;
        protected double balance;

        // בנאי
        public Account(int accountNumber, double balance)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
        }

        // פונקציית משיכה
        public virtual void Withdraw(double amount)
        {
            if (balance - amount >= 0)
            {
                balance -= amount;
                Console.WriteLine("Withdraw successful. New balance: " + balance);
            }
            else
            {
                Console.WriteLine("Not enough money");
            }
        }
    }
}
