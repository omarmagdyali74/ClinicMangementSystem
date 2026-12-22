namespace ClinicMangementSystem.Exeptions
{
    public class AppException : Exception
    {
        public AppException(string Message,int statusCode):base(Message)
        {
            StatusCode= statusCode;
        }
        public int StatusCode { get; set; }
    }
}
