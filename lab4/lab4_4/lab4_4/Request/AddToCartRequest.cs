using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Додавання ліків у кошик»: команда addtocart.</summary>
public static class AddToCartRequest
{
    public static async Task<bool> Send(int medicineId)
    {
        await NetworkClient.SendAsync(new { command = "addtocart", token = AppSession.Token, medicineId = medicineId });
        return true;
    }
}
