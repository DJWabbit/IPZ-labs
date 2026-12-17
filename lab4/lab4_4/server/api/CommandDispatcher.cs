using System.Diagnostics;
using System.Text.Json;
using lab4_4.Server.api.Protocol;
using lab4_4.Server.api.Services;
using Microsoft.EntityFrameworkCore;

namespace lab4_4.Server.api;

/// <summary>Розбирає JSON-запит, викликає потрібний сервіс і завжди повертає JSON-відповідь.</summary>
public class CommandDispatcher
{
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(ILogger<CommandDispatcher> logger)
    {
        _logger = logger;
    }

    public async Task<string> HandleAsync(string json, IServiceProvider services, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        string command = "?";
        try
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new AppException("BAD_JSON", "Порожній запит: очікується JSON-об'єкт.");

            JsonDocument doc;
            try
            {
                doc = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON.");
            }

            using (doc)
            {
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    throw new AppException("BAD_JSON", "Некоректний запит: очікується JSON-об'єкт.");

                var req = new Req(doc.RootElement);
                command = req.Command;
                var reply = await ExecuteAsync(command, req, services, ct);
                _logger.LogInformation("{Command} → OK ({Ms} мс)", command, sw.ElapsedMilliseconds);
                return reply;
            }
        }
        catch (AppException ex)
        {
            _logger.LogWarning("{Command} → {Code}: {Message}", command, ex.Code, ex.Message);
            return Responses.Fail(ex.Code, ex.Message);
        }
        catch (OperationCanceledException)
        {
            throw; // таймаут/зупинку обробляє TcpServer
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "{Command}: помилка запису в БД", command);
            return Responses.Fail("DB_ERROR", "Не вдалося зберегти дані в базі. Спробуйте ще раз.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Command}: непередбачена помилка", command);
            return Responses.Fail("INTERNAL", "Внутрішня помилка сервера. Спробуйте пізніше.");
        }
    }

    private async Task<string> ExecuteAsync(string command, Req req, IServiceProvider sp, CancellationToken ct)
    {
        var auth = sp.GetRequiredService<AuthService>();
        switch (command)
        {
            case "ping":
                return Responses.Ok(new { time = DateTime.Now.ToString("s") });

            case "register":
            {
                var id = await auth.RegisterAsync(req.String("login", 32), req.String("email", 120),
                    req.String("password", 100, allowEmpty: true), ct);
                return Responses.Ok(new { userId = id }, "Реєстрація успішна. Тепер увійдіть у систему.");
            }
            case "login":
            {
                var r = await auth.LoginAsync(req.String("login", 32), req.String("password", 100, allowEmpty: true), ct);
                return Responses.Ok(new { userId = r.UserId, login = r.Login, token = r.Token, expiresAt = r.ExpiresAt.ToString("s"), points = r.Points });
            }
            case "logout":
            {
                await auth.LogoutAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(null, "Ви успішно вийшли з системи.");
            }

            case "categories":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(await sp.GetRequiredService<CatalogService>().CategoriesAsync(ct));
            }
            case "medicines":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var result = await sp.GetRequiredService<CatalogService>()
                    .MedicinesAsync(s.UserId, req.String("query", 100, allowEmpty: true), req.Int("categoryId"), ct);
                return Responses.Ok(result);
            }
            case "addtocart":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                await sp.GetRequiredService<CartService>().AddAsync(s.UserId, req.Int("medicineId"), ct);
                return Responses.Ok(null, "Ліки додано в кошик.");
            }
            case "removefromcart":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                await sp.GetRequiredService<CartService>().RemoveAsync(s.UserId, req.Int("medicineId"), ct);
                return Responses.Ok(null, "Ліки видалено з кошика.");
            }
            case "cart":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(await sp.GetRequiredService<CartService>().GetAsync(s.UserId, ct));
            }
            case "getreceipt":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                return Responses.Ok(await sp.GetRequiredService<CartService>().CheckoutAsync(s.UserId, ct), "Покупку оформлено.");
            }
            case "ratemedicine":
            {
                var s = await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var result = await sp.GetRequiredService<RatingService>().RateAsync(s.UserId, req.Int("medicineId"), req.Int("score"), ct);
                return Responses.Ok(result, "Дякуємо за оцінку!");
            }
            // службові команди фармацевта (без вікна в клієнті)
            case "addcategory":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var id = await sp.GetRequiredService<CatalogService>().AddCategoryAsync(req.String("name", 100), ct);
                return Responses.Ok(new { categoryId = id }, "Категорію додано.");
            }
            case "addmedicine":
            {
                await auth.RequireSessionAsync(req.String("token", 100, allowEmpty: true), ct);
                var id = await sp.GetRequiredService<CatalogService>().AddMedicineAsync(req.String("name", 100), req.String("category", 100),
                    req.String("manufacturer", 100, allowEmpty: true), req.Double("price"), ct);
                return Responses.Ok(new { medicineId = id }, "Ліки додано в каталог.");
            }

            default:
                throw new AppException("UNKNOWN_COMMAND", $"Невідома команда '{command}'.");
        }
    }
}
