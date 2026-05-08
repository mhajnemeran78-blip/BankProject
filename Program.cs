namespace BankProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Account regularAccount = new Account(111, 1000);
            VipAccount vipAccount = new VipAccount(222, 1000);

            regularAccount.Withdraw(1500);
            vipAccount.Withdraw(1500);

            Console.ReadLine();
        }
    }
}
