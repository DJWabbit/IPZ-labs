namespace lab4_4.Server.api.Models;

public class Medicine
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int CategoryId { get; set; }
    public string Manufacturer { get; set; } = "";
    public double Price { get; set; }

    public Category Category { get; set; } = null!;
}
