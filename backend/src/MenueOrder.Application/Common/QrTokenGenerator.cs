using System.Security.Cryptography;

namespace MenueOrder.Application.Common;

/// <summary>Opaque, unguessable per-table QR token — never derived from or exposing the Table's internal Id.</summary>
public static class QrTokenGenerator
{
    public static string Generate()
    {
        Span<byte> bytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}
