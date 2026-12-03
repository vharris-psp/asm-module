using System.Text.Json.Serialization;
using VSharp.Validation;

namespace Asm.Options;

internal sealed record AsmConfiguration(
    [property: JsonPropertyName("base-url")] string? BaseUrl,
    [property: JsonPropertyName("token-url")] string? TokenUrl,
    string? Scope,
    [property: JsonPropertyName("page-size")] string? PageSize);

internal sealed class AsmConfigurationValidator : IValidator<AsmConfiguration>
{
    public Task<ValidationResult> ValidateAsync(
        AsmConfiguration value,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var diagnostics = new List<ValidationDiagnostic>();
        ValidateHttpsUrl(
            value.BaseUrl,
            "$.base-url",
            "asm.base_url.invalid",
            "The Apple School Manager API base URL must be an absolute HTTPS URL.",
            diagnostics);
        ValidateHttpsUrl(
            value.TokenUrl,
            "$.token-url",
            "asm.token_url.invalid",
            "The Apple OAuth token endpoint must be an absolute HTTPS URL.",
            diagnostics);
        if (value.Scope is not null && string.IsNullOrWhiteSpace(value.Scope))
        {
            diagnostics.Add(new ValidationDiagnostic(
                "asm.scope.invalid",
                "$.scope",
                "The OAuth scope must be non-empty when supplied.",
                ValidationSeverity.Error));
        }
        if (value.PageSize is not null &&
            (!int.TryParse(value.PageSize, out var pageSize) ||
             pageSize is < 1 or > 1000))
        {
            diagnostics.Add(new ValidationDiagnostic(
                "asm.page_size.invalid",
                "$.page-size",
                "The page size must be an integer from 1 through 1000.",
                ValidationSeverity.Error));
        }

        return Task.FromResult(new ValidationResult(diagnostics));
    }

    private static void ValidateHttpsUrl(
        string? value,
        string path,
        string code,
        string message,
        ICollection<ValidationDiagnostic> diagnostics)
    {
        if (value is null)
        {
            return;
        }
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            diagnostics.Add(new ValidationDiagnostic(
                code,
                path,
                message,
                ValidationSeverity.Error));
        }
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(AsmConfiguration))]
internal sealed partial class AsmJsonContext : JsonSerializerContext;
