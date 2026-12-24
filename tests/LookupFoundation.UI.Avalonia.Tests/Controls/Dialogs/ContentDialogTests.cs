using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
public sealed class ContentDialogTests
{
    [Test]
    public async Task Hide_OpenDialog_ReturnsNoneAndEmptiesTheHost()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var dialog = new ContentDialog(host) { PrimaryButtonText = "Add" };
        var closedEvents = 0;
        dialog.Closed += (_, _) => closedEvents++;
        var showTask = dialog.ShowAsync();

        // Act
        dialog.Hide();
        var result = await showTask;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(result).IsEqualTo(ContentDialogResult.None);
            await Assert.That(host.Content).IsNull();
            await Assert.That(closedEvents).IsEqualTo(1);
        }
    }

    [Test]
    public async Task Hide_ClosingCanceled_KeepsTheDialogOpen()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var dialog = new ContentDialog(host);
        dialog.Closing += (_, eventArgs) => eventArgs.Cancel = true;
        var showTask = dialog.ShowAsync();

        // Act
        dialog.Hide();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(showTask.IsCompleted).IsFalse();
            await Assert.That(host.Content).IsSameReferenceAs(dialog);
        }
    }

    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task Button_Click_RunsTheCommandAndClosesWithTheResultOfTheButton(ContentDialogButton button, ContentDialogResult expectedResult)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var events = new List<string>();
        var dialog = CreateDialogWithThreeButtons(host, events);
        dialog.Closing += (_, _) => events.Add("Closing");
        dialog.Closed += (_, _) => events.Add("Closed");
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Click(FindButton(dialog, button));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        var result = await showTask;
        using (Assert.Multiple())
        {
            await Assert.That(result).IsEqualTo(expectedResult);
            await Assert.That(events).IsEquivalentTo([$"Ran {button}", "Closing", "Closed"], CollectionOrdering.Matching).Because("the command runs before the dialog closes");
            await Assert.That(host.Content).IsNull();
        }
    }

    [Test]
    public async Task Button_ClickWithACommandThatCannotExecute_ClosesWithoutRunningTheCommand()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var executions = 0;
        var dialog = new ContentDialog(host)
        {
            PrimaryButtonText = "Add",
            PrimaryButtonCommand = new RelayCommand(() => executions++, () => false)
        };

        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        var primaryButton = FindButton(dialog, ContentDialogButton.Primary);
        var isEnabledBeforeTheClick = primaryButton.IsEffectivelyEnabled;

        // Act
        window.Click(primaryButton);
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        var result = await showTask;
        using (Assert.Multiple())
        {
            await Assert.That(isEnabledBeforeTheClick).IsTrue().Because("the command doesn't disable the button");
            await Assert.That(executions).IsEqualTo(0);
            await Assert.That(result).IsEqualTo(ContentDialogResult.Primary);
        }
    }

    [Test]
    [Arguments(ContentDialogButton.Primary)]
    [Arguments(ContentDialogButton.Secondary)]
    public async Task Button_ClickWhileDisabled_KeepsTheDialogOpen(ContentDialogButton button)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var events = new List<string>();
        var dialog = CreateDialogWithThreeButtons(host, events);
        dialog.IsPrimaryButtonEnabled = false;
        dialog.IsSecondaryButtonEnabled = false;
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        var disabledButton = FindButton(dialog, button);

        // Act
        window.Click(disabledButton);
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(disabledButton.IsEffectivelyEnabled).IsFalse();
            await Assert.That(showTask.IsCompleted).IsFalse();
            await Assert.That(host.Content).IsSameReferenceAs(dialog);
            await Assert.That(events).IsEmpty();
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Button_ClickWithTheClosingCanceled_RunsTheCommandAndKeepsTheDialogOpen()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var executions = 0;
        var dialog = new ContentDialog(host)
        {
            CloseButtonText = "Cancel",
            CloseButtonCommand = new RelayCommand(() => executions++)
        };

        dialog.Closing += (_, eventArgs) => eventArgs.Cancel = true;
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Click(FindButton(dialog, ContentDialogButton.Close));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(executions).IsEqualTo(1);
            await Assert.That(showTask.IsCompleted).IsFalse();
            await Assert.That(host.Content).IsSameReferenceAs(dialog);
        }
    }

    [Test]
    [Arguments(ContentDialogButton.Primary, null)]
    [Arguments(ContentDialogButton.Primary, "")]
    [Arguments(ContentDialogButton.Secondary, "")]
    [Arguments(ContentDialogButton.Close, "")]
    public async Task ButtonText_NullOrEmpty_HidesTheButton(ContentDialogButton hiddenButton, string? text)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var dialog = CreateDialogWithThreeButtons(host, []);
        dialog.SetValue(GetButtonTextProperty(hiddenButton), text);

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            foreach (var button in new[] { ContentDialogButton.Primary, ContentDialogButton.Secondary, ContentDialogButton.Close })
            {
                await Assert.That(FindButton(dialog, button).IsEffectivelyVisible).IsEqualTo(button != hiddenButton);
            }
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task ButtonText_NoneSet_HidesTheRowOfButtons()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var content = new Border { Height = 40 };
        var dialog = new ContentDialog(host)
        {
            Content = content,
            DialogWidth = 448
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var inside = GetInnerBounds(dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(FindTemplatePart<Control>(dialog, "CommandSpace").IsVisible).IsFalse();
            await Assert.That(inside.Bottom - GetBoundsIn(content, dialogBorder).Bottom).IsEqualTo(24d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task ButtonRow_CloseAndPrimaryButtons_SplitsTheRowInEqualWidthsFromCloseToPrimary()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var dialog = new ContentDialog(host)
        {
            Title = "Add a comment",
            Content = new Border { Height = 40 },
            PrimaryButtonText = "Add",
            CloseButtonText = "Cancel",
            DialogWidth = 448
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var closeButton = GetBoundsIn(FindButton(dialog, ContentDialogButton.Close), dialogBorder);
        var primaryButton = GetBoundsIn(FindButton(dialog, ContentDialogButton.Primary), dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(closeButton.Left).IsEqualTo(25d).Because("the 1-pixel border and the padding of 24 come before the row");
            await Assert.That(closeButton.Width).IsEqualTo(195d);
            await Assert.That(primaryButton.Left - closeButton.Right).IsEqualTo(8d);
            await Assert.That(primaryButton.Width).IsEqualTo(195d);
            await Assert.That(closeButton.Height).IsEqualTo(primaryButton.Height);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    [Arguments(ContentDialogButton.Primary)]
    [Arguments(ContentDialogButton.Secondary)]
    [Arguments(ContentDialogButton.Close)]
    public async Task ButtonRow_OneButton_TakesTheRightHalfOfTheRow(ContentDialogButton button)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var dialog = new ContentDialog(host)
        {
            Title = "Settings",
            Content = new Border { Height = 40 },
            DialogWidth = 448
        };

        dialog.SetValue(GetButtonTextProperty(button), "Close");

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var placed = GetBoundsIn(FindButton(dialog, button), dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(placed.Left).IsEqualTo(228d).Because("the button takes the column of the second of two buttons");
            await Assert.That(placed.Width).IsEqualTo(195d);
            await Assert.That(GetInnerBounds(dialogBorder).Right - placed.Right).IsEqualTo(24d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task ButtonRow_ThreeButtons_SplitsTheRowInEqualWidthsFromCloseToPrimary()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var dialog = CreateDialogWithThreeButtons(host, []);
        dialog.DialogWidth = 448;

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var closeButton = GetBoundsIn(FindButton(dialog, ContentDialogButton.Close), dialogBorder);
        var secondaryButton = GetBoundsIn(FindButton(dialog, ContentDialogButton.Secondary), dialogBorder);
        var primaryButton = GetBoundsIn(FindButton(dialog, ContentDialogButton.Primary), dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(closeButton.Left).IsEqualTo(25d);
            await Assert.That(secondaryButton.Left - closeButton.Right).IsEqualTo(8d);
            await Assert.That(primaryButton.Left - secondaryButton.Right).IsEqualTo(8d);
            await Assert.That(secondaryButton.Width).IsEqualTo(closeButton.Width);
            await Assert.That(primaryButton.Width).IsEqualTo(closeButton.Width);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    [Arguments(ContentDialogButton.None)]
    [Arguments(ContentDialogButton.Primary)]
    [Arguments(ContentDialogButton.Secondary)]
    [Arguments(ContentDialogButton.Close)]
    public async Task DefaultButton_Set_GivesOnlyTheDefaultButtonTheAccentLook(ContentDialogButton defaultButton)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var dialog = CreateDialogWithThreeButtons(host, []);
        dialog.DefaultButton = defaultButton;

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            foreach (var button in new[] { ContentDialogButton.Primary, ContentDialogButton.Secondary, ContentDialogButton.Close })
            {
                await Assert.That(FindButton(dialog, button).Classes.Contains("accent")).IsEqualTo(button == defaultButton);
            }
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Escape_DialogWithACloseButton_RunsTheCloseCommandAndReturnsNone()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var events = new List<string>();
        var dialog = CreateDialogWithThreeButtons(host, events);
        dialog.DefaultButton = ContentDialogButton.Primary;
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Escape);

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        var result = await showTask;
        using (Assert.Multiple())
        {
            await Assert.That(result).IsEqualTo(ContentDialogResult.None);
            await Assert.That(events).IsEquivalentTo(["Ran Close"]);
        }
    }

    [Test]
    public async Task Escape_DialogWithoutACloseButton_ReturnsNone()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var executions = 0;
        var dialog = new ContentDialog(host)
        {
            PrimaryButtonText = "Add",
            PrimaryButtonCommand = new RelayCommand(() => executions++),
            DefaultButton = ContentDialogButton.Primary
        };

        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Escape);

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        var result = await showTask;
        using (Assert.Multiple())
        {
            await Assert.That(result).IsEqualTo(ContentDialogResult.None);
            await Assert.That(executions).IsEqualTo(0);
        }
    }

    [Test]
    [Arguments(ContentDialogButton.Primary, ContentDialogResult.Primary)]
    [Arguments(ContentDialogButton.Secondary, ContentDialogResult.Secondary)]
    [Arguments(ContentDialogButton.Close, ContentDialogResult.None)]
    public async Task Enter_DefaultButtonSet_RunsItsCommandAndClosesWithItsResult(ContentDialogButton defaultButton, ContentDialogResult expectedResult)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var events = new List<string>();
        var dialog = CreateDialogWithThreeButtons(host, events);
        dialog.DefaultButton = defaultButton;
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Enter);

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        var result = await showTask;
        using (Assert.Multiple())
        {
            await Assert.That(result).IsEqualTo(expectedResult);
            await Assert.That(events).IsEquivalentTo([$"Ran {defaultButton}"]);
        }
    }

    [Test]
    [Arguments(ContentDialogButton.None, true)]
    [Arguments(ContentDialogButton.Primary, false)]
    public async Task Enter_NoEnabledDefaultButton_KeepsTheDialogOpen(ContentDialogButton defaultButton, bool isPrimaryButtonEnabled)
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var events = new List<string>();
        var dialog = CreateDialogWithThreeButtons(host, events);
        dialog.DefaultButton = defaultButton;
        dialog.IsPrimaryButtonEnabled = isPrimaryButtonEnabled;
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Press(Key.Enter);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(showTask.IsCompleted).IsFalse();
            await Assert.That(events).IsEmpty();
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Enter_FocusInATextBoxThatAcceptsReturn_AddsALineAndKeepsTheDialogOpen()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var textBox = new TextBox
        {
            AcceptsReturn = true,
            Text = "First line"
        };

        var dialog = new ContentDialog(host)
        {
            Content = textBox,
            PrimaryButtonText = "Add",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary
        };

        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        textBox.Focus();
        textBox.CaretIndex = textBox.Text.Length;

        // Act
        window.Press(Key.Enter);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(textBox.Text).IsEqualTo("First line" + textBox.NewLine);
            await Assert.That(showTask.IsCompleted).IsFalse();
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Enter_FocusInASingleLineTextBox_PressesTheDefaultButton()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var textBox = new TextBox { Text = "Kitchen" };
        var dialog = new ContentDialog(host)
        {
            Content = textBox,
            PrimaryButtonText = "Rename",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Primary
        };

        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        textBox.Focus();

        // Act
        window.Press(Key.Enter);

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        await Assert.That(await showTask).IsEqualTo(ContentDialogResult.Primary);
    }

    [Test]
    public async Task ShowAsync_SecondDialogInTheSameHost_ThrowsAndKeepsTheFirstOpen()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var firstDialog = new ContentDialog(host);
        var secondDialog = new ContentDialog(host);
        var firstShowTask = firstDialog.ShowAsync();

        // Act
        var action = () => secondDialog.ShowAsync();

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>().WithMessageContaining("another content dialog");
        await Assert.That(host.Content).IsSameReferenceAs(firstDialog);

        firstDialog.Hide();
        await firstShowTask;
    }

    [Test]
    public async Task ShowAsync_SameDialogTwice_ThrowsAndKeepsTheFirstShow()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var dialog = new ContentDialog(host);
        var showTask = dialog.ShowAsync();

        // Act
        var action = () => dialog.ShowAsync();

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>().WithMessageContaining("already open");

        dialog.Hide();
        await showTask;
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
    }

    [Test]
    public async Task ShowAsync_TokenCanceled_ClosesWithoutTheClosingEvent()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        using var cancellationSource = new CancellationTokenSource();
        var dialog = new ContentDialog(host);
        var closingEvents = 0;
        var closedEvents = 0;
        dialog.Closing += (_, _) => closingEvents++;
        dialog.Closed += (_, _) => closedEvents++;
        var showTask = dialog.ShowAsync(cancellationSource.Token);

        // Act
        await cancellationSource.CancelAsync();

        // Assert
        await Assert.That(() => showTask).Throws<OperationCanceledException>();
        using (Assert.Multiple())
        {
            await Assert.That(host.Content).IsNull();
            await Assert.That(closingEvents).IsEqualTo(0);
            await Assert.That(closedEvents).IsEqualTo(1);
        }
    }

    [Test]
    public async Task ShowAsync_WindowClosesWhileOpen_CompletesTheShow()
    {
        // Arrange
        var host = new ContentPresenter();
        var window = ControlWindow.Show(host);
        var dialog = new ContentDialog(host);
        var showTask = dialog.ShowAsync();

        // Act
        window.Dispose();
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue().Because("a dialog closes when it detaches from the visual tree");
    }

    [Test]
    public async Task ShowAsync_AfterTheDialogClosed_ShowsItAgain()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var dialog = new ContentDialog(host);
        var firstShowTask = dialog.ShowAsync();
        dialog.Hide();
        await firstShowTask;

        // Act
        var secondShowTask = dialog.ShowAsync();

        // Assert
        await Assert.That(host.Content).IsSameReferenceAs(dialog);

        dialog.Hide();
        await secondShowTask;
    }

    [Test]
    public async Task ShowAsync_NoHost_Throws()
    {
        // Arrange
        var dialog = new ContentDialog();

        // Act
        var action = () => dialog.ShowAsync();

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task Padding_Uniform24_PlacesTheContent24PixelsInsideTheBorder()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var content = new Border { Width = 200, Height = 40 };
        var dialog = new ContentDialog(host)
        {
            Content = content,
            Padding = new Thickness(24)
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var inside = GetInnerBounds(dialogBorder);
        var placed = GetBoundsIn(content, dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(placed.Left - inside.Left).IsEqualTo(24d);
            await Assert.That(placed.Top - inside.Top).IsEqualTo(24d);
            await Assert.That(inside.Right - placed.Right).IsEqualTo(24d);
            await Assert.That(inside.Bottom - placed.Bottom).IsEqualTo(24d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Template_TitleContentAndButtons_Pads24AndPuts16BetweenThem()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var content = new Border { Height = 100 };
        var dialog = new ContentDialog(host)
        {
            Title = "Add a comment",
            Content = content,
            PrimaryButtonText = "Add",
            CloseButtonText = "Cancel",
            DialogWidth = 448
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var inside = GetInnerBounds(dialogBorder);
        var title = GetBoundsIn(FindTemplatePart<Control>(dialog, "PART_TitlePresenter"), dialogBorder);
        var placedContent = GetBoundsIn(content, dialogBorder);
        var buttons = GetBoundsIn(FindButton(dialog, ContentDialogButton.Primary), dialogBorder);
        using (Assert.Multiple())
        {
            await Assert.That(title.Top - inside.Top).IsEqualTo(24d);
            await Assert.That(title.Left - inside.Left).IsEqualTo(24d);
            await Assert.That(title.Height).IsEqualTo(28d).Because("the title takes the line height of Subtitle");
            await Assert.That(placedContent.Top - title.Bottom).IsEqualTo(16d);
            await Assert.That(placedContent.Left - inside.Left).IsEqualTo(24d);
            await Assert.That(inside.Right - placedContent.Right).IsEqualTo(24d);
            await Assert.That(buttons.Top - placedContent.Bottom).IsEqualTo(16d);
            await Assert.That(inside.Bottom - buttons.Bottom).IsEqualTo(24d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task DialogHeight_NotSet_FollowsTheHeightOfTheContent()
    {
        // Arrange
        var host = new ContentPresenter { Width = 800, Height = 600 };
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var content = new Border { Height = 100 };
        var dialog = new ContentDialog(host)
        {
            Title = "Add a comment",
            Content = content,
            PrimaryButtonText = "Add",
            CloseButtonText = "Cancel",
            DialogWidth = 448
        };

        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var initialBounds = GetBoundsIn(dialogBorder, host);

        // Act
        content.Height = 131;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var grownBounds = GetBoundsIn(dialogBorder, host);
        using (Assert.Multiple())
        {
            await Assert.That(initialBounds.Height).IsEqualTo(242d).Because("the border, the padding, the title, the content, the button row, and two gaps of 16 add up to 242");
            await Assert.That(grownBounds.Height - initialBounds.Height).IsEqualTo(31d);
            await Assert.That(initialBounds.Center).IsEqualTo(new Point(x: 400, y: 300)).Because("the dialog is centered in its host");
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task Hide_ClosedDialog_RaisesNoClosingEvent()
    {
        // Arrange
        var dialog = new ContentDialog();
        var closingEvents = 0;
        dialog.Closing += (_, _) => closingEvents++;

        // Act
        dialog.Hide();

        // Assert
        await Assert.That(closingEvents).IsEqualTo(0);
    }

    [Test]
    public async Task ShowAsync_ContentTallerThanTheDialog_ScrollsTheContentWithTheWheel()
    {
        // Arrange
        var host = new ContentPresenter { Width = 600, Height = 400 };
        using var window = ControlWindow.Show(host, width: 600, height: 400);
        var content = new Border { Width = 200, Height = 2000 };
        var dialog = new ContentDialog(host) { Content = content };
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        var contentScroll = FindTemplatePart<ScrollViewer>(dialog, "PART_ContentScroll");
        var contentCenter = content.TranslatePoint(new Point(x: 100, y: 20), window.Window)!.Value;

        // Act
        window.Window.MouseWheel(contentCenter, new Vector(x: 0, y: -1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(contentScroll.Extent.Height).IsGreaterThan(contentScroll.Viewport.Height);
            await Assert.That(contentScroll.Offset.Y).IsGreaterThan(0d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task ShowAsync_ContentTallerThanTheHost_KeepsTheMarginToEachEdgeAndScrollsTheContent()
    {
        // Arrange
        var host = new ContentPresenter { Width = 600, Height = 400 };
        using var window = ControlWindow.Show(host, width: 600, height: 400);
        var dialog = new ContentDialog(host)
        {
            Title = "Title",
            Content = new Border { Height = 2000 },
            HorizontalContentAlignment = HorizontalAlignment.Stretch
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var contentScroll = FindTemplatePart<ScrollViewer>(dialog, "PART_ContentScroll");
        var placed = new Rect(dialogBorder.TranslatePoint(point: default, host)!.Value, dialogBorder.Bounds.Size);
        using (Assert.Multiple())
        {
            await Assert.That(placed.Left).IsEqualTo(24d);
            await Assert.That(placed.Top).IsEqualTo(24d);
            await Assert.That(host.Bounds.Width - placed.Right).IsEqualTo(24d);
            await Assert.That(host.Bounds.Height - placed.Bottom).IsEqualTo(24d);
            await Assert.That(contentScroll.Extent.Height).IsGreaterThan(contentScroll.Viewport.Height).Because("content taller than the space inside the margin scrolls");
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task DialogWidth_400InAWideHost_Is400PixelsWide()
    {
        // Arrange
        var host = new ContentPresenter { Width = 1000, Height = 600 };
        using var window = ControlWindow.Show(host, width: 1000, height: 600);
        var dialog = new ContentDialog(host)
        {
            Title = "Title",
            Content = new Border { Width = 100, Height = 40 },
            DialogWidth = 400,
            DialogHeight = 300,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        using (Assert.Multiple())
        {
            await Assert.That(dialogBorder.Bounds.Width).IsEqualTo(400d).Because("the centered dialog takes the exact width and doesn't shrink to its content");
            await Assert.That(dialogBorder.Bounds.Height).IsEqualTo(300d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task DialogWidth_LargerThanTheHost_KeepsTheMarginToEachEdge()
    {
        // Arrange
        var host = new ContentPresenter { Width = 600, Height = 400 };
        using var window = ControlWindow.Show(host, width: 600, height: 400);
        var dialog = new ContentDialog(host)
        {
            Title = "Title",
            Content = new Border { Height = 40 },
            DialogWidth = 2000,
            DialogHeight = 2000,
            DialogMaxWidth = double.PositiveInfinity,
            DialogMaxHeight = double.PositiveInfinity,
            HorizontalContentAlignment = HorizontalAlignment.Center,
            VerticalContentAlignment = VerticalAlignment.Center
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        var placed = new Rect(dialogBorder.TranslatePoint(point: default, host)!.Value, dialogBorder.Bounds.Size);
        using (Assert.Multiple())
        {
            await Assert.That(placed.Left).IsEqualTo(24d);
            await Assert.That(placed.Top).IsEqualTo(24d);
            await Assert.That(host.Bounds.Width - placed.Right).IsEqualTo(24d);
            await Assert.That(host.Bounds.Height - placed.Bottom).IsEqualTo(24d);
        }

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task DialogWidth_LargerThanDialogMaxWidth_TakesTheMaximum()
    {
        // Arrange
        var host = new ContentPresenter { Width = 1000, Height = 600 };
        using var window = ControlWindow.Show(host, width: 1000, height: 600);
        var dialog = new ContentDialog(host)
        {
            DialogWidth = 800,
            DialogMaxWidth = 480
        };

        // Act
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        await Assert.That(dialogBorder.Bounds.Width).IsEqualTo(480d);

        dialog.Hide();
        await showTask;
    }

    [Test]
    public async Task DialogWidth_ChangedWhileOpen_ResizesTheDialog()
    {
        // Arrange
        var host = new ContentPresenter { Width = 1000, Height = 600 };
        using var window = ControlWindow.Show(host, width: 1000, height: 600);
        var dialog = new ContentDialog(host) { DialogWidth = 400 };
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        // Act
        dialog.DialogWidth = 600;
        Dispatcher.UIThread.RunJobs();

        // Assert
        var dialogBorder = FindTemplatePart<Border>(dialog, "PART_DialogBorder");
        await Assert.That(dialogBorder.Bounds.Width).IsEqualTo(600d);

        dialog.Hide();
        await showTask;
    }

    [Test]
    [Arguments(2000d, false, true, true, false)]
    [Arguments(2000d, true, true, false, true)]
    [Arguments(2000d, true, false, false, false)]
    [Arguments(40d, false, true, false, true)]
    [Arguments(40d, false, false, false, true)]
    public async Task PointerWheel_DownOverTheContent_ScrollsTheParentOnlyAtTheEndOrWithoutOverflow(double contentHeight, bool isScrolledToTheEnd, bool isScrollChainingEnabled, bool expectedContentScrolled, bool expectedParentScrolled)
    {
        // Arrange
        var host = new ContentPresenter { Height = 400 };
        var parent = new ScrollViewer
        {
            Width = 600,
            Height = 400,
            Content = new StackPanel { Children = { host, new Border { Height = 400 } } }
        };

        using var window = ControlWindow.Show(parent, width: 600, height: 400);
        var content = new Border { Width = 200, Height = contentHeight };
        var dialog = new ContentDialog(host) { Content = content };
        ScrollViewer.SetIsScrollChainingEnabled(dialog, isScrollChainingEnabled);
        var showTask = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();

        var contentScroll = FindTemplatePart<ScrollViewer>(dialog, "PART_ContentScroll");
        var initialOffset = isScrolledToTheEnd ? contentScroll.ScrollBarMaximum.Y : 0;
        contentScroll.Offset = new Vector(x: 0, initialOffset);
        Dispatcher.UIThread.RunJobs();
        var pointerPosition = contentScroll.TranslatePoint(new Point(x: 100, y: 20), window.Window)!.Value;

        // Act
        window.Window.MouseWheel(pointerPosition, new Vector(x: 0, y: -1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(contentScroll.Offset.Y > initialOffset).IsEqualTo(expectedContentScrolled);
            await Assert.That(parent.Offset.Y > 0).IsEqualTo(expectedParentScrolled);
        }

        dialog.Hide();
        await showTask;
    }

    private static ContentDialog CreateDialogWithThreeButtons(ContentPresenter host, List<string> events)
    {
        return new ContentDialog(host)
        {
            Title = "Save the changes?",
            Content = new Border { Height = 40 },
            PrimaryButtonText = "Save",
            PrimaryButtonCommand = new RelayCommand<string>(parameter => events.Add($"Ran {parameter}")),
            PrimaryButtonCommandParameter = nameof(ContentDialogButton.Primary),
            SecondaryButtonText = "Don't save",
            SecondaryButtonCommand = new RelayCommand<string>(parameter => events.Add($"Ran {parameter}")),
            SecondaryButtonCommandParameter = nameof(ContentDialogButton.Secondary),
            CloseButtonText = "Cancel",
            CloseButtonCommand = new RelayCommand<string>(parameter => events.Add($"Ran {parameter}")),
            CloseButtonCommandParameter = nameof(ContentDialogButton.Close)
        };
    }

    private static StyledProperty<string?> GetButtonTextProperty(ContentDialogButton button)
    {
        return button switch
        {
            ContentDialogButton.Primary => ContentDialog.PrimaryButtonTextProperty,
            ContentDialogButton.Secondary => ContentDialog.SecondaryButtonTextProperty,
            _ => ContentDialog.CloseButtonTextProperty
        };
    }

    private static Button FindButton(ContentDialog dialog, ContentDialogButton button)
    {
        return FindTemplatePart<Button>(dialog, $"PART_{button}Button");
    }

    private static Rect GetBoundsIn(Visual visual, Visual relativeTo)
    {
        return new Rect(visual.TranslatePoint(point: default, relativeTo)!.Value, visual.Bounds.Size);
    }

    private static Rect GetInnerBounds(Border border)
    {
        return new Rect(border.Bounds.Size).Deflate(border.BorderThickness);
    }

    private static T FindTemplatePart<T>(ContentDialog dialog, string name) where T : Control
    {
        return dialog.GetTemplateDescendants().OfType<T>().Single(part => part.Name == name);
    }
}
