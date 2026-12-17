using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Перегляд каталогу і пошук ліків за назвою та категорією»: команда medicines.</summary>
public static class MedicinesRequest
{
    public static async Task<MedicinesResult> Send(string query, int categoryId)
    {
        var data = await NetworkClient.SendAsync(new { command = "medicines", token = AppSession.Token, query = query, categoryId = categoryId });
        return NetworkClient.Read<MedicinesResult>(data);
    }
}
