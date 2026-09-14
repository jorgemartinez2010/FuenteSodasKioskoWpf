using FuenteSodasKioskoWpf.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FuenteSodasKioskoWpf.Views
{
    /// <summary>
    /// Lógica de interacción para Grab_GoModal.xaml
    /// </summary>
    public partial class Grab_GoModal : Window
    {
        private readonly Func<string, Task<Producto?>> _buscarProducto;
        public string? CodigoIngresado { get; private set; }
        public Producto? ProductoEncontrado { get; private set; }
        public Grab_GoModal(Func<string, Task<Producto?>> buscarProducto)
        {
            InitializeComponent();
            _buscarProducto = buscarProducto;
            Loaded += (s, e) => TxtCodigoManual.Focus();

        }

        private async void TxtCodigoManual_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;
            TxtMensaje.Text = string.Empty; // limpiar mensaje previo
            var codigo = TxtCodigoManual.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            var producto = await _buscarProducto(codigo);
            //producto = null;
            if (producto != null)
            {
                CodigoIngresado = codigo;
                ProductoEncontrado = producto;
                TxtMensaje.Text = $"Producto agregado correctamente.";
                await Task.Delay(1500);
                DialogResult = true;
                Close();
            }
            else
            {
                TxtMensaje.Text = "Producto no encontrado, intenta de nuevo.";
                TxtCodigoManual.Clear();
                TxtCodigoManual.Focus(); // listo para el siguiente escaneo/intento
            }
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnAgregarManual_Click(object sender, RoutedEventArgs e)
        {
            CodigoIngresado = TxtCodigoManual.Text;
            DialogResult = true; // cierra automáticamente el ShowDialog()
            Close();
        }


    }
}
