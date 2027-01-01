# 0.1.1

- `ColorSwatch` shows a sample of a color.
  A translucent color has a checkerboard under it.
  A missing color is a checkerboard with a diagonal line.
- `EmptyState` shows why a page has no content and what to do next, with an icon, a header, a description, and an action in the center of the page.
  A screen reader announces the header and the description when the state appears and when they change.
- `IncrementalLoading` loads the next items with a command while a list or a scroll viewer scrolls to its end.
- `StickyDecorator` shows the heading of a long section at the top of the visible area while the section scrolls.
- `StickyRows.IsEnabled` of `LookupFoundation.UI.Avalonia.TreeDataGrid` shows the parents of the first visible row at the top of a scrolled `TreeDataGrid`.
  A click on a sticky row scrolls to the row.
  The sticky rows take at most 40 % of the height of the tree, and `StickyRows.MaxRows` limits their number.
  A tree inherits both properties, for example from its window.
- `ItemsStackPanel` shows the header of the current group at the top of a scrolled `ListBox`.
  `GroupHeaderType` is the type of the items that are headers.
  The next header pushes the sticky header out of view, and a click on the sticky header scrolls to the header in its own place.
- `KeyValueList` shows keys and their values in two columns.
  In a narrow list, each value is below its key.
  A `KeyValueItem` shows a skeleton while its value loads, and a person can select and copy the value.
- `KeyVisual` shows a key of a shortcut, for example `Ctrl` or `F7`.
  `RenderKeyAsGlyph` shows a symbol in place of the name of an arrow, Enter, Backspace, Shift, or the Windows key.
  A screen reader reads the symbol as words, for example "Left arrow".
  The keys `KeyVisualLeftArrowName`, `KeyVisualRightArrowName`, `KeyVisualUpArrowName`, `KeyVisualDownArrowName`, `KeyVisualEnterName`, `KeyVisualBackspaceName`, `KeyVisualShiftName`, and `KeyVisualWindowsName` set the words.
  The keys `KeyVisualMinWidth`, `KeyVisualMinHeight`, `KeyVisualPadding`, `KeyVisualGlyphPadding`, and `KeyVisualGlyphSize` set its sizes.
- `LookupFoundation.UI.Avalonia.Charts` draws the columns and the bars of ProCharts 12.2.0.1 in the colors, the font, and the density of the theme.
  A click on a column or a bar, or Enter on the focused one, raises `ItemClicked` of `ProChartView`.
- `LookupFoundation.UI.Avalonia.Inspection` is a package with the values that an inspector shows, for example a number with a unit, a color, a link, an exception, or a missing value.
  `ValueTemplates` has a data template for each type of value.
- `LookupFoundation.UI.Avalonia.Markdown` is a package with `MarkdownView`, a view of a Markdown text on ProMarkdown 0.3.3.
  The view renders the text in the style of GitHub, with the colors and the fonts of the theme.
  It shows headings, lists, tasks, quotes, alerts, code, tables, links, and pictures.
- `DirectionView` and `PointView` of `LookupFoundation.UI.Avalonia.Inspection` draw a direction and a point in a coordinate system.
- `GeometryView` of `LookupFoundation.UI.Avalonia.Inspection` draws a box, a mesh, a solid, a curve, or a point from above.
  Its properties change the colors, the opacity of the surface, and the visible parts.
  A curved surface of a solid, for example of a cylinder, has a continuous shade and an outline where it turns away from the viewer.
- `OutlineView` of `LookupFoundation.UI.Avalonia.Inspection` draws an outline with its openings and the direction of each segment.
- `SheetView` of `LookupFoundation.UI.Avalonia.Inspection` draws a sheet and its viewports to scale.
- The pictures of a direction, a point, a geometry, an outline, and a sheet have fixed colors in the light and in the dark theme.
  The shapes are blue.
  The arrows of `GeometryView` and `OutlineView` are orange.
  The X axis of a point in `GeometryView` is red, the Y axis is green, and the Z axis is blue.
  An application can replace each color with a resource, for example `GeometryViewSurfaceColor`.
- `MaterialLayersView` of `LookupFoundation.UI.Avalonia.Inspection` draws a cross section through layers of materials.
- `PropertySizer` is a splitter that changes a number, for example the width of the names in a list, with the pointer and the arrow keys.
  `Minimum` and `Maximum` limit the number, and `KeyboardIncrement` sets the step of the arrow keys.
  For the rows and the columns of a grid, use `GridSplitter`.
