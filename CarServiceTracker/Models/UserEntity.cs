using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using HostingEnvironmentExtensions = Microsoft.Extensions.Hosting.HostingEnvironmentExtensions;

namespace CarServiceTracker.Models;

public class UserEntity : IdentityUser<Guid>
{
    public new Guid Id { get; set; }
    
    public string Username { get; set; } = string.Empty;
    
    public string FirstName { get; set; } = string.Empty;
    
    public string? LastName { get; set; }
    
    public string PhoneNumber { get; set; } = string.Empty;
    public List<CarEntity> Cars { get; set; } = [];
}