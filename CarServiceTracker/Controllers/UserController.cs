using CarServiceTracker.Contexts;
using CarServiceTracker.DTO;
using CarServiceTracker.Options;
using CarServiceTracker.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CarServiceTracker.Controllers;
[Route("api/users")]
[ApiController]
public class UserController(IUserService userService,IHttpContextAccessor? httpContextAccessor, UserContext userContext) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var token = await userService.RegisterUser(model);
        return Ok(token);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDTO model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var token = await userService.LoginUser(model);
        return Ok(token);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UserDTO model)
    {
        var userId = userContext.UserId;

        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }

        await userService.UpdateAsync(model);
        return Ok(userId);
    }
    
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] Guid id, string oldPassword, string newPassword)
    {
        var userId = userContext.UserId;

        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        await userService.ChangePasswordAsync(id, oldPassword, newPassword);
        return Ok("Password changed");
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromBody] Guid id)
    {
        var userId = userContext.UserId;

        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        await userService.DeleteAsync(id);
        return Ok("User deleted");
    }
}