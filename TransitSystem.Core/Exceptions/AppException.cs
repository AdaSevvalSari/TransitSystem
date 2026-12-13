namespace TransitSystem.Core.Exceptions;

/// <summary>
/// İş kuralı hatalarının ortak tabanı. Api katmanı bu hataları ProblemDetails formatına çevirir
/// (type, title, status, detail).
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string type, string title, string detail) : base(detail)
    {
        Type = type;
        Title = title;
    }

    /// <summary>Hatanın kısa kodu, örn. "route_not_found".</summary>
    public string Type { get; }

    /// <summary>Kullanıcıya gösterilecek kısa başlık.</summary>
    public string Title { get; }
}
