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
    /// Lógica de interacción para CardBeneficiosDialog.xaml
    /// </summary>
    public partial class CardBeneficiosDialog : Window
    {
        public string Pin => Pwd.Password;
        private string _inputUsuario = "";

        public string ResultadoTarjeta { get; private set; }
        public CardBeneficiosDialog()
        {
            InitializeComponent();
            Loaded += (s, e) => Pwd.Focus();
        }

        private void Digitar_Click(object sender, RoutedEventArgs e)
        {
            TxtTitulo.Text = "Digite el número de tarjeta:";
            PanelBotonesIniciales.Visibility = Visibility.Collapsed;
            PanelDigitar.Visibility = Visibility.Visible;
            Pwd.Focus();
        }

        private void Digito_Click(object sender, RoutedEventArgs e)
        {
            var boton = (Button)sender;
            _inputUsuario += boton.Content.ToString();
            Pwd.Password = _inputUsuario;
        }

        private void Borrar_Click(object sender, RoutedEventArgs e)
        {
            if (_inputUsuario.Length > 0)
                _inputUsuario = _inputUsuario.Substring(0, _inputUsuario.Length - 1);

            Pwd.Password = _inputUsuario;
        }

        private void ConfirmarNumerico_Click(object sender, RoutedEventArgs e)
        {
            ResultadoTarjeta = Pwd.Password;
            DialogResult = true;
            Close();
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            ResultadoTarjeta = Pwd.Password;
            DialogResult = true;
            Close();
        }
    }
}
