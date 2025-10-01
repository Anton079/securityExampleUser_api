using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using securityExampleUser_api.Admins.Dto;

namespace securityExampleStudent_api.Admins.Controllers.Inerfaces
{
    [ApiController]
    [Route("api/v1/admins/")]
    public abstract class ControllerAPIAdmin:ControllerBase
    {
        [HttpPost("create")]
        [AllowAnonymous]
        [ProducesResponseType(statusCode: 201, type: typeof(DtoAdminView))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<DtoAdminView>> CreateAdmin([FromBody] AdminCreateRequest request);
    }
}
