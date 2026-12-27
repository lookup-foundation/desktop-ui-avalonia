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
- A sortable, groupable data grid built on ProDataGrid
- Column and bar charts built on ProCharts, in the colors of the theme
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

If your application shows a data grid, add the `LookupFoundation.UI.Avalonia.DataGrid` package and include `avares://LookupFoundation.UI.Avalonia.DataGrid/Styles/Styles.axaml` next to the styles of the library.

If your application shows a chart, add the `LookupFoundation.UI.Avalonia.Charts` package and include `avares://LookupFoundation.UI.Avalonia.Charts/Styles/Styles.axaml` in the same way.
A chart with one series of columns or bars has the look of the library.
The other kinds of ProCharts, such as lines and pies, take only the font and the colors.

Declare the namespace of the library in each XAML file that uses its controls:

```xml
<UserControl
    xmlns="https://github.com/avaloniaui"
    xmlns:ui="https://github.com/lookup-foundation">

    <ui:InfoBar IsOpen="True" Title="Saved" />

</UserControl>
```
