using ELMS.Application.Features.LeaveTypes.DTOs;
using ELMS.Application.Interfaces.Interfaces;
using ELMS.Domain.Entities;
using ELMS.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ELMS.API.Controllers
{
    [Route("api/LeaveTypes")]
    [ApiController]
    public class LeaveTypesController : ControllerBase
    {
      private readonly ILeaveTypeRepository _leavetype;
       public  LeaveTypesController(ILeaveTypeRepository leavetype)
        {

            _leavetype= leavetype;

        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLeaveTypeDto dto)
        {
            var leaveType = new LeaveType
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Code = dto.Code,
                MaxDaysPerYear = dto.MaxDaysPerYear,
                CarryForwardAllowed =
                    dto.CarryForwardAllowed,
                Description = dto.Description,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            };

            await _leavetype.AddAsync(leaveType);

            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result =
                await _leavetype.GetAllAsync();

            return Ok(result);
        }
    }
}
