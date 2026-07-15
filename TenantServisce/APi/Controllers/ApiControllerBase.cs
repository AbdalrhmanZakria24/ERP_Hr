using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TenantServisce.APi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        protected readonly IMediator _mediator;

        protected ApiControllerBase(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}
