namespace DivisiBill.Views;

public partial class FileListPage : ContentPage, IQueryAttributable
{
    private ViewModels.FileListViewModel? fileListViewModel;

    public FileListPage()
    {
        InitializeComponent();
    }

    ~FileListPage()
    {
        if (fileListViewModel is not null)
            fileListViewModel.ScrollItemsTo = null;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("FileListViewModel", out object? fileListViewModelObject)
            && fileListViewModelObject is ViewModels.FileListViewModel vm)
        {
            fileListViewModel?.ScrollItemsTo = null;
            BindingContext = fileListViewModel = vm;
            fileListViewModel.ScrollItemsTo = ScrollItemsTo;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (fileListViewModel is null)
            throw new InvalidOperationException("FileListPage requires a FileListViewModel before appearing.");

        if (await fileListViewModel.InitializeAsync())
            await fileListViewModel.SelectionCompleted.Task;
        else
        {
            // Something went wrong
            await Services.Utilities.DisplayAlertAsync("Error", "Unable to retrieve items from the cloud archive", "ok");
        }

        await Task.Yield(); // Give the UI a chance to update before we pop this page off the stack
        await App.PopAsync();
    }

    protected override void OnDisappearing()
    {
        fileListViewModel?.SelectionCompleted.TrySetResult(null);
        base.OnDisappearing();
    }

    #region Collection Scrolling
    private void ScrollItemsTo(int index, bool toEnd) // Passed in to viewModel
        => ItemsCollectionView.ScrollTo(index, position: toEnd ? ScrollToPosition.End : ScrollToPosition.Start);

    private void OnCollectionViewScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        if (fileListViewModel is null)
            return;

        fileListViewModel.FirstVisibleItemIndex = e.FirstVisibleItemIndex;
        fileListViewModel.LastVisibleItemIndex = e.LastVisibleItemIndex;
    }
    #endregion
}
