# 0.1.1

- `EmptyState` shows why a page has no content and what to do next, with an icon, a header, a description, and an action in the center of the page.
  A screen reader announces the header and the description when the state appears and when they change.
- `NavigationMenu` of the gallery is a control of `LookupFoundation.UI.Avalonia` in the namespace `LookupFoundation.UI.Avalonia.Navigation`.
  It replaces `LookupFoundation.UI.Avalonia.Playground.Controls.NavigationMenu`, and its property `VisibleItems` is removed.
- `FooterItemsSource` of a `NavigationMenu` lists the sections at the bottom of the menu, such as the settings.
  They stay in view while the other sections scroll.
- The arrow keys move the focus in a `NavigationMenu`, and Enter or Space opens the focused section.
  An arrow key opened every section that it reached and closed a drawer over the content.
- `Segmented` is a control of `LookupFoundation.UI.Avalonia` that selects one option from adjoining segments of text, icons, or both.
- With a light accent color, a link and an accent button of the dark theme have the hue of the accent color.
  They were white or almost white.
- With a light accent color, a link of the light theme is darker and easier to read.
- A text box has the border of a combo box, without the dark line at the bottom.
- A focused text box has an even neutral border of 1 pixel, without the line in the accent color.
- The auto-complete box, the numeric up-down, the button spinner, the calendar date picker, and the editable combo box draw their focus in the same way.
- The text of a single-line text box and of an auto-complete box is in the vertical center when the box is taller than the line.
- The text of an editable combo box is on the same line as the text of a combo box.
- A focused numeric up-down with a validation error keeps the color of the error.
- A menu item shows `Enter` for the Enter key, and no longer `Return`.

# 0.1.0

The first release of the packages:

- `LookupFoundation.UI.Avalonia.Theme` is the Fluent 2 theme of Avalonia 12.2.2 with fixes of its bugs and with text of 13 pixels centered for Segoe UI.
- `LookupFoundation.UI.Avalonia` contains the controls, the icons, the converters, the navigation, and the dialog and notification services.
- `LookupFoundation.UI.Avalonia.DataGrid` is a Fluent 2 theme of the ProDataGrid `DataGrid`, switched by the density of the application.
- `LookupFoundation.UI.Avalonia.Playground` contains the pages of the gallery.
