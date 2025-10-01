namespace securityExampleStudent_api.Books.Dto
{
    public class GetAllBookDto
    {
        public List<BookResponse> ListBook { get; set; } = new();
    }
}
