using System;
using System.Threading.Tasks;
using FuenteSodasKioskoWpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FuenteSodasKioskoWpf.Services;

/// <summary>
/// Navegación MVVM: cambia el ViewModel actual que muestra la ventana principal.
/// La ventana mapea cada ViewModel a su vista mediante DataTemplates (App.xaml).
/// </summary>
public class NavigationService
{
    private readonly IServiceProvider _sp;

    /// <summary>Se dispara con el ViewModel que debe mostrarse.</summary>
    public event Action<BaseViewModel>? CurrentChanged;

    public NavigationService(IServiceProvider sp) => _sp = sp;

    /// <summary>Crea un ViewModel nuevo desde el contenedor, lo muestra y carga sus datos.</summary>
    public T NavegarNuevo<T>(Action<T>? configurar = null) where T : BaseViewModel
    {
        var vm = _sp.GetRequiredService<T>();
        configurar?.Invoke(vm);
        CurrentChanged?.Invoke(vm);
        _ = CargarSeguroAsync(vm);
        return vm;
    }

    /// <summary>Muestra un ViewModel ya existente (para "regresar" sin perder su estado).</summary>
    public void Mostrar(BaseViewModel vm) => CurrentChanged?.Invoke(vm);

    private static async Task CargarSeguroAsync(BaseViewModel vm)
    {
        try
        {
            await vm.LoadAsync();
        }
        catch (Exception ex)
        {
            AppLog.Registrar($"LoadAsync({vm.GetType().Name})", ex);
            AppLog.MostrarEnPantalla(ex);
        }
    }
}
