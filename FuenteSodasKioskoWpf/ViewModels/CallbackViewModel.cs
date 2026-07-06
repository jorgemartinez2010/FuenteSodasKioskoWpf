using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FuenteSodasKioskoWpf.Interfaces;
using FuenteSodasKioskoWpf.Models.Request;
using FuenteSodasKioskoWpf.Services;
using FuenteSodasKioskoWpf.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace FuenteSodasKioskoWpf.ViewModels
{
    public partial class CallbackViewModel : BaseViewModel, ICallbackHandler
    {
        private CallbackWindow? _ventanaActiva;

        private readonly NavigationService _nav;
        private TaskCompletionSource<string>? _tcs;

        [ObservableProperty] private string _prompt = string.Empty;
        [ObservableProperty] private string _label = string.Empty;
        [ObservableProperty] private string _inputUsuario = string.Empty;
        [ObservableProperty] private bool _esMensaje;      // ONSCREENMESSAGE
        [ObservableProperty] private bool _esNumerico;     // NUMERIC
        [ObservableProperty] private bool _esOpcion;       // CHOICE
        [ObservableProperty] private ObservableCollection<UserSelection> _opciones = new();

        public BaseViewModel? Origen { get; set; }
        //public bool EsMensaje { get; private set; } //se genero con copilot para que no diera error

        public CallbackViewModel(NavigationService nav)
        {
            _nav = nav;
        }
        private static string InferirDataType(CallbackRequestBody callback)
        {
            var dataField = callback.DataFieldList?.DataFields?.FirstOrDefault();

            // Si viene DataType explícito úsalo
            if (!string.IsNullOrEmpty(dataField?.DataType))
                return dataField.DataType;

            // Inferir por el Prompt
            var prompt = callback.Prompt.ToLower();
            if (prompt.Contains("fecha") || prompt.Contains("cvv") ||
                prompt.Contains("codigo") || prompt.Contains("introducir"))
                return "NUMERIC";

            if (prompt.Contains("seleccione") || prompt.Contains("tipo"))
                return "CHOICE";

            // Default: mensaje con botón continuar
            return "ONSCREENMESSAGE";
        }
        public async Task<string> ManejarAsync(CallbackRequestBody callback)
        {
            try
            {
                _tcs = new TaskCompletionSource<string>();

                var dataField = callback.DataFieldList?.DataFields?.FirstOrDefault();
                var dataType = InferirDataType(callback); // ← reemplaza la línea anterior

                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    Debug.WriteLine($"[Callback] XML completo: {callback}");
                    Debug.WriteLine($"[Callback] dataField: {dataField?.DataType} Label:{dataField?.Label}");
                    // Reset explícito antes de actualizar
                    EsMensaje = false;
                    EsNumerico = false;
                    EsOpcion = false;
                    Debug.WriteLine($"[Callback] Reset — EsMensaje:{EsMensaje} EsNumerico:{EsNumerico}");

                    Opciones.Clear();
                    InputUsuario = string.Empty;

                    Prompt = callback.Prompt;
                    Label = dataField?.Label ?? string.Empty;

                    EsMensaje = dataType == "ONSCREENMESSAGE";
                    EsNumerico = dataType == "NUMERIC";
                    EsOpcion = dataType == "CHOICE";
                    Debug.WriteLine($"[Callback] Tipo:{dataType} — EsMensaje:{EsMensaje} EsNumerico:{EsNumerico} EsOpcion:{EsOpcion}");
                    Debug.WriteLine($"[Callback] Prompt:{Prompt}");
                    if (EsOpcion && dataField?.UserSelections is not null)
                        foreach (var s in dataField.UserSelections)
                            Opciones.Add(s);

                    if (_ventanaActiva is null || !_ventanaActiva.IsVisible)
                    {
                        _ventanaActiva = new CallbackWindow(this)
                        {
                            Owner = Application.Current.MainWindow
                        };
                        _ventanaActiva.Show();
                    }

                    // Bloquear ventana principal
                    Application.Current.MainWindow.IsEnabled = false;
                    _ventanaActiva.Topmost = true;
                });

                var resultado = await _tcs.Task;

                // Re-habilitar ventana principal solo cuando termina el flujo completo
                return resultado;
            }
            finally
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    Application.Current.MainWindow.IsEnabled = true;
                });
            }
        }

        // ONSCREENMESSAGE — botón Continuar
        [RelayCommand]
        private void Continuar() => _tcs?.TrySetResult("Continuar");

        // NUMERIC — botones del numpad
        [RelayCommand]
        private void Digito(string d) => InputUsuario += d;

        [RelayCommand]
        private void Borrar()
        {
            if (InputUsuario.Length > 0)
                InputUsuario = string.Empty;
        }
        [RelayCommand]
        private void Retroceder()
        {
            if (InputUsuario.Length > 0)
                InputUsuario = InputUsuario[..^1];
        }
        [RelayCommand]
        private void ConfirmarNumerico()
        {
            if (string.IsNullOrEmpty(InputUsuario)) return;
            _tcs?.TrySetResult(InputUsuario);
        }
        [RelayCommand]
        private void Cancelar()
        {
            _tcs?.TrySetResult("Continuar");
            CerrarVentana();
        }
        // CHOICE — usuario selecciona una opción
        [RelayCommand]
        private void SeleccionarOpcion(UserSelection opcion) =>
            _tcs?.TrySetResult(opcion.SelectionKey);

        private void Resolver(string valor)
        {
            InputUsuario = string.Empty;
            _tcs?.TrySetResult(valor);
            // No cerramos la ventana — se reutiliza para el siguiente Callback
        }

        // Llamar esto cuando termine el flujo completo (AddCustomerResponse recibido)
        public void CerrarVentana()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _ventanaActiva?.Close();
                _ventanaActiva = null;
                Application.Current.MainWindow.IsEnabled = true; // ← re-habilitar
            });
        }
    }
}
