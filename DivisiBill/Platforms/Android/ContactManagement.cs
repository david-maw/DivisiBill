using Android.Provider;

namespace DivisiBill.Platforms.Android;

internal static class ContactManagement
{
    public static Contact GetSelectedContactDetails(
        global::Android.Net.Uri sessionUri,
        string[]? projection)
    {
        var activity = Platform.CurrentActivity
            ?? throw new InvalidOperationException("Unable to access the Android activity.");

        using global::Android.Database.ICursor? cursor = activity.ContentResolver?.Query(
            sessionUri,
            projection,
            null,
            null,
            null);

        if (cursor is null || !cursor.MoveToFirst())
            throw new InvalidOperationException("Unable to read the selected contact.");

        string? firstName = null;
        string? middleName = null;
        string? lastName = null;
        string? displayName = null;
        List<string> emailAddresses = [];

        do
        {
            displayName ??= GetStringByColumnName(cursor, ContactsContract.Contacts.InterfaceConsts.DisplayName);

            string? mimeType = GetStringByColumnName(cursor, ContactsContract.Data.InterfaceConsts.Mimetype);

            if (mimeType == ContactsContract.CommonDataKinds.StructuredName.ContentItemType)
            {
                firstName ??= GetStringByColumnName(
                    cursor,
                    ContactsContract.CommonDataKinds.StructuredName.GivenName);
                middleName ??= GetStringByColumnName(
                    cursor,
                    ContactsContract.CommonDataKinds.StructuredName.MiddleName);
                lastName ??= GetStringByColumnName(
                    cursor,
                    ContactsContract.CommonDataKinds.StructuredName.FamilyName);

                if (string.IsNullOrWhiteSpace(firstName)
                    && string.IsNullOrWhiteSpace(middleName)
                    && string.IsNullOrWhiteSpace(lastName))
                {
                    string? name = GetStringByColumnName(cursor, ContactsContract.Data.InterfaceConsts.Data1);
                    if (!string.IsNullOrWhiteSpace(name))
                        (firstName, middleName, lastName) = SplitDisplayName(name);
                }

                continue;
            }

            if (mimeType == ContactsContract.CommonDataKinds.Email.ContentItemType)
            {
                string? address = GetStringByColumnName(
                    cursor,
                    ContactsContract.CommonDataKinds.Email.Address)
                    ?? GetStringByColumnName(cursor, ContactsContract.Data.InterfaceConsts.Data1);

                if (!string.IsNullOrWhiteSpace(address) && !emailAddresses.Contains(address))
                    emailAddresses.Add(address);
            }
        } while (cursor.MoveToNext());

        if (string.IsNullOrWhiteSpace(firstName)
            && string.IsNullOrWhiteSpace(middleName)
            && string.IsNullOrWhiteSpace(lastName)
            && !string.IsNullOrWhiteSpace(displayName))
        {
            (firstName, middleName, lastName) = SplitDisplayName(displayName);
        }

        return new Contact(
            sessionUri.ToString(),
            namePrefix: null,
            givenName: firstName,
            middleName: middleName,
            familyName: lastName,
            nameSuffix: null,
            phones: [],
            email: emailAddresses.ConvertAll(address => new ContactEmail(address)),
            displayName: displayName);
    }

    private static (string? FirstName, string? MiddleName, string? LastName) SplitDisplayName(
        string displayName)
    {
        string[] parts = displayName.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
            return (null, null, null);
        if (parts.Length == 1)
            return (parts[0], null, null);
        if (parts.Length == 2)
            return (parts[0], null, parts[1]);

        string firstName = parts[0];
        string lastName = parts[^1];
        string middleName = string.Join(' ', parts[1..^1]);
        return (firstName, middleName, lastName);
    }

    private static string? GetStringByColumnName(
        global::Android.Database.ICursor cursor,
        string columnName)
    {
        int columnIndex = cursor.GetColumnIndex(columnName);
        return columnIndex >= 0 ? cursor.GetString(columnIndex) : null;
    }
}
