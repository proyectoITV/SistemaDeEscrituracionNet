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
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para VentanaAuxiliar.xaml
    /// </summary>
    public partial class VentanaAuxiliar : Window
    {
        public int tipoSolicitud;
       public int lintFolio;
       public int lintIdDelagacion;
       public int lintIdPrograma;
       public string lsNumContrato;
       public string lsNumEscritura;
       public int lintNumDependiente;
       public string fechamodificacion;      
       public int lintClaveUsuario;
       public string lstIdCompropietario;
       public string IdConyuge;
       public string lstIdsolicitante;
       public string strEtiquetaAnterior;
     
      // int idcolonia=0;
      
       ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
             
    
       UserControl1 controlDependiente = new UserControl1();
       UserControl2 controlUsuario = new UserControl2();
       
       public VentanaAuxiliar()
       {
           InitializeComponent();
           //strEtiquetaAnterior ="";
       }

       
       public Boolean Existe(string id, string nomtabla)
       {
           SqlCommand cmd = new SqlCommand();
           ClsConfiguracion = new ClassConfiguracion();
           ClsConfiguracion.Cargar_Datos();

           //  se intenta una conexion
           SqlConnection con = new SqlConnection();
           con.ConnectionString = ClsConfiguracion.Cadena_conexion;
           cmd.Connection = con;
           string str;
           str = "SELECT COUNT(IdCopropietario) FROM DATOSCONYUGECOP  WHERE NUMESCRITURA='" + lsNumEscritura + "' AND IdCopropietario=" + lstIdCompropietario;
           cmd.CommandText = str;
           con.Open();

           if (System.Convert.ToDecimal(cmd.ExecuteScalar()) > 0)
           {

               return true;
           }
           else
           {
               return false;
           }
       }


       private void Window_Loaded(object sender, RoutedEventArgs e)
       {

           cboxTipoPersona.SelectedIndex = 0;
           controlUsuario = new UserControl2();
           this.stackPanel1.Children.Clear();
           this.stackPanel1.Children.Add(controlUsuario);
           controlUsuario.lsNumContrato = lsNumContrato;
           controlUsuario.lsNumEscritura = lsNumEscritura;
           controlUsuario.strEtiqueta = lblEtiqueta.Content.ToString();
           controlUsuario.lintIdDelagacion = lintIdDelagacion;
           controlUsuario.lintIdPrograma = lintIdPrograma;
           controlUsuario.lintFolio = lintFolio;
           controlUsuario.lintClaveUsuario = lintClaveUsuario;
           controlUsuario.lintNumDependiente = lintNumDependiente;
           controlUsuario.lstIdCompropietario = lstIdCompropietario;
           controlUsuario.lstIdsolicitante = lstIdsolicitante;
           controlUsuario.strEtiquetaAnterior = strEtiquetaAnterior;


           controlDependiente.strEtiqueta = lblEtiqueta.Content.ToString();
           controlDependiente.lsNumContrato = lsNumContrato;
           controlDependiente.lsNumEscritura = lsNumEscritura;
           controlDependiente.strEtiqueta = lblEtiqueta.Content.ToString();
           controlDependiente.lintIdDelagacion = lintIdDelagacion;
           controlDependiente.lintIdPrograma = lintIdPrograma;
           controlDependiente.lintFolio = lintFolio;
           controlDependiente.lintClaveUsuario = lintClaveUsuario;
           controlDependiente.lintNumDependiente = lintNumDependiente;
           controlDependiente.lstIdsolicitante = lstIdsolicitante;
           controlDependiente.strEtiquetaAnterior = strEtiquetaAnterior;
           if (tipoSolicitud == 6)
           {
               controlUsuario.tipoSolicitud = tipoSolicitud;
               controlUsuario.gboxPersonaMoral.Visibility = Visibility.Visible;
           }
          
           
           else
           {
               controlUsuario.tipoSolicitud = tipoSolicitud;          
               controlUsuario.gboxPersonaMoral.Visibility = Visibility.Hidden;
           }
           if (lblEtiqueta.Content.ToString() == "Modificar dependiente" || lblEtiqueta.Content.ToString() == "Agregar dependiente")
           {
               
               this.stackPanel1.Children.Clear();
               this.stackPanel1.Children.Add(controlDependiente);
               controlDependiente.strEtiquetaAnterior = lblEtiqueta.Content.ToString();
               controlDependiente.tipoSolicitud = tipoSolicitud;
           }
         
          
       }



       private void cboxTipoPersona_SelectionChanged(object sender, SelectionChangedEventArgs e)
       {

           
           
           if (cboxTipoPersona.SelectedValue.ToString() == "CONYUGE")
           {
               controlUsuario.txtNombre.Focus();
               lblEtiqueta.Content = "Agregar conyuge";
               controlUsuario.strEtiqueta = lblEtiqueta.Content.ToString();
               controlUsuario.cboxEdoCivil.SelectedIndex = 1;
               this.stackPanel1.Children.Clear();
               this.stackPanel1.Children.Add(controlUsuario);
               controlUsuario.txt_numeroActa.IsEnabled = false;
               controlUsuario.gboxDomicilio.IsEnabled = false;



           }
           if (cboxTipoPersona.SelectedValue.ToString() == "MENOR DE EDAD")
           {

               lblEtiqueta.Content = "Agregar dependiente";
               controlDependiente.txtNombre.Focus();
               controlDependiente.strEtiquetaAnterior = lblEtiqueta.Content.ToString();
               controlDependiente.strEtiqueta = lblEtiqueta.Content.ToString();
               strEtiquetaAnterior = lblEtiqueta.ToString();;
               // Añadir el CustomControl
               this.stackPanel1.Children.Clear();
               this.stackPanel1.Children.Add(controlDependiente);


           }
           if (cboxTipoPersona.SelectedValue.ToString() == "COPROPIETARIO")
           {
               lblEtiqueta.Content = "Agregar copropietario";
               controlUsuario.strEtiqueta = lblEtiqueta.Content.ToString();
               controlUsuario.cboxEdoCivil.SelectedIndex = 0;
               controlUsuario.cboxEdoCivil.IsEnabled = true;
               controlUsuario.txtNombre.Focus();
               this.stackPanel1.Children.Clear();
               this.stackPanel1.Children.Add(controlUsuario);
               controlUsuario.gboxDomicilio.IsEnabled = true;


           }
           if (cboxTipoPersona.SelectedValue.ToString() == "REPRESENTANTE")
           {
               controlUsuario.strEtiquetaAnterior = strEtiquetaAnterior;
               lblEtiqueta.Content = "Agregar representante";
               controlUsuario.strEtiqueta = lblEtiqueta.Content.ToString();
               controlUsuario.txtNombre.Focus();
               this.stackPanel1.Children.Clear();
               this.stackPanel1.Children.Add(controlUsuario);
               controlUsuario.gboxDomicilio.IsEnabled = true;


           }
           else
           {

           }
      
           }

     
       
      


      
       
    
      
       
      

    }
}
