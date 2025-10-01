using securityExampleStudent_api.System;

namespace securityExampleStudent_api.Admins.Exceptions
{
    public class AdminNotFoundException:Exception
    {
        public AdminNotFoundException() : base(ExceptionMessage.AdminNotFoundException)
        {

        }
    }
}
