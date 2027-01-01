using System.Collections.ObjectModel;
using Avalonia.Media;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Represents the brushes of an <see cref="AlternatingPanel" />.
/// </summary>
[PublicAPI]
public sealed class BrushCollection : Collection<IBrush>;
