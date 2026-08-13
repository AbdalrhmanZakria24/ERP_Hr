using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controller
{
    [Route("api/Attendance/[controller]")]
    [ApiController]
    [Authorize]
    public class HolidayController : ApiBaseController
    {
        public HolidayController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery]FilterAndPaginationHolidayQuery filter)
        {
            var result = await _mediator.Send(filter);
            return this.ToActionResult<PagedResult<GetHoliday>>(result);
        }
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid publicId)
        {
            var result = await _mediator.Send(new GetByIdHolidayQuery(publicId));
            return this.ToActionResult<GetHoliday>(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]CreateHolidayCommand create)
        {
            var result = await _mediator.Send(create);
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> Update([FromBody]UpdateHoliday update, [FromRoute] Guid publicId)
        {
            var result = await _mediator
                .Send(new UpdateHolidayCommand(publicId, update.Name,
                update.Date, update.IsRecurring, update.IsPaid));

            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("Active/{publicId:guid}")]
        public async Task<IActionResult> Active([FromRoute]Guid publicId)
        {
            var result = await _mediator.Send(new ActiveHolidayCommand(publicId));
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("Deactive/{publicId:guid}")]
        public async Task<IActionResult> Deactive([FromRoute] Guid publicId)
        {
            var result = await _mediator.Send(new DeactiveHolidayCommand(publicId));
            return this.ToActionResult<Guid>(result);
        }
    }
}
