using Asm.Commands;
using Vt.ModuleSdk;

namespace Asm.Options;

public static class ModuleSettings
{
    public static ModuleApplication CreateApplication() =>
        ModuleApplication
            .Create("asm", "Apple School Manager")
            .OperationEvents()
            .ConfigurationValidation(
                "asm/configuration/v1",
                new AsmConfigurationValidator(),
                AsmJsonContext.Default.AsmConfiguration)
            .Setting(
                "base-url",
                "Apple School Manager API base URL",
                required: false,
                defaultValue: "https://api-school.apple.com")
            .Setting(
                "token-url",
                "Apple account OAuth token endpoint",
                required: false,
                defaultValue: "https://account.apple.com/auth/oauth2/token")
            .Setting(
                "scope",
                "OAuth scope requested for the API session",
                required: false,
                defaultValue: "school.api")
            .Setting(
                "page-size",
                "Devices requested per API page (1-1000)",
                required: false,
                defaultValue: "100")
            .Secret(
                "ASM_CLIENT_ID",
                "Apple School Manager API client id",
                required: false)
            .Secret(
                "ASM_KEY_ID",
                "Apple School Manager API key id",
                required: false)
            .Secret(
                "ASM_PRIVATE_KEY",
                "Apple School Manager API private key (PEM)",
                required: false)
            .Default("Apple School Manager module is ready. Try 'vt asm devices'.")
            .Command<DevicesCommand, DevicesOptions>()
            .Command<TestCommand, TestOptions>();
}
