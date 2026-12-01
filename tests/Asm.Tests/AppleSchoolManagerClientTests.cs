using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using VSharp.Asm;
using Xunit;

namespace Asm.Tests;

public sealed class AppleSchoolManagerClientTests
{
    [Fact]
    public void CreateClientAssertion_ProducesVerifiableEs256Jwt()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var credentials = new AppleSchoolManagerCredentials(
            "CLIENT-1", "KEY-1", key.ExportECPrivateKeyPem());
        var issuedAt = DateTimeOffset.FromUnixTimeSeconds(1_800_000_000);

        var jwt = AppleClientAssertion.Create(
            credentials,
            AppleSchoolManagerClient.DefaultAssertionAudience,
            issuedAt,
            TimeSpan.FromMinutes(5),
            "assertion-1");

        var parts = jwt.Split('.');
        Assert.Equal(3, parts.Length);
        var header = JsonDocument.Parse(FromBase64Url(parts[0])).RootElement;
        Assert.Equal("ES256", header.GetProperty("alg").GetString());
        Assert.Equal("KEY-1", header.GetProperty("kid").GetString());
        var claims = JsonDocument.Parse(FromBase64Url(parts[1])).RootElement;
        Assert.Equal("CLIENT-1", claims.GetProperty("sub").GetString());
        Assert.Equal("CLIENT-1", claims.GetProperty("iss").GetString());
        Assert.Equal(1_800_000_000, claims.GetProperty("iat").GetInt64());
        Assert.Equal(1_800_000_300, claims.GetProperty("exp").GetInt64());
        Assert.True(key.VerifyData(
            Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}"),
            FromBase64Url(parts[2]),
            HashAlgorithmName.SHA256));
    }

    [Fact]
    public void ParseDevicePage_ReadsDevicesAndNextCursor()
    {
        using var document = JsonDocument.Parse("""
            {
              "data": [
                {
                  "id": "ABC123",
                  "attributes": {
                    "serialNumber": "ABC123",
                    "deviceModel": "MacBook Air (M3)",
                    "productFamily": "Mac",
                    "productType": "Mac15,12",
                    "status": "ASSIGNED",
                    "orderNumber": "ORDER-9",
                    "addedToOrgDateTime": "2026-01-02T03:04:05Z"
                  },
                  "relationships": {
                    "assignedServer": { "data": { "id": "MDM-1", "type": "mdmServers" } }
                  }
                }
              ],
              "links": {
                "next": "https://api-school.apple.com/v1/orgDevices?limit=100&cursor=abc%3D%3D"
              }
            }
            """);

        var page = AppleSchoolManagerClient.ParseDevicePage(document);

        var device = Assert.Single(page.Devices);
        Assert.Equal("ABC123", device.SerialNumber);
        Assert.Equal("MacBook Air (M3)", device.Model);
        Assert.Equal("Mac", device.ProductFamily);
        Assert.Equal("ASSIGNED", device.Status);
        Assert.Equal("MDM-1", device.AssignedServerId);
        Assert.Equal("ORDER-9", device.OrderNumber);
        Assert.Equal(new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero), device.AddedToOrgAt);
        Assert.Equal("abc==", page.NextCursor);
    }

    [Fact]
    public void ParseDevicePage_WithoutNextLinkHasNoCursor()
    {
        using var document = JsonDocument.Parse("""{ "data": [], "links": {} }""");

        var page = AppleSchoolManagerClient.ParseDevicePage(document);

        Assert.Empty(page.Devices);
        Assert.Null(page.NextCursor);
    }

    private static byte[] FromBase64Url(string value)
    {
        var padded = value.Replace('-', '+').Replace('_', '/');
        padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
        return Convert.FromBase64String(padded);
    }
}
