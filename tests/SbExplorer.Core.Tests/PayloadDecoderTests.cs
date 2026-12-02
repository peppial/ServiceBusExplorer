using System.IO.Compression;
using System.Text;
using SbExplorer.Core.Messaging;

namespace SbExplorer.Core.Tests;

public class PayloadDecoderTests
{
    private static byte[] Compress(string text, bool gzip)
    {
        using var output = new MemoryStream();
        using (Stream stream = gzip ? new GZipStream(output, CompressionMode.Compress) : new DeflateStream(output, CompressionMode.Compress))
        {
            stream.Write(Encoding.UTF8.GetBytes(text));
        }

        return output.ToArray();
    }

    [Theory]
    [InlineData(PayloadDecompression.GZip, true)]
    [InlineData(PayloadDecompression.Deflate, false)]
    public void Round_trips(PayloadDecompression mode, bool gzip)
    {
        Assert.True(PayloadDecoder.TryDecompress(Compress("hello", gzip), mode, out var result));
        Assert.Equal("hello", Encoding.UTF8.GetString(result.Span));
    }

    [Theory]
    [InlineData(PayloadDecompression.None)]
    [InlineData(PayloadDecompression.GZip)]
    [InlineData(PayloadDecompression.Deflate)]
    public void Invalid_or_unselected_returns_false_with_the_input_unchanged(PayloadDecompression mode)
    {
        var body = "not compressed"u8.ToArray();
        Assert.False(PayloadDecoder.TryDecompress(body, mode, out var result));
        Assert.Equal(body, result.ToArray());
    }

    [Fact]
    public void Refuses_output_over_the_cap()
    {
        var huge = Compress(new string('a', PayloadDecoder.MaxDecompressedBytes + 1), gzip: true);
        Assert.False(PayloadDecoder.TryDecompress(huge, PayloadDecompression.GZip, out _));
    }
}
