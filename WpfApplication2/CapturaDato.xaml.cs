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
    /// Lógica de interacción para CapturaDato.xaml
    /// </summary>
    public partial class CapturaDato : Window
    {
        public string letrero;
        public string titulo;
        public string operacion;
        public int tipo_usuario;
     
       
     public CapturaDato()
       {
           letrero = "";
           titulo = "";
           operacion = "";
           InitializeComponent();


       }

    

     private void cmd_Cancela_Click(object sender, RoutedEventArgs e)
     {
         this.Owner.IsEnabled = true;
         this.Close();
     }

     private void cmd_Ingresa_Click(object sender, RoutedEventArgs e)
     {

         this.Owner.IsEnabled = true;         
       
       //  if (txt_dato.Text == "" && this.Owner.ToString() != "WpfApplication2.Impresion")
         if (txt_dato.Text == "" )
         {
             MessageBox.Show("Por favor especifique el motivo de la detencion  del tramite. ", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
             return;
         }
         //if ((txtFechaAutorizacion.Text == "" || txtOficioAutorizacion.Text == "")&& this.Owner.ToString() == "WpfApplication2.Impresion")
         //{
         //    MessageBox.Show("Faltan algunos campos, Favor de verificar!!", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
         //    return;
         //}
         if (cboxNotificar.SelectedIndex == -1 && operacion == "rechazo")
         {
             if (MessageBox.Show("No se ha notificado a ninguna área ¿Es necesario notificar?\nEn caso de ser necesario, porfavor seleccione SI, De lo contrario seleccione la opción NO ", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
             {
                 return;
             }
             else { operacion = "detencion";  }
         }
         switch (operacion)
         {
             case "aut_tec":
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
                 ((wSeguimiento)this.Owner).ObservacionesTecnica = txtObservaciones.Text;
                 ((wSeguimiento)this.Owner).Autotiza_tecnica();
                 break;
             case "aut_fin":
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;

                 ((wSeguimiento)this.Owner).Autorizacion_Finanzas();
                 break;
             case "aut_jur":
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
                 ((wSeguimiento)this.Owner).Autorizacion_Juridica();
                 break;
             case "Liberacion":
                 ((Solicitud)this.Owner).dato_capturado = txt_dato.Text;
                 ((Solicitud)this.Owner).Registrar_Liberacion();
                 break;
             case "Historico":
                 ((Solicitud)this.Owner).dato_capturado = txt_dato.Text;
                 ((Solicitud)this.Owner).Registrar_tramiteHistorico();
                 break;
             case "aut_delegacion_sol":
                 ((Solicitud)this.Owner).dato_capturado = txt_dato.Text;                
                 ((Solicitud)this.Owner).Registrar_Aprobacion();
                 break;
             case "rechazo":
                 if (cboxNotificar.SelectedIndex == -1)
                 {
                     MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
                     return;
                 }
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
                 ((wSeguimiento)this.Owner).notificacion = cboxNotificar.SelectedValue.ToString();             
                 ((wSeguimiento)this.Owner).Registrar_Rechazo();
                 break;
             case "rechazo_impresion":
                 if (cboxNotificar.SelectedIndex == -1)
                 {
                     MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                     return;
                 }
                 ((Impresion)this.Owner).dato_capturado = txt_dato.Text;
                 ((Impresion)this.Owner).notificacion = cboxNotificar.SelectedValue.ToString();
                 ((Impresion)this.Owner).Registrar_Rechazo();
                 break;
             case "rechazo_certificacion":
                 if (cboxNotificar.SelectedIndex == -1)
                 {
                     MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                     return;
                 }
                 ((wEnvios)this.Owner).dato_capturado = txt_dato.Text;
                 ((wEnvios)this.Owner).notificacion = cboxNotificar.SelectedValue.ToString();
                 ((wEnvios)this.Owner).Registrar_Rechazo();
                 break;

             //case "cancelacion":
             //    ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
             //    ((wSeguimiento)this.Owner).Registrar_Cancelacion();
             //    break;
             case "detencion":
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
                 ((wSeguimiento)this.Owner).Registrar_Rechazo();
                 break;
             case "detencion_del_sol":
                 ((Solicitud)this.Owner).dato_capturado = txt_dato.Text;
                 ((Solicitud)this.Owner).Registrar_Rechazo();
                 break;
             case "RecExp":
                 ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;               
                 ((wSeguimiento)this.Owner).Recepcion_Expediente();
                 break;

             //case "fin_jur":
             //    ((wSeguimiento)this.Owner).dato_capturado = txt_dato.Text;
             //    ((wSeguimiento)this.Owner).Registrar_Finca();
             //    break;
             //case "aut_impresion":               
             //    ((Impresion)this.Owner).OficioAutorizacion = txtOficioAutorizacion.Text;
             //    try
             //    {
             //        ((Impresion)this.Owner).FechaAutorizacion = Convert.ToDateTime(txtFechaAutorizacion.Text);
             //    }
             //    catch { MessageBox.Show("Fromato de fecha inocrrecto!!");
             //    return;
             //    }
             //    ((Impresion)this.Owner).RegistroAutorizacion();
             //    this.Close();
             //    break;
         }

         this.Close();

     }

     private void Window_Loaded(object sender, RoutedEventArgs e)
     {

         label1.Content = letrero;
         this.Title = titulo;
         txt_dato.Focus();

         if (tipo_usuario == 58 || tipo_usuario == 74 || tipo_usuario == 0)
         {
             cboxNotificar.Items.Add("DELEGACION");
             cboxNotificar.Items.Add("TECNICA");
             cboxNotificar.Items.Add("FINANZAS");
             cboxNotificar.Items.Add("JURIDICO");
             txtObservaciones.Visibility = Visibility.Hidden;
             lblObservaciones.Visibility = Visibility.Hidden;
             txtObservaciones.Text = "";

         }
         else if (tipo_usuario == 59)
         {
             cboxNotificar.Items.Add("DELEGACION");
             cboxNotificar.Items.Add("TECNICA");
             cboxNotificar.Items.Add("FINANZAS");
             cboxNotificar.Items.Add("JURIDICO");
             if ("Superficie del Lote?" == letrero)
             {
                 txtObservaciones.Visibility = Visibility.Visible;
                 lblObservaciones.Visibility = Visibility.Visible;
             }
             else { 
             txtObservaciones.Visibility = Visibility.Hidden;
             lblObservaciones.Visibility = Visibility.Hidden;
             }
             txtObservaciones.Text = "";
         }
         else if (tipo_usuario == 60)
         {
             cboxNotificar.Items.Add("DELEGACION");
             cboxNotificar.Items.Add("TECNICA");
             cboxNotificar.Items.Add("FINANZAS");
             cboxNotificar.Items.Add("JURIDICO");
             txtObservaciones.Visibility = Visibility.Hidden;
             lblObservaciones.Visibility = Visibility.Hidden;
             txtObservaciones.Text = "";
         }
         else if (tipo_usuario == 61)
         {
             cboxNotificar.Items.Add("DELEGACION");
             cboxNotificar.Items.Add("TECNICA");
             cboxNotificar.Items.Add("FINANZAS");
             cboxNotificar.Items.Add("JURIDICO");
             txtObservaciones.Visibility = Visibility.Hidden;
             lblObservaciones.Visibility = Visibility.Hidden;
             txtObservaciones.Text = "";
         }
       


     }

     private void cboxNotificar_SelectionChanged(object sender, SelectionChangedEventArgs e)
     {

     }

     private void Window_Closed(object sender, EventArgs e)
     {
         this.Owner.IsEnabled = true;
         this.Owner.Activate();
     }

     private void cmdSalir_Click(object sender, RoutedEventArgs e)
     {
         this.Close();
     }

     private void cmd_Ingresa_Click_1(object sender, RoutedEventArgs e)
     {

     }

     

    }
}