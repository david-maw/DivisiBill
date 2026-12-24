using DivisiBill.ViewModels;

namespace DivisiBill.Views;

public partial class PersonEditPage : ContentPage
{
    private readonly PersonEditViewModel? personEditViewModel;

    public PersonEditPage()
    {
        InitializeComponent();
        personEditViewModel = BindingContext as PersonEditViewModel;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs e)
    {
        base.OnNavigatedTo(e);
        personEditViewModel?.OnNavigatedTo();
    }

    // When a field is completed by pressing Enter, MAUI will move to the next, this exits if the field has a return type of Done 
    private async void OnCompleted(object? sender, System.EventArgs e)
    {
        var entry = sender as Entry;
        if (personEditViewModel is not null && entry?.ReturnType == ReturnType.Done)
            await personEditViewModel.SaveAsync();
    }
}