using CommunityToolkit.Mvvm.Input;

namespace DivisiBill.ViewModels;

public partial class PaymentsViewModel(decimal charge, decimal roundedAmount, string? nickname, string? venmoId, decimal nicknameOwed, decimal unallocated)
{
    public decimal Charge { get; } = charge;
    public decimal RoundedAmount { get; } = roundedAmount;
    public string? Nickname { get; } = nickname;
    public string? VenmoId { get; } = venmoId;
    public decimal NicknameOwed { get; } = nicknameOwed;
    public decimal Unallocated { get; } = unallocated;
    public bool IsAnyUnallocated => Unallocated != 0;
    public bool IsPersonal => !string.IsNullOrWhiteSpace(Nickname);
    public decimal AdjustedTip => RoundedAmount - Charge;

    [RelayCommand]
    public async Task OpenVenmoAsync(object commandParam)
    {
        if (commandParam is not string username)
            username = "";

        username = username.Trim().TrimStart('@');

        var url = $"https://venmo.com/{Uri.EscapeDataString(username)}";

        await Browser.Default.OpenAsync(
            url,
            BrowserLaunchMode.SystemPreferred);
    }
}
