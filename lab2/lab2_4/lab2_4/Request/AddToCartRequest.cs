using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Додавання ліків у кошик» (лаб. 2 – мок).</summary>
public static class AddToCartRequest
{
    public static Task<bool> Send(int medicineId) =>
        MockServer.Run(() =>
        {
            MockServer.AddToCart(medicineId);
            return true;
        });
}
