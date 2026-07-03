using FuenteSodasKioskoWpf.ViewModels;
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
    /// Lógica de interacción para CallbackWindow.xaml
    /// </summary>
    public partial class CallbackWindow : Window
    {
        public CallbackWindow(CallbackViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
            //vm.CerrarVentana = () => Application.Current.Dispatcher.Invoke(Close);
        }
    }
}
