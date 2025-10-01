using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Books.Dto;

namespace securityExampleStudent_api.Books.Repository
{
    public interface IBookRepo
    {
        Task<GetAllBookDto> GetAllBooks();
        Task<BookResponse> CreateBook(BookRequest bookReq);
        Task<BookResponse> FindBookByName(string name);
        Task<BookResponse> DeleteBook(int id);
        Task<BookResponse> FindBookById(int id);
    }
}
