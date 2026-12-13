namespace TransitSystem.Core.Exceptions;

/// <summary>
/// İstek geçersiz, örn. olmayan bir yön ya da sıra numarası (HTTP 400).
/// </summary>
public class BadRequestException : AppException
{
    public BadRequestException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
