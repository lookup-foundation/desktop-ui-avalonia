# Lookup Foundation UI Avalonia

Lookup Foundation UI Avalonia is the Avalonia component library from which every Lookup Foundation desktop application builds its interface.

## What belongs here

* A type belongs here when another desktop application could use it.
* A type that one application shapes belongs to that application: an empty state written for one screen, a card that renders the records of one product, a settings type that names the files of one application, a client of one backend, or a page that only one application navigates to.
  A control that three applications copy still belongs to them when it renders the data of one product.
* This repository names no consumer.
  It contains no reference to an application that uses it, no configuration of a service, and no text about a product feature.
  A change that needs that knowledge belongs in the consumer.
* A consumer extends the playground by deriving `PlaygroundViewModel` and registers the derived type.
  The derived type uses `BuildMenu` for its categories, `HomePage` for its landing page, and `Title` for the name of its gallery.
  The playground declares no hook, marker interface, or contribution contract for the pages of a consumer.

## Layers

* The projects reference each other in one direction: the theme, `LookupFoundation.UI.Avalonia`, the opt-in packages, the playground, and the gallery.
  A lower layer never references a higher one.
* A third-party control has a separate opt-in package.
  Only this package references the third-party code.
* `LookupFoundation.UI.Avalonia` is the layer that an application binds against.
  Its `Styles/Styles.axaml` includes the theme.
  An application includes no other theme.

## Upstream code

Upstream code is third-party source that the repository changes in place:

| Project                               | Upstream folders                                    | Branch               |
|---------------------------------------|-----------------------------------------------------|----------------------|
| `LookupFoundation.UI.Avalonia.Theme`  | All                                                 | `upstream/fluent2`   |
| `LookupFoundation.UI.Avalonia.Charts` | `ProCharts`, `ProCharts.Skia`, `ProCharts.Avalonia` | `upstream/procharts` |

