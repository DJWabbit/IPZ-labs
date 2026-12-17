using lab4_4.Entity;

namespace lab4_4.Request;

/// <summary>Сценарій «Оцінювання ліків»: команда ratemedicine.</summary>
public static class RateMedicineRequest
{
    public static async Task<RatingInfo> Send(int medicineId, int score)
    {
        var data = await NetworkClient.SendAsync(new { command = "ratemedicine", token = AppSession.Token, medicineId = medicineId, score = score });
        return NetworkClient.Read<RatingInfo>(data);
    }
}
