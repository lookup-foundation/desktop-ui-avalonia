using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Icons;
using LookupFoundation.UI.Avalonia.Notifications;
using Microsoft.Extensions.Time.Testing;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;
using Button = Avalonia.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace LookupFoundation.UI.Avalonia.Tests.Notifications;

[TestExecutor<HeadlessTestExecutor>]
public sealed class NotificationServiceTests
{
    private const double WindowWidth = 800;
    private const double WindowHeight = 600;
    private const double EdgeMargin = 16;
    private const double StackSpacing = 8;
    private const int MaximumVisibleNotifications = 5;
    private const long TimerLimitTicks = 4_294_967_294 * TimeSpan.TicksPerMillisecond;

    private readonly FakeTimeProvider _timeProvider = new();

    [Test]
    [Arguments(NotificationType.Information)]
    [Arguments(NotificationType.Success)]
    [Arguments(NotificationType.Warning)]
    [Arguments(NotificationType.Error)]
    public async Task Show_EachSeverity_ShowsACardWithTheTitleTheMessageAndTheSeverity(NotificationType severity)
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        service.Show(new Notification("File not saved", "Close the file in the other application, and then try again.", severity));
        Dispatcher.UIThread.RunJobs();

        // Assert
        var card = FindCards(window).Single();
        var shownTexts = card.GetVisualDescendants().OfType<TextBlock>().Where(text => text.IsEffectivelyVisible).Select(text => text.Text).ToList();
        using (Assert.Multiple())
        {
            await Assert.That(card.NotificationType).IsEqualTo(severity);
            await Assert.That(shownTexts).Contains("File not saved");
            await Assert.That(shownTexts).Contains("Close the file in the other application, and then try again.");
        }
    }

    [Test]
    public async Task Show_ErrorWithTimeoutOf3Seconds_ClosesAtTheTimeout()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        service.Show(new Notification("File not saved", "Try again.", NotificationType.Error, TimeSpan.FromSeconds(3)));
        Dispatcher.UIThread.RunJobs();
        var card = FindCards(window).Single();

        // Act
        _timeProvider.Advance(TimeSpan.FromSeconds(3) - TimeSpan.FromMilliseconds(1));
        Dispatcher.UIThread.RunJobs();
        var isClosingBeforeTimeout = card.IsClosing;
        _timeProvider.Advance(TimeSpan.FromMilliseconds(1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isClosingBeforeTimeout).IsFalse();
            await Assert.That(card.IsClosing).IsTrue();
            await Assert.That(card.NotificationType).IsEqualTo(NotificationType.Error);
        }
    }

    [Test]
    public async Task Show_ZeroExpiration_StaysOpenUntilClosed()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        var notification = new Notification("Upload in progress", "Keep the application open.", expiration: TimeSpan.Zero);
        service.Show(notification);
        Dispatcher.UIThread.RunJobs();
        var card = FindCards(window).Single();

        // Act
        _timeProvider.Advance(TimeSpan.FromHours(1));
        Dispatcher.UIThread.RunJobs();
        var isClosingAfterAnHour = card.IsClosing;
        service.Close(notification);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isClosingAfterAnHour).IsFalse();
            await Assert.That(card.IsClosing).IsTrue();
        }
    }

    [Test]
    public async Task CloseButton_Click_ClosesTheNotification()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        service.Show(new Notification("Changes saved", "The changes are saved.", NotificationType.Success));
        Dispatcher.UIThread.RunJobs();
        var card = FindCards(window).Single();

        // Act
        // The open animation moves the card under the pointer.
        // The button receives a raised click wherever the card renders.
        FindPart<Button>(card, "CloseButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        // Assert
        await Assert.That(card.IsClosing).IsTrue();
    }

    [Test]
    public async Task Show_CardFinishesClosing_RemovesTheCardAndRunsOnCloseOnce()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        var closeCalls = 0;
        var notification = new Notification("Changes saved", "The changes are saved.", NotificationType.Success, TimeSpan.FromSeconds(3), onClose: () => closeCalls++);
        service.Show(notification);
        Dispatcher.UIThread.RunJobs();
        var card = FindCards(window).Single();
        service.Close(notification);

        // Act
        card.IsClosed = true;
        _timeProvider.Advance(TimeSpan.FromSeconds(3));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(FindCards(window)).IsEmpty().Because("after the close animation of the theme sets IsClosed, the manager removes the card");
            await Assert.That(closeCalls).IsEqualTo(1);
        }
    }

    [Test]
    [Arguments(MaximumVisibleNotifications, 0)]
    [Arguments(MaximumVisibleNotifications + 1, 1)]
    [Arguments(MaximumVisibleNotifications + 2, 2)]
    public async Task Show_SeveralNotifications_ClosesTheOldestBeyondTheMaximum(int shownNotifications, int expectedClosing)
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        for (var index = 0; index < shownNotifications; index++)
        {
            service.Show(new Notification($"Notification {index}", "Message."));
        }

        Dispatcher.UIThread.RunJobs();

        // Assert
        var cards = FindCards(window);
        var closingTitles = cards.Where(card => card.IsClosing).Select(card => ((INotification)card.Content!).Title!);
        var expectedTitles = Enumerable.Range(start: 0, expectedClosing).Select(index => $"Notification {index}");
        using (Assert.Multiple())
        {
            await Assert.That(closingTitles).IsEquivalentTo(expectedTitles);
            await Assert.That(cards.Count(card => !card.IsClosing)).IsEqualTo(MaximumVisibleNotifications);
        }
    }

    [Test]
    public async Task Show_ThreeNotifications_StacksThemAtTheTopRightWithoutOverlap()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        service.Show(new Notification("Update available", "Restart the application to finish the update."));
        service.Show(new Notification("Changes saved", "The changes are saved.", NotificationType.Success));
        service.Show(new Notification("File not saved", "Close the file in the other application, and then try again.", NotificationType.Error));
        Dispatcher.UIThread.RunJobs();

        // Assert
        var bounds = FindCards(window).Select(card => LayoutBoundsInWindow(card, window)).ToList();
        var newest = bounds[^1];
        using (Assert.Multiple())
        {
            await Assert.That(newest.Right).IsEqualTo(WindowWidth - EdgeMargin);
            await Assert.That(newest.Top).IsEqualTo(EdgeMargin).Because("the oldest notification closes at the end of the stack and doesn't move the others");
            await Assert.That(newest.Bottom + StackSpacing).IsEqualTo(bounds[1].Top);
            await Assert.That(bounds[1].Bottom + StackSpacing).IsEqualTo(bounds[0].Top);
        }
    }

    [Test]
    public async Task Show_FromBackgroundThread_ShowsTheNotificationOnTheUIThread()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        await Task.Run(() => service.Show(new Notification("Changes saved", "The changes are saved.", NotificationType.Success)));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(FindCards(window).Select(card => card.NotificationType)).IsEquivalentTo([NotificationType.Success]);
    }

    [Test]
    public async Task Show_BeforeTheWindowOpens_ShowsTheNotificationWhenTheWindowOpens()
    {
        // Arrange
        var window = new Window { Width = WindowWidth, Height = WindowHeight };
        var service = new NotificationService(_timeProvider);
        service.SetHost(window);
        service.Show(new Notification("Update available", "Restart the application to finish the update."));

        // Act
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var titles = window.GetVisualDescendants().OfType<NotificationCard>().Select(card => ((INotification)card.Content!).Title!).ToList();
        window.Close();
        await Assert.That(titles).IsEquivalentTo(["Update available"]);
    }

    [Test]
    public async Task Show_OneMoreThanTheMaximumBeforeTheWindowOpens_DropsTheOldestAndRunsItsOnCloseOnce()
    {
        // Arrange
        var pendingMaximum = WindowNotificationManager.MaxItemsProperty.GetDefaultValue(typeof(WindowNotificationManager));
        var window = new Window { Width = WindowWidth, Height = WindowHeight };
        var service = new NotificationService(_timeProvider);
        service.SetHost(window);
        var closedTitles = new List<string>();

        // Act
        for (var index = 0; index <= pendingMaximum; index++)
        {
            var title = $"Notification {index}";
            service.Show(new Notification(title, "Message.", onClose: () => closedTitles.Add(title)));
        }

        var closedBeforeTheWindowOpens = closedTitles.ToList();
        window.Show();
        Dispatcher.UIThread.RunJobs();

        // Assert
        var openTitles = window.GetVisualDescendants().OfType<NotificationCard>().Where(card => !card.IsClosing).Select(card => ((INotification)card.Content!).Title!).ToList();
        window.Close();
        var expectedOpenTitles = Enumerable.Range(pendingMaximum + 1 - MaximumVisibleNotifications, MaximumVisibleNotifications).Select(index => $"Notification {index}");
        using (Assert.Multiple())
        {
            await Assert.That(closedBeforeTheWindowOpens).IsEquivalentTo(["Notification 0"]).Because("the manager has no theme before the window opens and has the default maximum of its notifications");
            await Assert.That(closedTitles.Count(title => title == "Notification 0")).IsEqualTo(1);
            await Assert.That(openTitles).IsEquivalentTo(expectedOpenTitles, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Show_NoHost_ThrowsInvalidOperation()
    {
        // Arrange
        var service = new NotificationService(_timeProvider);

        // Act
        var action = () => service.Show(new Notification("Changes saved", "The changes are saved."));

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task Show_NegativeExpiration_ThrowsArgumentOutOfRange()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        var action = () => service.Show(new Notification("Changes saved", "The changes are saved.", expiration: TimeSpan.FromSeconds(-1)));

        // Assert
        await Assert.That(action).Throws<ArgumentOutOfRangeException>();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(FindCards(window)).IsEmpty();
    }

    [Test]
    public async Task Show_ExpirationAtTheTimerLimit_ClosesAtTheExpiration()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        var expiration = TimeSpan.FromTicks(TimerLimitTicks);
        service.Show(new Notification("Changes saved", "The changes are saved.", expiration: expiration));
        Dispatcher.UIThread.RunJobs();
        var card = FindCards(window).Single();

        // Act
        _timeProvider.Advance(expiration - TimeSpan.FromMilliseconds(1));
        Dispatcher.UIThread.RunJobs();
        var isClosingBeforeExpiration = card.IsClosing;
        _timeProvider.Advance(TimeSpan.FromMilliseconds(1));
        Dispatcher.UIThread.RunJobs();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isClosingBeforeExpiration).IsFalse();
            await Assert.That(card.IsClosing).IsTrue();
        }
    }

    [Test]
    [Arguments(TimerLimitTicks + 1)]
    [Arguments(long.MaxValue)]
    public async Task Show_ExpirationAboveTheTimerLimit_ThrowsArgumentOutOfRange(long expirationTicks)
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);

        // Act
        var action = () => service.Show(new Notification("Changes saved", "The changes are saved.", expiration: TimeSpan.FromTicks(expirationTicks)));

        // Assert
        await Assert.That(action).Throws<ArgumentOutOfRangeException>();
        Dispatcher.UIThread.RunJobs();
        await Assert.That(FindCards(window)).IsEmpty();
    }

    [Test]
    public async Task SetHost_SecondHost_ThrowsInvalidOperation()
    {
        // Arrange
        using var window = ShowHostWindow();
        var service = CreateService(window);
        var hostWindow = window.Window;

        // Act
        var action = () => service.SetHost(hostWindow);

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();
    }

    private static ControlWindow ShowHostWindow()
    {
        return ControlWindow.Show(new Border(), WindowWidth, WindowHeight);
    }

    private NotificationService CreateService(ControlWindow window)
    {
        var service = new NotificationService(_timeProvider);
        service.SetHost(window.Window);

        return service;
    }

    private static List<NotificationCard> FindCards(ControlWindow window)
    {
        return window.Window.GetVisualDescendants().OfType<NotificationCard>().ToList();
    }

    private static T FindPart<T>(NotificationCard card, string name) where T : Control
    {
        return card.GetTemplateDescendants().OfType<T>().Single(part => part.Name == name);
    }

    private static string? FindText(NotificationCard card, string name)
    {
        return card.GetLogicalDescendants().OfType<TextBlock>().Single(text => text.Name == name).Text;
    }

    /// <summary>
    ///     Adds the layout offsets of the ancestors without the render transforms of the open animation.
    /// </summary>
    private static Rect LayoutBoundsInWindow(Visual visual, ControlWindow window)
    {
        var position = visual.Bounds.Position;
        for (var parent = visual.GetVisualParent(); parent is not null && parent != window.Window; parent = parent.GetVisualParent())
        {
            position += parent.Bounds.Position;
        }

        return new Rect(position, visual.Bounds.Size);
    }

    private static Color? ColorOf(IBrush? brush)
    {
        return (brush as ISolidColorBrush)?.Color;
    }

    private static Color? FindColor(NotificationCard card, string resourceKey)
    {
        card.TryFindResource(resourceKey, card.ActualThemeVariant, out var brush);

        return ColorOf(brush as IBrush);
    }
}
