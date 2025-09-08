using System.ComponentModel.DataAnnotations;

namespace CarServiceTracker.Models;

public class RepairWorkTypeEntity
{
    public Guid RepairWorkTypeId { get; set; }
    
    public string TaskName { get; set; }
    
    public string Description { get; set; }
    
    public decimal Cost { get; set; }
    public Guid ServiceRecordId { get; set; }
    public ServiceRecordEntity? ServiceRecord { get; set; }
}