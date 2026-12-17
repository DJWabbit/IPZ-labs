namespace lab4_4.Entity;

/// <summary>Поточна сесія користувача (токен, отриманий від сервера після входу).</summary>
public static class AppSession
{
    public static int UserId { get; private set; }
    public static string Login { get; private set; } = "";
    public static string Token { get; private set; } = "";
    public static int Points { get; set; }
    public static bool IsLoggedIn => Token.Length > 0;

    public static void Start(LoginInfo info)
    {
        UserId = info.UserId;
        Login = info.Login;
        Token = info.Token;
        Points = info.Points;
    }

    public static void Clear()
    {
        UserId = 0;
        Login = "";
        Token = "";
        Points = 0;
    }
}
