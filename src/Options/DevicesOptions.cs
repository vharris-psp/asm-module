using Vt.ModuleSdk;

namespace Asm.Options;

public sealed record DevicesOptions(string? Serial, string? Cursor)
    : IModuleCommandOptions<DevicesOptions>
{
    private static readonly ModuleOptionDefinition<string> SerialOption =
        ModuleOption.String(
            "serial",
            "Show one device by serial number.",
            valueLabel: "SERIAL");

    private static readonly ModuleOptionDefinition<string> CursorOption =
        ModuleOption.String(
            "cursor",
            "Continue the device listing from an opaque page cursor.",
            valueLabel: "CURSOR");

    public static IReadOnlyList<ModuleOptionDefinition> Options { get; } =
        [SerialOption, CursorOption];

    public static ModuleParseResult<DevicesOptions> Bind(ModuleValueCollection values) =>
        ModuleParseResult<DevicesOptions>.Success(new DevicesOptions(
            values.GetOrDefault(SerialOption, string.Empty) is { Length: > 0 } serial
                ? serial
                : null,
            values.GetOrDefault(CursorOption, string.Empty) is { Length: > 0 } cursor
                ? cursor
                : null));
}
