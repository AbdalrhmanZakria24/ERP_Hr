using Microsoft.AspNetCore.Mvc;

namespace Leave.API.Controllers
{
    [Route("api/Leave/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveTypeController : ApiBaseController
    {
        public LeaveTypeController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]FilterAndPaginationLeaveTypeQuery filterAndPagination)
        {
            var result = await _mediator.Send(filterAndPagination);
            return this.ToActionResult(result);
        }
        [HttpGet("{leaveTypeId:guid}/GetById")]
        public async Task<IActionResult> GetById([FromRoute]Guid leaveTypeId)
        {
            var result =await _mediator.Send(new GetOneLeaveTypeQuery(leaveTypeId));
            return this.ToActionResult(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLeaveTypeCommand createLeave)
        {
            var result = await _mediator.Send(createLeave);
            return this.ToActionResult(result);
        }
        [HttpPut("{leaveTypeId:guid}/Update")]
        public async Task<IActionResult> Update([FromBody]UpdateLeaveTypeDTO updateLeave,[FromRoute]Guid leaveTypeId)
        {
            var result = await _mediator.Send(new UpdateLeaveTypeCommand(leaveTypeId,
                updateLeave.Name, updateLeave.DefaultDays, updateLeave.IsPaid,
                updateLeave.RequiresApproval));

            return this.ToActionResult(result);
        }

        [HttpGet("{leaveTypeId:guid}/Active")]
        public async Task<IActionResult> Active(Guid leaveTypeId)
        {
            var result = await _mediator.Send(new ActiveLeaveTypeCommand(leaveTypeId));
            return this.ToActionResult(result);
        }

        [HttpGet("{leaveTypeId:guid}/Deactive")]
        public async Task<IActionResult> Deactive(Guid leaveTypeId)
        {
            var result = await _mediator.Send(new DeactiveLeaveTypeCommand(leaveTypeId));
            return this.ToActionResult(result);
        }

    }
}
