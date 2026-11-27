using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryBank
{
    public class BankAccountService
    {
        private IBankAccountRepository _repo;

        public BankAccountService(IBankAccountRepository repo)
        {
            _repo = repo;
        }

        public void CalculateInterest()
        {
            foreach (BankAccount ba in _repo.GetAll())
            {
                double balance = ba.Balance;
                double interest = balance * 0.05;
                ba.Deposit(interest);
            }
        }

        public BankAccount GetAccount(int id)
        {
            return _repo.GetById(id);
        }

        public List<BankAccount> GetAll()
        {
            return _repo.GetAll();
        }
    }
}
