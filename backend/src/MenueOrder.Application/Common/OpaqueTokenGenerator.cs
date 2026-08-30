using System.Security.Cryptography;

namespace MenueOrder.Application.Common;

/// <summary>Opaque, unguessable random token — used for QR tokens and customer session tokens alike; never derived from or exposing an internal Id.</summary>
public static class OpaqueTokenGenerator
{
    public static string Generate()
    {
        Span<byte> bytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}
