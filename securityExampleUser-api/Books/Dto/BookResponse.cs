using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace securityExampleStudent_api.Books.Dto
{
    public class BookResponse
    {

        public string IdStudent { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
