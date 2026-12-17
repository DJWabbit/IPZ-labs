using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Вихід з системи»: команда logout.</summary>
public static class LogoutRequest
{
    public static async Task<bool> Send()
    {
        await NetworkClient.SendAsync(new { command = "logout", token = AppSession.Token });
        return true;
    }
}
