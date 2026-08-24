using CommunityToolkit.Mvvm.ComponentModel;
using FuenteSodasKioskoWpf.Enums;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Services;
using System.Diagnostics;

namespace FuenteSodasKioskoWpf.ViewModels;

/// <summary>ViewModel de la ventana principal: aloja el ViewModel/vista actual.</summary>
public partial class MainViewModel : ObservableObject
{
    private readonly NavigationService _nav;

    [ObservableProperty] private BaseViewModel? _currentView;

    public MainViewModel(NavigationService nav)
    {
        _nav = nav;
        _nav.CurrentChanged += vm => CurrentView = vm;
    }
    /// <summary>Arranca el flujo en la pantalla de bienvenida.</summary>
    public void Start()
    {
        try
        {
            _nav.NavegarNuevo<WelcomeViewModel>(vm => vm.Origen = WelcomeOrigen.StartApp);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Excepción en StartAsync: {ex.Message}");
        }
    }
}
