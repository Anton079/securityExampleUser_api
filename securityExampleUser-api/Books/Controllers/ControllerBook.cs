using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Admins.Service;
using securityExampleStudent_api.Books.Controllers.Interfaces;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Books.Exceptions;
using securityExampleStudent_api.Books.Service;
using securityExampleUser_api.Books.Service;

namespace securityExampleStudent_api.Books.Controllers
{
    public class ControllerBook : ControllerAPIBook
    {
        private readonly IQueryServiceBook _query;
        private readonly ICommandServiceBook _command;

        public ControllerBook(IQueryServiceBook service, ICommandServiceBook command)
        {
            _query = service;
            _command = command;
        }

        public override async Task<ActionResult<GetAllBookDto>> GetAllBook()
        {
            try
            {
                var books = await _query.GetAllBooks();
                return Ok(books);
            }catch(BookNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public override async Task<ActionResult<BookResponse>> CreateBook([FromBody] BookRequest request)
        {
            try
            {
                var books = await _command.CreateBook(request);
                return Ok(books);
            }
            catch (BookNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        public override async Task<ActionResult<BookResponse>> DeleteBook(int id)
        {
            try
            {
                var book = await _command.DeleteBook(id);
                return Ok(book);
            }
            catch (BookNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
