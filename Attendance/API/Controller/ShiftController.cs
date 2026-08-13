using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Attendance.API.Controller
{
    [Route("api/Attendance/[controller]")]
    [ApiController]
    [Authorize]
    public class ShiftController : ApiBaseController
    {
        public ShiftController(IMediator mediator):base(mediator)
        {
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(FilterShiftQuery filterShift)
        {   
            var result = await  _mediator.Send(filterShift);
            return this.ToActionResult<PagedResult<GetOneShift>>(result);
        }
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetById([FromRoute]Guid publicId)
        {
            var result = await _mediator.Send(new GetOneShiftQuery(publicId));
            return this.ToActionResult<GetOneShift>(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateShiftCommand createShift)
        {
            var result = await _mediator.Send(createShift);
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> Update(RequestUpdateShift updateShift,[FromRoute]Guid publicId)
        {
            var result = await _mediator
                .Send(new UpdateShiftCommand(publicId, updateShift.Name,
                updateShift.StartTime, updateShift.EndTime, updateShift.GracePeriodMinutes,
                updateShift.BreakMinutes,updateShift.IsNightShift));

            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("Active/{publicId}")]
        public async Task<IActionResult> Active(Guid publicId)
        {
            var result = await _mediator.Send(new ActiveShiftCommand(publicId));
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("Deactive/{publicId}")]
        public async Task<IActionResult> Deactive(Guid publicId)
        {
            var result = await _mediator.Send(new DeactiveShiftCommand(publicId));
            return this.ToActionResult<Guid>(result);
        }
    }
}
