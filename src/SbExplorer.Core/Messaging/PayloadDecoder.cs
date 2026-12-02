using System.IO.Compression;

namespace SbExplorer.Core.Messaging;

/// <summary>How a message body is compressed, so it can be shown as text.</summary>
public enum PayloadDecompression
{
    None,
    GZip,
    Deflate,
}

public static class PayloadDecoder
{
    /// <summary>Decompressed output beyond this is refused, so a small hostile payload can't exhaust memory.</summary>
    public const int MaxDecompressedBytes = 64 * 1024 * 1024;

    public static IReadOnlyList<PayloadDecompression> Options { get; } = Enum.GetValues<PayloadDecompression>();

    /// <summary>Returns false (and the input unchanged) when the body isn't valid data for <paramref name="mode"/>.</summary>
    public static bool TryDecompress(ReadOnlyMemory<byte> body, PayloadDecompression mode, out ReadOnlyMemory<byte> result)
    {
        result = body;
        if (mode == PayloadDecompression.None || body.IsEmpty)
        {
            return false;
        }

        try
        {
            using var input = new MemoryStream(body.ToArray());
            using Stream decoder = mode == PayloadDecompression.GZip
                ? new GZipStream(input, CompressionMode.Decompress)
                : new DeflateStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            var buffer = new byte[81920];
            int read;
            while ((read = decoder.Read(buffer, 0, buffer.Length)) > 0)
            {
                if (output.Length + read > MaxDecompressedBytes)
                {
                    return false;
                }

                output.Write(buffer, 0, read);
            }

            result = output.ToArray();
            return true;
        }
        catch (Exception e) when (e is InvalidDataException or IOException or NotSupportedException)
        {
            return false;
        }
    }
}
