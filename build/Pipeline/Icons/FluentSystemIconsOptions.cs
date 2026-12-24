using System.ComponentModel.DataAnnotations;

namespace Build.Pipeline.Icons;

/// <summary>
///     Represents the options of the Fluent System Icons release that supplies the icon fonts and the symbol table.
/// </summary>
[UsedImplicitly(ImplicitUseKindFlags.Assign, ImplicitUseTargetFlags.Members)]
public sealed class FluentSystemIconsOptions
{
    /// <summary>
    ///     The name of the configuration section that contains the options.
    /// </summary>
    public const string ConfigurationSectionName = "FluentSystemIcons";

    /// <summary>
    ///     Gets or sets the release tag of the <see href="https://github.com/microsoft/fluentui-system-icons">Fluent System Icons</see> repository.
    /// </summary>
    /// <example><c>1.1.347</c>.</example>
    [Required(ErrorMessage = "The FluentSystemIcons:Version setting is required. Set it in build/appsettings.json or as the FluentSystemIcons__Version environment variable.")]
    public string Version { get; set; } = null!;
}
