
using Microsoft.AspNetCore.Mvc;

namespace Leave.API.Controllers
{
    [Route("api/Leave/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveRequestController : ApiBaseController
    {
        public LeaveRequestController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] FilterAndPaginationLeaveRequestQuery filterAndPagination)
        {
            var result = await _mediator.Send(filterAndPagination);
            return this.ToActionResult(result);
        }
        [HttpGet("{leaveRequestId:guid}/GetById")]
        public async Task<IActionResult> GetById([FromRoute] Guid leaveRequestId)
        {
            var result = await _mediator.Send(new GetOneLeaveRequestQuery(leaveRequestId));
            return this.ToActionResult(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLeaveRequestCommand createLeave)
        {
            var result = await _mediator.Send(createLeave);
            return this.ToActionResult(result);
        }
        [HttpPut("{leaveRequestId:guid}/Update")]
        public async Task<IActionResult> Update([FromBody] UpdateLeaveRequestDTO updateLeave, [FromRoute] Guid leaveRequestId)
        {
            var result = await _mediator.Send(new UpdateLeaveRequestCommand(leaveRequestId,
                updateLeave.LeaveTypeId, updateLeave.StartDate, updateLeave.EndDate,
                updateLeave.Reason));

            return this.ToActionResult(result);
        }

       
    }
}
