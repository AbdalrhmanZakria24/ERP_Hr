using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.API.Controller
{
    [Route("api/Employee/[controller]")]
    [ApiController]
    [Authorize]
    public class BranchController : ApiBaseController
    {
        public BranchController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllBranchsQueiry());
            return this.ToActionResult(result);
        }

        [HttpGet("{branchId:guid}")]
        public async Task<IActionResult> GetOne([FromRoute] Guid branchId)
        {
            var request = new GetBranchQuery(branchId);
            var result = await _mediator.Send(request);
            return this.ToActionResult<GetBranchDTO>(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBranchCommand createBranch)
        {
            var result = await _mediator.Send(createBranch);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("{branchId:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdateBranchDto updateBranch, [FromRoute] Guid branchId)
        {
            var update = new UpdateBranchCommand(branchId, updateBranch.Name, updateBranch.description, updateBranch.Address);
            var result = await _mediator.Send(update);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("deactivate/{branchId:guid}")]
        public async Task<IActionResult> DeActive([FromRoute] Guid branchId)
        {
            var deActive = new DeactiveBranchCommand(branchId);
            var result = await _mediator.Send(deActive);
            return this.ToActionResult<Guid>(result);
        }

        [HttpPut("activate/{branchId:guid}")]
        public async Task<IActionResult> Active([FromRoute] Guid branchId)
        {
            var active = new ActiveBranchCommand(branchId);
            var result = await _mediator.Send(active);
            return this.ToActionResult<Guid>(result);
        }
    }
}
