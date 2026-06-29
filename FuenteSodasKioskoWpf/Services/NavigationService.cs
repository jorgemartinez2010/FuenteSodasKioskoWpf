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
    private BaseViewModel? _current; // agregar

    public event Action<BaseViewModel>? CurrentChanged;

    public NavigationService(IServiceProvider sp) => _sp = sp;

    public T NavegarNuevo<T>(Action<T>? configurar = null) where T : BaseViewModel
    {
        // Disponer el ViewModel anterior si implementa IDisposable
        if (_current is IDisposable disposable)
            disposable.Dispose(); // ← limpia suscripciones

        var vm = _sp.GetRequiredService<T>();
        configurar?.Invoke(vm);
        _current = vm; // ← guardar el actual
        CurrentChanged?.Invoke(vm);
        _ = CargarSeguroAsync(vm);
        return vm;
    }

    public void Mostrar(BaseViewModel vm)
    {
        if (_current is IDisposable disposable)
            disposable.Dispose();

        _current = vm;
        CurrentChanged?.Invoke(vm);
    }

    private static async Task CargarSeguroAsync(BaseViewModel vm)
    {
        try { await vm.LoadAsync(); }
        catch (Exception ex)
        {
            AppLog.Registrar($"LoadAsync({vm.GetType().Name})", ex);
            AppLog.MostrarEnPantalla(ex);
        }
    }
}
