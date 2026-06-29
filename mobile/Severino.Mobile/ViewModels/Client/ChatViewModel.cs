using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Severino.Mobile.Models;

namespace Severino.Mobile.ViewModels.Client;

public partial class ChatViewModel : ObservableObject
{
    [ObservableProperty]
    private List<ChatMessage> messages = new();

    [ObservableProperty]
    private string newMessage = string.Empty;

    [RelayCommand]
    private void Send()
    {
        if (string.IsNullOrWhiteSpace(NewMessage)) return;
        var list = new List<ChatMessage>(Messages);
        list.Add(new ChatMessage((ulong)(Messages.Count + 1), NewMessage, true, DateTime.Now.ToString("HH:mm")));
        Messages = list;
        NewMessage = string.Empty;
    }
}
