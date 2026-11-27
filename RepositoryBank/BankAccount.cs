using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryBank
{
    public class BankAccount
    {
        private double _balance;
        public int Id { get; private set; }
        public double Balance { get { return _balance; } }

        public BankAccount(int id, double balance)
        {
            Id = id;
            _balance = balance;
        }

        public void Deposit(double amount)
        {
            _balance += amount;
        }

        public override string ToString()
        {
            return $"Konto: {Id} - Balance: {_balance}";
        }
    }
}
