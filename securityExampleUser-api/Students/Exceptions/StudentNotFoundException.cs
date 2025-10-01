using securityExampleStudent_api.System;

namespace securityExampleStudent_api.Students.Exceptions
{
    public class StudentNotFoundException:Exception
    {
        public StudentNotFoundException() : base(ExceptionMessage.StudentNotFoundException)
        {

        }
    }
}
