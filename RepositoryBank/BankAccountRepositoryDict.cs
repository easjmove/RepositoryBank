using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryBank
{
    public class BankAccountRepositoryDict : IBankAccountRepository
    {
        private int nextId = 1;
        private Dictionary<int, BankAccount> accounts;

        public BankAccountRepositoryDict()
        {
            accounts = new();
        }

        public void Add(double balance)
        {
            BankAccount newAccount = new BankAccount(nextId++, balance);
            accounts.Add(newAccount.Id, newAccount);
        }

        public BankAccount GetById(int id)
        {
            return accounts[id];
        }

        public List<BankAccount> GetAll()
        {
            //List<BankAccount> result = new();
            //foreach (BankAccount ba in accounts.Values)
            //{
            //    result.Add(ba);
            //}
            //return result;
            return accounts.Values.ToList();
        }

        public List<BankAccount> GetMinBalance(double minBalance, double maxBalance)
        {
            return accounts.Values.Where(ba => ba.Balance >= minBalance && ba.Balance <= maxBalance).ToList();
        }
    }
}
