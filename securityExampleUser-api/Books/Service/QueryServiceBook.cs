using Microsoft.AspNetCore.Mvc;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Books.Exceptions;
using securityExampleStudent_api.Books.Repository;

namespace securityExampleStudent_api.Books.Service
{
    public class QueryServiceBook: IQueryServiceBook
    {
        private readonly IBookRepo _repo;

        public QueryServiceBook(IBookRepo repo)
        {
            _repo = repo;
        }

        public async Task<GetAllBookDto> GetAllBooks()
        {
            GetAllBookDto exist = await _repo.GetAllBooks();

            if(exist != null)
            {
                return exist;
            }

            throw new BookNotFoundException();
        }
    }
}
