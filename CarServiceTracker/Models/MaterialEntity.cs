using System.ComponentModel.DataAnnotations;

namespace CarServiceTracker.Models;

public class MaterialEntity
{
    public Guid MaterialId { get; set; }
    
    public string MaterialName { get; set; }
    
    public string Description { get; set; }
    
    public decimal Cost { get; set; }
    
    public Guid ServiceRecordId { get; set; }
    
    public ServiceRecordEntity? ServiceRecord { get; set; }
}