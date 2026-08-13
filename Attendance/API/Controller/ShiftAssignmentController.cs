using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controller
{
    [Route("api/Attendance/[controller]")]
    [ApiController]
    [Authorize]
    public class ShiftAssignmentController : ApiBaseController
    {
        public ShiftAssignmentController(IMediator mediator):base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]FilterShiftAssignmentQuery filter)
        {
            var result = await _mediator.Send(filter);
            return this.ToActionResult<PagedResult<GetOneShiftAssignment>>(result);
        }
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid publicId)
        {
            var result = await _mediator.Send(new GetOneShiftAssignmentQuey(publicId));
            return this.ToActionResult<GetOneShiftAssignment>(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateShiftAssignmentCommand createShiftAssignment)
        {
            var result = await _mediator.Send(createShiftAssignment);
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> Update([FromBody]UpdateShiftAssignmentDTO update, [FromRoute] Guid publicId)
        {
            var result = await _mediator
                .Send(new UpdateShiftAssignmentCommand(publicId, update.EmployeeId,
                update.ShiftId, update.FromDate, update.ToDate));

            return this.ToActionResult<Guid>(result);
        }
       
    }
}
