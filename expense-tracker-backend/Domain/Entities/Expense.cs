namespace Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string Note { get; set; } = "";
    public required decimal Amount { get; set; }
    public required DateOnly Date { get; set; }

    public required int CategoryId { get; set; }
    public Category? Category { get; set; }

    public required int UserId { get; set; }
    public User? User { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}