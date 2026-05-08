using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankProject
{
    internal class VipAccount : Account
    {
        public VipAccount(int accountNumber, double balance)
            : base(accountNumber, balance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (balance - amount >= -5000)
            {
                balance -= amount;
                Console.WriteLine("VIP Withdraw successful. New balance: " + balance);
            }
            else
            {
                Console.WriteLine("Over limit!");
            }
        }
    }
}
