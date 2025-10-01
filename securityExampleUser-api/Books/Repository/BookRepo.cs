using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using securityExampleStudent_api.Books.Dto;
using securityExampleStudent_api.Books.Models;
using securityExampleStudent_api.Data;

namespace securityExampleStudent_api.Books.Repository
{
    public class BookRepo:IBookRepo
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;

        public BookRepo(IMapper mapper, AppDbContext db)
        {
            _mapper = mapper;
            _db = db;
        }

        public async Task<GetAllBookDto> GetAllBooks()
        {
            var books = await _db.Books.ToListAsync();

            var mapped = _mapper.Map<List<BookResponse>>(books);

            return new GetAllBookDto
            {
                ListBook = mapped
            };
        }

        public async Task<BookResponse> CreateBook(BookRequest bookReq)
        {
            var book = _mapper.Map<Book>(bookReq);

            await _db.Books.AddAsync(book);
            await _db.SaveChangesAsync();
            var bookResponse = _mapper.Map<BookResponse>(book);
            return bookResponse;
        }

        public async Task<BookResponse> FindBookByName(string name)
        {
            Book searched = await _db.Books.FirstOrDefaultAsync(m => m.Name == name);

            BookResponse response = _mapper.Map<BookResponse>(searched);

            return response;
        }

        public async Task<BookResponse> DeleteBook(int id)
        {
            Book book = await _db.Books.FindAsync(id);

            BookResponse response = _mapper.Map<BookResponse>(book);

            _db.Remove(book);
            await _db.SaveChangesAsync();

            return response;
        }

        public async Task<BookResponse> FindBookById(int id)
        {
            var exist = await _db.Books.FirstOrDefaultAsync(p => p.Id == id);

            BookResponse response = _mapper.Map<BookResponse>(exist);

            return response;
        }
    }
}