- `SearchToolbar` is a toolbar with a header, tools, and a search.
  A narrow toolbar shows a button in place of the text box.
  The button opens the search over the complete width of the toolbar.
- `Segmented` is a control of `LookupFoundation.UI.Avalonia` that selects one option from adjoining segments of text, icons, or both.
  The segments have equal widths, and a stretched control shares its complete width between them.
- `Skeleton` is a gray bar that pulses while a value loads.
  The bar appears after 300 milliseconds.
- `SettingsCard.WrapThreshold` and `SettingsCard.WrapNoIconThreshold` change the widths below which a card moves its content under the header and hides its icon.
  They were constants.
- `SettingsGroup` shows related settings cards and settings expanders on one surface, under a header and a description.
  A line separates the visible rows.
- `TrimmedText.HasToolTip` shows the complete text of a trimmed `TextBlock` in a tooltip.
- The `subtle` class of a `ToggleButton` removes the fill and the border of a button that is switched off.
  A button that is switched on has the fill of a selected item in the navigation menu and draws its icon and its text in the accent text color.
- The `subtle` class of a `ComboBox`, a `DropDownButton`, a `SplitButton`, and a `ToggleSplitButton` removes the fill and the border of the control at rest.
- The `transparent` class of a `Button` and a `ToggleButton` removes the fill and the border in every state.
  Under the pointer and while the button is pressed, the text has the accent color.
- The `search` class of a `TextBox` and an `AutoCompleteBox` shows a search icon before the text.
- The `secondary`, `accent`, `success`, `caution`, and `critical` classes of a text and an icon set its color.
  A disabled text or icon with one of the classes has the disabled color.
- `CaptionSelectableTextBlockStyle`, `BodySelectableTextBlockStyle`, `BodyLargeStrongSelectableTextBlockStyle`, and `TitleSelectableTextBlockStyle` are the steps of the type ramp for a `SelectableTextBlock`.
- The `caution` and `critical` classes of a `Badge` mark a warning and an error.
- The `subtle` class of a `SettingsGroup` removes the fill and the border around the rows, for a group whose content has its own surface.
  The key `SettingsGroupBackground` sets the fill of every `SettingsGroup`.
- The `island` class of a `Border` draws a surface with rounded corners that clips its child, for panels side by side.
  The keys `IslandBackground` and `IslandBorderBrush` set its colors.
- The `tiles` class of a `ListBox` shows a choice between a few pictures.
  The items are in one row with equal widths, and the frame of the selected item has the accent color.
- `NavigationItem.InfoBadge` shows a dot, a number, or an icon on an entry of a `NavigationMenu`.
  The key `NavigationMenuCompactInfoBadgeMargin` sets its distance to the corner of the entry in the compact menu.
- The `cellActions` class of a panel in a row of a `TableView`, a `DataGrid`, or a `TreeDataGrid` shows its buttons only under the pointer, in a selected row, and while the focus is in the row.
- `BooleanConverters.ToIndex` binds a `bool` to the selected index of a control with two options, for example a `Segmented`.
- The keys `ListViewItemBackgroundSelected` and `ListViewItemBackgroundSelectedPointerOver` set the fill of a selected row of a `ListBox`.
  The key `GridSplitterBackgroundPointerOver` sets the fill of a `GridSplitter` and of a `PropertySizer` under the pointer.
- The tooltip and the automation name of the button in a `DrawerPage` are "Open Navigation" or "Close Navigation".
  They were "Toggle navigation drawer" in both states.
  The keys `NavigationButtonClosedName` and `NavigationButtonOpenName` set the two texts.
- The `icon` class of a `Button` and a `ToggleButton` makes the button a square of 32 pixels, or of 28 pixels in the compact density.
- A placeholder that is longer than its `TextBox`, `AutoCompleteBox`, `NumericUpDown`, or editable `ComboBox` ends with an ellipsis.
  Its last visible letter was cut.
- With a light accent color, a link and an accent button of the dark theme have the hue of the accent color.
  They were white or almost white.
- `LookupFoundation.UI.Avalonia.ColorPicker` is a package with a theme of the Avalonia `ColorPicker`.
  The picker opens a spectrum, a bar for the hue, a bar for the opacity, and a field for the color code.
  The code of a translucent color in a `ColorPicker` and a `ColorView` has the form `#AARRGGBB`, as in XAML.
