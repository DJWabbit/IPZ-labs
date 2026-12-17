namespace lab4_4.Server.api.Models;

/// <summary>Рядок чека: які ліки й за якою ціною куплено.</summary>
public class Purchase
{
    public int Id { get; set; }
    public int ReceiptId { get; set; }
    public int MedicineId { get; set; }
    public double Price { get; set; }

    public Receipt Receipt { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}
