namespace HSEBank.Domain
{
    public class Category
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        
        public Category(string id, string name, string type)
        {
            Id = id;
            Name = name;
            Type = type.ToLower();
        }
        
        public override string ToString()
        {
            return $"[Category] Id: {Id}, Name: {Name}, Type: {Type}";
        }
    }
}