- The `shades` class of a `ColorPicker` shows the color code between two lighter and two darker shades.
  A click on a shade selects it.
  Escape in the palette restores the color.
- `LookupFoundation.UI.Avalonia.ColorPicker` contains a theme of the Avalonia `ColorPreviewer`.
  The previewer is one strip with lighter shades on the left and darker shades on the right.
  A click selects a shade.
- With a light accent color, a link of the light theme is darker and easier to read.
- `NavigationMenu` of the gallery is a control of `LookupFoundation.UI.Avalonia` in the namespace `LookupFoundation.UI.Avalonia.Navigation`.
  It replaces `LookupFoundation.UI.Avalonia.Playground.Controls.NavigationMenu`.
  The property `VisibleItems` is removed.
- `FooterItemsSource` of a `NavigationMenu` lists the sections at the bottom of the menu.
  The other sections scroll above them.
- The arrow keys move the focus in a `NavigationMenu`.
  Enter or Space opens the focused section.
  An arrow key opened the next section and closed a drawer over the content.
- The key `NavigationMenuChevronMargin` is removed.
  The key `NavigationMenuItemContentMargin` sets the margin of an entry without a chevron.
- The key `SettingsGroupDescriptionFontSize` is removed.
  The description of a `SettingsGroup` has the size of `CaptionTextBlockFontSize`.
- New `AlternationBrushes` of an `AlternatingPanel` change the backgrounds of its child panels immediately.
  The previous backgrounds were visible until a child changed.
- A window with 200 controls of the library opens in 39 milliseconds.
  It took 48 milliseconds.
- `QuantityValue`, `ErrorValue`, `VectorValue`, `StateValue`, `LinkValue`, and `BoxGeometry3D` of `LookupFoundation.UI.Avalonia.Inspection` have required properties and no constructor with parameters.
  Replace `new QuantityValue("3000", "mm")` with `new QuantityValue { Number = "3000", Unit = "mm" }`.
  Replace `new ErrorValue("TimeoutException", "No response")` with `new ErrorValue { Type = "TimeoutException", Message = "No response" }`.
  Replace `new VectorValue("0", "0", "1")` with `new VectorValue { X = "0", Y = "0", Z = "1" }`.
  Replace `new StateValue("Not evaluated", "No access")` with `new StateValue { State = "Not evaluated", Reason = "No access" }`.
  Replace `new LinkValue("Entrance door", "Product", command)` with `new LinkValue { Name = "Entrance door", Detail = "Product", Command = command }`.
  `Reason` and `Detail` are optional.
  Replace `new BoxGeometry3D(minimum, maximum)` with `new BoxGeometry3D { Minimum = minimum, Maximum = maximum }`.
- `MarkdownSample`, `GeometryViewViewModel.GeometryKind`, and `ValueTemplatesViewModel.ValueExample` of `LookupFoundation.UI.Avalonia.Playground` have required properties with the names of the previous constructor parameters.
- `TextValue.MoreLineCount` of `LookupFoundation.UI.Avalonia.Inspection` is `TextValue.HiddenLineCount`.
  The key `TextValueOneMoreLineFormat` is `TextValueOneHiddenLineFormat`, and the key `TextValueMoreLinesFormat` is `TextValueHiddenLinesFormat`.
- The parameter in the constructor of `ContentDialog` has the type `ContentPresenter`.
  It had the type `ContentPresenter?`, although `null` caused an exception.
- Public names of `LookupFoundation.UI.Avalonia.Playground` have the same terms as the library:
  `PictureOptions` is `PictureSizes`, `LargestSize` and `LargestWidth` of `GeometryViewViewModel.GeometryKind` are `MaximumSize` and `MaximumWidth`, and `ChooseListStyleCommand` of `SplitButtonViewModel` is `SelectListStyleCommand`.
- `Title` of `PlaygroundViewModel` is the title of a gallery.
  The window, the taskbar, and the home page show it.
- `OptionSlider` of `LookupFoundation.UI.Avalonia.Playground` is a slider for the options of a `ControlExample`.
  It shows the name and the value of the option above the slider and tick marks below it.
- A text box has the border of a combo box, without the dark line at the bottom.
- A focused text box has an even neutral border of 1 pixel, without the line in the accent color.
- The auto-complete box, the numeric up-down, the button spinner, the calendar date picker, and the editable combo box draw their focus in the same way.
- The text of a single-line text box and of an auto-complete box is in the vertical center when the box is taller than the line.
- The text of an editable combo box is on the same line as the text of a combo box.
- In the compact density, a text box, an auto-complete box, a combo box, a numeric up-down, and the date and time pickers are 28 pixels high, as a button is.
  They were 24 pixels high.
