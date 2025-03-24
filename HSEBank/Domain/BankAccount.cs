namespace HSEBank.Domain;

public class BankAccount
{
    public string Id { get; set; }
    public string Name { get; set; } // Имя владельца счета
    public double Balance { get; set; }
        
    public BankAccount(string id, string name, double balance = 0.0)
    {
        Id = id;
        Name = name;
        Balance = balance;
    }
        
    public override string ToString()
    {
        return $"[BankAccount] Id: {Id}, Owner: {Name}, Balance: {Balance}";
    }
}