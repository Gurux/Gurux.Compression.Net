# Gurux.Compression.Net

Gurux.Compression.Net compresses and decompresses binary data using V.44.
Use it when exchanging data with a device or application that supports V.44.
Text can be compressed by encoding it into bytes first.

The library targets .NET 9, .NET 10 and .NET 11.

## Install

Add the package to your application when it is available from your configured NuGet feed:

```bash
dotnet add package Gurux.Compression.Net
```

## Compress and decompress

```csharp
using System.Text;
using Gurux.Compression;

byte[] original = Encoding.UTF8.GetBytes("Hello, hello, hello!");
byte[] compressed = new GXV44Encoder().Compress(original);
byte[] restored = new GXV44Decoder().Decompress(compressed);
string text = Encoding.UTF8.GetString(restored);
```

Both sides must use matching options. Configure them when needed:

```csharp
var options = new GXv44Options
{
    HistoryLimit = 3072,
    MaxCodewords = 1024
};
var encoder = new GXV44Encoder(options);
var decoder = new GXV44Decoder(options);
```

## Independent packets (DLMS/COSEM)

Select Packet mode when each PDU must be compressed and decompressed independently:

```csharp
using Gurux.Compression.Enums;

var options = new GXv44Options { Mode = CompressionMode.Packet };
var encoder = new GXV44Encoder(options);
var decoder = new GXV44Decoder(options);
byte[] compressedPdu = encoder.Compress(pdu);
byte[] restoredPdu = decoder.Decompress(compressedPdu);
```

Each call handles one complete packet with a fresh dictionary and ends with FLUSH
and zero padding. Packets can be decoded in any order, including with a fresh
decoder. When the dictionary fills, existing strings remain usable and no new
entries are added. Packet mode does not emit REINIT. Its decoder rejects REINIT,
missing FLUSH, invalid padding and any bytes following the packet's terminal FLUSH.

`HistoryLimit` applies only to Stream mode. Packet mode retains the entire packet
as history. The `Stream` overloads also process one packet per call; packet
encoding buffers all remaining input, so pass a stream limited to one PDU.
Packet boundaries refer to DLMS PDUs rather than individual HDLC fragments.

`Mode` defaults to `CompressionMode.Packet`. Set `Mode = CompressionMode.Stream`
explicitly to use bounded history and REINIT controls.
Other option defaults remain unchanged; both peers must use matching dictionary,
string-length and bit-width settings. The caller handles DLMS framing, encryption
and signaling whether a PDU is compressed. The encoder always returns compressed
data; choosing to send the original PDU when compression increases its size is
the caller's responsibility.

## Files and streams

```csharp
using var source = File.OpenRead("input.bin");
using var destination = File.Create("input.v44");
var options = new GXv44Options { Mode = CompressionMode.Stream };
new GXV44Encoder(options).Compress(source, destination);
```

Use `new GXV44Decoder(options).Decompress(source, destination)` with the same
Stream options to restore the compressed stream.
The component leaves both streams open. Use separate input and output streams.
Instances must be used by one operation at a time.

Optional `OnTrace` callbacks expose compressed data as a bit string such as
`"100011"`. Without a callback, no trace bit string is created.

## License

This software is available under either of the following licenses:

- **Open-source license:** GNU General Public License, version 2 only
  (GPL-2.0-only). See [LICENSE](LICENSE) for the full license text.
- **Commercial license:** Available from Gurux Ltd under a separate
  written agreement. This option allows use under the terms of that
  agreement instead of GPL-2.0-only.

A valid commercial license is required to use the commercial licensing
option. See [Gurux Commercial License Notice](LICENSES/LicenseRef-Gurux-Commercial.txt).

For commercial licensing inquiries, [contact Gurux Ltd](https://www.gurux.fi/).
