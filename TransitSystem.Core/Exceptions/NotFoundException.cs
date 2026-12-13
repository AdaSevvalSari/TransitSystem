namespace TransitSystem.Core.Exceptions;

/// <summary>
/// İstenen kayıt yok (HTTP 404).
/// </summary>
public class NotFoundException : AppException
{
    public NotFoundException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
