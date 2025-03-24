using HSEBank.Domain;
using HSEBank.Repositories;

namespace HSEBank.Facades;

public class AnalyticsFacade
{
    private readonly IRepository<Operation> _opRepository;
    private readonly CategoryFacade _categoryFacade;
        
    public AnalyticsFacade(IRepository<Operation> opRepo, CategoryFacade catFacade)
    {
        _opRepository = opRepo;
        _categoryFacade = catFacade;
    }
        
    public double CalculateIncomeExpenseDifference(DateTime startDate, DateTime endDate)
    {
        double difference = 0.0;
        foreach (var op in _opRepository.ListAll())
        {
            if (op.Date >= startDate && op.Date <= endDate)
            {
                if (op.Type == "income")
                    difference += op.Amount;
                else if (op.Type == "expense")
                    difference -= op.Amount;
            }
        }
        return difference;
    }
        
    public Dictionary<string, List<Operation>> GroupOperationsByCategory()
    {
        var groups = new Dictionary<string, List<Operation>>();
        foreach (var op in _opRepository.ListAll())
        {
            string catName = "Unknown";
            var cat = _categoryFacade.GetCategory(op.CategoryId);
            if (cat != null)
                catName = cat.Name;
            if (!groups.ContainsKey(catName))
                groups[catName] = new List<Operation>();
            groups[catName].Add(op);
        }
        return groups;
    }
}