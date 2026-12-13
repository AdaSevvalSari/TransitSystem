namespace TransitSystem.Core.Exceptions;

/// <summary>
/// İşlem mevcut verilerle çakışıyor, örn. aynı kod zaten var (HTTP 409).
/// </summary>
public class ConflictException : AppException
{
    public ConflictException(string type, string title, string detail) : base(type, title, detail)
    {
    }
}
