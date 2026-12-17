namespace lab2_4.Request;

/// <summary>Сценарій «Реєстрація» (лаб. 2 – мок).</summary>
public static class RegisterRequest
{
    public static Task<int> Send(string login, string email, string password) =>
        MockServer.Run(() => MockServer.Register(login, email, password));
}
