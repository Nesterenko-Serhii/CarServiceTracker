using CarServiceTracker.Contexts;
using CarServiceTracker.DTO;
using CarServiceTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarServiceTracker.Controllers;

[Route("api/{serviceId}/materials")]
[ApiController]
public class MaterialController(IMaterialsService materialsService, IHttpContextAccessor? httpContextAccessor, UserContext userContext) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        var materials = await materialsService.GetAllMaterialsAsync();
        return Ok(materials);
    }
    
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] MaterialDTO model,Guid id)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        
        await materialsService.AddMaterialAsync(id, model);
        return Ok(model.MaterialId);
    }

    [HttpPut("{materialId}")]
    public async Task<IActionResult> Update([FromBody] MaterialDTO model)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        await materialsService.UpdateMaterialAsync(model);
        return Ok(model.MaterialId);
    }

    [HttpDelete("{materialId}")]
    public async Task<IActionResult> Delete([FromBody] Guid id)
    {
        var userId = userContext.UserId;
        if (userId == null)
        {
            return BadRequest("Unable to identify the user."); 
        }
        await materialsService.DeleteMaterialAsync(id);
        return Ok("Material deleted");
    }
}