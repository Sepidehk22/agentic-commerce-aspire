namespace AgenticCommerce.ApiService.Models;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string Currency { get; set; } = "EUR";

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;
}