using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DivisiBill.Models;
using DivisiBill.Services;

namespace DivisiBill.ViewModels;

internal partial class PersonEditViewModel() : ObservableObjectPlus, IQueryAttributable
{
    private bool IsExistingPerson;
    private Person originalPerson = new(); // Temporary value, should be replaced by a copy of the person passed in via ApplyQueryAttributes

    [ObservableProperty]
    public partial Person CurrentPerson { get; private set; } = new();

    [ObservableProperty]
    public partial bool IsInUse { get; private set; } = false;

    public void OnNavigatedTo()
    {
        // If originalPerson isn't loaded, just give up
        if (originalPerson.PersonGUID.Equals(Guid.Empty))
            App.PopAsync();
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        if (IsExistingPerson)
        {
            if (IsInUse)
                await Utilities.ShowAppSnackBarAsync("You cannot delete this person, they are participating in the current bill");
            else
            {
                Person.AllPeople.Remove(originalPerson);
                await Person.SaveSettingsIfChangedAsync();
                await App.PopAsync();
            }
        }
        else // New person, nothing to delete, just exit to the caller
        {
            await App.PopAsync();
        }
    }

    /// <summary>
    /// Saves the current person and persists the list of people if something has changed. If the person fields are all empty and 
    /// the original is not in use, it will be removed from the list of people. If the person is in use and empty it will not be saved.
    /// In most cases, closes the page after it is done, if the person is in use and empty, it will not.
    /// </summary>
    [RelayCommand]
    public async Task SaveAsync()
    {
        bool closePage = false;
        try
        {
            if (IsExistingPerson && originalPerson.IsSameIdentityAs(CurrentPerson)) // Nothing has been changed
                closePage = true; // Just exit without doing anything else
            else if (CurrentPerson.IsEmpty)
            {
                // Require the Person be non-empty if it is in use, otherwise remove it from the global list
                if (IsInUse)
                    CurrentPerson.CopyIdentityFrom(originalPerson); // just reload the fields and do not close the page since we could not do what the user asked
                else if (Person.AllPeople.Any(p => p.PersonGUID.Equals(CurrentPerson.PersonGUID)) && Person.AllPeople.Remove(originalPerson))
                    await Person.SaveSettingsIfChangedAsync();
                else
                    closePage = true; // if we get to here it's a blank new person, so there's nothing to save, just close the page
            }
            else
            {
                if (Person.AllPeople.Any(item => CurrentPerson.IsSameName(item) && originalPerson != item))  // There is already another distinct entry that looks like this
                    await Utilities.DisplayAlertAsync("Error", "This person would look the same as an existing person");
                else
                {
                    originalPerson.CopyIdentityFrom(CurrentPerson); // Make the changes final
                    if (!IsExistingPerson)
                        originalPerson.PutInAllPeople();
                    if (IsExistingPerson)
                    {
                        // If this person is in the current meal (meaning IsInUse would have been true if we had tested it) make sure the nicknames are consistent
                        PersonCost? originalPersonCost = Meal.CurrentMeal.Costs.FirstOrDefault(pc => pc.Diner is not null && pc.Diner == originalPerson);
                        originalPersonCost?.Nickname = originalPerson.ShortName ?? "";
                    }
                    // Make sure any changes are persisted
                    await Person.SaveSettingsIfChangedAsync();
                    closePage = true;
                }
            }
        }
        catch (Exception ex)
        {
            Utilities.ReportCrash(ex);
            closePage = true;
        }
        if (closePage)
        {
            await App.PopAsync();
        }
    }

    [RelayCommand]
    public void Restore()
    {
        if (!originalPerson.IsEmpty)
            CurrentPerson.CopyIdentityFrom(originalPerson);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("TargetPerson", out object? targetPersonValue) && targetPersonValue is Person person)
        {
            Person? existingPerson = Person.FindByGuid(person.PersonGUID);
            IsExistingPerson = existingPerson is not null;
            originalPerson = existingPerson ?? person;
            CurrentPerson.CopyIdentityFrom(person);
            IsInUse = person.IsInUse;
        }
    }

}
