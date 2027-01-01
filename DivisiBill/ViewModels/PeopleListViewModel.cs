using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DivisiBill.Models;
using DivisiBill.Services;
using System.Collections.ObjectModel;
#if ANDROID
using DivisiBill.Platforms.Android;
#endif

namespace DivisiBill.ViewModels;

internal partial class PeopleListViewModel : Services.ObservableObjectPlus, IQueryAttributable
{
    #region Query Parameters
    public const string HandlePersonSelectionParameterName = nameof(HandlePersonSelection);
    public const string PersonCostParameterName = nameof(PersonCost);

    /// <summary>
    /// Gets or sets a value indicating whether person selection for a participant is handled.
    /// In other words are we here because a Person is going to be added to the current bill or is this
    /// just a list of people to view and edit.
    /// </summary>
    private bool HandlePersonSelection { get; set; }
    private PersonCost? PersonCost { get; set; }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        HandlePersonSelection = query.TryGetValue(HandlePersonSelectionParameterName, out object? handlePersonSelectionValue)
            && handlePersonSelectionValue is bool enabled
            && enabled;

        PersonCost = query.TryGetValue(PersonCostParameterName, out object? personCostValue)
            && personCostValue is PersonCost personCost
                ? personCost
                : null;
    }
    #endregion
    #region People Manipulation
    public ObservableCollection<Person> AllPeople => Person.AllPeople;

    [ObservableProperty]
    public partial bool ShowPeopleHint { get; set; } = false;

    partial void OnShowPeopleHintChanged(bool value) => App.Settings.ShowPeopleHint = value;

    #region Delete and Undelete
    [RelayCommand]
    private async Task Delete(Person personParam)
    {
        Person? p = personParam ?? SelectedPerson;
        if (p is not null)
        {
            if (p.IsInUse)
            {
                await Utilities.ShowAppSnackBarAsync($"Failed: {p.ShortName} cannot be deleted.\nThey are sharing the current bill");
                return;
            }
            if (p == SelectedPerson)
                SelectedPerson = AllPeople.Alternate(SelectedPerson);
            deletedPeople.Push(p);
            IsAnyDeletedPerson = true;
            OnPropertyChanged(nameof(IsManyDeletedPeople));
            AllPeople.Remove(p);
            await Person.SaveSettingsAsync();
        }
    }

    private readonly Stack<Person> deletedPeople = new();

    [RelayCommand]
    public async Task UnDeletePersonAsync()
    {
        if (IsAnyDeletedPerson)
        {
            deletedPeople.Pop().PutInAllPeople();
            IsAnyDeletedPerson = deletedPeople.Count > 0;
            await Person.SaveSettingsAsync();
        }
    }

    [RelayCommand]
    public async Task UnDeleteAllPeopleAsync()
    {
        if (IsAnyDeletedPerson)
        {
            while (deletedPeople.Count > 0)
                await UnDeletePersonAsync();
        }
    }
    public void ForgetDeletedPeople()
    {
        deletedPeople.Clear();
        IsAnyDeletedPerson = false;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsManyDeletedPeople))]
    public partial bool IsAnyDeletedPerson { get; set; } = false;

    public bool IsManyDeletedPeople => deletedPeople.Count > 1;
    #endregion

    [RelayCommand]
    public async Task GetRemotePeopleListAsync()
    {
        if (App.IsCloudAllowed)
        {
            FileListViewModel fileListViewModel = new(RemoteWs.PersonListTypeName);
            await fileListViewModel.InitializeAsync();
            if (fileListViewModel.FileListCount > 0)
            {
                await App.PushAsync(Routes.FileListPage, "FileListViewModel", fileListViewModel);
                RemoteItemInfo? result = await fileListViewModel.SelectionCompleted.Task;
                if (result is not null)
                {
                    bool loaded = await Person.LoadFromRemoteAsync(result.Name, result.ReplaceRequested);
                    if (!loaded)
                        await Utilities.DisplayAlertAsync("Error", "No remote list found");
                }
            }
            else
                await Utilities.DisplayAlertAsync("Error", "No lists were found");
        }
        else if (!App.Settings.IsCloudAccessAllowed)
            await Utilities.DisplayAlertAsync("Error", "Cloud access is not enabled in program settings");
        else
            await Utilities.DisplayAlertAsync("Error", "Cloud is enabled but currently inaccessible");
    }

    [RelayCommand]
    private async Task Use(Person personParam)
    {
        Person? p = personParam ?? SelectedPerson;
        if (p is not null)
        {
            if (p.IsInUse)
                await Utilities.ShowAppSnackBarAsync($"Failed: {p.ShortName} is already sharing the current bill");
            else
                await SelectPersonForUseAsync(p);
        }
    }

    private async Task SelectPersonForUseAsync(Person selectedPerson)
    {
        if (HandlePersonSelection)
        {
            if (PersonCost is null)
            {
                PersonCost = Meal.CurrentMeal.CostListAdd(selectedPerson);
                if (PersonCost is null) // Should not happen because we already checked the prerequisites
                {
                    await Utilities.ShowAppSnackBarAsync($"{selectedPerson.ShortName} cannot be added, the app is broken");
                }
            }
            else
                PersonCost.Diner = selectedPerson;
            await App.PopAsync();
            return;
        }

        if (Meal.CurrentMeal.Costs.Count >= LineItem.maxSharers)
            await Utilities.ShowAppSnackBarAsync($"Failed: bill already has {LineItem.maxSharers} sharers");
        else
        {
            Meal.CurrentMeal.CostListAdd(selectedPerson);
            await Utilities.ShowAppSnackBarAsync($"{selectedPerson.ShortName} added as a sharer of the current bill");
        }
    }

    [RelayCommand]
    private async Task Add()
    {
        Person p = new(Guid.NewGuid()) { FirstName = "New" };
        Contact? contact = null;
        if (OperatingSystem.IsAndroidVersionAtLeast(37))
        {
#if ANDROID
            try
            {
                (global::Android.Net.Uri? contactUri, string[]? projection) = await MainActivity.PickContactAsync();
                if (contactUri is not null)
                    contact = ContactManagement.GetSelectedContactDetails(contactUri, projection);
            }
            catch (Exception ex)
            {
                ex.ReportCrash();
            }
#endif
        }
        else if (OperatingSystem.IsAndroidVersionAtLeast(30)) // All non-ancient Android releases support old contact picker
        {
            try
            {
                if (await Utilities.HasContactsReadPermissionAsync())
                    contact = await Contacts.Default.PickContactAsync();
            }
            catch (PermissionException)
            {
                // Permission denied, just ignore it and offer up a screen with no initial values
            }
            catch (Exception ex)
            {
                ex.ReportCrash();
            }
        }

        if (contact is not null)
        {
            p.FirstName = contact.GivenName;
            p.MiddleName = contact.MiddleName;
            p.LastName = contact.FamilyName;
            p.Email = contact.Emails.FirstOrDefault()?.EmailAddress;
        }
        await ShowDetails(p);
    }

    [RelayCommand]
    private async Task GoToTotalsAsync()
    {
        await App.GoToAsync(Routes.TotalsPage);
    }

    [RelayCommand]
    private async Task ShowDetails(Person personParam)
    {
        Person? p = personParam ?? SelectedPerson;
        if (p is not null)
            await App.PushAsync(Routes.PersonEditPage, "TargetPerson", p);
    }

    [ObservableProperty]
    public partial Person? SelectedPerson { get; set; }

