using System.Globalization;
using System.Text;

namespace LookupFoundation.UI.Avalonia.Playground.Markup;

/// <summary>
///     Provides methods that write the XAML of an example from its current options.
/// </summary>
[PublicAPI]
public static class XamlSnippet
{
    /// <summary>
    ///     The largest number of attributes that <see cref="WriteElement" /> writes on the line of the element name.
    /// </summary>
    private const int MaximumInlineAttributeCount = 2;

    /// <summary>
    ///     The indentation of one nesting level, for an attribute on its own line and for the content of an element.
    /// </summary>
    private const string Indentation = "    ";

    /// <summary>
    ///     The line feed that ends each line on every platform.
    /// </summary>
    private const char LineBreak = '\n';

    /// <summary>
    ///     Writes an element with the attributes that have a value.
    /// </summary>
    /// <param name="tag">The name of the element, with its namespace prefix.</param>
    /// <param name="attributes">The attributes in their order in the element.</param>
    /// <param name="content">The XAML of each child element in its order in the element. Without a child element, the element is empty.</param>
    /// <returns>The XAML of the element.</returns>
    /// <exception cref="ArgumentException"><paramref name="tag" /> is <see langword="null" />, empty, or white space.</exception>
    /// <remarks>
    ///     <para>
    ///         An element with three or more attributes places each attribute on its own indented line.
    ///         The method omits an attribute with a <see langword="null" /> value and a <see langword="null" /> child element.
    ///         The method indents the content one level under the element.
    ///         Each line ends with a line feed on every platform.
    ///     </para>
    ///     <para>
    ///         The method escapes the ampersand, the quotation mark, and the less-than sign of a value.
    ///         A markup extension, such as <c>{Binding Path}</c>, passes unchanged.
    ///     </para>
    /// </remarks>
    /// <example>
    ///     <c>WriteElement("Button", [("Content", "Save"), ("IsEnabled", null)])</c> returns <c>&lt;Button Content="Save" /&gt;</c>.
    /// </example>
    public static string WriteElement(string tag, IEnumerable<(string Name, string? Value)> attributes, params IEnumerable<string?> content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tag);
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(content);

        var assignments = attributes
            .Where(attribute => attribute.Value is not null)
            .Select(attribute => $"{attribute.Name}=\"{Escape(attribute.Value!)}\"")
            .ToList();

        var builder = new StringBuilder();

        if (assignments.Count <= MaximumInlineAttributeCount)
        {
            builder.Append(string.Join(separator: ' ', [$"<{tag}", .. assignments]));
        }
        else
        {
            builder.Append('<').Append(tag);

            foreach (var assignment in assignments)
            {
                builder.Append(LineBreak).Append(Indentation).Append(assignment);
            }
        }

        var children = content.OfType<string>().ToList();
        if (children.Count == 0)
        {
            return builder.Append(" />").ToString();
        }

        builder.Append('>').Append(LineBreak);

        foreach (var line in children.SelectMany(child => child.Split('\n')))
        {
            builder.Append(Indentation).Append(line.TrimEnd('\r')).Append(LineBreak);
        }

        return builder.Append("</").Append(tag).Append('>').ToString();
    }

    /// <summary>
    ///     Creates an attribute that <see cref="WriteElement" /> omits when the value is the default.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the attribute.</param>
    /// <param name="value">The current value of the option.</param>
    /// <param name="defaultValue">The value the element has without the attribute.</param>
    /// <returns>The attribute with the value in the invariant culture, or with <see langword="null" /> for the default value.</returns>
    /// <example>
    ///     <c>Attribute("IsEnabled", false, defaultValue: true)</c> returns the attribute <c>IsEnabled="False"</c>.
    /// </example>
    public static (string Name, string? Value) Attribute<T>(string name, T value, T defaultValue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var isOmitted = value is null || EqualityComparer<T>.Default.Equals(value, defaultValue);

        return (name, isOmitted ? null : Convert.ToString(value, CultureInfo.InvariantCulture));
    }

    private static string Escape(string value)
    {
        return value
            .Replace("&", "&amp;")
            .Replace("\"", "&quot;")
            .Replace("<", "&lt;");
    }
}
