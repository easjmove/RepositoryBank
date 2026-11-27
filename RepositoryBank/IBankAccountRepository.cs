namespace RepositoryBank
{
    public interface IBankAccountRepository
    {
        void Add(double balance);
        List<BankAccount> GetAll();
        BankAccount GetById(int id);
        List<BankAccount> GetMinBalance(double minBalance, double maxBalance);
    }
}