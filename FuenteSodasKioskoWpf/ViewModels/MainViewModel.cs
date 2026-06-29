using CommunityToolkit.Mvvm.ComponentModel;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Services;
using System.Diagnostics;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>ViewModel de la ventana principal: aloja el ViewModel/vista actual.</summary>
public partial class MainViewModel : ObservableObject
{
    private readonly NavigationService _nav;

    [ObservableProperty] private BaseViewModel? _currentView;
    private readonly IXMLService _xmlService;

    public MainViewModel(NavigationService nav, IXMLService xmlService)
    {
        _nav = nav;
        _xmlService = xmlService;
        _nav.CurrentChanged += vm => CurrentView = vm;
    }

    /// <summary>Arranca el flujo en la pantalla de bienvenida.</summary>
    public async Task StartAsync()
    {
        try
        {
            var (requestId, responseCode) = await _xmlService.LoginPOS();
            if (responseCode == 0)
                _nav.NavegarNuevo<WelcomeViewModel>();
            else
                Debug.WriteLine($"Error en Login: {responseCode}");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Excepción en LoadAsync: {ex.Message}");
        }
    }
}
