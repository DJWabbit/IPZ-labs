namespace lab4_4.Server.api.Models;

/// <summary>Ліки в кошику користувача (кількість не потрібна: одні й ті самі ліки додаються один раз).</summary>
public class CartItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MedicineId { get; set; }
    public DateTime AddedAt { get; set; }

    public User User { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}
