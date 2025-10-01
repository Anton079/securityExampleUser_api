using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Students.Dto;
using securityExampleStudent_api.Students.Models;

namespace securityExampleStudent_api.Students.Controllers.Interfaces
{
    [ApiController]
    [Route("api/v1/students/")]
    [Route("api/v1/ControllerStudents/")]
    public abstract class ControllerAPIStudent:ControllerBase
    {

        [HttpGet("getALlUser")]
        [Authorize(Policy = "Read")]
        [ProducesResponseType(statusCode: 200, type: typeof(List<Student>))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<List<GetAllStudentDto>>> GetAllAsync();

        [HttpGet("createStudent")]
        [Authorize(Policy = "Write")]
        [ProducesResponseType(statusCode: 200, type: typeof(Student))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<CreateRequestStudent>> CreateStudnet();

    }
}
