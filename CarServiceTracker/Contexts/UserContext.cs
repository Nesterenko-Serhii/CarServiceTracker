using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace CarServiceTracker.Contexts;

public class UserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var idClaim = _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);

            return idClaim != null ? Guid.Parse(idClaim.Value) : null;
        }
    }
}