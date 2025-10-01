using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Exceptions;
using securityExampleStudent_api.Students.Serivce;
using securityExampleUser_api.Students.Exceptions;
using System.Runtime.CompilerServices;
using System.Windows.Input;


namespace securityExampleStudent_api.Students.Controllers
{
    [ApiController]
    [Route("api/v1[Controller]")]
    [Authorize] 
    public class ControllerStudent : ControllerBase
    {
        private readonly ICommandServiceStudent _command;
        private readonly IQueryServiceStudent _query;

        public ControllerStudent(ICommandServiceStudent command, IQueryServiceStudent query)
        {
            _command = command;
            _query = query;
        }

        [HttpGet("getAllUsers")]
        public async Task<ActionResult<List<GetAllStudentDto>>> GetAllAsync()
        {
            try
            {
                GetAllStudentDto result = await _query.GetAllAsync();
                return Ok(result);
            }
            catch (StudentNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("createStudent")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudentResponse>> CreateStudent([FromBody] CreateRequestStudent request)
        {
            try
            {
                StudentResponse result = await _command.CreateStudent(request);
                return Ok(result);
            }
            catch (StudentAlreadyExistException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("deleteStudent/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StudentResponse>> DeleteStudent(string id)
        {
            try
            {
                var result = await _command.DeleteStudent(id);
                return Ok(result);
            }
            catch (StudentNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}
