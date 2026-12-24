using Microsoft.Extensions.Options;

namespace Build.Pipeline.Icons;

/// <summary>
///     Represents the validator of the options of the Fluent System Icons release.
/// </summary>
[OptionsValidator]
internal sealed partial class FluentSystemIconsOptionsValidator : IValidateOptions<FluentSystemIconsOptions>;
