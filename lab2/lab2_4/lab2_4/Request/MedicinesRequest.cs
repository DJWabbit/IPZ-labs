using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Перегляд каталогу і пошук ліків за назвою та категорією» (лаб. 2 – мок).</summary>
public static class MedicinesRequest
{
    public static Task<MedicinesResult> Send(string query, int categoryId) =>
        MockServer.Run(() => MockServer.Medicines(query, categoryId));
}
