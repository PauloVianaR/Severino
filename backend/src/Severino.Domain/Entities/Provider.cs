namespace Severino.Domain.Entities;

public class Provider
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string? Description { get; set; }
    public decimal DefaultServiceRadiusKm { get; set; } = 10m;
}