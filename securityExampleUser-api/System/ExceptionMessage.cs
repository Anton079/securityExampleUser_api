namespace securityExampleStudent_api.System
{
    public class ExceptionMessage
    {


        //Student
        public const string StudentNotFoundException = "Student nu a fost gasit!";
        public const string StudentAlreadyExistException = " Student deja exista!";

        //Admin
        public const string AdminNotFoundException = "Admin nu a fost gasit!";
        public const string InvalidName = "Nume invalid";

        //Book
        public const string BookNotFoundException = "Cartea nu a fost gasita!";
        public const string BookAlreadyExistException = "Cartea deja exista!";
    }
}
