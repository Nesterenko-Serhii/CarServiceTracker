namespace CarServiceTracker.DTO;

public class RepairWorkTypeDTO
{
    public Guid RepairWorkTypeId { get; set; }
    
    public string TaskName { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public decimal Cost { get; set; }
}