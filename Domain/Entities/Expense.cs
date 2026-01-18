namespace ExpenseTracker.Domain.Entities;

public class Expense
{
    public Guid Id { get; private set; }
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }
    public string Category { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected Expense() { }

    public Expense(string description, decimal amount, DateTime date, string category)
    {
        Id = Guid.NewGuid();
        Description = description;
        Amount = amount;
        Date = date;
        Category = category;
        CreatedAt = DateTime.UtcNow;
        
        Validate();
    }

    public void Update(string description, decimal amount, DateTime date, string category)
    {
        Description = description;
        Amount = amount;
        Date = date;
        Category = category;
        
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Description))
            throw new ArgumentException("Descrição é obrigatória");
        
        if (Amount <= 0)
            throw new ArgumentException("Valor deve ser maior que zero");
        
        if (string.IsNullOrWhiteSpace(Category))
            throw new ArgumentException("Categoria é obrigatória");
    }
}