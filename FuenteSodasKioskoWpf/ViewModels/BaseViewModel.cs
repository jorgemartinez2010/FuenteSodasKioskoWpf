using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FuenteSodasKioskoWpf.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty] private bool _isBusy;
    [ObservableProperty] private string _titulo = string.Empty;

    /// <summary>ViewModel al que se regresa (para botones "Regresar"/"Cerrar").</summary>
    public BaseViewModel? Origen { get; set; }
    public Action<bool?> SolicitarCierre { get; internal set; }

    /// <summary>Carga de datos al navegar a este ViewModel. Se sobre-escribe.</summary>
    public virtual Task LoadAsync() => Task.CompletedTask;
}
