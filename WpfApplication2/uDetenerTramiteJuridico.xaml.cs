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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para uDetenerTramiteJuridico.xaml
    /// </summary>

    public partial class uDetenerTramiteJuridico : UserControl
    {

        public ClassSeguimiento ClsSeguimiento;
        ClassConfiguracion ClsConfiguracion;
        public string numescritura = "";
        public string fechainicio = "";
        public string fechafinal = "";
        public int idestatus = 0;
        public string contrato = "";
        public int strClaveUsuario = 0;
        SqlConnection con = new SqlConnection();
        SqlCommand cmd = new SqlCommand();
        string observaciones = "";
        
        public uDetenerTramiteJuridico()
        {
            InitializeComponent();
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
       public void cargarEnvio()
       {
           cboxOpcion.Items.Clear();           
           cboxOpcion.Items.Add("CERTIFICACIÓN");
           cboxOpcion.Items.Add("FIRMAS INTERNAS");
           cboxOpcion.Items.Add("FIRMAS DIRECTOR JURIDICO");
           cboxOpcion.Items.Add("FIRMAS DIRECTOR GENERAL");
           cboxOpcion.Items.Add("SELLO Y FIRMA");
           cboxOpcion.Items.Add("REGISTRO PUBLICO");
       }

        private void cmdAceptar_Click(object sender, RoutedEventArgs e)
       {
           string str = "";
           ClsConfiguracion = new ClassConfiguracion();
           ClsConfiguracion.Cargar_Datos();
           con = new SqlConnection();
           cmd = new SqlCommand();
           con.ConnectionString = ClsConfiguracion.Cadena_conexion;
           cmd.Connection = con;
          
            if (rbDetener.IsChecked == true)
            {
               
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
               

                string notificacion = cboxOpcion.SelectedValue.ToString();

                if (notificacion == "DELEGACION")
                {
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2 , aprobdel=3 ";
                }
                else if (notificacion == "TECNICA")
                {
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv=0, aprobjur = 2 , aprobtec=3  ";
                }
                else if (notificacion == "FINANZAS")
                {
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2  , aprobfin=3";
                }
                else if (notificacion == "JURIDICO")
                {
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3  ";
                }
                else if (notificacion == "JURIDICO-PLANTILLA")
                {
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 5  ";
                }

                if (chkReimpresion.IsChecked == false)
                {
                    if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reimpresion?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {

                        str = str + " , EscImp=0  , IdEmpModifica= '" + strClaveUsuario + "' where  cancelado=0 and NumEscritura= '" + numescritura + "' ";
                        observaciones = "SE ACTIVO LA REIMPRESION DE LA ESCRITURA";
                    }
                    else
                    {
                        str = str + ", IdEmpModifica= '" + strClaveUsuario + "'  where cancelado=0 and  NumEscritura= '" + numescritura + "' ";
                    }

                }
                
                cmd.CommandText = str;
                con.Open();
                if (cmd.ExecuteNonQuery() == 1)
                {
                     

                    con.Close();
                    ClsSeguimiento = new ClassSeguimiento();
                    ClsSeguimiento.idelemento = numescritura;
                    ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;
                    ClsSeguimiento.idoperador = strClaveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
                    ClsSeguimiento.estatus = "A";
                    ClsSeguimiento.observaciones = txtObservaciones.Text+"; "+observaciones;
                    ClsSeguimiento.Guarda_Seguimiento();
                    ClsSeguimiento.InsertarRegistro(numescritura);
                    try
                    {
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();
                        con = new SqlConnection();
                        cmd = new SqlCommand();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        // Registrar las escrituras como empaquetada paqenv = 1
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','" + contrato + "','" + ClsSeguimiento.idaccion + " "  + "','NumEsc:" + numescritura + "')";

                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                }
                else
                {
                    MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + numescritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


            }
            
           




            else if (rbVolverEnviar.IsChecked == false || rbDetener.IsChecked == false)
            {
                MessageBox.Show("Especifique la actividad a seguir de la escritura!!", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Window.GetWindow(this).Close();
            MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            wSeguimiento datos = new wSeguimiento();
            datos.dtpFechaInicio.Text=fechainicio;
            datos.dtpFechaTermino.Text = fechafinal;
            datos.cboxEstatus.SelectedIndex = 10;
            datos.cmdMostrar_Click(sender, e);    
            

        }

        private void rbDetener_Checked(object sender, RoutedEventArgs e)
        {
            rbVolverEnviar.IsChecked = false;
            lblNotificar.Content = "Notificar";           
            chkReimpresion.IsEnabled = true;
            cargarNotificar();
          

        }

        private void rbVolverEnviar_Checked(object sender, RoutedEventArgs e)
        {
            rbDetener.IsChecked = false;
            lblNotificar.Content = "Enviar";
            chkReimpresion.IsEnabled = true;
            cargarEnvio();
        }
    }
}


   