using lab4_4.Server.api.Models;
using lab4_4.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_4.Server.api.Services;

/// <summary>Кошик користувача та оформлення покупки (чек + бали).</summary>
public class CartService
{
    public const int PointsPerMedicine = 2;

    private readonly AppDbContext _db;

    public CartService(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(int userId, int medicineId, CancellationToken ct)
    {
        if (!await _db.Medicines.AnyAsync(m => m.Id == medicineId, ct))
            throw new AppException("NOT_FOUND", "Ліки не знайдено.");
        if (await _db.CartItems.AnyAsync(c => c.UserId == userId && c.MedicineId == medicineId, ct))
            throw new AppException("CONFLICT", "Ці ліки вже є у вашому кошику.");
        _db.CartItems.Add(new CartItem { UserId = userId, MedicineId = medicineId, AddedAt = DateTime.Now });
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // подвійний клік: другий запит упирається в унікальний індекс
            throw new AppException("CONFLICT", "Ці ліки вже є у вашому кошику.");
        }
    }

    public async Task RemoveAsync(int userId, int medicineId, CancellationToken ct)
    {
        var deleted = await _db.CartItems.Where(c => c.UserId == userId && c.MedicineId == medicineId).ExecuteDeleteAsync(ct);
        if (deleted == 0) throw new AppException("NOT_FOUND", "Цих ліків немає у вашому кошику.");
    }

    public async Task<object> GetAsync(int userId, CancellationToken ct)
    {
        var items = await _db.CartItems.Where(c => c.UserId == userId).OrderBy(c => c.AddedAt).ThenBy(c => c.Id)
            .Select(c => new { medicineId = c.MedicineId, name = c.Medicine.Name, category = c.Medicine.Category.Name, price = c.Medicine.Price })
            .ToListAsync(ct);
        return new { items, total = Math.Round(items.Sum(i => i.price), 2) };
    }

    /// <summary>Чек: рядки покупок з кошика, сума, бали (2 за кожні ліки); кошик очищується. Усе в одній транзакції.</summary>
    public async Task<object> CheckoutAsync(int userId, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        var items = await _db.CartItems.Include(c => c.Medicine).Where(c => c.UserId == userId).OrderBy(c => c.AddedAt).ToListAsync(ct);
        if (items.Count == 0)
            throw new AppException("VALIDATION", "Кошик порожній. Додайте ліки, щоб отримати чек.");

        var ids = items.Select(c => c.Id).ToList();
        var deleted = await _db.CartItems.Where(c => ids.Contains(c.Id)).ExecuteDeleteAsync(ct);
        if (deleted != items.Count)
            throw new AppException("CONFLICT", "Кошик змінився під час оформлення. Перевірте його й спробуйте ще раз.");

        var user = await _db.Users.FirstAsync(u => u.Id == userId, ct);
        var earned = items.Count * PointsPerMedicine;
        user.Points += earned;
        var receipt = new Receipt
        {
            UserId = userId, CreatedAt = DateTime.Now, PointsEarned = earned,
            Total = Math.Round(items.Sum(c => c.Medicine.Price), 2)
        };
        foreach (var c in items) _db.Purchases.Add(new Purchase { Receipt = receipt, MedicineId = c.MedicineId, Price = c.Medicine.Price });
        _db.Receipts.Add(receipt);
        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new
        {
            receiptId = receipt.Id, createdAt = receipt.CreatedAt.ToString("yyyy-MM-dd HH:mm"), total = receipt.Total,
            pointsEarned = earned, points = user.Points,
            items = items.Select(c => new { medicineId = c.MedicineId, name = c.Medicine.Name, price = c.Medicine.Price }).ToList()
        };
    }
}
