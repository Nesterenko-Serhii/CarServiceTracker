namespace CarServiceTracker.DTO;

public class MaterialDTO
{
    public Guid MaterialId { get; set; }
    
    public string MaterialName { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Cost { get; set; }
}