using FuenteSodasKioskoWpf.Models;
using FuenteSodasKioskoWpf.Models.Response;
using FuenteSodasKioskoWpf.Services;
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
        private readonly Func<string, Task<AddItemGrabGoResponse?>> _buscarProducto;
        private CartService _cartService;

        public string? CodigoIngresado { get; private set; }
        public AddItemGrabGoResponse? ProductoEncontrado { get; private set; }
        public Producto? Producto { get; private set; }
        public Grab_GoModal(Func<string, Task<AddItemGrabGoResponse?>> buscarProducto, CartService cartService)
        {
            InitializeComponent();
            _buscarProducto = buscarProducto;
            _cartService = cartService;
            Loaded += (s, e) => TxtCodigoManual.Focus();
        }

        private async void TxtCodigoManual_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter) return;

            var codigo = TxtCodigoManual.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            var producto = await _buscarProducto(codigo);

            if (producto != null)
            {
                Producto = new Producto{
                    Upc = producto.AddItemResult.UPC,
                    Description = producto.AddItemResult.Descripcion,
                    NormalPrice = producto.AddItemResult.TransactionTotals.Total
                };
                MostrarConfirmacion(producto);
            }
            else
            {
                TxtMensaje.Text = "Producto no encontrado, intenta de nuevo";
                TxtCodigoManual.Clear();
                TxtCodigoManual.Focus();
            }
        }

        private void MostrarConfirmacion(AddItemGrabGoResponse producto)
        {
            TxtProductoNombre.Text = producto.AddItemResult.Descripcion;
            TxtProductoPrecio.Text = producto.AddItemResult.TransactionTotals.Total.ToString("C");

            PanelEscaneo.Visibility = Visibility.Collapsed;
            PanelConfirmacion.Visibility = Visibility.Visible;
        }

        private void BtnCancelarAgregar_Click(object sender, RoutedEventArgs e)
        {
            // Regresa al estado de escaneo para intentar otro código
            PanelConfirmacion.Visibility = Visibility.Collapsed;
            PanelEscaneo.Visibility = Visibility.Visible;
            TxtCodigoManual.Clear();
            TxtCodigoManual.Focus();
        }

        private void BtnAgregarManual_Click(object sender, RoutedEventArgs e)
        {
            if (Producto != null)
            {
                _cartService.Agregar(new LineaPedido
                {
                    Upc = Producto.Upc,
                    Descripcion = Producto.Description,
                    PrecioBase = Producto.NormalPrice
                });
            }
            DialogResult = true;
            Close();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
