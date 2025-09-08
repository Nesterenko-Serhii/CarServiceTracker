namespace CarServiceTracker.DTO;

public class CarDTO
{
    public Guid CarId { get; set; }
    public string Mark { get; set; } = string.Empty;
    public string Model { get; set; } = null!;
    public int YearOfProduction { get; set; } 
    public string VIN { get; set; } = null!;
    public double Distance { get; set; }
}