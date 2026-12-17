using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Перегляд каталогу ліків: список категорій»: команда categories.</summary>
public static class CategoriesRequest
{
    public static async Task<CategoriesResult> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "categories", token = AppSession.Token });
        return NetworkClient.Read<CategoriesResult>(data);
    }
}
