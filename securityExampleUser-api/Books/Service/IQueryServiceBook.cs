using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Books.Dto;

namespace securityExampleStudent_api.Books.Service
{
    public interface IQueryServiceBook
    {
        Task<GetAllBookDto> GetAllBooks();
    }
}
