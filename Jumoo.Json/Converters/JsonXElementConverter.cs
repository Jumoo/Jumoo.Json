using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Linq;

namespace Jumoo.Json.Converters;

/// <summary>
/// A JSON converter for <see cref="XElement"/>.
/// </summary>
public class JsonXElementConverter : JsonConverter<XElement>
{
    /// <summary>
    ///  Reader settings for the XML held in the string value.
    /// </summary>
    /// <remarks>
    ///  <see cref="XElement.Parse(string)"/> processes DTDs. Nothing we serialize carries a
    ///  DOCTYPE, so refuse them rather than expand whatever entities a value declares.
    ///  Whitespace handling matches <see cref="XElement.Parse(string)"/>'s default.
    /// </remarks>
    private static readonly XmlReaderSettings _readerSettings = new()
    {
        DtdProcessing = DtdProcessing.Prohibit,
        XmlResolver = null,
        IgnoreWhitespace = true,
    };

    /// <summary>
    ///  Reads an <see cref="XElement"/> from its string representation.
    /// </summary>
    public override XElement? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var stringReader = new StringReader(reader.GetString() ?? string.Empty);
        using var xmlReader = XmlReader.Create(stringReader, _readerSettings);
        return XElement.Load(xmlReader);
    }

    /// <summary>
    ///  Writes an <see cref="XElement"/> out as a string value.
    /// </summary>
    public override void Write(Utf8JsonWriter writer, XElement value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
