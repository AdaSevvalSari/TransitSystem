namespace TransitSystem.Core.Exceptions;

// İş kuralı hatalarının tabanı; Api bunları ProblemDetails'e çevirir.
public abstract class AppException : Exception
{
    protected AppException(string type, string title, string detail) : base(detail)
    {
        Type = type;
        Title = title;
    }

    // örn. "route_not_found"
    public string Type { get; }

    public string Title { get; }
}
