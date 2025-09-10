using System.ComponentModel.DataAnnotations;
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [EmailAddress] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Institution { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
public class Category {
    public Guid Id { get; set; } = Guid.NewGuid(); 
public Guid UserId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Expense"; 
}
public class Transaction {
    public Guid Id { get; set; } = Guid.NewGuid(); 
public Guid UserId { get; set; } 
public Guid AccountId { get; set; } 
public DateOnly Date { get; set; } 
public decimal Amount { get; set; } 
public string? Merchant { get; set; } 
public Guid? CategoryId { get; set; } 
public string? Notes { get; set; } 
}
