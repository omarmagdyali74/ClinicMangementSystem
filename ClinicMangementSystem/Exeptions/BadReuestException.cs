namespace ClinicMangementSystem.Exeptions
{
    public class BadReuestException(string message):AppException(message,StatusCodes.Status400BadRequest)
    {
    }
}
