using Avalonia.Controls.Templates;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Inspection;

namespace LookupFoundation.UI.Avalonia.Playground.SampleData;

/// <summary>
///     Contains the value that the state matrix of the value templates shows.
/// </summary>
[PublicAPI]
public static class StateValues
{
    /// <summary>
    ///     Gets the template of a link to an object.
    /// </summary>
    /// <remarks>The template builds the link immediately, and the matrix finds the button of the link in it.</remarks>
    public static IDataTemplate LinkTemplate { get; } = new FuncDataTemplate<object>(static (_, _) => new ValueTemplates().Build(new LinkValue { Name = "Entrance door", Detail = "Product", Command = new RelayCommand(static () => { }) }));
}
