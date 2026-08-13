using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TenantServisce.Application.DTOs.Commend;
namespace TenantServisce.APi.Controllers
{
    [Route("api/Tenant/[controller]")]
    [ApiController]
    public class TenantController : ApiControllerBase
    {
        public TenantController(IMediator mediator) : base(mediator)
        {
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllTenantQuery());

            return this.ToActionResult<IReadOnlyList<GetTenantDto>>(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById([FromRoute]Guid id)
        {
            var result = await _mediator.Send(new GetOneQuery(id));

            return this.ToActionResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTenantCommend command)
        {
            var result = await _mediator.Send(command);

            return this.ToActionResult(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update([FromBody] UpdateTenantRequest update, [FromRoute] Guid id)
        {
            var UpdateCommand = new UpdateTenantCommand(id, update.Name, update.Code, update.LogoUrl);
         
            var result = await _mediator.Send(UpdateCommand);

            return this.ToActionResult(result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var DeleteCommand = new DeleteTenantCommand(id);
         
            var result = await _mediator.Send(DeleteCommand);

            return this.ToActionResult(result);
        }
    }
}
