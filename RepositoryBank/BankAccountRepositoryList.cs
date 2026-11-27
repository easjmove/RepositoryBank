using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryBank
{
    public class BankAccountRepositoryList : IBankAccountRepository
    {
        private int nextId = 1;
        private List<BankAccount> accounts;

        public BankAccountRepositoryList()
        {
            accounts = new();
        }

        public void Add(double balance)
        {
            BankAccount newAccount = new BankAccount(nextId++, balance);
            accounts.Add(newAccount);
        }

        public BankAccount GetById(int id)
        {
            return accounts.FirstOrDefault(x => x.Id == id);
        }

        public List<BankAccount> GetAll()
        {
            //List<BankAccount> result = new();
            //foreach (BankAccount ba in accounts.Values)
            //{
            //    result.Add(ba);
            //}
            //return result;
            return accounts.ToList();
        }

        public List<BankAccount> GetMinBalance(double minBalance, double maxBalance)
        {
            return accounts.Where(ba => ba.Balance >= minBalance 
            && ba.Balance <= maxBalance).ToList();
        }
    }
}
