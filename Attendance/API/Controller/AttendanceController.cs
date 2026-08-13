using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controller
{
    [Route("api/Attendance/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ApiBaseController
    {
        public AttendanceController(IMediator mediator) : base(mediator)
        {
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] FilterAttendanceQuery filter)
        {
            var result = await _mediator.Send(filter);
            return this.ToActionResult<PagedResult<GetOne>>(result);
        }
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid publicId)
        {
            var result = await _mediator.Send(new GetByIdAttendanceQuery(publicId));
            return this.ToActionResult<GetOne>(result);
        }
       
        [HttpPost("check-in")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInCommand create)
        {
            var result = await _mediator.Send(create);
            return this.ToActionResult<Guid>(result);
        }
        [HttpPost("check-out")]
        public async Task<IActionResult> CheckOut([FromBody] CheckOutCommand create)
        {
            var result = await _mediator.Send(create);
            return this.ToActionResult<CheckOutResponse>(result);
        }
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> Update([FromBody] UPdateAttendanceDto update, [FromRoute] Guid publicId)
        {
            var result = await _mediator
                .Send(new UpdateAttendanceCommand(publicId, update.ShiftId,
                update.AttendanceDate, update.CheckIn, update.CheckOut,
                update.Status,update.Notes,update.DeviceId));

            return this.ToActionResult<CheckOutResponse>(result);
        }
        
    }
}
