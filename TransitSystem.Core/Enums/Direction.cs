namespace TransitSystem.Core.Enums;

/// <summary>
/// Hattın yönü. Veritabanında smallint olarak tutulur (0 = gidiş, 1 = dönüş).
/// </summary>
public enum Direction : short
{
    Outbound = 0,
    Return = 1
}
