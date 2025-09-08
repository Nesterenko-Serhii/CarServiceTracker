namespace CarServiceTracker.DTO;

public class ServiceRecordDTO
{
    public Guid ServiceRecordId { get; set; }
    
    public string ServiceStation { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal TotalCost { get; set; }
}