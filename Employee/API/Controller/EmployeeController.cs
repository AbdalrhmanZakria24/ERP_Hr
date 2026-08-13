using Employee.Application.CQRS.Command.Employee.ActiveEmployee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controller
{
    [Route("api/Employee/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ApiBaseController
    {
        public EmployeeController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetEmployeeQueiry());
            return this.ToActionResult(result);
        }

        [HttpGet("{employeeId:guid}")]
        public async Task<IActionResult> GetOne([FromRoute] Guid employeeId)
        {
            var request = new Employee.Application.CQRS.Queiry.Employee.GetOneQueiry.GetOneQueiry(employeeId);
            var result = await _mediator.Send(request);
            return this.ToActionResult<GetEmployeeDto>(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand createEmployee)
        {
            var result = await _mediator.Send(createEmployee);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("{employeeId:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdateEmployeeDto ue, [FromRoute] Guid employeeId)
        {
            var update = new UpdateEmployeeCommand
                (employeeId, ue.FirstName, ue.MiddleName,ue.LastName,
                ue.Email,ue.PhoneNumber,ue.NationalId,ue.BirthDate,
                ue.Gender,ue.EmploymentType,ue.EmployeeStatus,ue.DepartmentId,ue.PositionId,ue.BranchId);

            var result = await _mediator.Send(update);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("deactivate/{employeeId:guid}")]
        public async Task<IActionResult> DeActive([FromRoute] Guid employeeId)
        {
            var deActive = new DeactivateEmployeeCommand(employeeId);
            var result = await _mediator.Send(deActive);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("activate/{employeeId:guid}")]
        public async Task<IActionResult> Active([FromRoute] Guid employeeId)
        {
            var active = new ActiveEmployeeCommand(employeeId);
            var result = await _mediator.Send(active);
            return this.ToActionResult<Guid>(result);
        }
    }
}
