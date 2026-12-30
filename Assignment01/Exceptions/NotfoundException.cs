namespace Assignment04.Exceptions
{
    public class NotfoundException: AppException
    {
        public NotfoundException(string message): base(message, StatusCodes.Status404NotFound)
        {
            
        }
    }
}
