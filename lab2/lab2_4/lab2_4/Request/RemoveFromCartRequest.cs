using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Видалення ліків з кошика» (лаб. 2 – мок).</summary>
public static class RemoveFromCartRequest
{
    public static Task<bool> Send(int medicineId) =>
        MockServer.Run(() =>
        {
            MockServer.RemoveFromCart(medicineId);
            return true;
        });
}
