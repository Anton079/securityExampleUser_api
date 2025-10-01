using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Admins.Controllers.Inerfaces;
using securityExampleStudent_api.Admins.Dto;
using securityExampleStudent_api.Admins.Models;
using securityExampleStudent_api.Admins.Service;
using securityExampleUser_api.Admins.Dto;
using securityExampleUser_api.Admins.Exceptions;

namespace securityExampleStudent_api.Admins.Controllers
{
    [ApiController]
    [Route("api/v1/[Controller]")]
    public class ControllerAdmin:ControllerAPIAdmin
    {
        private readonly ICommandServiceAdmin _command;

        public ControllerAdmin(ICommandServiceAdmin command)
        {
            _command = command;
        }

        private static DtoAdminView MapToDto(Admin a)
        {
            return new DtoAdminView
            {
                Id = a.Id,
                UserName = a.UserName,
                Role = a.Role,
                Email = a.Email
            };
        }

        public override async Task<ActionResult<DtoAdminView>> CreateAdmin([FromBody] AdminCreateRequest request)
        {
            try
            {
                var admin = new Admin
                {
                    UserName = request.UserName,
                    Email = request.Email,
                    Password = request.Password
                };
                var created = await _command.CreateAdmin(admin);
                return Ok(MapToDto(created));
            }catch(InvalidName ex)
            {
                return BadRequest(ex.Message);
            }
        }




    }
}
