using Build.Pipeline;
using Build.Pipeline.Compilation;
using Build.Pipeline.Formatting;
using Build.Pipeline.Icons;
using Build.Pipeline.Packaging;
using Build.Pipeline.Publishing;
using Build.Pipeline.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var builder = Pipeline.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json");
builder.Configuration.AddUserSecrets<Program>();
builder.Configuration.AddEnvironmentVariables();

builder.Services.AddOptionsWithValidateOnStart<BuildOptions>().Bind(builder.Configuration.GetSection(BuildOptions.ConfigurationSectionName));
builder.Services.AddSingleton<IValidateOptions<BuildOptions>, BuildOptionsValidator>();
builder.Services.AddOptions<NuGetOptions>().Bind(builder.Configuration.GetSection(NuGetOptions.ConfigurationSectionName));
builder.Services.AddOptionsWithValidateOnStart<FluentSystemIconsOptions>().Bind(builder.Configuration.GetSection(FluentSystemIconsOptions.ConfigurationSectionName));
builder.Services.AddSingleton<IValidateOptions<FluentSystemIconsOptions>, FluentSystemIconsOptionsValidator>();

if (args.Length == 0 || args.Contains("compile"))
{
    builder.AddModule<CompileProjectsModule>();
}

if (args.Contains("test"))
{
    builder.AddModule<TestProjectsModule>();
}

if (args.Contains("xaml-verify"))
{
    builder.AddModule<VerifyXamlFormattingModule>();
}

if (args.Contains("xaml-format"))
{
    builder.AddModule<FormatXamlModule>();
}

if (args.Contains("icons"))
{
    builder.AddModule<UpdateFluentSystemIconsModule>();
}

if (args.Contains("pack"))
{
    builder.AddModule<CleanProjectsModule>();
    builder.AddModule<PackProjectModule>();
    builder.AddModule<PackNuGetPackageModule>();
}

if (args.Contains("aot"))
{
    builder.AddModule<VerifyNativeAotModule>();
}

if (args.Contains("release"))
{
    builder.Services.AddOptionsWithValidateOnStart<NuGetOptions>();
    builder.Services.AddSingleton<IValidateOptions<NuGetOptions>, NuGetOptionsValidator>();

    builder.AddModule<PublishNuGetPackageModule>();
    builder.AddModule<PublishGitHubModule>();
}

await builder.RunAsync();
