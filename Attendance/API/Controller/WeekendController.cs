using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Attendance.API.Controller
{
    [Route("api/Attendance/[controller]")]
    [ApiController]
    [Authorize]
    public class WeekendController : ApiBaseController
    {
        public WeekendController(IMediator mediator):base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllWeekendQuery());
            return this.ToActionResult<IReadOnlyList<GetWeekend>>(result);
        }
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetById([FromRoute] Guid publicId)
        {
            var result = await _mediator.Send(new GetByIdWeekendQuery(publicId));
            return this.ToActionResult<GetWeekend>(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CrateWeekendCommand create)
        {
            var result = await _mediator.Send(create);
            return this.ToActionResult<Guid>(result);
        }
        [HttpPut("{publicId:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdateWeekendDto update, [FromRoute] Guid publicId)
        {
            var result = await _mediator
                .Send(new UpdateWeekendCommand(publicId, update.Day));

            return this.ToActionResult<Guid>(result);
        }

        //[HttpPut("Active/{publicId:guid}")]
        //public async Task<IActionResult> Active([FromRoute] Guid publicId)
        //{
        //    var result = await _mediator.Send(new ActiveHolidayCommand(publicId));
        //    return this.ToActionResult<Guid>(result);
        //}
        //[HttpPut("Deactive/{publicId:guid}")]
        //public async Task<IActionResult> Deactive([FromRoute] Guid publicId)
        //{
        //    var result = await _mediator.Send(new DeactiveHolidayCommand(publicId));
        //    return this.ToActionResult<Guid>(result);
        //}
    }
}
