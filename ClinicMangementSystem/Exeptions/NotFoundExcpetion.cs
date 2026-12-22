namespace ClinicMangementSystem.Exeptions
{
    public class NotFoundExcpetion : AppException
    {
        public NotFoundExcpetion(string message) : base(message,StatusCodes.Status404NotFound)
        {
        }
    }
}