* The branch stores the source as its authors publish it, with one commit per release.
  [CONTRIBUTING.md](CONTRIBUTING.md#upstream-code-updates) describes the update.
* Upstream code has the layout, the formatting, the warnings, the comments, and the documentation of its source.
  A diff against the branch shows only the Lookup Foundation changes.
  The EditorConfig, the inspections, the warnings as errors, and the documentation requirement apply only to first-party code.
* A Lookup Foundation change replaces the upstream value in place, with a comment that starts with `Lookup Foundation` on the changed line or above a block of changed lines.
  A merge of the branch then conflicts only in the marked lines.
* Before an addition to a control, look for a member of the upstream code that does the job.
  Add a member to the upstream control in place of a new control.
* The code of an addition is in a first-party folder of the project, in a part of the partial upstream class.
  The marked upstream line only calls it.
  A type of the first-party folders is in the upstream namespace.
* The import of a release and a change of the upstream code are separate commits.
* Never squash a pull request that contains the merge of an upstream branch: merge it with a merge commit.
  The merge commit makes the upstream branch an ancestor of `main`.
  The next update merges only the changes of the new release.
* The theme departs from upstream only for the text size of 13 and to fix an upstream bug: a missing compact value, a missing focus brush, a text that is cut without an ellipsis, or a background that hides the effect of a window.
  The paddings of a text control center a line of Segoe UI at 13 in the upstream height of the control.
  A stock control has the upstream colors and the upstream corner radius.

## Hosting and services

* Only `PlaygroundApplication` calls `PlaygroundHost.GetService<T>()`, to create the window.
* Register a playground default, such as a view, a view model, or a page, with `TryAdd*`, never `Add*`.
  A consumer replaces a default by registering its own type before or after the default.
  A type that a consumer is expected to replace isn't `sealed`.
* A library service that needs a visual root declares `SetHost`.
  `SetHost` takes the root once and throws on a second call.
  Where a caller reads the root back, the service declares `GetHost`.
  The window that owns the root calls `SetHost`: with the `NavigationPage` for `INavigationService`, the `TopLevel` for `INotificationService`, and the dialog presenter for `IContentDialogService`.
* The playground reads its configuration only from environment variables and runs in the `Development` environment.
  The gallery takes no command-line option.

## Native AOT

* `LookupFoundation.UI.Avalonia`, the theme, and the opt-in packages are compatible with Native AOT and trimming.
  A trimming or AOT warning fails their build.
* `tests/LookupFoundation.UI.Avalonia.NativeAot` is the Native AOT check of the shipped packages: one window with their controls and the themed stock controls.
  The application references the projects of the shipped packages and includes their styles.
  The window shows one view for each category of the gallery, from `Views/`.
  Add a new control of a shipped package to the view of its category.
  A control that other controls contain, such as `DataGridRow`, needs no entry.
  The method `OpenPopups` of a view opens the popups of its controls: Avalonia creates the content of a popup when the popup opens.
* Build, pack, publish, the Native AOT check, the check of the XAML formatting, and the icon update run through the ModularPipelines modules in `build`.

## Design

* The Fluent 2 theme is the design of the library.
  A stock control without a style class looks as Avalonia draws it, with the text at 13.
  `TableView` is an exception: it shares the look of the DataGrid theme through the `TabularSurface` resources of `Styles/Controls/TableView`.
  A text control is an exception: it has no strong line at the bottom.
  At rest and under the pointer, it has the border of a combo box.
  With the focus, its border is 1 pixel of `ControlStrongStrokeColorDefaultBrush` on each side.
  `Styles/Styles.axaml` overrides the keys of the theme for this border.
  `WindowNotificationManager` puts the newest notification at the edge of the window.
  The flyout of `ColorPicker` must show the spectrum, the bars, and the color code in one panel.
* A control of a single line must be 32 pixels high in the normal density and 28 pixels high in the compact density.
  Its text must be in the vertical center.
  Controls that stand in one row, for example a text box, a `Segmented`, and a `ComboBox`, have one height.
  `CheckBox` and `RadioButton` are an exception: they are 24 pixels high in the compact density.
  The rule doesn't apply to a button with an explicit `Height` or `Padding`, to the rows of a list, a tree, a menu, a table view, or a data grid, or to the editor of a data grid cell.
* A control of the library takes its colors, corner radii, and font sizes from the resources of the theme.
* A style class of a stock control adds a variant that the theme lacks, as `subtle`, `danger`, and `icon` of `Button` do.
  It never changes the default look of the control.
* A template has the fewest elements that draw the look.
* The library draws a state, an animation, or a visible focus for every control that has one.
* No template names a font family: the text of a control is in Segoe UI, from `ContentControlThemeFontFamily`.
  Only code uses Commit Mono, from `ContentControlMonoThemeFontFamily`: a code block, and the code in a Markdown text.
* A control takes the corner radius `ControlCornerRadius`.
  A card, a panel, and a flyout surface take `OverlayCornerRadius`.
* Every list of the button classes reads default, accent, subtle, transparent, danger, icon: in the gallery, in the styles, and in the documents.

## Controls and styles

* A control exposes its state through `StyledProperty`.
  A style in `Styles/Controls` templates the control, never markup inside a view.
* `Styles/Styles.axaml` is the only file an application includes.
  It merges `Styles/Typography.axaml` (the type ramp) and `Styles/Controls.axaml` (the styles of the library controls and the additions to the themes of the stock Avalonia controls, one file for each control).
  `Styles/Styles.axaml` contains the additions that need a selector.
* A style or a page takes its colors from theme resources.
  A comment beside a color literal states why no theme resource fits, as the code palette of `CodeBlock` and the shadow of `ContentDialog` do.
* A value outside the theme that changes with the density is an entry of `DensityResources` with a normal and a compact value.
  A template reads the entry through `DynamicResource`.
* Every icon is a glyph of Fluent System Icons, drawn by `SymbolIcon` from a `Symbol`.
  The repository uses no other icon font and no system font, such as Segoe Fluent Icons.
  `FontIcon` takes only a glyph of the packaged fonts.
  A fixed icon size in a template is a design size of the icon set: 12, 16, 20, 24, 28, 32, or 48.
* The fonts of the library are in `source/LookupFoundation.UI.Avalonia/Assets/Fonts`: the Fluent System Icons fonts with their license and the Commit Mono font with its license.
  An `avares://LookupFoundation.UI.Avalonia/Assets/Fonts#<family>` address names a font family.
* The icons module of `build` generates the Fluent System Icons fonts and their license in `Assets/Fonts` and generates `Symbol.g.cs` and `SymbolGlyphTable.g.cs` in `Icons`.
  Never edit them by hand.
* List the code, values, and fonts taken from a third-party project in `THIRD-PARTY-NOTICES.md`, with the copyright and the license of the project.
  A source file ported from a third-party project names the project and its license in its header.
  Every package contains the notices file.

## Logging

* A call to the Avalonia `Logger` passes the exception as its last property value, without a placeholder.
* A log destination is an `ILoggerProvider`.
  The playground writes to the console and the debugger from the `Debug` level and adds no remote destination.
* Log an address without its user information, query, and fragment, through `Uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.UriEscaped)`: the user information can contain a password, and a query can contain a token.

## Playground and gallery

### Pages

* Every control of the library has a gallery page, added with the control.
* A page shows each example in a `ControlExample` card with the XAML of the example.
  An example that a consumer writes in code, such as a notification, shows its C# through `CSharpCode` in place of the XAML.
  A page of a control with visual states has an **Examples** tab and a **States** tab, written by hand in XAML.
  A page without a **States** tab shows its examples without tabs.
* A **States** tab shows a state that the theme draws through another pseudo-class or on a template part with a `StateMatrixPseudoClass`, never with a style of the page.
* A page has a **States** tab only if the theme of the control, its items, or its parts has a style for an interaction state, for example `:pointerover`, `:pressed`, `:focus`, or `:disabled`.
* A pseudo-class that a property of the control sets is a variant, for example `:horizontal` or `:icon`.
  The page shows the variants in an example.
* A category of the menu is a short noun phrase in sentence case, such as "Basic input" or "Dialogs and flyouts".
  It takes the name of the WinUI Gallery where that gallery has the category.
* The menu names a page by the type of its control, such as `SettingsCard`.
* An example fits its example area at every window width.
  A width option of an example sets the `Width` of the control if its largest value fits the narrowest example area (442 pixels).
  A larger range sets the `MaxWidth` of the control or of a grid column.
* A slider in the options of an example is an `OptionSlider` with a range that ends where the control stops changing.
* A slider moves only the thing that it controls.
  A centered picture with a variable width sets `UseLayoutRounding` to `False`: layout rounding moves its center by half a pixel at an odd width.
* A visual change is verified in the gallery.

### Examples

* The first example of a page shows the common case of the control, with options for the properties that change its look or its behavior.
* A value of one property that changes only the look, such as a size, a severity, a placement, or an orientation, is an option of an example, never a copy of the example.
* A separate example shows what an option can't: another structure of the markup, another set of options, or the control inside a host.
  Another structure is, for example, an icon, a template, or bound items.
  A host is, for example, a navigation item with a badge.
* A complete example with every feature is only for a composite control or a pattern of several controls, such as a settings page.
  It comes last, after the examples of each feature.
* The examples of a page follow one order: the common case, the variants of the look, the behaviors and the events, the control in a host, and the complete example.
  A page has two to five examples in most cases.
  Above six examples, options merge the examples that differ in one value.
* The header of an example is a noun phrase of two to six words in sentence case, without a final period or a leading article.
  It names what sets the example apart: a variant, such as "Clickable settings card", a feature, such as "Content alignment", or a host, such as "In a toolbar".
  The first example has the plain name of the control, such as "Settings card".
* The description of an example has one to three short sentences.
  The first one states the purpose of the control or of the variant, such as "Turns a setting on or off with an immediate effect."
  The next ones name the properties that change the behavior, such as "Set ContentAlignment to Vertical to put a wide control under the header."
  A behavior that isn't visible at rest comes with the input that shows it, such as "Double-click a cell or press F2 to edit it."
* A description never states the arrangement of the example, such as the spacing between the cards or a width.
  It doesn't describe the options or the sample data.
* An example has an output line only when it raises an event or produces a value that the control doesn't show as text: a command that ran, a menu item, a dialog result, a close reason, or a count.
  A check box, a toggle switch, and every other control that shows its own state have none.
* An output line names an event with a verb in the past tense and the item, such as "Opened Notifications" or "Clicked 3 times".
  It names a value as a label and the value, such as "Selected: Paris".
  The line is empty until the first interaction and has no final period.
* The view model of a page writes the XAML of each example as a C# string with the current values of the options.
  The page binds `XamlCode` to the string and never writes the XAML as an escaped attribute.
* The XAML of an example is the markup a consumer copies: the control and the properties the example demonstrates.
  It has none of the names, the bindings, and the sizes that only the gallery needs.
  It names a type of the library with the prefix `ui`, as an application does.
* The XAML of an example writes a generated single value as the literal it shows, such as the drawn name of a file.
  It writes a generated list as the binding of its items.

### Text

* The text of the gallery is written for a developer who chooses a control and learns to use it: the menu, the headers, the descriptions, the introductions, and the output lines.
  It answers three questions: what the control is for, when an application needs it, and which property changes its behavior.
  It follows the guidelines of JetBrains for a [short text](https://plugins.jetbrains.com/docs/intellij/writing-short.html), a [description](https://plugins.jetbrains.com/docs/intellij/inline-help-text.html), and [punctuation](https://plugins.jetbrains.com/docs/intellij/punctuation.html).
* A text never explains how a familiar control works, such as that a click checks a check box, and never repeats the header or the label beside it.
* A text doesn't address the reader with "you" or "your".
  An instruction is an imperative, such as "Set Icon" or "Press F2".
* A text of one sentence has no final period.
  A text of several sentences has a period after each one.
* The description of a page in the menu is one phrase about what the control is or does, such as "A bar that resizes the rows or columns of a grid".
* The introduction of a design guidance page is as long as its subject needs.
  Only a description in a card is short.
* A verb of the gallery text names the action itself.
  "Hold" describes only a key or a button held down.
  The text has no figurative "keep", "carry", "leave", "live", or "serve", and no abstract "handle", "ensure", "provide", or "enable".
* A description gives an example through the example on the page, as in "Here, a second line explains each option", with "like", or with "for example".
  A page uses "such as" at most once.
* A text of the gallery describes what happens and avoids a negation: "The comment appears immediately", never "A fast value shows no bar".
  If a fact has only a negative form, an action verb takes "doesn't", as in "doesn't run a command", never "runs no command".
  In this case, "has no" and "there's no" are also correct.
* The text has no "never", no "as soon as", and no ", so" clause.
  A consequence is a separate sentence or follows a colon.
  A moment is a "when" clause.
* A description names no count that changes with the library, such as the number of shades of a color.
  A count that is a rule of the control is correct, such as the two states of a toggle switch.
* A description states what sets a value apart, never that the value is the same in every theme.
* A header and a description name a control in words, such as "settings card", and a property by its API name.
* A title, a header, and a button label are in sentence case.
* A design guidance page opens with the resource by name, its main rule with the numbers, and the way a page references it in markup.
  The resource is, for example, Segoe UI, the brushes of the theme, or Fluent System Icons.
  The introduction names the resource as the default of Lookup Foundation apps and doesn't list the values that the page shows, such as the design sizes of the icons.
  The introduction has no sentence about type, color, or icons in general.
* The gallery formats a count with its noun, a file size, and a relative time with Humanizer, never with a hand-written plural or unit.
* The documentation comments, the code comments, and the changelog follow the writing standard of the organization, not the tone of the gallery.

### Sample data

* `SampleFaker` generates the sample data of the examples with Bogus and a fixed seed.
  Every run shows the same records.
  No example draws a random value outside `SampleFaker`.
* Filler comes from `SampleFaker`, never from a literal in a view model or a page.
  Filler is a value that only fills the example: the name of a person, the text of a comment, the date of a record, a city, a file, and a row of a table.
* A value that the example demonstrates is hand-written: a size, a format, a threshold such as the 99+ of a badge, the choices of an option, a label of a control, the items and gestures of a menu, and a message that a severity or a validation rule owns.
* A **States** tab is hand-written in full, filler included.
  Its screenshot doesn't change with the generator.
  A time on a **States** tab is an offset from now, such as two hours ago.

## Terms

Each concept has one term, in the code and in the documents.

| Term            | Concept                                                                                                                     |
|-----------------|-----------------------------------------------------------------------------------------------------------------------------|
| playground      | The `LookupFoundation.UI.Avalonia.Playground` library: the window, the navigation, the pages, and their view models.        |
| gallery         | The standalone executable `LookupFoundation.UI.Avalonia.Gallery`, or the executable of a consumer that runs the playground. |
| page            | A view that the navigation shows, with its view model.                                                                      |
| example         | A `ControlExample` card on a page; never "sample".                                                                          |
| sample data     | The records that `SampleFaker` generates for the examples.                                                                  |
| category        | A top-level entry of the navigation menu that groups pages.                                                                 |
| breadcrumbs     | The entries of the navigation path, in API names: `Breadcrumbs`, `NavigationBreadcrumb`, `BreadcrumbBar`.                   |
| navigation path | The same entries in prose and in the text of the gallery; never "trail".                                                    |
| appearance      | The theme variant, the density, and the backdrop of a window. "Theme" names only the Fluent 2 theme and its variants.       |
| host            | The generic host of `Microsoft.Extensions.Hosting`, and the root that a service receives through `SetHost`.                 |

## Accepted exceptions

* `NavigationItem.PageType` keys navigation by the type of the view.
  `PlaygroundMenu` references the page types.
  The menu of the playground lists pages.
  A consumer derives the menu to add its own pages.
  This is the only reference from a view model to a view.
* The playground, the gallery, and the test projects set `IsAotCompatible` to `false`.
  The playground package is for the gallery of a consumer.
  Native AOT doesn't apply to it.
* A library control created in XAML has no container and logs through the Avalonia `Logger` with `Logger.TryGet(level, area)?.Log(...)` in place of `[LoggerMessage]` methods.
* `HeadlessTestExecutor` runs every test of its assembly on the UI thread of one headless session, one test at a time.
  It gives each test a new application.
  A test class needs no `[NotInParallel]`.
* A 0.x version of a package guarantees no compatibility with another version.
  Package validation compares the package with no baseline version.
  Set `PackageValidationBaselineVersion` with the 1.0.0 release.

## Public API naming

* A public name follows the terms of this file.
  Rename a public name that departs from them in the release that finds it, with a changelog entry that names the replacement.
* A service interface is `I<Subject>Service`.
  Its default implementation is `<Subject>Service`.
* The automation peer of a control is `<Control>AutomationPeer`.

## Documents

* The README, the gallery, and the XML documentation of the public API are the documentation of a consumer.
  The repository has no wiki.
* [CHANGELOG.md](CHANGELOG.md) lists the changes of each release under a heading with its version.
  A pull request that changes a package adds its entry under the next version.
  An entry for a removed or renamed type names its replacement.
* Prose names no consumer.
  An example uses made-up names.

## Code conventions

* Set the Rider ConfigureAwait analysis mode to `UI` in the `.csproj.DotSettings` of each first-party project: the libraries, the playground, the gallery, the tests, and `build`.
* No test waits for real time.
  The headless animation clock reads the wall time.
  A test of an animation or a transition gives it the `ControlledEasing` of `tests/LookupFoundation.UI.Avalonia.Tests/Controls` and renders each frame at the progress the test sets.
  The test gives the animation or the transition the duration `ControlledEasing.Duration`: the clock ends an animation or a transition of a shorter duration during the test.
  A test of a composition animation stops and moves the `CompositionClock` of the same folder.
* A test project documents only its helpers.
* A test window that wraps a control under test ends in `Window`, as `ControlWindow` does.
* A test covers what a shipped package gives an application: the look, the layout, and the behavior of a control, a style, a service, or a converter.
* The playground has no tests of its pages, its sample data, its own controls, or a view model that a consumer doesn't derive.
  A gallery page changes at any time.
  A person checks it by hand.
* The playground tests cover only what the gallery of a consumer uses: the host and its registrations, the menu of a derived `PlaygroundViewModel`, `ControlExample`, and `OptionSlider`.

## Project-specific layouts

* `Views/` and `ViewModels/` of the playground are grouped by page category.
* Folders form no cycle: a folder references no folder that references it.
* A service interface is in the folder of its feature, next to its implementation: `Navigation/INavigationService.cs`, `Notifications/INotificationService.cs`, and `IContentDialogService.cs` next to `ContentDialog`.
* `Controls/` of the library groups the controls in subject folders, such as `Panels/`, `Dialogs/`, `Status/`, `Layout/`, and `Settings/`.
  A control, its parts, its event arguments, and its enumerations share its subject folder.
* A control with several files has its own folder in its subject folder, named after the control, as `Controls/Status/InfoBar/` and `Navigation/BreadcrumbBar/` are.
  A single-file control is in its subject folder.
  A subject folder with one control contains its files directly, as `Dialogs/` and `Chrome/` do.
  A navigation control is in `Navigation/` with the navigation service.
  An icon control is in `Icons/`.
  The subject and control folders of `Controls/` add no namespace: a type in them is in `LookupFoundation.UI.Avalonia.Controls`.
  `NamespaceFoldersToSkip` in the `.csproj.DotSettings` of the library and of its tests lists the folders.
  A control folder of `Navigation/` adds no namespace either.
* The style of a control is in `Styles/Controls/`, in the subject folder of the control.
  `Controls/Status/InfoBar/InfoBar.cs` has `Styles/Controls/Status/InfoBar.axaml`.
  `Navigation/BreadcrumbBar/BreadcrumbBar.cs` has `Styles/Controls/Navigation/BreadcrumbBar.axaml`.
  A style is one file.
  `Styles/Controls/` has the subject folders without the control folders.
  The subject places a control and its style together.
  `Controls.axaml` merges every style from the one tree of `Styles/Controls/`.
* The playground declares its sample data types and `SampleFaker` in `SampleData/`.
* `Controls/` of the playground contains its single-file controls, such as `ControlExample` and `CodeBlock`.
  A playground control with several files has its own folder, as `Controls/StateMatrix/` and `Controls/BrushSwatch/` are.
  The control folders add no namespace.
  The styles of the playground controls are the files of `Styles/Controls/`.
* A test of the theme or of an opt-in package in `LookupFoundation.UI.Avalonia.Tests` is in the folder of its subject: `Theme/`, `DataGrid/`, `Charts/`, `ColorPicker/`, `TreeDataGrid/`, `Markdown/`, or `Inspection/`.

## Repository map

Put code into the project of its subject:

* `source/LookupFoundation.UI.Avalonia` — A control, a style, an icon, a converter, or a service that needs no third-party control.
* `source/LookupFoundation.UI.Avalonia.Theme` — A marked fix of the Fluent 2 theme.
* `source/LookupFoundation.UI.Avalonia.DataGrid` — The theme of `DataGrid`.
* `source/LookupFoundation.UI.Avalonia.Charts` — The theme of `ProChartView` and the additions to ProCharts.
* `source/LookupFoundation.UI.Avalonia.ColorPicker` — The themes of `ColorPicker` and `ColorPreviewer`.
* `source/LookupFoundation.UI.Avalonia.TreeDataGrid` — The theme of `TreeDataGrid` and its sticky rows.
* `source/LookupFoundation.UI.Avalonia.Markdown` — The view of a Markdown text on ProMarkdown.
* `source/LookupFoundation.UI.Avalonia.Inspection` — A type of value that an inspector shows, its view, and the drawing of a geometry, a point, a direction, a sheet, or layers.
* `source/LookupFoundation.UI.Avalonia.Playground` — A page of a control, its view model, and the sample data.
* `source/LookupFoundation.UI.Avalonia.Gallery` — The start of the gallery application.
* `tests/LookupFoundation.UI.Avalonia.Tests` — A test of the library, the theme, or an opt-in package.
* `tests/LookupFoundation.UI.Avalonia.Playground.Tests` — A test of the playground that the gallery of a consumer uses.
* `tests/LookupFoundation.UI.Avalonia.NativeAot` — The use of a shipped control in the Native AOT check.
* `tests/LookupFoundation.UI.Avalonia.Benchmarks` — A benchmark of code that runs on each layout or each frame, or that renders a long document.
* `build` — A step of the build, the packages, or the release.

## Build and verify

[CONTRIBUTING.md](CONTRIBUTING.md) states the build, the gallery, the tests, the Native AOT check, the updates of the icons and of the upstream code, and the release.
