namespace lab4_4.Server.api.Models;

public class Receipt
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public double Total { get; set; }
    public int PointsEarned { get; set; }

    public User User { get; set; } = null!;
}
