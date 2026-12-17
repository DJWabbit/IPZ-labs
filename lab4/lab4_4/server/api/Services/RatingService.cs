using lab4_4.Server.api.Models;
using lab4_4.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_4.Server.api.Services;

/// <summary>Оцінювання ліків (1–5). Повторна оцінка тим самим користувачем замінює попередню.</summary>
public class RatingService
{
    private readonly AppDbContext _db;

    public RatingService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<object> RateAsync(int userId, int medicineId, int score, CancellationToken ct)
    {
        if (score < 1 || score > 5) throw new AppException("VALIDATION", "Оцінка має бути від 1 до 5.");
        if (!await _db.Medicines.AnyAsync(m => m.Id == medicineId, ct))
            throw new AppException("NOT_FOUND", "Ліки не знайдено.");

        var rating = await _db.Ratings.FirstOrDefaultAsync(r => r.UserId == userId && r.MedicineId == medicineId, ct);
        if (rating == null)
            _db.Ratings.Add(new Rating { UserId = userId, MedicineId = medicineId, Score = score, CreatedAt = DateTime.Now });
        else
        {
            rating.Score = score;
            rating.CreatedAt = DateTime.Now;
        }

        await _db.SaveChangesAsync(ct);
        var scores = await _db.Ratings.Where(r => r.MedicineId == medicineId).Select(r => r.Score).ToListAsync(ct);
        return new { medicineId, rating = Math.Round(scores.Average(), 1), votes = scores.Count };
    }
}
