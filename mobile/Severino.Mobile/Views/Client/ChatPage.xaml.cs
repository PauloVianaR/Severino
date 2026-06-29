using Severino.Mobile.ViewModels.Client;

namespace Severino.Mobile.Views.Client;

public partial class ChatPage : ContentPage
{
    public ChatPage(ChatViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
