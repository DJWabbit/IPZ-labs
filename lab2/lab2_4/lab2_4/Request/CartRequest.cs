using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Перегляд кошика» (лаб. 2 – мок).</summary>
public static class CartRequest
{
    public static Task<CartInfo> Send() =>
        MockServer.Run(() => MockServer.Cart());
}
