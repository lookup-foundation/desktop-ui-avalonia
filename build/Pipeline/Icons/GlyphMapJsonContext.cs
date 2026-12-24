using System.Text.Json.Serialization;

namespace Build.Pipeline.Icons;

/// <summary>
///     Provides JSON serialization metadata for the glyph maps that Fluent System Icons publishes next to its fonts.
/// </summary>
/// <remarks>A glyph map is an object whose property names are glyph names and whose values are code points.</remarks>
[JsonSerializable(typeof(Dictionary<string, int>))]
internal sealed partial class GlyphMapJsonContext : JsonSerializerContext;
