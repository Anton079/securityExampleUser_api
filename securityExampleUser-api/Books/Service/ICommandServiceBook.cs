using securityExampleStudent_api.Books.Dto;

namespace securityExampleUser_api.Books.Service
{
    public interface ICommandServiceBook
    {
        Task<BookResponse> CreateBook(BookRequest request);
        Task<BookResponse> DeleteBook(int id);
    }
}
