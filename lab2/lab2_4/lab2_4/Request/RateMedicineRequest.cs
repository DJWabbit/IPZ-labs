using lab2_4.Entity;

namespace lab2_4.Request;

/// <summary>Сценарій «Оцінювання ліків» (лаб. 2 – мок).</summary>
public static class RateMedicineRequest
{
    public static Task<RatingInfo> Send(int medicineId, int score) =>
        MockServer.Run(() => MockServer.Rate(medicineId, score));
}
