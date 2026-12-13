namespace TransitSystem.Api.Validators;

internal static class ValidationRules
{
    /// <summary>Haritadaki çizgi rengi, örn. #1976d2.</summary>
    public const string HexColor = "^#[0-9A-Fa-f]{6}$";
}
