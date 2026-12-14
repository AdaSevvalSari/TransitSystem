namespace TransitSystem.Core.Exceptions;

// 409
public class ConflictException : AppException
{
    public ConflictException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
