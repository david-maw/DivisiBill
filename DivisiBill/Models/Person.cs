using CommunityToolkit.Mvvm.ComponentModel;
using DivisiBill.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace DivisiBill.Models;

// Primarily needed because List<Tuple<Guid, Guid>> in Xamarin Forms breaks XmlSerializer
public class GuidMappingEntry : IComparable<GuidMappingEntry>, IEquatable<GuidMappingEntry> // needed because the XmlSerializer fails with List<Tuple<Guid,Guid>>
{
    public Guid Key { get; set; }
    public Guid Value { get; set; }

    /// <summary>
    /// Compares this GuidMappingEntry with another based on the Key property only.
    /// </summary>
    /// <param name="other">The GuidMappingEntry to compare with. Can be null.</param>
    /// <returns>A value indicating the relative order: negative if this Key is less than other's Key,
    /// zero if equal, positive if greater.</returns>
    public int CompareTo(GuidMappingEntry? other)
    {
        if (other is null)
            return 1;
        return Key.CompareTo(other.Key);
    }

    /// <summary>
    /// Determines whether this GuidMappingEntry is equal to another based on the Key property only.
    /// </summary>
    /// <param name="other">The GuidMappingEntry to compare with. Can be null.</param>
    /// <returns>true if both objects have the same Key; otherwise, false.</returns>
    public bool Equals(GuidMappingEntry? other)
    {
        if (other is null)
            return false;
        return Key.Equals(other.Key);
    }

    /// <summary>
    /// Returns the hash code for this GuidMappingEntry based on the Key property only.
    /// </summary>
    /// <returns>The hash code of the Key.</returns>
    public override int GetHashCode()
    {
        return Key.GetHashCode();
    }

    /// <summary>
    /// Determines whether this GuidMappingEntry is equal to another object based on the Key property only.
    /// </summary>
    /// <param name="obj">The object to compare with. Can be null.</param>
    /// <returns>true if obj is a GuidMappingEntry with the same Key; otherwise, false.</returns>
    public override bool Equals(object? obj)
    {
        return Equals(obj as GuidMappingEntry);
    }
}

[DataContract(Name = "Person", Namespace = "http://schemas.datacontract.org/2004/07/DivisiBill.DataStore")]
[DebuggerDisplay("{DisplayName} - {PersonGUID.ToString()}")]
public partial class Person : ObservableObjectPlus, IComparable<Person>
{
    public const string PersonFolderName = "People";
    public const string PersonFileName = "People.xml";
    public const string FromBill = "From Bill";
    private static readonly string PersonPathName = Path.Combine(App.BaseFolderPath, PersonFolderName, PersonFileName);
    public static ObservableCollection<Person> AllPeople { get; set; } = [];

    static Person()
    {
        AllPeople.CollectionChanged += AllPeople_CollectionChanged;
        Meal.CurrentMealChanged += RefreshIsInUseForCurrentMealChanged;
        RefreshIsInUse();
    }

    internal static void RefreshIsInUse()
    {
        foreach (Person person in AllPeople)
            person.IsInUse = Meal.CurrentMeal?.Costs.Any(pc => pc.Diner == person) ?? false;
    }

    private static void RefreshIsInUseForCurrentMealChanged(Meal oldMeal, Meal newMeal) => RefreshIsInUse();

