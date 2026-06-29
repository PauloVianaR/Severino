using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Admin;

public partial class AdminConfigsViewModel : ObservableObject
{
    private readonly ISeverinoAdminApi _adminApi;

    public AdminConfigsViewModel(ISeverinoAdminApi adminApi)
    {
        _adminApi = adminApi;
    }

    [ObservableProperty]
    private ObservableCollection<ConfigItemDto> _configs = new();

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [RelayCommand]
    private async Task LoadConfigsAsync()
    {
        IsLoading = true;
        ErrorMessage = null;

        try
        {
            var response = await _adminApi.GetConfigsAsync();
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Configs = new ObservableCollection<ConfigItemDto>(response.Content);
            }
            else
            {
                ErrorMessage = "Erro ao carregar configuracoes.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Erro: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToEditAsync(ConfigItemDto config)
    {
        if (config.IsEditable)
        {
            await Shell.Current.GoToAsync($"admin/configs/edit?key={config.Key}");
        }
    }
}
