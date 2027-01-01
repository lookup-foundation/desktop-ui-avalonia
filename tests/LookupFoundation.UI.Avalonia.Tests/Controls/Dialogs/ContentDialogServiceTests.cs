using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Threading;
using LookupFoundation.UI.Avalonia.Controls;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Controls;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class ContentDialogServiceTests
{
    [Test]
    public async Task ShowAsync_DialogClosed_CompletesAndShowsTheDialogInTheHost()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var service = new ContentDialogService();
        var dialog = new ContentDialog();
        service.SetHost(host);

        // Act
        var showTask = service.ShowAsync(dialog);
        var shownContent = host.Content;
        dialog.Hide();
        await showTask;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(shownContent).IsSameReferenceAs(dialog);
            await Assert.That(host.Content).IsNull();
        }
    }

    [Test]
    public async Task ShowAsync_PrimaryButtonClicked_ReturnsPrimary()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host, width: 800, height: 600);
        var service = new ContentDialogService();
        var dialog = new ContentDialog
        {
            PrimaryButtonText = "Add",
            CloseButtonText = "Cancel"
        };

        service.SetHost(host);
        var showTask = service.ShowAsync(dialog);
        Dispatcher.UIThread.RunJobs();

        // Act
        window.Click(dialog.GetTemplateDescendants().OfType<Button>().Single(button => button.Name == "PART_PrimaryButton"));
        Dispatcher.UIThread.RunJobs();

        // Assert
        await Assert.That(showTask.IsCompletedSuccessfully).IsTrue();
        await Assert.That(await showTask).IsEqualTo(ContentDialogResult.Primary);
    }

    [Test]
    public async Task ShowAsync_SecondDialogWhileOneIsOpen_ThrowsAndTheFirstCompletesOnClose()
    {
        // Arrange
        var host = new ContentPresenter();
        using var window = ControlWindow.Show(host);
        var service = new ContentDialogService();
        var firstDialog = new ContentDialog();
        service.SetHost(host);
        var firstShowTask = service.ShowAsync(firstDialog);

        // Act
        var action = () => service.ShowAsync(new ContentDialog());

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();

        firstDialog.Hide();
        await firstShowTask;
        await Assert.That(firstShowTask.IsCompletedSuccessfully).IsTrue();
    }

    [Test]
    public async Task ShowAsync_NoHost_Throws()
    {
        // Arrange
        var service = new ContentDialogService();

        // Act
        var action = () => service.ShowAsync(new ContentDialog());

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>().WithMessageContaining("SetHost");
    }

    [Test]
    public async Task ShowAsync_DialogOfAnotherHost_ThrowsAndShowsNothing()
    {
        // Arrange
        var host = new ContentPresenter();
        var otherHost = new ContentPresenter();
        var service = new ContentDialogService();
        service.SetHost(host);

        // Act
        var action = () => service.ShowAsync(new ContentDialog(otherHost));

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();
        await Assert.That(host.Content).IsNull();
    }

    [Test]
    public async Task SetHost_SecondHost_ThrowsAndKeepsTheFirst()
    {
        // Arrange
        var host = new ContentPresenter();
        var service = new ContentDialogService();
        service.SetHost(host);

        // Act
        var action = () => service.SetHost(new ContentPresenter());

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>();
        await Assert.That(service.GetHost()).IsSameReferenceAs(host);
    }
}
