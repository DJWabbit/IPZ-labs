using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Перегляд кошика»: команда cart.</summary>
public static class CartRequest
{
    public static async Task<CartInfo> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "cart", token = AppSession.Token });
        return NetworkClient.Read<CartInfo>(data);
    }
}
