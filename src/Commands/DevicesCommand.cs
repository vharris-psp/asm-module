using Asm.Options;
using VSharp.Asm;
using Vt.ModuleSdk;

namespace Asm.Commands;

public sealed class DevicesCommand : ModuleCommand<DevicesOptions>
{
    private static readonly HttpClient Http = new();

    public override ModuleCommandInfo Info { get; } = new(
        "devices",
        "Browse the organization's Apple School Manager device inventory.",
        ModuleCommandState.Implemented,
        ModuleResponseKind.Table);

    public override async ValueTask<ModuleCommandOutcome> ExecuteAsync(
        ModuleContext context,
        DevicesOptions options)
    {
        var client = CreateClient(context);
        if (options.Serial is { } serial)
        {
            return await ShowAsync(client, serial);
        }
        return await ListAsync(context, client, options.Cursor);
    }

    private static async ValueTask<ModuleCommandOutcome> ListAsync(
        ModuleContext context,
        AppleSchoolManagerClient client,
        string? cursor)
    {
        var pageSize = int.TryParse(
            context.Configuration.GetValueOrDefault("page-size"),
            out var configured) && configured is >= 1 and <= 1000
                ? configured
                : 100;
        var page = await client.ListOrgDevicesAsync(pageSize, cursor);
        var rows = page.Devices
            .Select(device => new ModuleTableRow(
                device.SerialNumber,
                [
                    device.SerialNumber,
                    device.Model,
                    device.ProductFamily,
                    device.Status,
                ],
                ["devices", "--serial", device.SerialNumber]))
            .ToList();
        if (page.NextCursor is { } next)
        {
            rows.Add(new ModuleTableRow(
                "next-page",
                ["→ Next page…", string.Empty, string.Empty, string.Empty],
                ["devices", "--cursor", next]));
        }
        return ModuleCommandResult.Render(new ModuleTableResponse(
            $"Apple School Manager — Devices ({rows.Count - (page.NextCursor is null ? 0 : 1)})",
            ["SERIAL", "MODEL", "FAMILY", "STATUS"],
            rows));
    }

    private static async ValueTask<ModuleCommandOutcome> ShowAsync(
        AppleSchoolManagerClient client,
        string serial)
    {
        var device = await client.GetOrgDeviceAsync(serial);
        if (device is null)
        {
            return ModuleCommandResult.Fail(
                $"Apple School Manager has no device '{serial}'.");
        }
        return ModuleCommandResult.Render(new ModuleTableResponse(
            $"Device {device.SerialNumber}",
            ["FIELD", "VALUE"],
            [
                new ModuleTableRow("serial", ["Serial number", device.SerialNumber]),
                new ModuleTableRow("model", ["Model", device.Model]),
                new ModuleTableRow("family", ["Product family", device.ProductFamily]),
                new ModuleTableRow("type", ["Product type", device.ProductType]),
                new ModuleTableRow("status", ["Status", device.Status]),
                new ModuleTableRow("server", ["Assigned MDM server", device.AssignedServerId ?? "—"]),
                new ModuleTableRow("order", ["Order number", device.OrderNumber ?? "—"]),
                new ModuleTableRow("added", [
                    "Added to organization",
                    device.AddedToOrgAt?.ToString("yyyy-MM-dd HH:mm 'UTC'") ?? "—",
                ]),
                new ModuleTableRow("back", ["← Back to device list", string.Empty], ["devices"]),
            ]));
    }

    private static AppleSchoolManagerClient CreateClient(ModuleContext context) =>
        new(
            Http,
            new AppleSchoolManagerCredentials(
                context.RequireSecret("ASM_CLIENT_ID"),
                context.RequireSecret("ASM_KEY_ID"),
                context.RequireSecret("ASM_PRIVATE_KEY")),
            context.Configuration.GetValueOrDefault(
                "base-url", AppleSchoolManagerClient.DefaultBaseUrl),
            context.Configuration.GetValueOrDefault(
                "token-url", AppleSchoolManagerClient.DefaultTokenUrl),
            context.Configuration.GetValueOrDefault(
                "scope", AppleSchoolManagerClient.DefaultScope));
}
