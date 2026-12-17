namespace lab4_4.Entity;

public class LoginInfo
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public string Token { get; set; } = "";
    public int Points { get; set; }
}

public class CategoryInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class CategoriesResult
{
    public List<CategoryInfo> Categories { get; set; } = new();
}

public class MedicineInfo
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public double Price { get; set; }
    public double Rating { get; set; }
    public int Votes { get; set; }
    public bool InCart { get; set; }

    public string PriceText => $"{Price:0.00} грн";
    public string RatingText => Votes == 0 ? "—" : $"{Rating:0.0} ({Votes})";
    public string InCartText => InCart ? "у кошику" : "";
}

public class MedicinesResult
{
    public int Total { get; set; }
    public List<MedicineInfo> Medicines { get; set; } = new();
}

public class CartItemInfo
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public double Price { get; set; }

    public string PriceText => $"{Price:0.00} грн";
}

public class CartInfo
{
    public List<CartItemInfo> Items { get; set; } = new();
    public double Total { get; set; }
}

public class ReceiptLine
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = "";
    public double Price { get; set; }

    public string PriceText => $"{Price:0.00} грн";
}

public class ReceiptInfo
{
    public int ReceiptId { get; set; }
    public string CreatedAt { get; set; } = "";     // рядок: System.Text.Json не читає "2026-01-01 12:00" у DateTime
    public double Total { get; set; }
    public int PointsEarned { get; set; }
    public int Points { get; set; }
    public List<ReceiptLine> Items { get; set; } = new();

    public string Title => $"Чек № {ReceiptId} від {CreatedAt}";
    public string TotalText => $"Разом: {Total:0.00} грн";
    public string PointsText => $"Нараховано балів: {PointsEarned}. Усього балів: {Points}";
}

public class RatingInfo
{
    public int MedicineId { get; set; }
    public double Rating { get; set; }
    public int Votes { get; set; }
}
