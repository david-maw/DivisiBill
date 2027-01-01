namespace DivisiBill.Views;

/// <summary>
/// This page lists the available people and is used either when it's directly navigated to or 
/// when a person is added to a bill. In the latter case it is used to select the person to add.
/// </summary>
public partial class PeopleListPage : ContentPage
{
    #region Global
    private readonly ViewModels.PeopleListViewModel context;
    private bool isFlyoutBehaviorOverridden;

    public PeopleListPage()
    {
        InitializeComponent();
        context = BindingContext is ViewModels.PeopleListViewModel vm
            ? vm
            : throw new InvalidOperationException("PeopleListPage must have a PeopleListViewModel as its BindingContext");
        context.ScrollItemsTo = ScrollItemsTo;
    }
    ~PeopleListPage() { context.ScrollItemsTo = null; }
    #endregion
    #region Navigation Events
    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        isFlyoutBehaviorOverridden = false;
        if (Shell.Current.Navigation.NavigationStack.Count > 1
            && Shell.Current.FlyoutBehavior is not FlyoutBehavior.Disabled) // we got here by push navigation
        {
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
            isFlyoutBehaviorOverridden = true;
        }
        context.ShowPeopleHint = App.Settings.ShowPeopleHint;
    }

    protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
    {
        base.OnNavigatedFrom(args);
        if (isFlyoutBehaviorOverridden)
        {
            Shell.Current.ClearValue(Shell.FlyoutBehaviorProperty); // so undo the fact we set it explicitly
            isFlyoutBehaviorOverridden = false;
        }
        context.ForgetDeletedPeople();
    }
    #endregion
    #region Collection Scrolling
    private void ScrollItemsTo(int index, bool toEnd) // Passed in to viewModel
        => CurrentCollectionView.ScrollTo(index, position: toEnd ? ScrollToPosition.End : ScrollToPosition.Start);
    private void OnCollectionViewScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        context.FirstVisibleItemIndex = e.FirstVisibleItemIndex;
        context.LastVisibleItemIndex = e.LastVisibleItemIndex;
    }
    #endregion
}