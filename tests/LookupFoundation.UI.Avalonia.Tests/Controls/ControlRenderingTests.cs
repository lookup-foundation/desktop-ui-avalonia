using System.Reflection;
using System.Reflection.Emit;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Logging;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Controls;
using LookupFoundation.UI.Avalonia.Logging;
using LookupFoundation.UI.Avalonia.Tests.Logging;
using Microsoft.Extensions.Logging;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ControlRenderingTests
{
    [Test]
    [MethodDataSource(nameof(LibraryControlTypes))]
    public async Task Show_EachLibraryControl_RendersWithoutAWarning(Type controlType)
    {
        // Arrange
        var control = (Control)Activator.CreateInstance(controlType)!;

        // A closed info bar is hidden and renders nothing
        if (control is InfoBar infoBar)
        {
            infoBar.IsOpen = true;
        }

        var loggerFactory = new RecordingLoggerFactory(LogLevel.Warning);
        var previousSink = Logger.Sink;
        Logger.Sink = new LoggerFactoryLogSink(loggerFactory);

        // Act
        try
        {
            using var window = ControlWindow.Show(control);
            window.Capture();
        }
        finally
        {
            Logger.Sink = previousSink;
        }

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(loggerFactory.Entries.Select(entry => entry.Message)).IsEmpty();
            if (control is TemplatedControl)
            {
                await Assert.That(control.GetVisualChildren()).IsNotEmpty().Because("a style of the library templates every templated control");
            }
        }
    }

    [Test]
    [MethodDataSource(nameof(UnsealedTemplatedControlTypes))]
    public async Task Show_DerivedLibraryControl_TakesTheThemeOfTheBase(Type controlType)
    {
        // Arrange
        var baseControl = (TemplatedControl)Activator.CreateInstance(controlType)!;
        var derivedControl = (TemplatedControl)Activator.CreateInstance(CreateDerivedType(controlType))!;

        // Act
        using var window = ControlWindow.Show(new StackPanel { Children = { baseControl, derivedControl } });

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(derivedControl.Template).IsNotNull();
            await Assert.That(derivedControl.Template).IsSameReferenceAs(baseControl.Template)
                .Because("a control derived from a library control takes the control theme of the library control");
        }
    }

    public static IEnumerable<Func<Type>> UnsealedTemplatedControlTypes()
    {
        return LibraryControlTypes()
            .Select(createType => createType())
            .Where(type => typeof(TemplatedControl).IsAssignableFrom(type) && !type.IsSealed)
            .Select(type => (Func<Type>)(() => type));
    }

    public static IEnumerable<Func<Type>> LibraryControlTypes()
    {
        return typeof(InfoBadge).Assembly.GetExportedTypes()
            .Where(type => typeof(Control).IsAssignableFrom(type))
            .Where(type => type is { IsAbstract: false, ContainsGenericParameters: false } && type.GetConstructor(Type.EmptyTypes) is not null)
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .Select(type => (Func<Type>)(() => type));
    }

    /// <summary>
    ///     Creates a type in a dynamic assembly that derives from <paramref name="baseType" /> and declares no member.
    /// </summary>
    /// <param name="baseType">The control type to derive from.</param>
    /// <returns>The derived type, with a parameterless constructor that calls the constructor of <paramref name="baseType" />.</returns>
    private static Type CreateDerivedType(Type baseType)
    {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("DerivedControls"), AssemblyBuilderAccess.Run);
        var module = assembly.DefineDynamicModule("DerivedControls");
        return module.DefineType($"Derived{baseType.Name}", TypeAttributes.Public | TypeAttributes.Sealed, baseType).CreateType();
    }
}
