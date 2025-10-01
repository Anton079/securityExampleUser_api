using AutoMapper;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Books.Exceptions;
using securityExampleStudent_api.Books.Models;
using securityExampleStudent_api.Books.Repository;
using securityExampleUser_api.Books.Exceptions;

namespace securityExampleUser_api.Books.Service
{
    public class CommandServiceBook:ICommandServiceBook
    {
        private readonly IBookRepo _repo;
        private readonly IMapper _mapper;

        public CommandServiceBook(IBookRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<BookResponse> CreateBook(BookRequest request)
        {
            BookResponse verif = await _repo.FindBookByName(request.Name);

            if(verif == null)
            {
                BookResponse response = await _repo.CreateBook(request);

                return response;
            }
            throw new BookAlreadyExistException();
        }

        public async Task<BookResponse> DeleteBook(int id)
        {
            BookResponse verif = await _repo.FindBookById(id);

            if (verif != null)
            {
                BookResponse response = await _repo.DeleteBook(id);

                return response;
            }

            throw new BookNotFoundException();
        }
    }
}
