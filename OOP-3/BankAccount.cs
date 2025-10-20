using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class BankAccount
    {
        private string owner;
        private double balance;

        public string Owner
        {
            get { return owner; }
            set { owner = value; }
        }
        public double Balance
        {
            get { return balance; }
            set
            {
                if (value > 0)
                    balance = value;
                else
                    Console.WriteLine("Ошибка.");
            }
        }
        public BankAccount(string owner, double balance)
        {
            this.owner = owner;
            this.balance = balance >= 0 ? balance : 0;
        }
        public void Deposit()
        {
            balance = balance + 500;
            Console.WriteLine($"{owner}, баланс {balance}");

        }
        public void Withdraw()
        {
            balance = balance - 500;
            Console.WriteLine($"{owner}, баланс {balance}");
        }
    }

}
