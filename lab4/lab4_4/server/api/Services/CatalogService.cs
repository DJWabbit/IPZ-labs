using lab4_4.Server.api.Models;
using lab4_4.Server.api.Protocol;
using Microsoft.EntityFrameworkCore;

namespace lab4_4.Server.api.Services;

/// <summary>Каталог ліків: категорії, пошук за назвою і категорією, додавання категорій та ліків.</summary>
public class CatalogService
{
    private readonly AppDbContext _db;

    public CatalogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<object> CategoriesAsync(CancellationToken ct)
    {
        var list = await _db.Categories.OrderBy(c => c.Name).Select(c => new { id = c.Id, name = c.Name }).ToListAsync(ct);
        return new { categories = list };
    }

    /// <summary>Пошук: частина назви (без урахування регістру) + категорія (0 = усі). Пошук у пам'яті – SQLite LIKE не розрізняє регістр кирилиці.</summary>
    public async Task<object> MedicinesAsync(int userId, string query, int categoryId, CancellationToken ct)
    {
        if (categoryId < 0) throw new AppException("INVALID_FIELD", "Некоректна категорія.");
        if (categoryId > 0 && !await _db.Categories.AnyAsync(c => c.Id == categoryId, ct))
            throw new AppException("NOT_FOUND", "Категорію не знайдено.");

        var all = await _db.Medicines.Include(m => m.Category).OrderBy(m => m.Name).ToListAsync(ct);
        var found = all.Where(m => (categoryId == 0 || m.CategoryId == categoryId)
                                   && (query.Length == 0 || m.Name.Contains(query, StringComparison.InvariantCultureIgnoreCase))).ToList();

        var ratings = await _db.Ratings.GroupBy(r => r.MedicineId)
            .Select(g => new { MedicineId = g.Key, Average = g.Average(x => x.Score), Votes = g.Count() }).ToListAsync(ct);
        var inCart = await _db.CartItems.Where(c => c.UserId == userId).Select(c => c.MedicineId).ToListAsync(ct);

        var medicines = found.Select(m =>
        {
            var r = ratings.FirstOrDefault(x => x.MedicineId == m.Id);
            return new
            {
                id = m.Id, name = m.Name, category = m.Category.Name, manufacturer = m.Manufacturer, price = m.Price,
                rating = r == null ? 0 : Math.Round(r.Average, 1), votes = r?.Votes ?? 0, inCart = inCart.Contains(m.Id)
            };
        }).ToList();
        return new { total = medicines.Count, medicines };
    }

    public async Task<int> AddCategoryAsync(string name, CancellationToken ct)
    {
        if (name.Length < 2) throw new AppException("VALIDATION", "Назва категорії має містити щонайменше 2 символи.");
        var all = await _db.Categories.ToListAsync(ct);
        if (all.Any(c => c.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)))
            throw new AppException("CONFLICT", "Категорія з такою назвою вже існує.");
        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(ct);
        return category.Id;
    }

    public async Task<int> AddMedicineAsync(string name, string categoryName, string manufacturer, double price, CancellationToken ct)
    {
        if (name.Length < 2) throw new AppException("VALIDATION", "Назва ліків має містити щонайменше 2 символи.");
        if (price <= 0 || price > 100000) throw new AppException("VALIDATION", "Ціна має бути більшою за 0 і не перевищувати 100000 грн.");
        var medicines = await _db.Medicines.ToListAsync(ct);
        if (medicines.Any(m => m.Name.Equals(name, StringComparison.InvariantCultureIgnoreCase)))
            throw new AppException("CONFLICT", "Ліки з такою назвою вже є в каталозі.");
        var categories = await _db.Categories.ToListAsync(ct);
        var category = categories.FirstOrDefault(c => c.Name.Equals(categoryName, StringComparison.InvariantCultureIgnoreCase))
                       ?? throw new AppException("NOT_FOUND", $"Категорії «{categoryName}» не існує. Спершу додайте її.");
        var medicine = new Medicine { Name = name, CategoryId = category.Id, Manufacturer = manufacturer, Price = Math.Round(price, 2) };
        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync(ct);
        return medicine.Id;
    }
}
