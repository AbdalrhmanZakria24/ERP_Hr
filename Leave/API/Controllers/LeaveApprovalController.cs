using Microsoft.AspNetCore.Mvc;

namespace Leave.API.Controllers
{
    [Route("api/Leave/[controller]")]
    [ApiController]
    [Authorize]
    public class LeaveApprovalController : ApiBaseController
    {
        public LeaveApprovalController(IMediator mediator) : base(mediator)
        {
        }
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] FilterAndPaginationQuery filterAndPagination)
        {
            var result = await _mediator.Send(filterAndPagination);
            return this.ToActionResult(result);
        }
        [HttpGet("{leaveApprovalId:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid leaveApprovalId)
        {
            var result = await _mediator.Send(new GetOneLeaveApprovaQuery(leaveApprovalId));
            return this.ToActionResult(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLeaveApprovaCommand createLeave)
        {
            var result = await _mediator.Send(createLeave);
            return this.ToActionResult(result);
        }
      

      
    }
}
