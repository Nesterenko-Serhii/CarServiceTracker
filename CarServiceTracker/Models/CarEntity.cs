
namespace CarServiceTracker.Models;

public class CarEntity
{
    public Guid CarId { get; set; }
    
    public Mark Mark { get; set; } 
    
    public string Model { get; set; } = null!;
    
    public int YearOfProduction { get; set; }
    
    public string VIN { get; set; } = string.Empty;
    
    public double Distance { get; set; }
    
    public Guid UserId { get; set; }
    
    public UserEntity? User { get; set; }
    
    public List<ServiceRecordEntity>? ServiceRecords { get; set; }
}   