namespace Assignment04.Exceptions
{
    public class BadRequestException(string message): AppException(message, StatusCodes.Status400BadRequest)
    {
    }
}
