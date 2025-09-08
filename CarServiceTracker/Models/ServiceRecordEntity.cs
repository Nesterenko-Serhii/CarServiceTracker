using System.ComponentModel.DataAnnotations;

namespace CarServiceTracker.Models;

public class ServiceRecordEntity
{
    public Guid ServiceRecordId { get; set; }
    
    public DateTime ServiceDate { get; set; }
    
    public string ServiceStation { get; set; }
    
    public string Description { get; set; }
    
    public decimal TotalCost { get; set; }
    
    public Guid CarId { get; set; }
    
    public CarEntity? Car { get; set; }

    public List<RepairWorkTypeEntity>? RepairWorkNames { get; set; }

    public List<MaterialEntity>? Materials { get; set; }
}