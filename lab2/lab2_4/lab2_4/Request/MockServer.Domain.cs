using lab2_4.Entity;
using lab2_4.Infrastructure;

namespace lab2_4.Request;

/// <summary>Домен аптеки для лаби 2: каталог, кошик, чек, оцінки. Правила й тексти помилок – як у сервері (лаба 3).</summary>
public static partial class MockServer
{
    private class MockMedicine { public int Id; public string Name = ""; public int CategoryId; public string Manufacturer = ""; public double Price; }

    // Початкові дані беруться з MockData (генерується з БД сервера); окремого static-конструктора тут немає – він уже є в MockServer.cs
    private static readonly List<MockMedicine> Medicines_ = MockData.Medicines
        .Select(m => new MockMedicine { Id = m.Id, Name = m.Name, CategoryId = m.CategoryId, Manufacturer = m.Manufacturer, Price = m.Price }).ToList();
    private static readonly List<(int UserId, int MedicineId)> CartItems = MockData.CartItems.ToList();
    private static readonly List<(int UserId, int MedicineId, int Score)> Ratings = MockData.Ratings.ToList();
    private static int _receiptCount = MockData.ReceiptCount;
    private const int PointsPerMedicine = 2;

    // ---------- Каталог ----------
    public static CategoriesResult Categories()
    {
        RequireUser();
        return new CategoriesResult
        {
            Categories = MockData.Categories.OrderBy(c => c.Name).Select(c => new CategoryInfo { Id = c.Id, Name = c.Name }).ToList()
        };
    }

    public static MedicinesResult Medicines(string query, int categoryId)
    {
        var userId = RequireUser();
        if (categoryId < 0) throw new ApiException("INVALID_FIELD", "Некоректна категорія.");
        if (categoryId > 0 && MockData.Categories.All(c => c.Id != categoryId)) throw new ApiException("NOT_FOUND", "Категорію не знайдено.");
        var found = Medicines_
            .Where(m => (categoryId == 0 || m.CategoryId == categoryId) && (query.Length == 0 || m.Name.Contains(query, StringComparison.InvariantCultureIgnoreCase)))
            .OrderBy(m => m.Name)
            .Select(m =>
            {
                var scores = Ratings.Where(r => r.MedicineId == m.Id).Select(r => r.Score).ToList();
                return new MedicineInfo
                {
                    Id = m.Id, Name = m.Name, Category = MockData.Categories.First(c => c.Id == m.CategoryId).Name, Manufacturer = m.Manufacturer,
                    Price = m.Price, Rating = scores.Count == 0 ? 0 : Math.Round(scores.Average(), 1), Votes = scores.Count,
                    InCart = CartItems.Contains((userId, m.Id))
                };
            }).ToList();
        return new MedicinesResult { Total = found.Count, Medicines = found };
    }

    // ---------- Кошик ----------
    public static void AddToCart(int medicineId)
    {
        var userId = RequireUser();
        if (Medicines_.All(m => m.Id != medicineId)) throw new ApiException("NOT_FOUND", "Ліки не знайдено.");
        if (CartItems.Contains((userId, medicineId))) throw new ApiException("CONFLICT", "Ці ліки вже є у вашому кошику.");
        CartItems.Add((userId, medicineId));
    }

    public static void RemoveFromCart(int medicineId)
    {
        var userId = RequireUser();
        if (!CartItems.Remove((userId, medicineId))) throw new ApiException("NOT_FOUND", "Цих ліків немає у вашому кошику.");
    }

    public static CartInfo Cart()
    {
        var userId = RequireUser();
        var items = CartItems.Where(c => c.UserId == userId).Select(c => Medicines_.First(m => m.Id == c.MedicineId))
            .Select(m => new CartItemInfo
            {
                MedicineId = m.Id, Name = m.Name, Category = MockData.Categories.First(c => c.Id == m.CategoryId).Name, Price = m.Price
            }).ToList();
        return new CartInfo { Items = items, Total = Math.Round(items.Sum(i => i.Price), 2) };
    }

    // ---------- Чек ----------
    public static ReceiptInfo Checkout()
    {
        var userId = RequireUser();
        var cart = Cart();
        if (cart.Items.Count == 0) throw new ApiException("VALIDATION", "Кошик порожній. Додайте ліки, щоб отримати чек.");
        CartItems.RemoveAll(c => c.UserId == userId);
        var user = Users.First(u => u.Id == userId);
        var earned = cart.Items.Count * PointsPerMedicine;
        user.Points += earned;
        _receiptCount++;
        return new ReceiptInfo
        {
            ReceiptId = _receiptCount, CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), Total = cart.Total,
            PointsEarned = earned, Points = user.Points,
            Items = cart.Items.Select(i => new ReceiptLine { MedicineId = i.MedicineId, Name = i.Name, Price = i.Price }).ToList()
        };
    }

    // ---------- Оцінки ----------
    public static RatingInfo Rate(int medicineId, int score)
    {
        var userId = RequireUser();
        if (score < 1 || score > 5) throw new ApiException("VALIDATION", "Оцінка має бути від 1 до 5.");
        if (Medicines_.All(m => m.Id != medicineId)) throw new ApiException("NOT_FOUND", "Ліки не знайдено.");
        Ratings.RemoveAll(r => r.UserId == userId && r.MedicineId == medicineId);
        Ratings.Add((userId, medicineId, score));
        var scores = Ratings.Where(r => r.MedicineId == medicineId).Select(r => r.Score).ToList();
        return new RatingInfo { MedicineId = medicineId, Rating = Math.Round(scores.Average(), 1), Votes = scores.Count };
    }
}
