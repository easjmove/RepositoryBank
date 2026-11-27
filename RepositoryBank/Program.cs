using RepositoryBank;

IBankAccountRepository repo = new BankAccountRepositoryList() ;
repo.Add(500);
repo.Add(600);
repo.Add(700);
BankAccountService bas = new BankAccountService(repo);

BankMenuUI ui = new BankMenuUI(bas);

ui.RunUI();