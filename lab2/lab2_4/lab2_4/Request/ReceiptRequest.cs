using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Отримання чека (оформлення покупки)» (лаб. 2 – мок).</summary>
public static class ReceiptRequest
{
    public static Task<ReceiptInfo> Send() =>
        MockServer.Run(() => MockServer.Checkout());
}
