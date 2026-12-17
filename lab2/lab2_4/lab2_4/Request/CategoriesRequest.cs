using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Перегляд каталогу ліків: список категорій» (лаб. 2 – мок).</summary>
public static class CategoriesRequest
{
    public static Task<CategoriesResult> Send() =>
        MockServer.Run(() => MockServer.Categories());
}
