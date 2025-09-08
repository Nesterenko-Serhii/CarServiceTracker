using CarServiceTracker.Contexts;
using CarServiceTracker.DTO;
using CarServiceTracker.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarServiceTracker.Controllers;

[Route("api/{carId}/service-records")]
[ApiController]
public class ServiceRecordController(IServiceRecordsService serviceRecordsService, IHttpContextAccessor? httpContextAccessor, UserContext userContext) : ControllerBase
{
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            var services = await serviceRecordsService.GetAllServicesAsync();
            return Ok(services);
        }
    
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ServiceRecordDTO model,Guid id)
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
            await serviceRecordsService.AddServiceAsync(id, model);
            return Ok(model.ServiceRecordId);
        }

        [HttpPut("{serviceId}")]
        public async Task<IActionResult> Update([FromBody] ServiceRecordDTO model)
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            await serviceRecordsService.UpdateServiceRecordAsync(model);
            return Ok(model.ServiceRecordId);
        }

        [HttpDelete("{serviceId}")]
        public async Task<IActionResult> Delete([FromBody] Guid id)
        {
            var userId = userContext.UserId;
            if (userId == null)
            {
                return BadRequest("Unable to identify the user."); 
            }
            await serviceRecordsService.DeleteServiceRecordAsync(id);
            return Ok("Service record deleted");
        }
}