using lab2_4.Entity;
using lab2_4.Infrastructure;

namespace lab2_4.Request;

/// <summary>
/// Лаба 2: «сервер» у пам'яті – мережі й БД немає. Правила й тексти помилок такі самі, як у справжньому сервері (лаба 3).
/// LIB_MOCK_DOWN=1 імітує недоступний сервер. Доменні методи додавати в цей самий клас (partial) у MockServer.Domain.cs.
/// </summary>
public static partial class MockServer
{
    private const int LatencyMs = 150;
    private static readonly object Sync = new();

    private class MockUser { public int Id; public string Login = ""; public string Email = ""; public string Password = ""; public int Points; }

    private static readonly List<MockUser> Users = new();
    private static readonly Dictionary<string, int> Sessions = new();

    static MockServer()
    {
        var id = 1;
        foreach (var (login, email, points) in MockData.Users)
            Users.Add(new MockUser { Id = id++, Login = login, Email = email, Password = MockData.DemoPassword, Points = points });
    }

    /// <summary>Імітація відповіді сервера: затримка (видно індикатор) + можливий збій «мережі».</summary>
    public static async Task<T> Run<T>(Func<T> action)
    {
        await Task.Delay(LatencyMs);
        if (Environment.GetEnvironmentVariable("LIB_MOCK_DOWN") == "1")
            throw new ApiException("SERVER_UNAVAILABLE", "Не вдалося підключитися до сервера. Запустіть серверну частину.");
        T result;
        lock (Sync)
        {
            result = action();
        }

        return await Task.FromResult(result);
    }

    public static int Register(string login, string email, string password)
    {
        if (Users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)))
            throw new ApiException("CONFLICT", "Користувач з таким логіном уже існує.");
        if (Users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            throw new ApiException("CONFLICT", "Користувач з такою електронною поштою вже зареєстрований.");
        var user = new MockUser { Id = Users.Max(u => u.Id) + 1, Login = login, Email = email, Password = password };
        Users.Add(user);
        return user.Id;
    }

    public static LoginInfo Login(string login, string password)
    {
        var user = Users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase))
                   ?? throw new ApiException("USER_NOT_FOUND", "Користувача з таким логіном не знайдено.");
        if (user.Password != password) throw new ApiException("WRONG_PASSWORD", "Невірний пароль.");
        var token = Guid.NewGuid().ToString("N");
        Sessions[token] = user.Id;
        return new LoginInfo { UserId = user.Id, Login = user.Login, Token = token, Points = user.Points };
    }

    public static void Logout()
    {
        if (!Sessions.Remove(AppSession.Token)) throw Unauthorized();
    }

    /// <summary>Id користувача за поточним токеном або UNAUTHORIZED.</summary>
    public static int RequireUser()
    {
        if (!Sessions.TryGetValue(AppSession.Token, out var id)) throw Unauthorized();
        return id;
    }

    private static ApiException Unauthorized() =>
        new("UNAUTHORIZED", "Сесія не активна або завершилась. Увійдіть у систему знову.");
}
