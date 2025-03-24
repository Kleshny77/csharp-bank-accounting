using HSEBank.Domain;

namespace HSEBank.Repositories;

public class OperationRepository : IRepository<Operation>
{
    private readonly Dictionary<string, Operation> _data = new Dictionary<string, Operation>();
        
    public void Add(Operation item)
    {
        _data[item.Id] = item;
    }
        
    public void Update(Operation item)
    {
        if (_data.ContainsKey(item.Id))
            _data[item.Id] = item;
    }
        
    public void Delete(string id)
    {
        if (_data.ContainsKey(id))
            _data.Remove(id);
    }
        
    public Operation Get(string id)
    {
        _data.TryGetValue(id, out Operation item);
        return item;
    }
        
    public List<Operation> ListAll()
    {
        return _data.Values.ToList();
    }
}