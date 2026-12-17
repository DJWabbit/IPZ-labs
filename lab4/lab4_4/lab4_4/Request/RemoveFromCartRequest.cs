using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Видалення ліків з кошика»: команда removefromcart.</summary>
public static class RemoveFromCartRequest
{
    public static async Task<bool> Send(int medicineId)
    {
        await NetworkClient.SendAsync(new { command = "removefromcart", token = AppSession.Token, medicineId = medicineId });
        return true;
    }
}