#if WINDOWS
    private Person? lastPersonSelectedByMe = null;
#endif

    [RelayCommand]
    public void SelectPerson(Person personParam)
    {
#if WINDOWS
        // Unfortunately Windows selects any new item before calling this code
        // probably related to https://github.com/dotnet/maui/issues/5446
        // This kludge works around that as long as you only use this method for selection
        if (personParam == lastPersonSelectedByMe)
        {
            SelectedPerson = null;
            lastPersonSelectedByMe = null;
        }
        else
        {
            SelectedPerson = personParam;
            lastPersonSelectedByMe = personParam;
        }
#else        
        if (personParam == SelectedPerson)
            SelectedPerson = null;
        else if (personParam is not null)
            SelectedPerson = personParam;
#endif
    }

    #endregion
    #region Scrolling Item list
    [ObservableProperty]
    public partial bool IsSwipeUpAllowed { get; set; }

    [ObservableProperty]
    public partial bool IsSwipeDownAllowed { get; set; }

    [ObservableProperty]
    public partial int FirstVisibleItemIndex { get; set; }

    partial void OnFirstVisibleItemIndexChanged(int value) => IsSwipeDownAllowed = value > 0;

    [ObservableProperty]
    public partial int LastVisibleItemIndex { get; set; }

    partial void OnLastVisibleItemIndexChanged(int value) => IsSwipeUpAllowed = value > 0 && value < AllPeople.Count - 1;

    public delegate void ScrollItemsToDelegate(
        int scrollTargetIndex,
        bool toEnd);
    public ScrollItemsToDelegate? ScrollItemsTo = null;

    [RelayCommand]
    private void ScrollItems(string whereTo)
    {
        if (FirstVisibleItemIndex == LastVisibleItemIndex || ScrollItemsTo is null || AllPeople is null)
            return;
        int lastItemIndex = AllPeople.Count - 1;
        if (lastItemIndex < 2)
            return;
        try
        {
            switch (whereTo)
            {
                case "Up":
                    if (LastVisibleItemIndex < lastItemIndex)
                        ScrollItemsTo(LastVisibleItemIndex, false); break;
                case "Down":
                    if (FirstVisibleItemIndex > 0)
                        ScrollItemsTo(FirstVisibleItemIndex, true); break;
                case "End":
                    if (LastVisibleItemIndex < lastItemIndex)
                        ScrollItemsTo(lastItemIndex, true); break;
                case "Start":
                    if (FirstVisibleItemIndex > 0)
                        ScrollItemsTo(0, false); break;
                default: break;
            }
        }
        catch (Exception ex)
        {
            ex.ReportCrash("fault attempting to scroll");
            // Do nothing, we do not really care if a scroll attempt fails
        }
    }
    #endregion
}