using CarServiceTracker.Contexts;
using CarServiceTracker.DTO;
using CarServiceTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarServiceTracker.Controllers;

[Route("api/{serviceId}/repair-work-types")]
[ApiController]
public class RepairWorkTypeController(IRepairWorkTypesService repairWorkTypesService, IHttpContextAccessor? httpContextAccessor, UserContext userContext) : ControllerBase
{
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            var repairWorkTypes = await repairWorkTypesService.GetAllRepairWorkTypesAsync();
            return Ok(repairWorkTypes);
        }
    
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] RepairWorkTypeDTO model,Guid id)
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            await repairWorkTypesService.AddRepairWorkTypeAsync(id, model);
            return Ok(model.RepairWorkTypeId);
        }

        [HttpPut("{repairworktypeId}")]
        public async Task<IActionResult> Update([FromBody] RepairWorkTypeDTO model)
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            await repairWorkTypesService.UpdateRepairWorkTypeAsync(model);
            return Ok(model.RepairWorkTypeId);
        }

        [HttpDelete("{repairworktypeId}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            await repairWorkTypesService.DeleteRepairWorkTypeAsync(id);
            return Ok("Repair work type deleted");
        }
}