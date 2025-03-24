namespace HSEBank.Domain;

public class Operation
{
    public string Id { get; set; }
    public string Type { get; set; } // "income" или "expense"
    public string BankAccountId { get; set; }
    public double Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; }
    public string CategoryId { get; set; }
        
    public Operation(string id, string type, string bankAccountId, double amount, DateTime date, string categoryId, string description = "")
    {
        Id = id;
        Type = type;
        BankAccountId = bankAccountId;
        Amount = amount;
        Date = date;
        CategoryId = categoryId;
        Description = description;
    }
        
    public override string ToString()
    {
        return $"[Operation] Id: {Id}, Type: {Type}, AccountId: {BankAccountId}, Amount: {Amount}, Date: {Date.ToShortDateString()}, CategoryId: {CategoryId}, Description: {Description}";
    }
}