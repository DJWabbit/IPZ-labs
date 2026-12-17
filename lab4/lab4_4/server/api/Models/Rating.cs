namespace lab4_4.Server.api.Models;

/// <summary>Оцінка ліків користувачем (1–5); одна оцінка на пару користувач + ліки.</summary>
public class Rating
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MedicineId { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}
