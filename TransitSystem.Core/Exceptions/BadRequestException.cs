namespace TransitSystem.Core.Exceptions;

// 400
public class BadRequestException : AppException
{
    public BadRequestException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
