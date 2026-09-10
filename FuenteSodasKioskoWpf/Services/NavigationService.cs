using FuenteSodasKioskoWpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using System.Windows;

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
    public bool? MostrarDialogo<TView, TViewModel>(
    Action<TViewModel>? configurar = null)
    where TView : Window
    where TViewModel : BaseViewModel
    {
        var vm = _sp.GetRequiredService<TViewModel>();

        configurar?.Invoke(vm);

        var window = _sp.GetRequiredService<TView>();

        window.Owner = Application.Current.MainWindow;
        window.DataContext = vm;

        return window.ShowDialog();
    }
    public async Task<bool?> MostrarDialogoAsync<TView, TViewModel>(
        Action<TViewModel>? configurar = null)
        where TView : Window
        where TViewModel : BaseViewModel
    {
        var vm = _sp.GetRequiredService<TViewModel>();

        configurar?.Invoke(vm);

        await CargarSeguroAsync(vm);

        var window = _sp.GetRequiredService<TView>();

        var owner = Application.Current.MainWindow;

        window.Owner = owner;
        window.DataContext = vm;

        // Permitir que el ViewModel cierre el diálogo
        Action<bool?> cerrarDialogo = resultado =>
        {
            if (window.IsVisible)
                window.DialogResult = resultado;
        };

        vm.SolicitarCierre += cerrarDialogo;

        if (owner is MainWindow mainWindow)
            mainWindow.MostrarOverlay();

        try
        {
            return window.ShowDialog();
        }
        finally
        {
            vm.SolicitarCierre -= cerrarDialogo;

            if (owner is MainWindow mainWindow2)
                mainWindow2.OcultarOverlay();
        }
    }

}
