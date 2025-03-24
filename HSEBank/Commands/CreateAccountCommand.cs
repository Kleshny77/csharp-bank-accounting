using HSEBank.Facades;

namespace HSEBank.Commands;

public class CreateAccountCommand : ICommand
{
    private readonly BankAccountFacade _facade;
    private readonly string _ownerName;
    private readonly double _initialBalance;
        
    public CreateAccountCommand(BankAccountFacade facade, string ownerName, double initialBalance)
    {
        this._facade = facade;
        this._ownerName = ownerName;
        this._initialBalance = initialBalance;
    }
        
    public object Execute()
    {
        var account = _facade.CreateAccount(_ownerName, _initialBalance);
        System.Console.WriteLine("Счет создан: " + account);
        return account;
    }
}