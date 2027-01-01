<div align="center">
    <picture>
        <source media="(prefers-color-scheme: dark)" srcset="https://github.com/user-attachments/assets/7e70d7f3-47fb-4ac7-8ec2-e249188c3a39">
        <img alt="Lookup Foundation UI" src="https://github.com/user-attachments/assets/ec108e8b-2498-4373-9f09-e967b3db72d4">
    </picture>
</div>
<br/>

Controls, icons, and navigation for Avalonia desktop applications based on the Fluent 2 theme.

## Features

- The stock Fluent 2 look of the Avalonia controls, in light and dark, with a compact density
- Additional controls: info bar, info badge, breadcrumb bar, settings card, content dialog, and more
- Every icon of Fluent System Icons, drawn the same on every platform
- Page navigation with a navigation service and a breadcrumb path
- A color picker with a spectrum, bars for the hue and the opacity, and a field for the color code
- A sortable, groupable data grid built on ProDataGrid
- A tree with columns built on TreeDataGrid, for thousands of rows
- Column and bar charts built on ProCharts, in the colors of the theme
- A view that renders a Markdown text in the style of GitHub, built on ProMarkdown
- Data templates for the numbers, colors, links, errors, and missing values of an inspected object
- Native AOT and trimming support for the packages an application ships

## Installation

1. Add the package feed of the organization to the `NuGet.config` of your solution:

   ```xml
   <add key="lookup-foundation" value="https://nuget.pkg.github.com/lookup-foundation/index.json" />
   ```

2. Add the library to your application:

   ```shell
   dotnet add package LookupFoundation.UI.Avalonia
   ```

## Usage

Include the styles of the library in your application:

```xml
<Application.Styles>
    <StyleInclude Source="avares://LookupFoundation.UI.Avalonia/Styles/Styles.axaml" />
</Application.Styles>
```

The library draws its text in Segoe UI.
On Linux and macOS, the text takes the default font of the system.

Declare the namespace of the library in each XAML file that uses its controls:

```xml
<UserControl
    xmlns="https://github.com/avaloniaui"
    xmlns:ui="https://github.com/lookup-foundation">

    <ui:InfoBar IsOpen="True" Title="Saved" />

</UserControl>
```

### DataGrid

If your application shows a data grid, add the theme of ProDataGrid and include its styles next to the styles of the library:

```shell
dotnet add package LookupFoundation.UI.Avalonia.DataGrid
```

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.DataGrid/Styles/Styles.axaml" />
```

### Charts

If your application shows a chart, add the charts and include their styles next to the styles of the library:

```shell
dotnet add package LookupFoundation.UI.Avalonia.Charts
```

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.Charts/Styles/Styles.axaml" />
```

### ColorPicker

If your application shows a color picker, add its theme and include the styles next to the styles of the library:

```shell
dotnet add package LookupFoundation.UI.Avalonia.ColorPicker
```

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.ColorPicker/Styles/Styles.axaml" />
```

### TreeDataGrid

If your application shows a tree with columns, add the theme of TreeDataGrid and include its styles next to the styles of the library:

```shell
dotnet add package LookupFoundation.UI.Avalonia.TreeDataGrid
```

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.TreeDataGrid/Styles/Styles.axaml" />
```

### Markdown

If your application shows release notes, a description, or another Markdown text, add the view and include its styles next to the styles of the library:

```shell
dotnet add package LookupFoundation.UI.Avalonia.Markdown
```

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.Markdown/Styles/Styles.axaml" />
```

Bind the text to the view, and put a long text into a scroll viewer:

```xml
<ScrollViewer>
    <markdown:MarkdownView xmlns:markdown="using:LookupFoundation.UI.Avalonia.Markdown" Markdown="{Binding Description}" />
</ScrollViewer>
```

The view loads the pictures of the text from the network.

### Inspection

If your application shows the values of an object, add the values and put their templates into the data templates of the application:

```shell
dotnet add package LookupFoundation.UI.Avalonia.Inspection
```

```xml
<Application.DataTemplates>
    <inspection:ValueTemplates xmlns:inspection="using:LookupFoundation.UI.Avalonia.Inspection" />
</Application.DataTemplates>
```

A view model creates a value, and a `ContentControl` shows it:

```csharp
Value = new QuantityValue { Number = "5000", Unit = "mm" };
```

```xml
<ContentControl Content="{Binding Value}" />
```

The package also draws a point, a direction, a geometry, an outline, a sheet, and layers of materials.
To use a drawing, include the styles of the package:

```xml
<StyleInclude Source="avares://LookupFoundation.UI.Avalonia.Inspection/Styles/Styles.axaml" />
```

A drawing fills the space that it receives:

```xml
<inspection:PointView Height="160" Point="12500, 7200, 3600" XText="12500 mm" YText="7200 mm" ZText="3600 mm" />
```

`XText`, `YText`, and `ZText` specify the texts beside the axes.
Without them, the drawing shows the numbers.
