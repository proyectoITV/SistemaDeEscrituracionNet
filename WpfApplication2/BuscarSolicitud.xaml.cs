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
    /// Lógica de interacción para BuscarSolicitud.xaml
    /// </summary>
    public partial class BuscarSolicitud : Window
    {
        
        public BuscarSolicitud()
        {
            InitializeComponent();
        }

        private void cmd_localizar_Click(object sender, RoutedEventArgs e)
        {
            string strNumContrato = txt_contrato.Text;           
            ((wSeguimiento)this.Owner).localizar(txt_contrato.Text);
            this.Owner.Visibility = Visibility.Visible;
            this.Close(); 
           
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void lblHerramienta_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //Abre la opcion de Busquedas(Por nombre, Por lotes, Por Folio.)
            wBusquedas ventanaBusqueda =new wBusquedas();
            ventanaBusqueda.frm_padre = "Seguimiento";
            ventanaBusqueda.Owner = this;           
            ventanaBusqueda.Show();
            
            this.Hide();
        }

        private void cmd_Determinar_Click(object sender, RoutedEventArgs e)
        {
            ((wSeguimiento)this.Owner).strContrato = txt_contrato.Text;
            this.Hide();
            ((wSeguimiento)this.Owner).Determinar(txt_contrato.Text);
            this.Owner.Visibility = Visibility.Visible;
            
        }

        private void txt_numescritura_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Determinar_Click(sender, e);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt_contrato.Focus();
        }
    }
}
