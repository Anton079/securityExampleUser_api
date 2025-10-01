using securityExampleStudent_api.System;

namespace securityExampleUser_api.Books.Exceptions
{
    public class BookAlreadyExistException:Exception
    {
        public BookAlreadyExistException() : base(ExceptionMessage.BookAlreadyExistException)
        {

        }
    }
}
