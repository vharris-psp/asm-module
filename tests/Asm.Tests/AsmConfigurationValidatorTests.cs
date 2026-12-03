using Asm.Options;

namespace Asm.Tests;

public sealed class AsmConfigurationValidatorTests
{
    [Fact]
    public async Task ValidateAsync_AcceptsAbsentOptionalOverrides()
    {
        var result = await new AsmConfigurationValidator().ValidateAsync(
            new AsmConfiguration(null, null, null, null));

        Assert.True(result.IsValid);
        Assert.Empty(result.Diagnostics);
    }

    [Fact]
    public async Task ValidateAsync_ReportsStableDiagnosticsForInvalidOverrides()
    {
        var result = await new AsmConfigurationValidator().ValidateAsync(
            new AsmConfiguration(
                "http://api-school.apple.com",
                "not-a-url",
                " ",
                "1001"));

        Assert.False(result.IsValid);
        Assert.Equal(
            [
                "asm.base_url.invalid",
                "asm.token_url.invalid",
                "asm.scope.invalid",
                "asm.page_size.invalid",
            ],
            result.Diagnostics.Select(diagnostic => diagnostic.Code));
    }
}
