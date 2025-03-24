using HSEBank.Domain;
using HSEBank.Factories;
using HSEBank.Repositories;

namespace HSEBank.Facades;

public class BankAccountFacade
{
    private readonly IRepository<BankAccount> _repository;
        
    public BankAccountFacade(IRepository<BankAccount> repo)
    {
        _repository = repo;
    }
        
    public BankAccount CreateAccount(string ownerName, double initialBalance = 0.0)
    {
        var account = DomainFactory.CreateBankAccount(ownerName, initialBalance);
        _repository.Add(account);
        return account;
    }
        
    public void UpdateAccount(BankAccount account)
    {
        _repository.Update(account);
    }
        
    public void DeleteAccount(string accountId)
    {
        _repository.Delete(accountId);
    }
        
    public List<BankAccount> ListAccounts()
    {
        return _repository.ListAll();
    }
}