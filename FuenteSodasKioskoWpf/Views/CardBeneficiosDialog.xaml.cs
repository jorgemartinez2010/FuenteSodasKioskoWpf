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

        public CardBeneficiosDialog()
        {
            InitializeComponent();
            Loaded += (s, e) => Pwd.Focus();
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
