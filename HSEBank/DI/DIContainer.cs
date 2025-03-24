using HSEBank.Facades;
using HSEBank.Repositories;

namespace HSEBank.DI;

public class DIContainer
{
    public BankAccountRepository BankAccountRepo { get; private set; }
    public CategoryRepository CategoryRepo { get; private set; }
    public OperationRepository OperationRepo { get; private set; }
        
    public BankAccountFacade BankAccountFacade { get; private set; }
    public CategoryFacade CategoryFacade { get; private set; }
    public OperationFacade OperationFacade { get; private set; }
    public AnalyticsFacade AnalyticsFacade { get; private set; }
        
    public DIContainer()
    {
        BankAccountRepo = new BankAccountRepository();
        CategoryRepo = new CategoryRepository();
        OperationRepo = new OperationRepository();
            
        BankAccountFacade = new BankAccountFacade(BankAccountRepo);
        CategoryFacade = new CategoryFacade(CategoryRepo);
        OperationFacade = new OperationFacade(OperationRepo, BankAccountRepo, CategoryFacade);
        AnalyticsFacade = new AnalyticsFacade(OperationRepo, CategoryFacade);
    }
}