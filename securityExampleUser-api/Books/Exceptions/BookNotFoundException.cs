using securityExampleStudent_api.System;

namespace securityExampleStudent_api.Books.Exceptions
{
    public class BookNotFoundException:Exception
    {
        public BookNotFoundException() : base(ExceptionMessage.BookNotFoundException)
        {

        }

        
    }
}
