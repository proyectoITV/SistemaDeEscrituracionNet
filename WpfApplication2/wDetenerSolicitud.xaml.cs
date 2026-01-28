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
using System.Data.SqlClient;
using System.Data;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wAprobarDetenerSolicitud.xaml
    /// </summary>
    public partial class wDetenerSolicitud : Window
    {
        
     
        
        
        string accion = "Detener";
        
        public string clave_escritura = "";
        public int tipousuario=0;
        int reimpresion = 0;
        public int ulaccion=0;

        public wDetenerSolicitud()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            

        }
        public void cargarNotificar()
        {

            cboxOpcion.Items.Clear();

            cboxOpcion.Items.Add("DELEGACION");
            cboxOpcion.Items.Add("TECNICA");
            cboxOpcion.Items.Add("FINANZAS");
            cboxOpcion.Items.Add("JURIDICO");
            cboxOpcion.Items.Add("JURIDICO-PLANTILLA");
        }
        public void cargarEnvio(int ultimaaccion)
        {
            
            if (ultimaaccion == 68) // FIRMAS INTERNAS
            {
                cboxOpcion.Items.Add("CERTIFICACION");
                //rbVolverEnviar.Visibility = Visibility.Hidden;

            }
            if (ultimaaccion == 69) // FIRMAS INTERNAS
            {
                cboxOpcion.Items.Clear();
                cboxOpcion.Items.Add("CERTIFICACION");
                cboxOpcion.Items.Add("FIRMAS INTERNAS");

            }
            else if (ultimaaccion == 94) //DIRECTOR JURIDICO
            {
                cboxOpcion.Items.Clear();
                cboxOpcion.Items.Add("CERTIFICACION");
                cboxOpcion.Items.Add("FIRMAS INTERNAS");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");

            }
            else if (ultimaaccion == 82) //DIRECTOR GENERAL
            {
                cboxOpcion.Items.Clear();
                cboxOpcion.Items.Add("CERTIFICACION");
                cboxOpcion.Items.Add("FIRMAS INTERNAS");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR GENERAL");


            }
            else if (ultimaaccion == 81) //SELLO Y FIRMA
            {
                cboxOpcion.Items.Clear();
                cboxOpcion.Items.Add("CERTIFICACION");
                cboxOpcion.Items.Add("FIRMAS INTERNAS");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR GENERAL");
                cboxOpcion.Items.Add("SELLO Y FIRMA");

            }

            else if (ultimaaccion == 70) //REGISTRO PUBLICO
            {
               cboxOpcion.Items.Clear();
               cboxOpcion.Items.Add("CERTIFICACION");
               cboxOpcion.Items.Add("FIRMAS INTERNAS");
               cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");
               cboxOpcion.Items.Add("FIRMAS DIRECTOR GENERAL");
               cboxOpcion.Items.Add("SELLO Y FIRMA");
               cboxOpcion.Items.Add("REGISTRO PUBLICO");

            }
            else
            {   cboxOpcion.Items.Clear();
                cboxOpcion.Items.Add("CERTIFICACION");
                cboxOpcion.Items.Add("FIRMAS INTERNAS");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");
                cboxOpcion.Items.Add("FIRMAS DIRECTOR GENERAL");
                cboxOpcion.Items.Add("SELLO Y FIRMA");
                cboxOpcion.Items.Add("REGISTRO PUBLICO");
               
            }
        }

        private void rbDetener_Checked(object sender, RoutedEventArgs e)
        {
            rbVolverEnviar.IsChecked = false;
            lblNotificar.Content = "Notificar";
           // chkReimpresion.IsEnabled = true;
            chkReimpresion.Visibility = Visibility.Hidden;
            accion = "Detener";
            cargarNotificar();


        }

        private void rbVolverEnviar_Checked(object sender, RoutedEventArgs e)
        {
            rbDetener.IsChecked = false;
            lblNotificar.Content = "Enviar";
            chkReimpresion.IsEnabled = true;
            chkReimpresion.Visibility = Visibility.Visible;
            accion = "Enviar";
            cargarEnvio(ulaccion);
        }
        

        private void cmdAceptar_Click(object sender, RoutedEventArgs e)
        {

            if (rbVolverEnviar.IsChecked == false && rbDetener.IsChecked == false)
            {
                MessageBox.Show("Especifique la actividad a seguir de la escritura!!", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (cboxOpcion.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (txtObservaciones.Text == "")
            {
                MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
           
            else
            {

                ((wSeguimiento)this.Owner).Detencion_Juridico(accion, cboxOpcion.SelectedValue.ToString(), txtObservaciones.Text, reimpresion);
                this.Close();
            }
        }

        private void chkReimpresion_Checked(object sender, RoutedEventArgs e)
        {
            reimpresion = 1;
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }



    }
}
