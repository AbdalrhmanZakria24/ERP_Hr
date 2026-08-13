using Microsoft.AspNetCore.Mvc;

namespace Leave.API.Controllers
{
    [Route("api/Leave/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveBalanceController : ApiBaseController
    {
        public LeaveBalanceController(IMediator mediator) : base(mediator)
        {
        }


        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] FilterAndPaginationLeaveBalanceQuery filterAndPagination)
        {
            var result = await _mediator.Send(filterAndPagination);
            return this.ToActionResult(result);
        }
        [HttpGet("{leaveBalanceId:guid}/GetById")]
        public async Task<IActionResult> GetById([FromRoute] Guid leaveBalanceId)
        {
            var result = await _mediator.Send(new GetOneLeaveBalanceQuey(leaveBalanceId));
            return this.ToActionResult(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLeaveBalanceCommand createLeave)
        {
            var result = await _mediator.Send(createLeave);
            return this.ToActionResult(result);
        }
        [HttpPut("{leaveBalanceId:guid}/Update")]
        public async Task<IActionResult> Update([FromBody] UpdateLeaveBalanceDTO updateLeave, [FromRoute] Guid leaveBalanceId)
        {
            var result = await _mediator.Send(new UpdateLeaveBalanceCommand(leaveBalanceId,
                updateLeave.Year, updateLeave.UsedDays));

            return this.ToActionResult(result);
        }

        [HttpDelete("{leaveBalanceId:guid}")]
        public async Task<IActionResult> Remove(Guid leaveBalanceId)
        {
            var result = await _mediator.Send(new RemoveLeaveBalanceCommand(leaveBalanceId));
            return this.ToActionResult(result);
        }

    }
}
