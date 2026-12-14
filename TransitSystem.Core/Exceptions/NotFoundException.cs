namespace TransitSystem.Core.Exceptions;

// 404
public class NotFoundException : AppException
{
    public NotFoundException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
