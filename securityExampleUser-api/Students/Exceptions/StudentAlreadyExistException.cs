using securityExampleStudent_api.System;

namespace securityExampleUser_api.Students.Exceptions
{
    public class StudentAlreadyExistException:Exception
    {
        public StudentAlreadyExistException() : base(ExceptionMessage.StudentAlreadyExistException)
        {

        }
    }
}
