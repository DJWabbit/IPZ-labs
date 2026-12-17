using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Отримання чека (оформлення покупки)»: команда getreceipt.</summary>
public static class ReceiptRequest
{
    public static async Task<ReceiptInfo> Send()
    {
        var data = await NetworkClient.SendAsync(new { command = "getreceipt", token = AppSession.Token });
        return NetworkClient.Read<ReceiptInfo>(data);
    }
}
