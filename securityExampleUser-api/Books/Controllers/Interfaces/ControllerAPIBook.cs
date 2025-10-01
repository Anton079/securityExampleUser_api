using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Students.Dto;

namespace securityExampleStudent_api.Books.Controllers.Interfaces
{
    [ApiController]
    [Route("api/v1/books/")]
    public abstract class ControllerAPIBook : ControllerBase
    {
        [HttpGet("allBooks")]
        [Authorize(Policy = "Read")]
        [ProducesResponseType(statusCode: 200, type: typeof(GetAllBookDto))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<GetAllBookDto>> GetAllBook();

        [HttpPost("createBook")]
        [Authorize(Policy = "Write")]
        [ProducesResponseType(statusCode: 200, type: typeof(BookResponse))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<BookResponse>> CreateBook([FromBody] BookRequest request);

        [HttpDelete("deleteBook/{id}")]
        [Authorize(Policy = "Write")]
        [ProducesResponseType(statusCode: 200, type: typeof(BookResponse))]
        [ProducesResponseType(statusCode: 400, type: typeof(string))]
        public abstract Task<ActionResult<BookResponse>> DeleteBook(int id);
    }
}
