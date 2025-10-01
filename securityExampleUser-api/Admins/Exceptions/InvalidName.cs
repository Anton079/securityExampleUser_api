using securityExampleStudent_api.System;

namespace securityExampleUser_api.Admins.Exceptions
{
    public class InvalidName:Exception
    {
        public InvalidName(): base(ExceptionMessage.InvalidName) { }
    }
}
