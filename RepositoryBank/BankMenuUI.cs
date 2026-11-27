using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryBank
{
    public class BankMenuUI
    {
        private BankAccountService _bankService;

        public BankMenuUI(BankAccountService bankService)
        {
            this._bankService = bankService;
        }

        public void RunUI()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Velkommen til super bank!");
                Console.WriteLine("Hvad vil du?");
                Console.WriteLine("Tast 1 for at tjekke en bankkonto");
                Console.WriteLine("Tast 2 for at udregne renter");
                Console.WriteLine("Tast 3 for at vise alle konti");

                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1: CheckAccount(); break;
                    case 2: CalculateInterest(); break;
                    case 3: ShowAll(); break;
                    default: Console.WriteLine("Dumt valg, prøv igen..."); break;
                }
            }
        }

        public void CheckAccount()
        {
            Console.WriteLine("Indtast konto ID:");
            int id = Convert.ToInt32(Console.ReadLine());
            BankAccount account = _bankService.GetAccount(id);
            Console.WriteLine($"Saldoen på kontoen er: {account.Balance}");
            Console.ReadKey();
        }

        public void CalculateInterest()
        {
            Console.WriteLine("Udregner renter:");
            _bankService.CalculateInterest();
            Console.WriteLine("Færdig med at udregne...");
            Console.ReadKey();
        }
        public void ShowAll()
        {
            List<BankAccount> allAccounts = _bankService.GetAll();
            foreach(BankAccount ba in allAccounts)
            {
                Console.WriteLine(ba);
            }
            Console.ReadKey();
        }
    }
}
