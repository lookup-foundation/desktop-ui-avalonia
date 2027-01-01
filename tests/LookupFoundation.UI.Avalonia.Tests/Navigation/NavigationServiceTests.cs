using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using LookupFoundation.UI.Avalonia.Navigation;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace LookupFoundation.UI.Avalonia.Tests.Navigation;

[TestExecutor<HeadlessTestExecutor>]
internal sealed class NavigationServiceTests
{
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task SetRootAsync_NavigationCallback_ObservesTheDestinationItem(bool hasMenuEntry)
    {
        // Arrange
        var destinationPage = new SecondPage();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(destinationPage));
        var viewModel = new CurrentItemViewModel(serviceWindow.Service);
        destinationPage.DataContext = viewModel;
        await serviceWindow.Service.SetRootAsync(new NavigationItem { Header = "Home", PageType = typeof(FirstPage) });
        var destination = new NavigationItem { Header = "Category", PageType = typeof(SecondPage) };

        // Act
        if (hasMenuEntry)
        {
            await serviceWindow.Service.SetRootAsync(destination);
        }
        else
        {
            await serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Category");
        }

        // Assert
        await Assert.That(viewModel.ObservedItems.Single()).IsSameReferenceAs(hasMenuEntry ? destination : null);
    }

    [Test]
    public async Task GoBack_ThreeLevelsDeep_ShowsTheFirstPage()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");
        await serviceWindow.Service.PushAsync(typeof(ThirdPage), "Third");
        await serviceWindow.Service.PushAsync(typeof(FourthPage), "Fourth");

        // Act
        await serviceWindow.Service.GoBackAsync();
        await serviceWindow.Service.GoBackAsync();
        await serviceWindow.Service.GoBackAsync();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>();
            await Assert.That(serviceWindow.Service.CanGoBack).IsFalse();
        }
    }

    [Test]
    public async Task SetRoot_AfterPushes_ResetsTheStackToOnePage()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");

        // Act
        await serviceWindow.Service.SetRootAsync(typeof(ThirdPage), "Third");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(serviceWindow.Page.StackDepth).IsEqualTo(1);
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<ThirdPage>();
            await Assert.That(serviceWindow.Service.CanGoBack).IsFalse();
        }
    }

    [Test]
    public async Task Push_WithParameter_DeliversItToTheViewModel()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        const string parameter = "document-42";

        // Act
        await serviceWindow.Service.PushAsync(typeof(FirstPage), "First", parameter);

        // Assert
        await Assert.That(((ParameterViewModel)serviceWindow.VisibleContent!.DataContext!).Parameters).IsEquivalentTo(new object?[] { parameter });
    }

    [Test]
    public async Task Push_DuringAnotherPush_KeepsBothPages()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");

        // Act
        var first = serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");
        var second = serviceWindow.Service.PushAsync(typeof(ThirdPage), "Third");
        await Task.WhenAll(first, second);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(serviceWindow.Page.StackDepth).IsEqualTo(3);
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<ThirdPage>();
        }
    }

    [Test]
    public async Task Breadcrumbs_NestedMenuEntryWithPushedPage_ListsCategoryAndPages()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var page = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        var category = new NavigationItem { Header = "Basic input", Children = [page] };

        // Act
        await serviceWindow.Service.SetRootAsync(page);
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Toggle button");

        // Assert
        await Assert.That(serviceWindow.Service.Breadcrumbs).IsEquivalentTo(
            [
                new NavigationBreadcrumb("Basic input", Item: category),
                new NavigationBreadcrumb("Buttons", StackIndex: 0),
                new NavigationBreadcrumb("Toggle button", StackIndex: 1)
            ],
            CollectionOrdering.Matching);
    }

    [Test]
    public async Task GoTo_RootBreadcrumb_ClosesThePagesAboveIt()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");
        await serviceWindow.Service.PushAsync(typeof(ThirdPage), "Third");

        // Act
        await serviceWindow.Service.GoToAsync(serviceWindow.Service.Breadcrumbs[0]);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(serviceWindow.Page.StackDepth).IsEqualTo(1);
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>();
            await Assert.That(serviceWindow.Service.Breadcrumbs).Count().IsEqualTo(1);
        }
    }

    [Test]
    public async Task SetRoot_VisiblePageAgain_KeepsThePage()
    {
        // Arrange
        var sharedPage = new FirstPage { DataContext = new ParameterViewModel() };
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(sharedPage));
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        var visiblePage = serviceWindow.Page.CurrentPage;

        // Act
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");

        // Assert
        await Assert.That(serviceWindow.Page.CurrentPage).IsSameReferenceAs(visiblePage);
    }

    [Test]
    public async Task SetRoot_MenuEntryWithoutPage_Throws()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        var category = new NavigationItem { Header = "Basic input" };

        // Act
        var action = () => service.SetRootAsync(category);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(action).Throws<ArgumentException>();
            await Assert.That(serviceWindow.Page.StackDepth).IsEqualTo(0);
        }
    }

    [Test]
    public async Task SetRoot_PageThatFailsToBuild_KeepsThePreviousEntry()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        var working = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        var failing = new NavigationItem { Header = "Broken", PageType = typeof(FailingPage) };
        await service.SetRootAsync(working);
        var breadcrumbs = service.Breadcrumbs;

        // Act
        var action = () => service.SetRootAsync(failing);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(action).Throws<InvalidOperationException>();
            await Assert.That(service.CurrentItem).IsSameReferenceAs(working);
            await Assert.That(service.Breadcrumbs).IsSameReferenceAs(breadcrumbs);
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>();
        }
    }

    [Test]
    public async Task SetRoot_AfterAFailedNavigation_OpensTheEntry()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        var first = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        var second = new NavigationItem { Header = "Toggles", PageType = typeof(SecondPage) };
        var failing = new NavigationItem { Header = "Broken", PageType = typeof(FailingPage) };
        await service.SetRootAsync(first);
        await Assert.That(() => service.SetRootAsync(failing)).Throws<InvalidOperationException>();

        // Act
        await service.SetRootAsync(second);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(service.CurrentItem).IsSameReferenceAs(second);
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<SecondPage>();
        }
    }

    [Test]
    public async Task Push_NoHost_Throws()
    {
        // Arrange
        var service = new NavigationService(new TestPageFactory());

        // Act
        var action = () => service.PushAsync(typeof(FirstPage), "First");

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>().WithMessageContaining("SetHost");
    }

    [Test]
    public async Task GoBack_NoHost_Throws()
    {
        // Arrange
        var service = new NavigationService(new TestPageFactory());

        // Act
        var action = service.GoBackAsync;

        // Assert
        await Assert.That(action).Throws<InvalidOperationException>().WithMessageContaining("SetHost");
    }

    [Test]
    public async Task SetHost_SecondHost_ThrowsAndKeepsTheFirst()
    {
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;

        await Assert.That(() => service.SetHost(new NavigationPage())).Throws<InvalidOperationException>();

        await service.SetRootAsync(typeof(FirstPage), "First");
        await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>().Because("the first host continues to show the pages");
    }

    [Test]
    public async Task SetRoot_VisiblePageCancelsTheNavigation_KeepsTheStackAndTheEntry()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        var home = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        var destination = new NavigationItem { Header = "Toggles", PageType = typeof(SecondPage) };
        await service.SetRootAsync(home);
        await service.PushAsync(typeof(LockedPage), "Editor");
        var stack = serviceWindow.Page.NavigationStack.ToList();
        var breadcrumbs = service.Breadcrumbs;
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.SetRootAsync(destination);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(service.CurrentItem).IsSameReferenceAs(home);
            await Assert.That(service.CanGoBack).IsTrue();
            await Assert.That(serviceWindow.Page.NavigationStack).IsEquivalentTo(stack, CollectionOrdering.Matching);
            await Assert.That(service.Breadcrumbs).IsSameReferenceAs(breadcrumbs);
            await Assert.That(navigatedCount).IsEqualTo(0);
        }
    }

    [Test]
    public async Task Push_VisiblePageCancelsTheNavigation_KeepsTheStack()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(LockedPage), "Editor");
        var stack = serviceWindow.Page.NavigationStack.ToList();
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.PushAsync(typeof(SecondPage), "Second");

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(serviceWindow.Page.NavigationStack).IsEquivalentTo(stack, CollectionOrdering.Matching);
            await Assert.That(service.CanGoBack).IsFalse();
            await Assert.That(navigatedCount).IsEqualTo(0);
        }
    }

    [Test]
    public async Task SetRoot_PageOfACancelledNavigation_ReceivesTheNextNavigationOnce()
    {
        // Arrange
        var destinationPage = new DestinationPage { DataContext = new ParameterViewModel() };
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(destinationPage));
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(LockedPage), "Editor");
        await service.SetRootAsync(typeof(DestinationPage), "Destination", "cancelled");
        ((LockedPage)serviceWindow.Page.CurrentPage!).IsLocked = false;

        // Act
        await service.SetRootAsync(typeof(DestinationPage), "Destination", "opened");

        // Assert
        await Assert.That(((ParameterViewModel)destinationPage.DataContext).Parameters).IsEquivalentTo(new object?[] { "opened" });
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task GoBack_PageSetAsTheRootAgain_ReceivesTheNavigationOnce(bool hasTransition)
    {
        // Arrange
        var viewModel = new ParameterViewModel();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new DestinationPage { DataContext = viewModel }), hasTransition ? new RecordingPageTransition() : null);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(DestinationPage), "Destination");
        await service.SetRootAsync(typeof(DestinationPage), "Destination");
        await service.PushAsync(typeof(SecondPage), "Second");
        viewModel.Parameters.Clear();

        // Act
        await service.GoBackAsync();

        // Assert
        await Assert.That(viewModel.Parameters).IsEquivalentTo(new object?[] { null });
    }

    [Test]
    public async Task SetRoot_PageRemovedUnderAnotherRootPage_ReceivesTheNavigationOnce()
    {
        // Arrange
        var viewModel = new ParameterViewModel();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new DestinationPage { DataContext = viewModel }));
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(DestinationPage), "Destination");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.SetRootAsync(typeof(ThirdPage), "Third");
        viewModel.Parameters.Clear();

        // Act
        await service.SetRootAsync(typeof(DestinationPage), "Destination", "opened");

        // Assert
        await Assert.That(viewModel.Parameters).IsEquivalentTo(new object?[] { "opened" });
    }

    [Test]
    public async Task Navigated_SetRoot_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.SetRootAsync(typeof(SecondPage), "Second");

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(1);
    }

    [Test]
    public async Task Navigated_Push_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.PushAsync(typeof(SecondPage), "Second");

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(1);
    }

    [Test]
    public async Task Navigated_GoBack_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.GoBackAsync();

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(1);
    }

    [Test]
    public async Task Navigated_GoToAPageEntry_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.PushAsync(typeof(ThirdPage), "Third");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.GoToAsync(service.Breadcrumbs[0]);

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(1);
    }

    [Test]
    public async Task Navigated_PopOfTheNavigationPage_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await serviceWindow.Page.PopAsync();

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(navigatedCount).IsEqualTo(1);
            await Assert.That(service.Breadcrumbs).Count().IsEqualTo(1);
        }
    }

    [Test]
    public async Task Navigated_PopToRootOfTheNavigationPage_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.PushAsync(typeof(ThirdPage), "Third");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await serviceWindow.Page.PopToRootAsync();

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(1).Because("the navigation page raises Popped for each closed page");
    }

    [Test]
    public async Task Navigated_InsertPageOfTheNavigationPage_IsRaisedOnce()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();

        // Act
        serviceWindow.Page.InsertPage(new ContentPage { Header = "Inserted" }, serviceWindow.Page.CurrentPage!);

        // Assert
        await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: false, CanGoBack: true, "Inserted > First")]);
    }

    [Test]
    [Arguments(1, "First > Third")]
    [Arguments(2, "First > Second")]
    public async Task Navigated_RemovePageOfTheNavigationPage_IsRaisedOnce(int stackIndex, string expectedBreadcrumbs)
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.PushAsync(typeof(ThirdPage), "Third");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();

        // Act
        serviceWindow.Page.RemovePage(serviceWindow.Page.NavigationStack[stackIndex]);

        // Assert
        await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: false, CanGoBack: true, expectedBreadcrumbs)]);
    }

    [Test]
    public async Task Navigated_GoBackWithoutAPageUnderTheVisibleOne_IsNotRaised()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.GoBackAsync();

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(0);
    }

    [Test]
    public async Task Navigated_GoToTheVisibleEntry_IsNotRaised()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        var navigatedCount = 0;
        service.Navigated += (_, _) => navigatedCount++;

        // Act
        await service.GoToAsync(service.Breadcrumbs[^1]);

        // Assert
        await Assert.That(navigatedCount).IsEqualTo(0);
    }

    [Test]
    public async Task Push_HostWithATransition_RunsTheTransitionForward()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");

        // Act
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");

        // Assert
        await Assert.That(transition.Directions).IsEquivalentTo(new[] { true }, CollectionOrdering.Matching).Because("the first page of the stack shows without a transition");
    }

    [Test]
    public async Task GoBack_HostWithATransition_RunsTheTransitionBackward()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");
        transition.Directions.Clear();

        // Act
        await serviceWindow.Service.GoBackAsync();

        // Assert
        await Assert.That(transition.Directions).IsEquivalentTo(new[] { false }, CollectionOrdering.Matching);
    }

    [Test]
    [Arguments(0, 2, 1d)]
    [Arguments(2, 0, -1d)]
    [Arguments(1, 1, 1d)]
    public async Task SetRoot_EntryUnderTheTopLevelEntryOfTheCurrentOne_SlidesThePageInFromTheSideOfTheMenuOrder(int currentIndex, int destinationIndex, double expectedFirstOffset)
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: new DrillInTransition());
        NavigationItem[] entries =
        [
            new() { Header = "Buttons", PageType = typeof(FirstPage) },
            new() { Header = "Check boxes", PageType = typeof(SecondPage) },
            new() { Header = "Toggle switches", PageType = typeof(ThirdPage) }
        ];

        _ = new NavigationItem { Header = "Basic input", Children = entries };
        await serviceWindow.Service.SetRootAsync(entries[currentIndex]);

        // Act
        var firstOffset = await serviceWindow.ReadFirstSlideOffsetAsync(service => service.SetRootAsync(entries[destinationIndex]));

        // Assert
        await Assert.That(firstOffset).IsEqualTo(expectedFirstOffset);
    }

    [Test]
    public async Task SetRoot_EntryUnderAnotherTopLevelEntry_SlidesThePageInFromTheRight()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: new DrillInTransition());
        var earlierEntry = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        var laterEntry = new NavigationItem { Header = "List box", PageType = typeof(SecondPage) };
        _ = new NavigationItem { Header = "Basic input", Children = [earlierEntry] };
        _ = new NavigationItem { Header = "Collections", Children = [laterEntry] };
        await serviceWindow.Service.SetRootAsync(laterEntry);

        // Act
        var firstOffset = await serviceWindow.ReadFirstSlideOffsetAsync(service => service.SetRootAsync(earlierEntry));

        // Assert
        await Assert.That(firstOffset).IsEqualTo(1d).Because("the service has no order for two top-level entries");
    }

    [Test]
    public async Task SetRoot_PageWithoutAnEntry_SlidesThePageInFromTheRight()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: new DrillInTransition());
        await serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Search");

        // Act
        var firstOffset = await serviceWindow.ReadFirstSlideOffsetAsync(service => service.SetRootAsync(typeof(FirstPage), "Browse"));

        // Assert
        await Assert.That(firstOffset).IsEqualTo(1d);
    }

    [Test]
    [Arguments(SlideNavigationTransitionEffect.FromRight, 1d)]
    [Arguments(SlideNavigationTransitionEffect.FromLeft, -1d)]
    public async Task SetRoot_SlideEffectOnAHostWithADrillIn_SlidesThePageInFromTheSideOfTheEffect(SlideNavigationTransitionEffect effect, double expectedFirstOffset)
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: new DrillInTransition());
        await serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Search");

        // Act
        var firstOffset = await serviceWindow.ReadFirstSlideOffsetAsync(service => service.SetRootAsync(typeof(FirstPage), "Browse", parameter: null, effect));

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(firstOffset).IsEqualTo(expectedFirstOffset).Because("a new root page slides in whatever the transition of the navigation page is");
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>();
        }
    }

    [Test]
    public async Task SetRoot_SlideEffectOverTheMenuOrder_SlidesThePageInFromTheSideOfTheEffect()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: new DrillInTransition());
        var entry = new NavigationItem { Header = "Buttons", PageType = typeof(FirstPage) };
        _ = new NavigationItem { Header = "Basic input", Children = [entry] };
        await serviceWindow.Service.SetRootAsync(entry);

        // Act
        var firstOffset = await serviceWindow.ReadFirstSlideOffsetAsync(service => service.SetRootAsync(typeof(SecondPage), "Search", parameter: null, SlideNavigationTransitionEffect.FromLeft));

        // Assert
        await Assert.That(firstOffset).IsEqualTo(-1d);
    }

    [Test]
    [Arguments(SlideNavigationTransitionEffect.FromRight)]
    [Arguments(SlideNavigationTransitionEffect.FromLeft)]
    public async Task SetRoot_SlideEffectOnAHostWithoutATransition_ShowsThePageAtOnce(SlideNavigationTransitionEffect effect)
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Search");

        // Act
        var navigation = serviceWindow.Service.SetRootAsync(typeof(FirstPage), "Browse", parameter: null, effect);
        var isCompletedAtOnce = navigation.IsCompleted;
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedAtOnce).IsTrue();
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<FirstPage>();
        }
    }

    [Test]
    [SuppressMessage("ReSharper", "AccessToDisposedClosure", Justification = "The Throws assertion runs the action before the window is disposed.")]
    public async Task SetRoot_UndefinedSlideEffect_ThrowsAndKeepsThePage()
    {
        // Arrange
        using var serviceWindow = NavigationServiceWindow.Show();
        await serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Search");

        // Act
        var action = () => serviceWindow.Service.SetRootAsync(typeof(FirstPage), "Browse", parameter: null, (SlideNavigationTransitionEffect)2);

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(action).Throws<ArgumentOutOfRangeException>();
            await Assert.That(serviceWindow.VisibleContent).IsTypeOf<SecondPage>();
        }
    }

    [Test]
    public async Task Push_HostWithATransition_PassesTheParameterOnceBeforeTheTransitionCompletes()
    {
        // Arrange
        const string parameter = "document-42";
        var viewModel = new ParameterViewModel();
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new SecondPage { DataContext = viewModel }), transition);
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");
        transition.Completion = new TaskCompletionSource();

        // Act
        var navigation = serviceWindow.Service.PushAsync(typeof(SecondPage), "Second", parameter);
        var isCompletedDuringTheTransition = navigation.IsCompleted;
        var parametersDuringTheTransition = viewModel.Parameters.ToList();
        transition.Completion.SetResult();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(parametersDuringTheTransition).IsEquivalentTo(new object?[] { parameter }).Because("the page shows the content of its parameter during the transition");
            await Assert.That(viewModel.Parameters).IsEquivalentTo(new object?[] { parameter });
        }
    }

    [Test]
    public async Task SetRoot_HostWithATransition_PassesTheParameterOnceBeforeTheSlideCompletes()
    {
        // Arrange
        const string parameter = "document-42";
        var viewModel = new ParameterViewModel();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new SecondPage { DataContext = viewModel }), new DrillInTransition());
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First");

        // Act
        var navigation = serviceWindow.Service.SetRootAsync(typeof(SecondPage), "Second", parameter);
        var isCompletedDuringTheSlide = navigation.IsCompleted;
        var parametersDuringTheSlide = viewModel.Parameters.ToList();
        serviceWindow.StopTransition();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheSlide).IsFalse();
            await Assert.That(parametersDuringTheSlide).IsEquivalentTo(new object?[] { parameter }).Because("the page shows the content of its parameter during the slide");
            await Assert.That(viewModel.Parameters).IsEquivalentTo(new object?[] { parameter });
        }
    }

    [Test]
    public async Task GoBack_HostWithATransition_PassesNullToThePageUnderOnceBeforeTheTransitionCompletes()
    {
        // Arrange
        const string parameter = "document-42";
        var viewModel = new ParameterViewModel();
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new FirstPage { DataContext = viewModel }), transition);
        await serviceWindow.Service.SetRootAsync(typeof(FirstPage), "First", parameter);
        await serviceWindow.Service.PushAsync(typeof(SecondPage), "Second");
        transition.Completion = new TaskCompletionSource();

        // Act
        var navigation = serviceWindow.Service.GoBackAsync();
        var parametersDuringTheTransition = viewModel.Parameters.ToList();
        transition.Completion.SetResult();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(parametersDuringTheTransition).IsEquivalentTo(new object?[] { parameter, null }, CollectionOrdering.Matching).Because("the page shows its content during the slide");
            await Assert.That(viewModel.Parameters).IsEquivalentTo(new object?[] { parameter, null }, CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Navigated_PushOnAHostWithATransition_IsRaisedOnceWhileTheTransitionRuns()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Completion = new TaskCompletionSource();

        // Act
        var navigation = service.PushAsync(typeof(SecondPage), "Second");
        var isCompletedDuringTheTransition = navigation.IsCompleted;
        transition.Completion.SetResult();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: true, "First > Second")]).Because("a window shows its Back button when the pushed page starts to slide in");
        }
    }

    [Test]
    public async Task Navigated_GoBackOnAHostWithATransition_IsRaisedOnceWhileTheTransitionRuns()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Completion = new TaskCompletionSource();

        // Act
        var navigation = service.GoBackAsync();
        var isCompletedDuringTheTransition = navigation.IsCompleted;
        transition.Completion.SetResult();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: false, "First")]);
        }
    }

    [Test]
    public async Task Navigated_GoToTheRootOnAHostWithATransition_IsRaisedOnceWhileTheTransitionRuns()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.PushAsync(typeof(ThirdPage), "Third");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Completion = new TaskCompletionSource();

        // Act
        var navigation = service.GoToAsync(service.Breadcrumbs[0]);
        var isCompletedDuringTheTransition = navigation.IsCompleted;
        transition.Completion.SetResult();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: false, "First")]);
        }
    }

    [Test]
    public async Task Navigated_PopOfTheNavigationPageWithATransition_IsRaisedOnceWhileTheTransitionRuns()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Completion = new TaskCompletionSource();

        // Act
        var pop = serviceWindow.Page.PopAsync();
        var isCompletedDuringTheTransition = pop.IsCompleted;
        transition.Completion.SetResult();
        await pop;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: false, "First")]);
        }
    }

    [Test]
    public async Task Navigated_PushOfTheNavigationPageWithATransition_IsRaisedOnceWhileTheTransitionRuns()
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Completion = new TaskCompletionSource();

        // Act
        var push = serviceWindow.Page.PushAsync(new ContentPage { Header = "Pushed" });
        var isCompletedDuringTheTransition = push.IsCompleted;
        transition.Completion.SetResult();
        await push;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheTransition).IsFalse();
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: true, "First > Pushed")]);
        }
    }

    [Test]
    [Arguments(SlideNavigationTransitionEffect.FromRight)]
    [Arguments(SlideNavigationTransitionEffect.FromLeft)]
    public async Task Navigated_SetRootOnAHostWithATransition_IsRaisedOnceWhileTheSlideRuns(SlideNavigationTransitionEffect effect)
    {
        // Arrange
        var transition = new RecordingPageTransition();
        using var serviceWindow = NavigationServiceWindow.Show(pageTransition: transition);
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        await service.PushAsync(typeof(ThirdPage), "Third");
        var snapshots = serviceWindow.RecordNavigatedSnapshots();
        transition.Directions.Clear();

        // Act
        var navigation = service.SetRootAsync(typeof(FourthPage), "Fourth", parameter: null, effect);
        var isCompletedDuringTheSlide = navigation.IsCompleted;
        serviceWindow.StopTransition();
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedDuringTheSlide).IsFalse();
            await Assert.That(transition.Directions).IsEmpty().Because("a new root page slides in without the transition of the navigation page");
            await Assert.That(snapshots).IsEquivalentTo([(IsTransitionRunning: true, CanGoBack: false, "Fourth")]).Because("the pages under the new root page leave the stack after the transition");
            await Assert.That(serviceWindow.Page.StackDepth).IsEqualTo(1);
        }
    }

    [Test]
    public async Task Navigated_PushOnAHostWithoutATransition_IsRaisedAfterThePageReceivesTheNavigation()
    {
        // Arrange
        var events = new List<string>();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new SecondPage { DataContext = new EventLogViewModel(events) }));
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        service.Navigated += (_, _) => events.Add("Navigated");

        // Act
        var navigation = service.PushAsync(typeof(SecondPage), "Second");
        var isCompletedAtOnce = navigation.IsCompleted;
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedAtOnce).IsTrue();
            await Assert.That(events).IsEquivalentTo(["OnNavigatedTo", "Navigated"], CollectionOrdering.Matching);
        }
    }

    [Test]
    public async Task Navigated_GoBackOnAHostWithoutATransition_IsRaisedAfterThePageReceivesTheNavigation()
    {
        // Arrange
        var events = new List<string>();
        using var serviceWindow = NavigationServiceWindow.Show(new SharedPageFactory(new FirstPage { DataContext = new EventLogViewModel(events) }));
        var service = serviceWindow.Service;
        await service.SetRootAsync(typeof(FirstPage), "First");
        await service.PushAsync(typeof(SecondPage), "Second");
        events.Clear();
        service.Navigated += (_, _) => events.Add("Navigated");

        // Act
        var navigation = service.GoBackAsync();
        var isCompletedAtOnce = navigation.IsCompleted;
        await navigation;

        // Assert
        using (Assert.Multiple())
        {
            await Assert.That(isCompletedAtOnce).IsTrue();
            await Assert.That(events).IsEquivalentTo(["OnNavigatedTo", "Navigated"], CollectionOrdering.Matching);
        }
    }

    private sealed class NavigationServiceWindow : IDisposable
    {
        private readonly Window _window;

        private NavigationServiceWindow(Window window, NavigationPage page, NavigationService service)
        {
            _window = window;
            Page = page;
            Service = service;
        }

        public NavigationPage Page { get; }

        public NavigationService Service { get; }

        public Control? VisibleContent => Page.CurrentPage is ContentPage { Content: Control content } ? content : null;

        /// <summary>
        ///     Gets a value indicating whether the navigation page shows the page of a navigation and the page that it replaces.
        /// </summary>
        /// <remarks>The navigation page shows both pages while a transition runs.</remarks>
        public bool IsTransitionRunning => PagePresenters.Count(presenter => presenter.IsVisible) == 2;

        /// <summary>
        ///     Gets the two presenters between which the navigation page moves its pages in a transition.
        /// </summary>
        private IEnumerable<ContentPresenter> PagePresenters => Page.GetVisualDescendants()
            .OfType<ContentPresenter>()
            .Where(presenter => presenter.Name is "PART_PagePresenter" or "PART_PageBackPresenter");

        public void Dispose()
        {
            Service.Dispose();
            _window.Close();
        }

        /// <summary>
        ///     Records the state of the service at each <see cref="NavigationService.Navigated" /> event.
        /// </summary>
        /// <returns>
        ///     The list that receives a snapshot at each event: <see cref="IsTransitionRunning" />, <see cref="NavigationService.CanGoBack" />,
        ///     and the headers of <see cref="NavigationService.Breadcrumbs" />, separated by " > ".
        /// </returns>
        public List<(bool IsTransitionRunning, bool CanGoBack, string Breadcrumbs)> RecordNavigatedSnapshots()
        {
            var snapshots = new List<(bool IsTransitionRunning, bool CanGoBack, string Breadcrumbs)>();
            Service.Navigated += (_, _) => snapshots.Add((
                IsTransitionRunning,
                Service.CanGoBack,
                string.Join(" > ", Service.Breadcrumbs.Select(breadcrumb => breadcrumb.Header))));

            return snapshots;
        }

        /// <summary>
        ///     Starts a navigation that slides a page in, renders the first frame of the slide, and stops the slide.
        /// </summary>
        /// <param name="navigate">The navigation to start.</param>
        /// <returns>
        ///     A task that represents the asynchronous navigation.
        ///     The task result contains the horizontal offset of the page in the first frame, in page widths: 1 to the right of its place, -1 to the left.
        /// </returns>
        public async Task<double> ReadFirstSlideOffsetAsync(Func<NavigationService, Task> navigate)
        {
            var navigation = navigate(Service);
            var presenter = PagePresenters.Single(presenter => ReferenceEquals(presenter.Content, Page.CurrentPage));
            var translation = ((TransformGroup)presenter.RenderTransform!).Children.OfType<TranslateTransform>().Single();
            var offsets = new List<double>();
            translation.PropertyChanged += (_, eventArgs) =>
            {
                if (eventArgs.Property == TranslateTransform.XProperty)
                {
                    offsets.Add((double)eventArgs.NewValue!);
                }
            };

            PageTransitionFrame.Render(Page);
            StopTransition();
            await navigation;

            return offsets[0] / presenter.Bounds.Width;
        }

        /// <summary>
        ///     Stops the running transition of the navigation page.
        /// </summary>
        /// <remarks>The navigation page cancels its transition when it leaves the window.</remarks>
        public void StopTransition()
        {
            _window.Content = null;
            Dispatcher.UIThread.RunJobs();
        }

        public static NavigationServiceWindow Show(INavigationPageFactory? pageFactory = null, IPageTransition? pageTransition = null)
        {
            // The transitions of the theme run on the wall clock.
            // Without a transition, a navigation completes at once.
            var page = new NavigationPage
            {
                PageTransition = pageTransition
            };

            var window = new Window
            {
                Width = 800,
                Height = 600,
                Content = page
            };

            window.Show();
            Dispatcher.UIThread.RunJobs();

            var service = new NavigationService(pageFactory ?? new TestPageFactory());
            service.SetHost(page);

            return new NavigationServiceWindow(window, page, service);
        }
    }

    private sealed class TestPageFactory : INavigationPageFactory
    {
        public Control Create(Type pageType)
        {
            if (pageType == typeof(FailingPage))
            {
                throw new InvalidOperationException("The page could not be built.");
            }

            var page = (Control)Activator.CreateInstance(pageType)!;
            page.DataContext = new ParameterViewModel();

            return page;
        }
    }

    private sealed class SharedPageFactory(Control sharedPage) : INavigationPageFactory
    {
        public Control Create(Type pageType)
        {
            return pageType == sharedPage.GetType() ? sharedPage : new TestPageFactory().Create(pageType);
        }
    }

    /// <summary>
    ///     Represents a page transition that records the direction of each start.
    /// </summary>
    /// <remarks>A transition completes with <see cref="Completion" />, or at once without it.</remarks>
    private sealed class RecordingPageTransition : IPageTransition
    {
        public List<bool> Directions { get; } = [];

        public TaskCompletionSource? Completion { get; set; }

        public Task Start(Visual? from, Visual? to, bool forward, CancellationToken cancellationToken)
        {
            Directions.Add(forward);

            return Completion?.Task ?? Task.CompletedTask;
        }
    }

    private sealed class ParameterViewModel : INavigationAware
    {
        public List<object?> Parameters { get; } = [];

        public void OnNavigatedTo(object? parameter)
        {
            Parameters.Add(parameter);
        }
    }

    /// <summary>
    ///     Represents a view model that adds an entry to a list of events for each navigation to its page.
    /// </summary>
    private sealed class EventLogViewModel(List<string> events) : INavigationAware
    {
        public void OnNavigatedTo(object? parameter)
        {
            events.Add(nameof(OnNavigatedTo));
        }
    }

    private sealed class CurrentItemViewModel(NavigationService service) : INavigationAware
    {
        public List<NavigationItem?> ObservedItems { get; } = [];

        public void OnNavigatedTo(object? parameter)
        {
            ObservedItems.Add(service.CurrentItem);
        }
    }

    private sealed class FirstPage : Border;

    private sealed class SecondPage : Border;

    private sealed class ThirdPage : Border;

    private sealed class FourthPage : Border;

    private sealed class FailingPage : Border;

    private sealed class DestinationPage : ContentPage;

    /// <summary>
    ///     Represents a page that cancels each navigation away from it while <see cref="IsLocked" /> is <see langword="true" />.
    /// </summary>
    private sealed class LockedPage : ContentPage
    {
        public bool IsLocked { get; set; } = true;

        protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
        {
            args.Cancel = IsLocked;
        }
    }
}
