using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        UMensaje2 uc_image = new UMensaje2();
        public Window2()
        {
            InitializeComponent();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
          
           // Entrega entrega = new Entrega();
            //entrega.limpiarDatos();
        }
    }
}