- In the normal density, a date picker and a time picker are 32 pixels high.
  They were 30 pixels high.
- A button with an icon has the height of a button with a text.
  It was 2 pixels higher.
- The controls of a row have equal heights at a display scaling of 125%, 150%, and 200%.
- In a narrow `SettingsCard`, the left edge of a `ToggleSwitch` without a text is below the left edge of the header.
  It was 12 pixels to the right.
- In a taller row, a combo box and an auto-complete box are in the vertical center.
  They were at the top.
- A `ComboBox` with the keyboard focus has the same frame as a button.
  The control drew a separate frame and cut it off.
- The back button of a `NavigationPage` and a tab of a `TabbedPage` with the keyboard focus have only the frame of a button.
  A second border was inside the frame.
- A `DataGrid` with the keyboard focus has one frame, around the current cell or the current group header.
  The frame has the corners and the side margins of the frame in a `TreeDataGrid`.
  Without a current cell, the frame is around the grid.
- An editable `ComboBox` with the focus has the background of a focused text box.
- A `Window` shows Mica, acrylic, or blur if an application only sets `TransparencyLevelHint`.
  Its background is transparent while the system draws the effect, and solid in every other case.
  The solid background covered the effect.
- The focused column in the flyout of a `DatePicker` and a `TimePicker` has its focus frame inside the column.
  The frame covered the next columns, and the flyout cut it off.
- The first column in the flyout of a `DatePicker` and a `TimePicker` has the focus frame if the keyboard opened the flyout.
  The frame was visible only after Tab.
- A disabled editable `ComboBox` has one background.
  The background of its text box was lighter in the dark theme.
- A focused numeric up-down with a validation error has the border color of the error.
- The selected text of a `TextBox`, a `NumericUpDown`, and a `SelectableTextBlock` is white in both themes.
  In the light theme, it was dark on the accent color.
- A closed `InfoBar` takes no space in a panel.
  Its margin and the spacing of the panel were visible.
- The sort icon of a `DataGrid` column is in the place that `VerticalContentAlignment` of its header sets.
  It was always in the vertical center of the header.
  A header has the same height with and without the icon.
- A child of an `EqualPanel` that needs more than the equal share takes the length that it needs if all children fit together.
  The panel cut the child, for example the longest text of a `Segmented`.
- In a narrow `EqualPanel`, a child fits its content into the length that it receives: a picture scales, and a text wraps or ends with an ellipsis.
  The panel cut off the end of the child.
- The shortcuts of a menu end at the right edge of the item.
  A submenu in the same menu moved them 34 pixels to the left.
- A resize moves the children of an `EqualPanel` only in the direction of the resize.
  The distance between two texts of a `Segmented` changed by a pixel back and forth.
- A menu item shows `Enter` for the Enter key.
  It showed `Return`.
- The `subtle` class removes the border, the rounded corners, and the background of a `DataGrid` inside a pane that has a frame.
- `DateTimeConverters.ToRelativeTime` returns the elapsed time when the clocks changed between the two times.
  In the hour after the clocks went back, a time of 40 minutes ago was `20 minutes from now`.
- `DateTimeConverters.ToRelativeTime` reads a value of the kind `Utc` as a UTC time.
  It read the value as a local time.
- `LookupFoundation.UI.Avalonia.TreeDataGrid` is a Fluent 2 theme of `TreeDataGrid.A` 1.0.1, a tree with columns.
  An application binds its rows to the `Model` property.
  The theme draws the grid lines of `GridLinesVisibility` and the alternating rows of `AreAlternatingRowsEnabled`.

# 0.1.0

The first release of the packages:

- `LookupFoundation.UI.Avalonia.Theme` is the Fluent 2 theme of Avalonia 12.2.2 with fixes of its bugs and with text of 13 pixels centered for Segoe UI.
- `LookupFoundation.UI.Avalonia` contains the controls, the icons, the converters, the navigation, and the dialog and notification services.
- `LookupFoundation.UI.Avalonia.DataGrid` is a Fluent 2 theme of the ProDataGrid `DataGrid`, switched by the density of the application.
- `LookupFoundation.UI.Avalonia.Playground` contains the pages of the gallery.