    private static void CreateFakePeople()
    {
        // They've got fixed GUID values (the first was randomly generated) so as to simplify mix and match between bills and people lists of varying provenances
        // This list is intentionally not in alphabetical order so as to validate sorting in AllPeople
        List<Person> defaultPeople = [
            new("8C720F0B-7062-4482-B55E-E7E19DCF3791") {FirstName = "John",       LastName = "Smith"},
            new("8C720F0B-7062-4482-B55E-E7E19DCF3792") {FirstName = "Robert",     LastName = "Smith",                  Nickname = "Bob"},
            new("8C720F0B-7062-4482-B55E-E7E19DCF3793") {FirstName = "Thomas",     LastName = "Green",                  Nickname = "Tom" },
            new("8C720F0B-7062-4482-B55E-E7E19DCF3794") {FirstName = "Craig",      LastName = "Brown"},
            new("8C720F0B-7062-4482-B55E-E7E19DCF3795") {FirstName = "Support",                                         Nickname = "Support",     Email = "support@autopl.us"},
            new("8C720F0B-7062-4482-B55E-E7E19DCF3796") {FirstName = "Evangeline", LastName = "Throatwarbler-Mangrove", Nickname = "Evie"}
        ];
        defaultPeople.Sort();
        AllPeople.Clear();
        foreach (Person person in defaultPeople)
            AllPeople.Add(person);
        UpdateTime = DateTime.MinValue; // Note that the list contains only default values
    }
    private static void AllPeople_CollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
        {
            if (e.NewItems is not null)
            {
                foreach (Person person in e.NewItems)
                    Aliases.Add(person.PersonGUID, person);
            }
        }
        else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
        {
            if (e.OldItems is not null)
            {
                foreach (Person person in e.OldItems)
                    Aliases.Remove(person.PersonGUID);
            }
        }
        else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Replace)
        {
            Aliases.Clear();
            if (e.NewItems is not null)
            {
                foreach (Person person in e.NewItems)
                    Aliases.Add(person.PersonGUID, person);
            }
        }
        else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
        {
            Aliases.Clear();
        }
        else if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Move)
        {
            // There should already be an alias entry, so there's nothing to do
        }
        else
            throw new NotImplementedException();
        UpdateTime = DateTime.Now; // Note that the list has been updated
    }

    private static bool LoadFromStream(Stream allPeopleStream, bool doReplace)
    {
        if (allPeopleStream is null)
            return false;
        else
        {
            Updater = App.Settings.PeopleUpdater;
            if (Updater == Guid.Empty)
                Updater = App.Current.Id; // Set the current app id
            Utilities.DebugExamineStream(allPeopleStream);
            DeserializeAllPeople(allPeopleStream, doReplace);
            return true;
        }
    }

    public static async Task<bool> LoadFromRemoteAsync(string? name, bool replace)
    {
        Stream? stream = null;
        if (App.IsCloudAllowed)
            stream = await RemoteWs.GetItemStreamAsync(RemoteWs.PersonListTypeName, name);
        if (stream is null)
            return false;
        else
            try
            {
                if (LoadFromStream(stream, replace))
                {
                    await SaveSettingsAsync(remote: false);
                    return true;
                }
            }
            catch (Exception ex)
            {
                ex.ReportCrash();
            }
        return false;
    }

    public static bool LoadFromLocal()
    {
        Stream allPeopleStream = new FileStream(PersonPathName, FileMode.Open, FileAccess.Read);
        if (allPeopleStream is not null)
            try
            {
                DateTime savedUpdateTime = App.Settings.PeopleUpdateTime;
                if (savedUpdateTime == DateTime.MinValue)
                    savedUpdateTime = File.GetCreationTime(PersonPathName);
                LoadFromStream(allPeopleStream, true);
                //The deserialize operation changes the update time when it adds items to the list, so restore the old time
                UpdateTime = savedUpdateTime;
                return true;
            }
            catch (Exception ex)
            {
                ex.ReportCrash();
            }
        return false;
    }

    public static void InitializeFolders()
    {
        string? directoryName = Path.GetDirectoryName(PersonPathName);
        if (directoryName is not null)
            Directory.CreateDirectory(directoryName);
    }

    public static async Task InitializeAsync()
    {
        Utilities.DebugMsg("Enter Person.InitializeAsync");
        bool loaded = false;
        InitializeFolders();
        if (File.Exists(PersonPathName))
            loaded = LoadFromLocal();
        if (loaded)
            await Utilities.StatusMsgAsync("Person list loaded locally");
        else if (App.IsCloudAllowed)
        {
            loaded = await LoadFromRemoteAsync(null, true); // Pass Null for name to select most recent one
            if (loaded)
                await Utilities.StatusMsgAsync("Person list loaded from cloud");
        }
        if (!loaded)
        {
            CreateFakePeople();
            await Utilities.StatusMsgAsync("Person list set to default values");
        }
        Utilities.DebugMsg($"Exit Person.InitializeAsync, AllPeople.Count = {AllPeople.Count}");
    }

    public static async Task SaveSettingsIfChangedAsync()
    {
        if (!IsSaved)
            await SaveSettingsAsync();
    }

    /// <summary>
    /// Save the list of people, first serialize the list to stream, then
    /// copy that stream to the cloud and locally, whatever is permitted.
    /// </summary>
    /// <returns></returns>
    public static async Task SaveSettingsAsync(bool remote = true)
    {
        bool failed = true;
        using MemoryStream stream = new(10000);
        SerializeAllPeople(stream);
        stream.Position = 0;
        Utilities.DebugExamineStream(stream);
        try
        {
            File.Delete(PersonPathName);
            using (Stream file = new FileStream(PersonPathName, FileMode.CreateNew, FileAccess.Write))
            {
                await stream.CopyToAsync(file);
            }
            App.Settings.PeopleUpdateTime = UpdateTime;
            App.Settings.PeopleUpdater = Updater;
            failed = false;
        }
        catch (IOException ex)
        {
            Utilities.DebugMsg($"In Person.{nameof(SaveSettingsAsync)}, exception {ex}");
            // Put it in the output stream, but just go on
        }
        catch (Exception ex)
        {
            ex.ReportCrash();
        }
        // Initiate backup to cloud if it is permitted
        if (remote && App.IsCloudAllowed)
        {
            stream.Position = 0;
            await RemoteWs.PutItemStreamAsync(RemoteWs.PersonListTypeName, stream);
        }
        if (failed)
            File.Delete(PersonPathName);
    }

    private static readonly Dictionary<Guid, Person> Aliases = [];

    internal static DateTime UpdateTime { get; set; }

    internal static bool IsDefaultList => UpdateTime == DateTime.MinValue;
    internal static bool IsSaved => IsDefaultList || App.Settings.PeopleUpdateTime == UpdateTime;

    public static Guid Updater { get; set; }

    public static Person? FindByGuid(Guid PersonGUID)
    {
        Aliases.TryGetValue(PersonGUID, out Person? p);
        return p;
    }
    public int CompareTo(Person? otherPerson) => string.Compare(DisplayName, otherPerson?.DisplayName, ignoreCase: true);

    private static readonly DataContractSerializer peopleSerializer = new(typeof(List<Person>));
    private static readonly DataContractSerializer aliasSerializer = new(typeof(Dictionary<Guid, Guid>));


    public static List<Person>? DeserializeList(Stream s)
    {
        var reader = XmlReader.Create(s);
        while (reader.Read())
        {
            if (peopleSerializer.IsStartObject(reader))
            {
                var newPeople = (List<Person>?)peopleSerializer.ReadObject(reader);
                newPeople?.Sort(); // The list should already be sorted, but in case it is not, or the sort order changes, sort it here
                return newPeople;
            }
        }
        return null;
    }

    /// <summary>
    /// Deserialize from the provided stream into AllPeople and Aliases
    /// Called during initialization and whenever the user reloads the list from remote
    /// </summary>
    /// <param name="s"></param>
    /// <param name="doReplace"></param>
    public static void DeserializeAllPeople(Stream s, bool doReplace)
    {
        var reader = XmlReader.Create(s);
        while (reader.Read())
        {
            if (peopleSerializer.IsStartObject(reader))
            {
                if (doReplace)
                    AllPeople.Clear(); // Discard the existing ones (will also clear Aliases)
                var newPeople = (List<Person>?)peopleSerializer.ReadObject(reader);
                if (newPeople is not null)
                {
                    newPeople.Sort(); // The list should already be sorted, but in case it is not, or the sort order changes, sort it here
                    foreach (Person newPerson in newPeople)
                    {
                        if (newPerson.personGUID.Equals(Guid.Empty)) // Created by an earlier release with a bug
                            newPerson.personGUID = Guid.NewGuid();
                        if (Aliases.TryGetValue(newPerson.personGUID, out Person? existingPerson))
                            existingPerson.Merge(newPerson);
                        else // we have not seen this person (identified by their GUID) yet
                        {
                            Person? p = AllPeople.FirstOrDefault(newPerson.IsSameName);
                            if (p is null)
                                newPerson.PutInAllPeople(); // This is a brand new person
                            else
                                Aliases.Add(newPerson.PersonGUID, p); // Someone we know, but with a different PersonGUID
                        }
                    }
                }
            }
            if (aliasSerializer.IsStartObject(reader))
            {
                var storedAliases = (Dictionary<Guid, Guid>?)aliasSerializer.ReadObject(reader);
                if (storedAliases is not null)
                {
                    foreach (KeyValuePair<Guid, Guid> alias in storedAliases)
                    {
                        Person? p = FindByGuid(alias.Value);
                        // Insert the person, but a bad alias list could contain them twice! 
                        if (p is not null && !Aliases.ContainsKey(alias.Key))
                            Aliases.Add(alias.Key, p);
                    }
                }
            }
        }
        if (doReplace)
            MergeParticipants(); // the people on the current bill
        else
            MergeSimilarPeople(); // there may be duplicate names with differing GUIDs
    }

    /// <summary>
    /// Adds the current person into the AllPeople list if it isn't already there
    /// returns it or the corresponding Person that was already in the list
    /// </summary>
    public Person? PersonFromList()
    {
        if (Aliases.ContainsKey(personGUID))
            return FindByGuid(personGUID); // Another object with the same GUID
        else // we have not seen this person (identified by their GUID) yet
        {
            Person? p = AllPeople.FirstOrDefault(IsSameName);
            if (p is null)
            {
                if (personGUID.Equals(Guid.Empty))
                    personGUID = Guid.NewGuid();
                PutInAllPeople(); // This is a brand new person, insert it in the correct place
                UpdateTime = DateTime.Now;
                return this;
            }
            else
            {
                if (!personGUID.Equals(Guid.Empty))
                    Aliases.Add(PersonGUID, p); // Someone we know, but with a different PersonGUID
                UpdateTime = DateTime.Now;
                return p;
            }
        }
    }

    /// <summary>
    /// Takes a list of people and either replaces the current list or inserts any that are not already there
    /// </summary>
    /// <param name="newPeople">The list of added people</param>
    /// <param name="replace">Whether to delete the existing people first</param>
    public static void AddPeople(IEnumerable<Person> newPeople, bool replace)
    {
        if (replace)
        {
            AllPeople.Clear();
            Aliases.Clear();
        }
        foreach (Person newPerson in newPeople)
            newPerson.PersonFromList();
    }

    public static List<GuidMappingEntry> AliasGuidList
    {
        get
        {
            Dictionary<Guid, Person> storedAliases = [with(Aliases)];
            foreach (Person person in AllPeople)
                storedAliases.Remove(person.PersonGUID);
            field.Clear();
            foreach (KeyValuePair<Guid, Person> alias in storedAliases)
                field.Add(new GuidMappingEntry() { Key = alias.Key, Value = alias.Value.PersonGUID });
            return field;
        }

        set
        {
            field.Clear();
            foreach (GuidMappingEntry entry in value)
            {
                if (FindByGuid(entry.Key) == null // there is no existing person
                    && !Aliases.ContainsKey(entry.Key))
                {
                    // What we would expect, there is no existing alias entry, or person with this guid
                    Person? person = FindByGuid(entry.Value);
                    if (person is not null)
                        Aliases.Add(entry.Key, person);
                    else
                        Services.Utilities.DebugMsg($"In Person.AliasGuidList.Set: There is no person {entry.Value}");
                }
                Services.Utilities.DebugMsg($"In Person.AliasGuidList.Set: {entry.Key} is already used");
            }
            field = value;
        }
    } = [];

    public static void SerializeAllPeople(Stream s)
    {
        XmlWriterSettings settings = new()
        {
            Indent = true
        };
        var writer = XmlWriter.Create(s, settings);
        writer.WriteStartDocument(true);
        writer.WriteStartElement("DivisiBill-People");
        List<Person> people = [.. AllPeople];
        people.Sort();
        peopleSerializer.WriteObject(writer, people);
        Dictionary<Guid, Guid> storedAliases = [];
        foreach (KeyValuePair<Guid, Person> alias in Aliases)
            storedAliases.Add(alias.Key, alias.Value.PersonGUID);
        foreach (Person person in AllPeople)
            storedAliases.Remove(person.PersonGUID);
        if (storedAliases.Count > 0)
        {
            aliasSerializer.WriteObject(writer, storedAliases);
        }
        writer.WriteEndElement();
        writer.WriteEndDocument();
        writer.Flush();
        s.Flush();
    }
    #region Person Data 
    #region Data Elements
    private Guid personGUID;
    #endregion
    #region Constructors
    public Person() // public for XAML / XmlSerializer deserialize
    {
    }

    public Person(Guid guid) => PersonGUID = guid == Guid.Empty ? Guid.NewGuid() : guid;
    public Person(string guidString) : this(Guid.ParseExact(guidString, "D")) { } // Guid in format 00000000-0000-0000-0000-000000000000
    public Person(Person p) : this(Guid.NewGuid())
    {
        Nickname = p.Nickname;
        FirstName = p.FirstName;
        MiddleName = p.MiddleName;
        LastName = p.LastName;
        Email = p.Email;
        VenmoId = p.VenmoId;
    }
    #endregion
    #region Utilities

    /// <summary>
    /// Copies the nickname, name, and email address from another person but does not change PersonGuid
    /// </summary>
    /// <param name="p">The person whose identity values are copied.</param>
    public void CopyIdentityFrom(Person p)
    {
        Nickname = p.Nickname;
        FirstName = p.FirstName;
        MiddleName = p.MiddleName;
        LastName = p.LastName;
        Email = p.Email;
        VenmoId = p.VenmoId;
    }

    /// <summary>
    /// Does this person have the same name, email, and Venmo ID properties as the current one,
    /// this is a stronger test than <see cref="IsSameName"/>.
    /// </summary>
    /// <param name="p">The person object to check against</param>
    /// <returns>true of the Person has identical property values</returns>
    public bool IsSameIdentityAs(Person p) => IsSameName(p) && SameString(Email, p.Email) && SameString(VenmoId, p.VenmoId);
    private static bool SameString(string? s1, string? s2) => (string.IsNullOrEmpty(s1) && string.IsNullOrEmpty(s2))
            || string.Equals(s1, s2, StringComparison.CurrentCulture);

    /// <summary>
    /// Does this person 'look like' the current one, so it has the same name but not necessarily the same email, this is a weaker test 
    /// than <see cref="IsSameIdentityAs"/>.
    /// </summary>
    /// <param name="p">The person object to check against</param>
    /// <returns>true of the Person has identical display name property values</returns>
    public bool IsSameName(Person p) => this == p || SameString(DisplayName, p.DisplayName);

    public bool IsEmpty => string.IsNullOrWhiteSpace(Nickname) && Complexity() == 0;

    private int Complexity()
    {
        int complexityScore = 0;
        if (!string.IsNullOrWhiteSpace(FirstName))
            complexityScore += 1;
        if (!string.IsNullOrWhiteSpace(MiddleName))
            complexityScore += 1;
        if (!string.IsNullOrWhiteSpace(LastName))
            complexityScore += 5;
        if (!string.IsNullOrWhiteSpace(Email))
            complexityScore += 10;
        if (!string.IsNullOrWhiteSpace(VenmoId))
            complexityScore += 10;
        return complexityScore;
    }

    /// <summary>
    /// Determine if the base string "includes" the includedString. A null or blank string is included by anything, otherwise they must be equal 
    /// </summary>
    /// <param name="baseString"></param>
    /// <param name="includedString"></param>
    /// <returns></returns>
    private static bool StringIncludes(string? baseString, string? includedString) => string.IsNullOrEmpty(includedString)
                  || baseString?.Equals(includedString, StringComparison.CurrentCulture) == true;

    private bool Includes(Person p) => SameString(Nickname, p.Nickname)
                && StringIncludes(FirstName, p.FirstName)
                && StringIncludes(MiddleName, p.MiddleName)
                && StringIncludes(LastName, p.LastName)
                && StringIncludes(Email, p.Email)
                && StringIncludes(VenmoId, p.VenmoId);

    /// <summary>
    /// Adds this person to the AllPeople collection in sorted order.
    /// </summary>
    /// <returns>true if this person was added; false if the object was already present in AllPeople.</returns>
    public bool PutInAllPeople()
    {
        int index = -1, newIndex = -1;
        foreach (Person item in AllPeople)
        {
            index++;
            if (item == this)
                return false; // it's already present
            else if (newIndex < 0 && CompareTo(item) <= 0)
            {
                newIndex = index;
                break;
            }
        }
        if (newIndex < 0)
            AllPeople.Add(this);// it should be at the end
        else
            AllPeople.Insert(newIndex, this);
        return true;
    }
    public void Merge(Person p)
    {
        Nickname ??= p.Nickname;
        FirstName ??= p.FirstName;
        MiddleName ??= p.MiddleName;
        LastName ??= p.LastName;
        Email ??= p.Email;
        VenmoId ??= p.VenmoId;
    }

    /// <summary>
    /// Add the participants in the current bill, if they are not already there.
    /// </summary>
    public static void MergeParticipants()
    {
        if (Meal.CurrentMeal.Costs is null)
            return;
        foreach (PersonCost pc in Meal.CurrentMeal.Costs)
        {
            pc.Diner ??= new Person(pc.PersonGUID) { Nickname = pc.Nickname, LastName = FromBill };
            Person? personInList = pc.Diner.PersonFromList();
            if (personInList != null)
                pc.Diner = personInList;
        }
    }

    public static void MergeSimilarPeople()
    {
        Person[] people = [.. AllPeople.OrderBy(p => p.ShortName).ThenBy(p => p.Complexity())];
        Person currentPerson = people[^1];
        for (int i = people.Length - 2; i >= 0; i--)
        {
            Person nextPerson = people[i];
            if (currentPerson.Includes(nextPerson))
            {
                currentPerson.Merge(nextPerson);
                Aliases[nextPerson.PersonGUID] = currentPerson;
                AllPeople.Remove(nextPerson);
            }
            else
            {
                currentPerson = nextPerson;
            }
        }
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        // Verify that it is in the list before moving it around 
        if (AllPeople is not null && AllPeople.Contains(this) && e.PropertyName is not null)
        {
            if (e.PropertyName.Equals(nameof(DisplayName), StringComparison.Ordinal))
                AllPeople.Upsert(this); // The place in the list will have changed
            UpdateTime = DateTime.Now; // Note that the list has been updated
        }
        base.OnPropertyChanged(e);
    }
    #endregion
    #region Properties
    [DataMember(EmitDefaultValue = false)]
    public Guid PersonGUID
    {
        // Basically, this can only be set once, and reading it sets it
        get
        // Basically, this can only be set once, and reading it sets it
        => personGUID;
        set
        {
            if ((personGUID == Guid.Empty) && (value != Guid.Empty))
            {
                personGUID = value;
                // Note that OnPropertyChanged is not called, this value is not observeable
            }
        }
    }

    [ObservableProperty]
    public partial bool IsInUse { get; set; }

    /// <summary>
    /// Gets the formatted name of the person, including their nickname if it is set and different from their first name.
    /// examples: "Fred", "Dave", "John Smith", "Bob (Robert Smith)", "Eve (Evangeline Throatwarbler-Mangrove)"
    /// </summary>
    public string? DisplayName
    {
        get
        {
            string? fullName = FullName;
            return string.IsNullOrEmpty(fullName) || string.Equals(fullName, Nickname, StringComparison.Ordinal)
                ? Nickname
                : string.IsNullOrEmpty(Nickname) || string.Equals(FirstName, Nickname, StringComparison.Ordinal)
                    ? fullName
                    : Nickname + " (" + fullName + ")";
        }
    }

    public string? ShortName => Nickname ?? FirstName ?? LastName;
    private string? FullName
    {
        get
        {
            StringBuilder s = new();
            if (FirstName is not null)
                s.Append(FirstName);
            if (MiddleName is not null)
                s.Append(" " + MiddleName);
            if (LastName is not null)
                s.Append(" " + LastName);
            string y = s.ToString().Trim();
            return string.IsNullOrEmpty(y) ? Nickname : y;
        }
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    [NotifyPropertyChangedFor(nameof(ShortName))]
    [DataMember(EmitDefaultValue = false)]
    public partial string? FirstName { get; set; }

    partial void OnFirstNameChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            FirstName = normalized;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    [NotifyPropertyChangedFor(nameof(ShortName))]
    [DataMember(EmitDefaultValue = false)]
    public partial string? MiddleName { get; set; }

    partial void OnMiddleNameChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            MiddleName = normalized;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    [NotifyPropertyChangedFor(nameof(ShortName))]
    [DataMember(EmitDefaultValue = false)]
    public partial string? LastName { get; set; }

    partial void OnLastNameChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            LastName = normalized;
    }

    /// <summary>
    /// This the Nickname, note it does not store anything if no nickname has been set. 
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    [NotifyPropertyChangedFor(nameof(ShortName))]
    [DataMember(EmitDefaultValue = false)]
    public partial string? Nickname { get; set; }

    [ObservableProperty]
    [DataMember(EmitDefaultValue = false)]
    public partial string? Email { get; set; }

    [ObservableProperty]
    [DataMember(EmitDefaultValue = false)]
    public partial string? VenmoId { get; set; }

    partial void OnNicknameChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            Nickname = normalized;
    }

    partial void OnEmailChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            Email = normalized;
    }

    partial void OnVenmoIdChanged(string? value)
    {
        string? normalized = value.NullIfWhiteSpace();
        if (!string.Equals(value, normalized, StringComparison.Ordinal))
            VenmoId = normalized;
    }
    #endregion
    #endregion
}
