using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Severino.Mobile.Services;

namespace Severino.Mobile.ViewModels.Admin;

[QueryProperty(nameof(Key), "key")]
public partial class AdminConfigEditViewModel : ObservableObject
{
    private readonly ISeverinoAdminApi _adminApi;

    public AdminConfigEditViewModel(ISeverinoAdminApi adminApi)
    {
        _adminApi = adminApi;
    }

    [ObservableProperty]
    private string _key = string.Empty;

    [ObservableProperty]
    private string _value = string.Empty;

    [ObservableProperty]
    private string _type = "string";

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isSaving;

    [ObservableProperty]
    private string? _message;

    [ObservableProperty]
    private bool _isSuccess;

    partial void OnKeyChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            _ = LoadConfigAsync();
        }
    }

    [RelayCommand]
    private async Task LoadConfigAsync()
    {
        IsLoading = true;
        Message = null;

        try
        {
            var response = await _adminApi.GetConfigAsync(Key);
            if (response.IsSuccessStatusCode && response.Content is not null)
            {
                Value = response.Content.Value;
                Type = response.Content.Type;
                Description = response.Content.Description;
            }
        }
        catch (Exception ex)
        {
            Message = $"Erro: {ex.Message}";
            IsSuccess = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        IsSaving = true;
        Message = null;

        try
        {
            var response = await _adminApi.UpdateConfigAsync(Key, new UpdateConfigDto { Value = Value });
            if (response.IsSuccessStatusCode)
            {
                IsSuccess = true;
                Message = "Configuracao atualizada com sucesso!";
            }
            else
            {
                IsSuccess = false;
                Message = "Erro ao salvar configuracao.";
            }
        }
        catch (Exception ex)
        {
            IsSuccess = false;
            Message = $"Erro: {ex.Message}";
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
