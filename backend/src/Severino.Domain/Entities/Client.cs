namespace Severino.Domain.Entities;

public class Client
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string? TaxId { get; set; }
}