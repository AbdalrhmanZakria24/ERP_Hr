using Employee.Application.CQRS.Command.Department.ActiveDeparment;
using Employee.Application.CQRS.Command.Department.DeactivateDepartment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controller
{
    [Route("api/Employee/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentController : ApiBaseController
    {
        public DepartmentController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetDepartmentQueiry());
            return this.ToActionResult(result);
        }

        [HttpGet("{departmentId:guid}")]
        public async Task<IActionResult> GetOne([FromRoute] Guid departmentId)
        {
            var request = new Employee.Application.CQRS.Queiry.Department.GetOne.GetOneQueiry(departmentId);
            var result = await _mediator.Send(request);
            return this.ToActionResult<GetDepartmentDto>(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentCommand createDepartment)
        {
            var result = await _mediator.Send(createDepartment);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("{departmentId:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdateDepartmentDTO updateDepartment, [FromRoute] Guid departmentId)
        {
            var update = new UpdateDepartmentCommand(departmentId, updateDepartment.Name, updateDepartment.Description);
            var result = await _mediator.Send(update);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("deactivate/{departmentId:guid}")]
        public async Task<IActionResult> DeActive([FromRoute] Guid departmentId)
        {
            var deActive = new DeactivateDepartmentCommand(departmentId);
            var result = await _mediator.Send(deActive);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("activate/{departmentId:guid}")]
        public async Task<IActionResult> Active([FromRoute] Guid departmentId)
        {
            var active = new ActiveDepartmentCommand(departmentId);
            var result = await _mediator.Send(active);
            return this.ToActionResult<Guid>(result);
        }
    }
}
