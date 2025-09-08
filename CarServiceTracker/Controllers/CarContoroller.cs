using CarServiceTracker.Contexts;
using CarServiceTracker.DTO;
using CarServiceTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarServiceTracker.Controllers;

[Route("api/cars")]
[ApiController]
public class CarContoroller(ICarsService carsService, IHttpContextAccessor? httpContextAccessor, UserContext userContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        var cars = await carsService.GetAllCarsAsync();
        return Ok(cars);
    }
    
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CarDTO model,Guid id)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        if (id == Guid.Empty || !ModelState.IsValid)
        {
            return BadRequest();
        }
        await carsService.AddCarAsync(id, model);
        return Ok(model.CarId);
    }

    [HttpPut("{carId}")]
    public async Task<IActionResult> Update([FromBody] CarDTO model)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        await carsService.UpdateCarAsync(model);
        return Ok(model.CarId);
    }

    [HttpDelete("{carId}")]
    public async Task<IActionResult> Delete([FromBody] Guid id)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        await carsService.DeleteCarAsync(id);
        return Ok("Car deleted");
    }
}