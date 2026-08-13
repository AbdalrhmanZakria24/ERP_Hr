using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Employee.API.Controller
{  
    [Route("api/Employee/[controller]")]
    [ApiController]
    [Authorize]
    public class PositionController : ApiBaseController
    {
        public PositionController(IMediator mediator):base(mediator)
        { 
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetPositionQueiry());
            return this.ToActionResult(result);
        }

        [HttpGet("{PositionId:guid}")]
        public async Task<IActionResult> GetOne([FromRoute] Guid PositionId)
        {
            var requestt = new GetOneQueiry(PositionId);
            var result = await _mediator.Send(requestt);
            return this.ToActionResult<GetPositionDto>(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreatePositionCommand createPosition)
        {
            var result = await _mediator.Send(createPosition);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("{positionId:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdatePositionDTO updatePosition ,[FromRoute]Guid positionId)
        {
            var update = new UpdatePositionCommand(positionId, updatePosition.Name, updatePosition.Description);
            var result = await _mediator.Send(update);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("deactivate/{positionId:guid}")]
        public async Task<IActionResult> DeActive([FromRoute]Guid positionId)
        {
            var deActive = new DeactivatePositionCommand(positionId);
            var result = await _mediator.Send(deActive);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("activate/{positionId:guid}")]
        public async Task<IActionResult> Active([FromRoute]Guid positionId)
        {
            var active = new ActivePositionCommand(positionId);
            var result = await _mediator.Send(active);
            return this.ToActionResult<Guid>(result);
        }
    }
}
