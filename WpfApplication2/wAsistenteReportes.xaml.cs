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

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
using System.Threading;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wAsistenteReportes.xaml
    /// </summary>
//    public partial class wAsistenteReportes : Window
//    {
//        UMensaje2 uc_image = new UMensaje2();
//        //string strReporte = "";
//        int intIdmunicipio=0;
//        int intIdDelegacion = 0;
//        int intIdColonia = 0;
//        int intOperacion=0;
//        int intTipoReporte=0;
//        string cadena_conexion = "";
//        string strEnvio = "";
//        public int tipoUsuario;
//        public int tipoUsuarioReporte=0;
//        public int claveUsuario = 0;
//        string strOperacion = "";
//        int intLiberaciones = 0;
//        string strEnvioSol = "";
//        Boolean mostrar = false;
//        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//        public wAsistenteReportes()
//        {
            
//            InitializeComponent();
//        }

//        private void Window_Loaded(object sender, RoutedEventArgs e)
//        {
           
//            gBienvenida.Visibility = Visibility.Visible;
//            cmdAnterior.IsEnabled = false;
//            rectangle1.Visibility = Visibility.Hidden;
//            rectangle2.Visibility = Visibility.Hidden;
            
           
//            ClsConfiguracion.Cargar_Datos();
//            cadena_conexion = ClsConfiguracion.Cadena_conexion;
//            dtpFechaInicio.IsEnabled = false;
//            dtpFechaTermino.IsEnabled = false;
//            dtpFechaInicioArea.Text = "14/05/2012";



//            try
//            {
//                 ClsConfiguracion = new ClassConfiguracion();
//                ClsConfiguracion.Cargar_Datos();
//                SqlConnection con = new SqlConnection();
//                SqlCommand cmd = new SqlCommand();
//                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                cmd.Connection = con;
//                con.Open();
//                // Registrar las escrituras como empaquetada paqenv = 1
//                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','','Accesó a la ventana de asisitente de reportes', NULL)";
//                cmd.CommandText = str;
//                cmd.ExecuteNonQuery();
//                con.Close();
//            }
//            catch { }
//            ValidarPermisos();
//        }


//        void ValidarPermisos()
//        {

//            int clave_permiso;
//            SqlConnection con = new SqlConnection();
//            SqlCommand cmd = new SqlCommand();
//            SqlDataReader lectura;
//            string str;            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + "and IdEstatus=0 order by idactividad asc";
//            cmd.CommandText = str;
//            ClsConfiguracion.Cargar_Datos();
//            con.ConnectionString = ClsConfiguracion.Cadena_conexion; 
//            // cadenaConexion = ((Menu)this.Owner).ClsConfiguracion.Cadena_conexion;
//            cmd.Connection = con;
//            con.Open();
//            lectura = cmd.ExecuteReader();
//            bool continuar;
//            continuar = lectura.HasRows;
//            while (continuar)
//            {
//                if (lectura.Read())
//                {
//                    clave_permiso = lectura.GetInt16(0);
//                    switch (clave_permiso)
//                    {

                        
//                        case 145:
//                            rbRecExp.Visibility = Visibility.Visible;
//                            rbRecExp2.Visibility = Visibility.Visible;
//                            mostrar = true;
//                            continuar = false;
//                            break;
//                        default:
                            
//                            rbRecExp.Visibility = Visibility.Hidden;
//                            rbRecExp2.Visibility = Visibility.Hidden;
//                            mostrar = false;
//                            break;


//                    }
//                }

//                else
//                {
//                    continuar = false;
//                    break;
//                }
//            }
            

//        }

//        void LimpiarCampos()
//        {
//            lblBarra.Content = "";
//            txtNumContrato.Text="";
//            txtOficio.Text="";
//            rbCronologiaTiempo.IsChecked=false;
//            rbCronologiaSimple.IsChecked=false;
//            rbDetallado.IsChecked=false;
//            rbGeneral.IsChecked=false;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbSolicitudesAprobadas.IsChecked = false;
//            rbSolicitudesAprobadasSinFinalizar.IsChecked = false;
//            rbSolicitudesCapturadas.IsChecked = false;
//            rbSolicitudesCapturadas2.IsChecked = false;
//            rbCronologiaDel.IsChecked = false;
//            rbActividadesUsuario.IsChecked = false;
//            rbActividadesDel.IsChecked = false;
//            rbRecExp.IsChecked = false;
//            rbRecExp2.IsChecked = false;
//            chkEntregadas.IsChecked = false;
//            chkReporte.IsChecked = false;
//            chkEntregadas.Visibility = Visibility.Hidden;
//            chkReporte.Visibility = Visibility.Hidden;
//            chktodoslosenvios.IsChecked = false;
//            rbGeneralxMes.IsChecked = false;            
//            txtAño.Text = "";
//            txtAño.Visibility = Visibility.Hidden;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            rbResumenEscriturasAprobadasJur.IsChecked = false;
//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//        }


//        //BOTONES
//        private void cmdSiguiente_Click(object sender, RoutedEventArgs e)
//        {
            
//            if (lblVista.Content.ToString() == "Bienvenida")
//            {
//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
              
//                gTipoReporte.Visibility = Visibility.Hidden;
                
//                gGenerar.Visibility = Visibility.Hidden;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;

//                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
//                {   
                                   
//                    gSeleccionReporteDel.Visibility = Visibility.Visible;
//                    gSeleccionReporte.Visibility = Visibility.Hidden;
//                    if (tipoUsuario == 59 || tipoUsuario == 60)
//                    {
//                        gboxListadosDelegacion.Visibility = Visibility.Hidden;
                        
//                        //valida si tiene el permiso para mostrar el listado de solicitudes recibidas(expedientes)
//                        if (mostrar == false)
//                        {
//                            gboxListadosFinanzasTecnica.Visibility = Visibility.Hidden;
//                        }
//                        else { gboxListadosFinanzasTecnica.Visibility = Visibility.Visible; }                        
                        
//                    }
//                    else
//                    {
//                        gboxListadosDelegacion.Visibility = Visibility.Visible;
//                        gboxListadosFinanzasTecnica.Visibility = Visibility.Hidden;
//                    }
//                }
//                else
//                {
//                    gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                    gSeleccionReporte.Visibility = Visibility.Visible;
//                }
                
//                rbCronologia.IsChecked = false;
//                rbTramiteJuridico.IsChecked = false;
//                rbImpresas.IsChecked = false;
//                rbEnviadas.IsChecked = false;
//                rbRecibidas.IsChecked = false;
//                rbConFinca.IsChecked = false;
//                rbGeneralxMes.IsChecked = false;
//                rbActualmenteEn.IsChecked = false;
//                rbActividades.IsChecked = false;
//                rbGeneralporMesR.IsChecked = false;
//                rbDetalladoR.IsChecked = false;
//                rbGeneralR.IsChecked = false;
//                rbResumenEscriturasAprobadasJur.IsChecked = false;


//                lblVista.Content = "1.- Seleccion de Reporte";
//                lblSeleccionReporte.FontWeight = FontWeights.Bold;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                cmdAnterior.IsEnabled = true;
              

//            }
//            else if (lblVista.Content.ToString() == "1.- Seleccion de Reporte")
//            {
//                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
//                {

//                    if (tipoUsuario == 58)
//                    {
//                        if (rbCronologiaDel.IsChecked == false && rbActividadesDel.IsChecked == false && rbSolicitudesCapturadas.IsChecked == false && rbSolicitudesAprobadas.IsChecked == false && rbSolicitudesAprobadasSinFinalizar.IsChecked == false && rbCronologia.IsChecked == false && rbActividadesDel.IsChecked == false && rbSolicitudesCanceladas.IsChecked == false && rbEscritruasEntregadasDel.IsChecked == false && rbSolicitudesEnDel.IsChecked==false)
//                        {
//                            MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//                            return;
//                        }
//                    }
//                    else 
//                    {
//                        if (rbCronologiaDel.IsChecked == false && rbActividadesDel.IsChecked == false && rbRecExp2.IsChecked == false)
//                        {
//                            MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//                            return;
//                        }
//                    }
//                }
//                else
//                {
//                    if (rbCronologia.IsChecked == false  && rbActividades.IsChecked == false && rbTramiteJuridico.IsChecked == false 
//                        && rbImpresas.IsChecked == false && rbEnviadas.IsChecked == false && rbRecibidas.IsChecked == false 
//                        && rbConFinca.IsChecked == false && rbActualmenteEn.IsChecked == false && rbActividades.IsChecked == false
//                        && rbPorArea.IsChecked == false && rbDevueltosDelegacion.IsChecked == false && rbRecExp.IsChecked == false && rbVencidas.IsChecked == false && rbSolicitudesAprobadasSinFin.IsChecked == false && rbSolicitudesCapturadas2.IsChecked == false && rbResumenEscriturasAprobadasJur.IsChecked==false)
//                    {
//                        MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//                        return;
//                    }
//                }
              

//                    //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Visible;              
//                gGenerar.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
              
         
                           

//                lblVista.Content = "2.-Tipo Reporte";

//                rbGeneralporMesR.IsChecked = false;
//                rbDetalladoR.IsChecked = false;
//                rbGeneralR.IsChecked = false;

//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Bold;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                cmdAnterior.IsEnabled = true;

//                if (rbActividades.IsChecked == true||rbActividadesDel.IsChecked==true)
//                {
//                    rbActividadesUsuario.Visibility = Visibility.Visible;
//                    rbActividadesUsuario.IsChecked = true;
//                }
//                else
//                {
//                    rbGeneralxMes.IsChecked = false;
//                    rbCronologiaSimple.IsChecked = false;
//                    rbCronologiaTiempo.IsChecked = false;
                    
//                    rbActividadesUsuario.IsChecked = false;
//                    rbActividadesUsuario.Visibility = Visibility.Hidden;
                  

                   
//                    rbGeneral.IsChecked = false;
//                    rbDetallado.IsChecked = false;
//                    if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbVencidas.IsChecked == true  || rbSolicitudesAprobadasSinFin.IsChecked==true)
//                    {
//                        rbDetallado.IsChecked = true;
//                        rbGeneral.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                    }
//                    else  if (rbEnviadas.IsChecked == true)
//                    {
//                        intTipoReporte = 5;
//                        rbDetallado.IsChecked = false;
//                    }
//                    else if (rbRecibidas.IsChecked == true)
//                    {
//                        intTipoReporte = 6;
//                        rbDetallado.IsChecked = false;
//                    }
//                    else if (rbSolicitudesEnDel.IsChecked == true)
//                    {
//                        rbDetallado.IsChecked = false;
//                        rbGeneral.Visibility = Visibility.Hidden;
//                    }
//                    else if (rbResumenEscriturasAprobadasJur.IsChecked==true){
//                        //rbGeneral.IsChecked = true;
//                        rbGeneral.Visibility = Visibility.Visible;
//                        rbGeneralxMes.Visibility = Visibility.Visible;
//                        rbDetallado.Visibility = Visibility.Hidden;
//                    }
//                    else if (rbConFinca.IsChecked == true)
//                    {
//                        rbGeneralxMes.Visibility = Visibility.Visible;
//                    }
//                    else if (rbRecExp.IsChecked == true)
//                    {
                     
//                        rbGeneralxMes.Visibility = Visibility.Visible;
//                    }
//                    else
//                    {
//                        intTipoReporte = 0;
//                        rbDetallado.IsChecked = false;
//                    }
//                }
              
               
               
//            }

//            else if (lblVista.Content.ToString() == "2.-Tipo Reporte") 
//            {

//                if (rbCronologiaTiempo.IsChecked == false && rbCronologiaSimple.IsChecked == false && rbGeneral.IsChecked == false && rbDetallado.IsChecked == false && rbActividadesUsuario.IsChecked == false && rbGeneralxMes.IsChecked == false && rbGeneralporMesR.IsChecked == false && rbDetalladoR.IsChecked == false && rbGeneralR.IsChecked == false)
//                {
//                    MessageBox.Show("Por favor seleccione el tipo de reporte que desea1", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
//                    return;
//                }

//                lblVista.Content = "3.- Filtros de Información";
//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Bold;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                cmdAnterior.IsEnabled = true;
                
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;
//                gGenerar.Visibility = Visibility.Hidden;
                
//                cmdAnterior.IsEnabled = true;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;

//                rbFechaA.IsChecked = false;
//                chkMunicipioA.IsChecked = false;
//                chkColoniaA.IsChecked = false;
//                dtFechaTerminoA.IsEnabled = false;
//                dtFechaInicioA.IsEnabled = false;               

//                if (rbCronologia.IsChecked == true|| rbCronologiaDel.IsChecked==true)
//                {
//                    txtNumContrato.Text = "";
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Visible;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    txtAño.Visibility = Visibility.Hidden;
//                    rbGeneralxMes.Visibility = Visibility.Hidden;
//                    lblAño.Visibility = Visibility.Hidden;
//                }
//               else if (rbActividades.IsChecked == true||rbActividadesDel.IsChecked==true)
//                {
//                    txtUsuario.Text = "";
//                    txtNumContrato.Text = "";
//                    dtpFechaInicio.Text = "14/05/2012";
//                    dtpFechaTermino.Text = DateTime.Now.ToString();
                   
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;                   
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Visible;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    txtAño.Visibility = Visibility.Hidden;
//                    rbGeneralxMes.Visibility = Visibility.Hidden;
//                    lblAño.Visibility = Visibility.Hidden;

                  
//                }
//                else if (rbSolicitudesEnDel.IsChecked == true )
//                {


//                    cboxArea.SelectedIndex = -1;
//                    lblEstatus.Visibility = Visibility.Hidden;
//                    cboxAreaSol.Visibility = Visibility.Hidden;
//                    cboxEstatus.SelectedIndex = -1;
//                    cboxEstatus.Visibility=Visibility.Hidden;
//                    cboxAreaSol.Visibility = Visibility.Visible;
//                    chkDelegacionPorArea.IsChecked = false;
//                    chkMunicipioArea.IsChecked = false;
//                    chkColoniaArea.IsChecked = false;

//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                    txtAño.Visibility = Visibility.Hidden;
//                    rbGeneralxMes.Visibility = Visibility.Hidden;
//                    lblAño.Visibility = Visibility.Hidden;

//                }
//                else if (rbTramiteJuridico.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;

//                    if (rbGeneral.IsChecked == true || rbGeneralR.IsChecked == true)
//                    {
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        chkEntregadas.Visibility = Visibility.Hidden;
//                        chkReporte.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        dtpFechaInicioG.Visibility = Visibility.Visible;
//                        dtpFechaTerminoG.Visibility = Visibility.Visible;
//                        label14.Visibility = Visibility.Visible;
//                        label15.Visibility = Visibility.Visible;
                        
//                    } else if (rbGeneralxMes.IsChecked == true || rbGeneralporMesR.IsChecked == true)
//                    {
//                        txtAño.Text = "";
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;


//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        dtpFechaInicioG.Visibility = Visibility.Hidden;
//                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
//                        chkEntregadas.Visibility = Visibility.Hidden;
//                        chkReporte.Visibility = Visibility.Hidden;
//                        textBlock7.Visibility = Visibility.Hidden;
//                        label14.Visibility = Visibility.Hidden;
//                        label15.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Visible;
//                        rbGeneralxMes.Visibility = Visibility.Visible;
//                        lblAño.Visibility = Visibility.Visible;
//                    }
//                    else 
//                    {
//                        dtpFechaInicioG.Visibility = Visibility.Visible;
//                        dtpFechaTerminoG.Visibility = Visibility.Visible;
//                        label14.Visibility = Visibility.Visible;
//                        label15.Visibility = Visibility.Visible;
//                        chkMunicipioG.Visibility = Visibility.Visible;
//                        cboxMunicipioG.Visibility = Visibility.Visible;
//                        chkColoniaG.Visibility = Visibility.Visible;
//                        cboxColoniaG.Visibility = Visibility.Visible;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }
//                }
//                else if (rbImpresas.IsChecked==true)
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;

//                    chkMunicipio.IsChecked = false;


//                    if (rbGeneral.IsChecked == true)
//                    {
//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        chkEntregadas.Visibility = Visibility.Hidden;
//                        chkReporte.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                        dtpFechaInicioG.Visibility = Visibility.Visible;
//                        dtpFechaTerminoG.Visibility = Visibility.Visible;
//                        label14.Visibility = Visibility.Visible;
//                        label15.Visibility = Visibility.Visible;
//                    }
//                    else
//                    {
//                        chkMunicipioG.Visibility = Visibility.Visible;
//                        cboxMunicipioG.Visibility = Visibility.Visible;
//                        chkColoniaG.Visibility = Visibility.Visible;
//                        cboxColoniaG.Visibility = Visibility.Visible;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }



//                }
//                else if (rbConFinca.IsChecked == true )
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    chkEntregadas.IsChecked = false;
//                    chkEntregadas.Visibility = Visibility.Visible;
//                    chkReporte.IsChecked = false;
//                    chkReporte.Visibility = Visibility.Visible;
          
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                        chkReporte.Visibility = Visibility.Hidden;
                     
//                    }
//                    if (rbGeneralxMes.IsChecked==true)
//                    {
//                        txtAño.Text = "";
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;


//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        dtpFechaInicioG.Visibility = Visibility.Hidden;
//                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
//                        chkEntregadas.Visibility = Visibility.Hidden;                      
//                        chkReporte.Visibility = Visibility.Hidden;
//                        textBlock7.Visibility = Visibility.Hidden;
//                        label14.Visibility = Visibility.Hidden;
//                        label15.Visibility = Visibility.Hidden;
//                    }
//                    else
//                    {
//                        chkMunicipioG.IsChecked = false;
//                        chkColonia.IsChecked = false;
//                        chkMunicipioG.Visibility = Visibility.Visible;
//                        cboxMunicipioG.Visibility = Visibility.Visible;
//                        chkColoniaG.Visibility = Visibility.Visible;
//                        cboxColoniaG.Visibility = Visibility.Visible;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }

//                }
//                else if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true )
//                {
//                    rbFecha.IsChecked = false;
//                    chkMunicipio.IsChecked = false;
//                    chkColonia.IsChecked = false;
//                    rbFechaA.IsChecked = false;
//                    chkMunicipioA.IsChecked = false;
//                    chkColoniaA.IsChecked = false;
//                    dtFechaTerminoA.IsEnabled = false;
//                    dtFechaInicioA.IsEnabled = false;

//                    dtpFechaInicio.Text = "14/05/2012";
//                    dtpFechaTermino.Text = DateTime.Now.ToString();
//                    rbOficio.IsChecked = false;
//                    rbFecha.IsChecked = false;
//                    chkMunicipio.IsChecked = false;
//                    chkColonia.IsChecked = false;
//                    txtOficio.Text = "";
//                    cargarEnvio();

//                    if (rbEnviadas.IsChecked == true)
//                    { cboxEnvio.Items.Add("RESGUARDO"); }

                   
                    
//                    if (rbGeneral.IsChecked == true)                        
//                    {
//                        if (rbEnviadas.IsChecked == true)
//                        { cboxEnviosGral.Items.Add("RESGUARDO"); }
//                        gFiltros.Visibility = Visibility.Hidden;
//                        gFiltrosCronologia.Visibility = Visibility.Hidden;
//                        gFiltrosEnviadas.Visibility = Visibility.Visible;
//                        gFiltroUsuario.Visibility = Visibility.Hidden;
//                        cboxEnviosGral.SelectedIndex = 0;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }
//                    else
//                    {
//                        gFiltros.Visibility = Visibility.Visible;
//                        gFiltrosCronologia.Visibility = Visibility.Hidden;
//                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                        gFiltroUsuario.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
                       
//                    }
//                }
//                else if (rbActualmenteEn.IsChecked==true)
//                {
                   
//                    rbFecha.IsChecked = false;
//                    chkMunicipio.IsChecked = false;
//                    chkColonia.IsChecked = false;
//                    rbFechaA.IsChecked = false;
//                    chkMunicipioA.IsChecked = false;
//                    chkColoniaA.IsChecked = false;
//                    dtFechaTerminoA.IsEnabled = false;
//                    dtFechaInicioA.IsEnabled = false;
                  
//                    cargarEnvio();
//                    cboxEnvioA.Items.Add("RESGUARDO-DELEGACION");
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Visible;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;


//                    if (rbGeneral.IsChecked == true)
//                    {
//                        chkMunicipioA.Visibility = Visibility.Hidden;
//                        cboxMunicipioA.Visibility = Visibility.Hidden;
//                        chkColoniaA.Visibility = Visibility.Hidden;
//                        cboxColoniaA.Visibility = Visibility.Hidden;
//                        chkNotarioA.Visibility = Visibility.Hidden;
//                        cboxNotarioA.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
                        
//                    }
//                    else
//                    {
//                        chkMunicipioA.Visibility = Visibility.Visible;
//                        cboxMunicipioA.Visibility = Visibility.Visible;
//                        chkColoniaA.Visibility = Visibility.Visible;
//                        cboxColoniaA.Visibility = Visibility.Visible;
//                        chkNotarioA.Visibility = Visibility.Hidden;
//                        cboxNotarioA.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;

//                    }
//                }
//                else if (rbPorArea.IsChecked==true)
//                {
//                    cboxArea.SelectedIndex = -1;
//                    cboxEstatus.SelectedIndex = -1;
//                    chkDelegacionPorArea.IsChecked = false;
//                    chkMunicipioArea.IsChecked = false;
//                    chkColoniaArea.IsChecked = false;

//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                    txtAño.Visibility = Visibility.Hidden;
//                    rbGeneralxMes.Visibility = Visibility.Hidden;
//                    lblAño.Visibility = Visibility.Hidden;


//                }else if(rbResumenEscriturasAprobadasJur.IsChecked==true)
                
//                {
                   

//                    //gFiltros.Visibility = Visibility.Hidden;
//                    //gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    //gFiltrosGeneral.Visibility = Visibility.Visible;
//                    //gFiltroUsuario.Visibility = Visibility.Hidden;
//                    //gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    //gFiltrosEn.Visibility = Visibility.Hidden;
//                    //gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    //chkMunicipioG.Visibility = Visibility.Hidden;
//                    //chkColoniaG.Visibility = Visibility.Hidden;
//                    //cboxMunicipioG.Visibility = Visibility.Hidden;
//                    //cboxColoniaG.Visibility = Visibility.Hidden;
//                    //txtAño.Visibility = Visibility.Hidden;
//                    //lblAño.Visibility = Visibility.Hidden;


//                    if (rbGeneral.IsChecked == true)
//                    {
//                        gFiltros.Visibility = Visibility.Hidden;
//                        gFiltrosCronologia.Visibility = Visibility.Hidden;
//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        gFiltroUsuario.Visibility = Visibility.Hidden;
//                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                        gFiltrosEn.Visibility = Visibility.Hidden;
//                        gFiltrosPorArea.Visibility = Visibility.Hidden;
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                        label14.Visibility = Visibility.Visible;
//                        label15.Visibility = Visibility.Visible;
//                        dtpFechaInicioG.Visibility = Visibility.Visible;
//                        dtpFechaTerminoG.Visibility = Visibility.Visible;

//                    }
//                    else if (rbGeneralxMes.IsChecked == true)
//                    {
//                        txtAño.Text = "";
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;


//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        dtpFechaInicioG.Visibility = Visibility.Hidden;
//                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
//                        chkEntregadas.Visibility = Visibility.Hidden;
//                        chkReporte.Visibility = Visibility.Hidden;
//                        textBlock7.Visibility = Visibility.Hidden;
//                        label14.Visibility = Visibility.Hidden;
//                        label15.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Visible;
//                        rbGeneralxMes.Visibility = Visibility.Visible;
//                        lblAño.Visibility = Visibility.Visible;
//                    }
//                    else
//                    {
//                        gFiltros.Visibility = Visibility.Hidden;
//                        gFiltrosCronologia.Visibility = Visibility.Hidden;
//                        gFiltrosGeneral.Visibility = Visibility.Visible;
//                        gFiltroUsuario.Visibility = Visibility.Hidden;
//                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                        gFiltrosEn.Visibility = Visibility.Hidden;
//                        gFiltrosPorArea.Visibility = Visibility.Hidden;
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }


                
//                }
//                else if (rbSolicitudesCapturadas2.IsChecked == true|| rbSolicitudesCapturadas.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true || rbVencidas.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
//                {

//                   // intIdDelegacion=ClsConfiguracion.iddelegacion;
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    cboxArea.SelectedIndex = -1;
//                    cboxEstatus.SelectedIndex = -1;
//                    chkDelegacionPorArea.IsChecked = false;
//                    chkMunicipioArea.IsChecked = false;
//                    chkColoniaArea.IsChecked = false;
//                    cboxArea.Visibility = Visibility.Hidden;
//                    cboxEstatus.Visibility = Visibility.Hidden;
//                    lblEstatus.Visibility = Visibility.Hidden;
//                    lblArea.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                }
//                else if (rbSolicitudesAprobadas.IsChecked == true)
//                {
//                   // intIdDelegacion = ClsConfiguracion.iddelegacion;
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    cboxArea.SelectedIndex = -1;
//                    cboxEstatus.SelectedIndex = -1;
//                    chkDelegacionPorArea.IsChecked = false;
//                    chkMunicipioArea.IsChecked = false;
//                    chkColoniaArea.IsChecked = false;
//                    cboxArea.Visibility = Visibility.Hidden;
//                    cboxEstatus.Visibility = Visibility.Hidden;
//                    lblEstatus.Visibility = Visibility.Hidden;
//                    lblArea.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                }
//                else if (rbSolicitudesAprobadasSinFinalizar.IsChecked == true)
//                {
//                    // intIdDelegacion = ClsConfiguracion.iddelegacion;
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    cboxArea.SelectedIndex = -1;
//                    cboxEstatus.SelectedIndex = -1;
//                    chkDelegacionPorArea.IsChecked = false;
//                    chkMunicipioArea.IsChecked = false;
//                    chkColoniaArea.IsChecked = false;
//                    cboxArea.Visibility = Visibility.Hidden;
//                    cboxEstatus.Visibility = Visibility.Hidden;
//                    lblEstatus.Visibility = Visibility.Hidden;
//                    lblArea.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                }
//                else if (rbDevueltosDelegacion.IsChecked == true || rbDevueltosDelegacion.IsChecked == true)
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    chkMunicipio.IsChecked = false;
//                    chkMunicipioG.Visibility = Visibility.Visible;
//                    cboxMunicipioG.Visibility = Visibility.Visible;
//                    chkColoniaG.Visibility = Visibility.Visible;
//                    cboxColoniaG.Visibility = Visibility.Visible;
//                    chkReporte.Visibility = Visibility.Hidden;
//                    lblAño.Visibility = Visibility.Hidden;
//                    txtAño.Visibility = Visibility.Hidden;




//                }
//                else if (rbEscritruasEntregadasDel.IsChecked==true)
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    chkEntregadas.IsChecked = false;
//                    chkEntregadas.Visibility = Visibility.Visible;
//                    chkReporte.IsChecked = false;
//                    chkReporte.Visibility = Visibility.Hidden;

//                    if (rbGeneral.IsChecked == true)
//                    {
//                        chkMunicipioG.Visibility = Visibility.Hidden;
//                        cboxMunicipioG.Visibility = Visibility.Hidden;
//                        chkColoniaG.Visibility = Visibility.Hidden;
//                        cboxColoniaG.Visibility = Visibility.Hidden;
//                        txtAño.Visibility = Visibility.Hidden;
//                        rbGeneralxMes.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }
//                    else
//                    {
//                        chkEntregadas.Visibility = Visibility.Hidden;
//                        chkEntregadas.IsChecked = true; ;
//                        chkMunicipioG.IsChecked = false;
//                        chkColonia.IsChecked = false;
//                        chkMunicipioG.Visibility = Visibility.Visible;
//                        cboxMunicipioG.Visibility = Visibility.Visible;
//                        chkColoniaG.Visibility = Visibility.Visible;
//                        cboxColoniaG.Visibility = Visibility.Visible;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }
//                }
                
               
//            }

//            else if (lblVista.Content.ToString() == "3.- Filtros de Información")
//            {

                
                
//                if (rbCronologia.IsChecked == true )
//                {
//                    if (txtNumContrato.Text == "")
//                    {
//                        MessageBox.Show("Especifique por favor el numero de contrato. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                        return;                       
//                    }
//                    else
//                    {
//                        lblBarra.Content = lblBarra.Content + " > " + txtNumContrato.Text;
//                    }
                    
//                }
//                else if (rbPorArea.IsChecked==true)
//                {
//                    if (cboxArea.SelectedIndex == -1)
//                    {
//                        MessageBox.Show("Especifique por favor el área de la cual desea generar el reporte. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                        return;
//                    }
//                    if (cboxEstatus.SelectedIndex == -1)
//                    {
//                        MessageBox.Show("Especifique por favor el estatus de las escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                        return;
//                    }
//                }
//                else if (rbActividades.IsChecked == true)
//                {
//                    if (txtUsuario.Text == "")
//                    {
//                        MessageBox.Show("Especifique por favor el usuario del cual desea generar el reporte. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                        return;
//                    }
//                    else
//                    {
//                        lblBarra.Content = lblBarra.Content + " > " + txtUsuario.Text;
//                    }

//                }
//                else if (rbTramiteJuridico.IsChecked == true)
//                {
//                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;
//                }
//                else if (rbImpresas.IsChecked == true)
//                {                  
//                  lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;
//                }
//                else if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true || rbActualmenteEn.IsChecked == true)
//                {

//                    if (rbEnviadas.IsChecked == true)
//                    {
//                        intOperacion = 1;
//                    }
//                    else { intOperacion = 2; }

//                    if (rbGeneral.IsChecked == true)
//                    {
//                        if (rbActualmenteEn.IsChecked == true)
//                        {
//                            if (cboxEnvioA.SelectedIndex <= 0)
//                            {
//                                MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                return;
//                            }
//                        }
//                        else
//                        {
//                            if (cboxEnviosGral.SelectedIndex<=0)
//                            {
//                                MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                return;
//                            }                            
//                        }
//                    }

//                    else
//                    {
//                        if (
//                            rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true)
//                        {

//                            if (rbOficio.IsChecked == false && rbFecha.IsChecked == false)
//                            {
//                                MessageBox.Show("Por favor especifique si la busqueda se realizará por oficio o por fecha.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                return;
//                            }
//                            else
//                            {
//                                if (rbOficio.IsChecked == true && (txtOficio.Text == "" || txtOficio.Text.Length < 2))
//                                {
//                                    MessageBox.Show("Se menciona que la busqueda se hará por oficio, pero no se ha especificado un número de oficio valido.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                    return;
//                                }
//                            }
//                        }
//                        if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true || rbActualmenteEn.IsChecked == true)
//                        {
//                            if (rbActualmenteEn.IsChecked == true)
//                            {
//                                if (cboxEnvioA.SelectedIndex <= 0)
//                                {

//                                    MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                    return;
//                                }
//                            }
//                            else
//                            {
//                                if (cboxEnvio.SelectedIndex <= 0)
//                                {

//                                    MessageBox.Show("Especifique por favor a donde fueron enviadas las escrituras.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                    return;
//                                }


//                                if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && Convert.ToInt16(cboxColonia.SelectedValue) <= 0)
//                                {
//                                    MessageBox.Show("Porfavor, Especifique el la colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                    return;

//                                }
//                                if (chkColonia.IsChecked == true && Convert.ToInt16(cboxColonia.SelectedValue) <= 0)
//                                {
//                                    MessageBox.Show("Porfavor, Especifique el la colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                                    return;

//                                }
//                                if (chkNotario.IsChecked == true
//                                     && chkMunicipio.IsChecked == false && chkColonia.IsChecked == false
//                                     && Convert.ToInt16(cboxNotario.SelectedValue) <= 0)
//                                {
//                                    MessageBox.Show("Porfavor, Especifique el nombre del notario.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

//                                    return;
//                                }
//                                if (rbOficio.IsChecked == true)
//                                {
//                                    lblBarra.Content = lblBarra.Content + " > " + txtOficio.Text;
                                  
//                                }
//                                else
//                                {
//                                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text;
//                                }
                                
//                            }
//                        }
                        
//                    }

//                }
//                else if (rbConFinca.IsChecked == true)
//                {
                    
//                    if(rbGeneralxMes.IsChecked==true)
//                    {


//                     if ( txtAño.Text=="")
//                    {
//                        MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

//                        return;
//                    }

//                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
//                    }else{
//                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;
                
//                    }
//                }

//                else if (rbRecExp.IsChecked==true)
//                {
//                    if (rbGeneralxMes.IsChecked == true || rbGeneralporMesR.IsChecked==true)
//                    {
//                        if (txtAño.Text == "")
//                        {
//                            MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

//                            return;
//                        }
//                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
//                    }
//                    else
//                    {
//                        lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;

//                    }
//                }
//                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
//                {
//                    if (rbGeneralxMes.IsChecked == true )
//                    {
//                        if (txtAño.Text == "")
//                        {
//                            MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

//                            return;
//                        }
//                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
//                    }
//                    else
//                    {
//                        lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;

//                    }
//                }
               
//                if (rbPorArea.IsChecked == true) {
                    
//                    lblBarra.Content = lblBarra.Content.ToString() + ">" +cboxArea.Text+"-"+ cboxEstatus.Text;
//                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioArea.Text + "-" + dtpFechaTerminoArea.Text;
//                }
              

//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;

//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;             
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;
//                gGenerar.Visibility = Visibility.Visible;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
//                gFiltroUsuario.Visibility = Visibility.Hidden;


//                lblVista.Content = "4.- Generar Reporte";
//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Bold;
//                txtBtnSiguiente.Text = "Vista previa";
//                cmdAnterior.IsEnabled = true;

                
//            }
//            else if (lblVista.Content.ToString() == "4.- Generar Reporte")
//            {
               
//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;               
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltroUsuario.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;
//                gGenerar.Visibility = Visibility.Visible;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;


//                lblVista.Content = "4.- Generar Reporte";
//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Bold;
//                txtBtnSiguiente.Text = "Vista previa";
//                cmdAnterior.IsEnabled = true;
//                try
//                {
//                    this.stpMensaje.Children.Add(uc_image);
//                }
//                catch { }
//                if (rbCronologia.IsChecked == true || rbCronologiaDel.IsChecked==true)
//                {
//                    if (rbCronologiaTiempo.IsChecked == true)
//                    {
//                        RepCronologia();  
//                    }
//                    else
//                    {                      
//                      RepHistorial();
//                    }
//                }
//                else if (rbActividadesUsuario.IsChecked == true || rbActividadesUsuario.IsChecked==true)
//                {
//                   new System.Threading.Thread(RepOperacionesUsuario).Start(); 
                   

//                }
//                else if (rbTramiteJuridico.IsChecked == true)
//                {
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        new System.Threading.Thread(ResumenEscriturasEnTramiteJuridico).Start(); 
//                    }
//                    else
//                    { new System.Threading.Thread(EscriturasEnTramiteJuridico).Start(); }
//                }
//                else if (rbImpresas.IsChecked == true)
//                {
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        new System.Threading.Thread(ResumenEscriturasEnTramiteImpresas).Start();
//                    }
//                    else
//                    { new System.Threading.Thread(EscriturasEnTramiteImpresas).Start(); }
//                }
//                else if (rbEnviadas.IsChecked == true)
//                { 
                 
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        strEnvio = cboxEnviosGral.SelectedValue.ToString();
//                        new System.Threading.Thread(ResumenEscriturasEnviosRecibidas).Start();
                    
//                    }
//                    else
//                    {
//                        strEnvio = cboxEnvio.SelectedValue.ToString();
//                        EstablecerFiltro();
                       
//                        new System.Threading.Thread(EscriturasEnvidas).Start();
                      
//                    }
//                }
//                else if (rbRecibidas.IsChecked == true)
//                {
                   
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        strEnvio = cboxEnviosGral.SelectedValue.ToString();
//                        new System.Threading.Thread(ResumenEscriturasEnviosRecibidas).Start();

//                    }
//                    else
//                    {
//                        strEnvio = cboxEnvio.SelectedValue.ToString();
//                        EstablecerFiltro();
//                        if (chkerror.IsChecked == true)
//                        {
//                            new System.Threading.Thread(EscriturasRecibidasConError).Start();
//                        }
//                        else 
//                        {
//                            new System.Threading.Thread(EscriturasEnvidas).Start();
//                        }
                       



//                    }
//                }
//                else if (rbConFinca.IsChecked==true)
//                {
//                    if (rbGeneral.IsChecked == true)
//                    {

//                        new System.Threading.Thread(ResumenEscriturasFinalizadas).Start();
//                    }
//                    else if (rbGeneralxMes.IsChecked == true)
//                    {

//                        new System.Threading.Thread(ResumenPorMes).Start();

//                    }
//                    else
//                    {
//                    new System.Threading.Thread(EscriturasFinalizadas).Start(); }
                 
//                }
//                else if (rbActualmenteEn.IsChecked==true)
//                {
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        strEnvio = cboxEnvioA.SelectedValue.ToString();
                      
//                        new System.Threading.Thread(ResumenEscriturasEn).Start();
//                    }
//                    else
//                    {
//                        strEnvio = cboxEnvioA.SelectedValue.ToString();
//                        EstablecerFiltro();                       
//                       new System.Threading.Thread(EscriturasEn).Start();
//                    }

//                }
//                else if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked==true)
//                {
//                    PorArea();                    
//                }
//                else if (rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesCapturadas2.IsChecked == true)
//                {
//                    new System.Threading.Thread(SolicitudesCapturadas).Start();
//                }
//                else if (rbDevueltosDelegacion.IsChecked == true || rbSolicitudesCanceladas.IsChecked == true)
//                {
//                    new System.Threading.Thread(EscriturasEnTramiteDevueltosADelegacion).Start();
//                }
//                else if (rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
//                {
//                    if (rbGeneral.IsChecked == true)
//                    {

//                        new System.Threading.Thread(ResumenEscriturasRecibidasExp).Start();
//                    }
//                    else if (rbGeneralxMes.IsChecked == true)
//                    {

//                        new System.Threading.Thread(ResumenPorMesRecibidas).Start();
//                    }
//                    if (rbGeneralR.IsChecked == true)
//                    {

//                        new System.Threading.Thread(ResumenEscriturasRecibidasExpPrimeraVez).Start();
//                    }
                    
//                    else if (rbGeneralporMesR.IsChecked == true)
//                    {
//                        new System.Threading.Thread(ResumenPorMesRecibidasPrimeraVez).Start();
//                    }
//                    else if (rbDetalladoR.IsChecked == true)
//                    {
//                        new System.Threading.Thread(SolicitudesRecibidasExpPrimeraVez).Start();
//                    }

//                    else
//                    {
//                        new System.Threading.Thread(SolicitudesRecibidasExp).Start();
//                    }



                   
//                }
//                else if (rbEscritruasEntregadasDel.IsChecked == true)
//                {
                    
//                        new System.Threading.Thread(EscriturasEntregadas).Start();
                    

//                }
//                else if (rbVencidas.IsChecked == true)
//                {
//                    new System.Threading.Thread(SolicitudesVencidas).Start();
//                }
//                else if (rbSolicitudesEnDel.IsChecked==true)
//                {
//                 //SP_ReporteEscriturasEnTramitesAreas();
//                  new System.Threading.Thread(SP_ReporteEscriturasEnTramitesAreas).Start();


//                }
//                else if(rbResumenEscriturasAprobadasJur.IsChecked==true)
//                {
//                    // if (rbGeneral.IsChecked == true)
//                    //{
                      
//                    //    new System.Threading.Thread(ResumenEscriturasAprobadasJur).Start();

//                    //}



//                     if (rbGeneral.IsChecked == true)
//                     {

//                         new System.Threading.Thread(ResumenEscriturasAprobadasJur).Start();
//                     }
//                     else if (rbGeneralxMes.IsChecked == true)
//                     {

//                         new System.Threading.Thread(ResumenEscriturasAprobadasJurPorMes).Start();
//                     }

                    
                    
//                }
             
                
            
//                cmdSiguiente.IsEnabled = true;
//            }
//        }
              
//        private void cmdAnterior_Click(object sender, RoutedEventArgs e)
//        {

//            if (lblVista.Content.ToString() == "1.- Seleccion de Reporte")
//            {
//                rbActividades.IsChecked = false;



//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Visible;
//                gPasos.Visibility = Visibility.Hidden;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;              
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden; 
//                gGenerar.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;
//                lblVista.Content = "Bienvenida";
//                txtBtnSiguiente.Text = "Siguiente";
//                cmdAnterior.IsEnabled = false;
//                rectangle1.Visibility = Visibility.Hidden;
//                rectangle2.Visibility = Visibility.Hidden;
//                LimpiarCampos();
//                lblBarra.Content = "Inicio";
               

//            }

//            else if (lblVista.Content.ToString() == "2.-Tipo Reporte")
//            {
//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
                
//                gTipoReporte.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden; 
//                gGenerar.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;
              
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
//                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
//                {

//                    gSeleccionReporteDel.Visibility = Visibility.Visible;
//                    gSeleccionReporte.Visibility = Visibility.Hidden;
//                    if (tipoUsuario == 59 || tipoUsuario == 60)

//                    { gboxListadosDelegacion.Visibility = Visibility.Hidden; }
//                }
//                else
//                {
//                    gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                    gSeleccionReporte.Visibility = Visibility.Visible;
//                }


//                lblVista.Content = "1.- Seleccion de Reporte";
//                lblSeleccionReporte.FontWeight = FontWeights.Bold;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                txtBtnSiguiente.Text = "Siguiente";
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
//            }

//            else if (lblVista.Content.ToString() == "3.- Filtros de Información")
//            {
//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Visible;
//                gGenerar.Visibility = Visibility.Hidden;
//                gFiltros.Visibility = Visibility.Hidden;
//                gFiltrosGeneral.Visibility = Visibility.Hidden;              
//                gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
//                gFiltrosEn.Visibility = Visibility.Hidden;
//                gFiltrosPorArea.Visibility = Visibility.Hidden;

//                if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked==true)
//                {
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    rbDetallado.Visibility = Visibility.Hidden;
//                    rbActividadesUsuario.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
                   
//                }
//                if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesCapturadas2.IsChecked == true)
//                {
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    rbDetallado.Visibility = Visibility.Visible;
                  
//                }
//                if(rbRecExp.IsChecked==true)
//                {
//                    rbGeneralxMes.Visibility = Visibility.Visible;
//                }
               
//                chktodoslosenvios.IsChecked = false;
//                lblVista.Content = "2.-Tipo Reporte";
//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Bold;
//                lblFiltros.FontWeight = FontWeights.Normal;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                txtBtnSiguiente.Text = "Siguiente";
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
               
//            }
//            else if (lblVista.Content.ToString() == "4.- Generar Reporte")
//            {
//                //GRID OCULTOS
//                gBienvenida.Visibility = Visibility.Hidden;
//                gPasos.Visibility = Visibility.Visible;
//                gSeleccionReporte.Visibility = Visibility.Hidden;
//                gSeleccionReporteDel.Visibility = Visibility.Hidden;
//                gTipoReporte.Visibility = Visibility.Hidden;
               
//                gGenerar.Visibility = Visibility.Hidden;
//                gFiltrosCronologia.Visibility = Visibility.Hidden;
//                gFiltrosEn.Visibility = Visibility.Hidden; 
//                rectangle1.Visibility = Visibility.Visible;
//                rectangle2.Visibility = Visibility.Visible;
//                txtBtnSiguiente.Text = "Siguiente";
               
//                if (rbCronologia.IsChecked == true || rbCronologiaDel.IsChecked==true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Visible;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden; 

//                }
//                else if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked==true)
//                {
                    
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Visible;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden; 

//                }
//                else if (rbTramiteJuridico.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    dtpFechaInicioG.Visibility = Visibility.Visible;
//                    dtpFechaTerminoG.Visibility = Visibility.Visible;
//                    label14.Visibility = Visibility.Visible;
//                    label15.Visibility = Visibility.Visible;
//                    if (rbGeneralporMesR.IsChecked == true)
//                    {
//                        dtpFechaInicioG.Visibility = Visibility.Hidden;
//                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
//                        label14.Visibility = Visibility.Hidden;
//                        label15.Visibility = Visibility.Hidden;
//                    }

                    
                   
//                }
//                else if (rbImpresas.IsChecked==true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden; 
//                }
//                else if (rbEnviadas.IsChecked==true  || rbRecibidas.IsChecked==true )
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden; 
                  
//                    if (rbGeneral.IsChecked == true)
//                    {
//                        gFiltrosEnviadas.Visibility = Visibility.Visible;
//                    }
//                    else
//                    {
                      
//                       gFiltros.Visibility = Visibility.Visible;
                        
//                    }

//                    if (rbRecibidas.IsChecked == true)
//                    {
//                        chktodoslosenvios.Visibility = Visibility.Hidden;
//                    }
                    

//                }
//                else if (rbConFinca.IsChecked==true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
                    

//                }
//                else if (rbActualmenteEn.IsChecked == true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Visible;

//                    if (rbGeneral.IsChecked == true)
//                    {

//                        chkMunicipioA.Visibility = Visibility.Hidden;
//                        cboxMunicipioA.Visibility = Visibility.Hidden;
//                        chkColoniaA.Visibility = Visibility.Hidden;
//                        cboxColoniaA.Visibility = Visibility.Hidden;
//                        chkNotarioA.Visibility = Visibility.Hidden;
//                        cboxNotarioA.Visibility = Visibility.Hidden;
//                    }
//                    else
//                    {
//                        chkMunicipioA.Visibility = Visibility.Visible;
//                        cboxMunicipioA.Visibility = Visibility.Visible;
//                        chkColoniaA.Visibility = Visibility.Visible;
//                        cboxColoniaA.Visibility = Visibility.Visible;
//                        chkNotarioA.Visibility = Visibility.Visible;
//                        cboxNotarioA.Visibility = Visibility.Visible;
//                        txtAño.Visibility = Visibility.Hidden;
//                        lblAño.Visibility = Visibility.Hidden;
//                    }

//                }
//                else if (rbPorArea.IsChecked==true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                    if (rbGeneral.IsChecked == true)
//                    {

                        
//                    }
//                    else
//                    {
                        
//                    }

//                }
//                else if ( rbSolicitudesCapturadas2.IsChecked == true  || rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbVencidas.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
//                {
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    cboxArea.Visibility = Visibility.Hidden;
//                    cboxEstatus.Visibility = Visibility.Hidden;
//                    lblEstatus.Visibility = Visibility.Hidden;
//                    lblArea.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
//                }
//                else if (rbDevueltosDelegacion.IsChecked == true || rbSolicitudesCanceladas.IsChecked==true)
//                {
//                    dtpFechaInicioG.Text = "14/05/2012";
//                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    chkReporte.Visibility = Visibility.Hidden;
//                    chkMunicipio.IsChecked = false;

//                    chkMunicipioG.Visibility = Visibility.Visible;
//                    cboxMunicipioG.Visibility = Visibility.Visible;
//                    chkColoniaG.Visibility = Visibility.Visible;
//                    cboxColoniaG.Visibility = Visibility.Visible;




//                }
//                else if (rbSolicitudesEnDel.IsChecked == true)
//                {
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Visible;
                

//                }


//                else if (rbEscritruasEntregadasDel.IsChecked==true)
//                {
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;


//                }
//                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
//                {


//                    gFiltros.Visibility = Visibility.Hidden;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Visible;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;
//                    chkMunicipioG.Visibility = Visibility.Hidden;
//                    chkColoniaG.Visibility = Visibility.Hidden;
//                    cboxMunicipioG.Visibility = Visibility.Hidden;
//                    cboxColoniaG.Visibility = Visibility.Hidden;
//                    rbGeneralxMes.Visibility = Visibility.Visible;

                    


//                }
//                else
//                {
//                    rbGeneral.Visibility = Visibility.Hidden;
//                    gFiltros.Visibility = Visibility.Visible;
//                    gFiltrosCronologia.Visibility = Visibility.Hidden;
//                    gFiltrosGeneral.Visibility = Visibility.Hidden;
//                    gFiltroUsuario.Visibility = Visibility.Hidden;
//                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
//                    gFiltrosEn.Visibility = Visibility.Hidden;
//                    gFiltrosPorArea.Visibility = Visibility.Hidden;

//                }


//                lblVista.Content = "3.- Filtros de Información";
//                lblSeleccionReporte.FontWeight = FontWeights.Normal;
//                lblTipoReporte.FontWeight = FontWeights.Normal;
//                lblFiltros.FontWeight = FontWeights.Bold;
//                lblGenerar.FontWeight = FontWeights.Normal;
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
             
//            }
//        }

//        private void cmdSalir_Click(object sender, RoutedEventArgs e)
//        {
//            this.Close();
//        }
            
       
        

//         //CHECKBOX
//        private void chkDelegacionPorArea_Checked(object sender, RoutedEventArgs e)
//        {


//            cargarDelegacion();
//            cboxDelegacionArea.IsEnabled = true;
//        }
//        private void chkMunicipioArea_Checked(object sender, RoutedEventArgs e)
//        {
//            if (chkDelegacionPorArea.IsChecked== true && Convert.ToInt16(cboxDelegacionArea.SelectedValue) > 0)
//            {
//                cargarMunicipioDelegacion();
//                cboxMunicipioArea.IsEnabled = true;
//            }
//            else if ((chkDelegacionPorArea.IsChecked == true && Convert.ToInt16(cboxDelegacionArea.SelectedValue) <= 0) || chkDelegacionPorArea.IsChecked == false)
//            {
//                MessageBox.Show("Seleccione por favor la delegacion al cual peretenece la Municipio. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                chkMunicipioArea.IsChecked = false;
//            }

           
//        }

//        private void chkColoniaArea_Checked(object sender, RoutedEventArgs e)
//        {
//            if (chkMunicipioArea.IsChecked == true && Convert.ToInt16(cboxMunicipioArea.SelectedValue) > 0)
//            {
//                cboxColoniaArea.IsEnabled = true;
//                cargarColonia();
//            }
//            else if ((chkMunicipioArea.IsChecked == true && Convert.ToInt16(cboxMunicipioArea.SelectedValue) <= 0) || chkMunicipioArea.IsChecked == false)
//            {
//                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                chkColoniaArea.IsChecked = false;
//            }
//        }

//        private void chkMunicipio_Checked(object sender, RoutedEventArgs e)
//        {
//            cargarMunicipio();
//            cboxMunicipio.IsEnabled = true;
         
//        }
//        private void chkColonia_Checked(object sender, RoutedEventArgs e)
//        {





//            if (chkMunicipio.IsChecked == true && Convert.ToInt16(cboxMunicipio.SelectedValue) > 0)
//            {
//                cboxColonia.IsEnabled = true;
//                cargarColonia();
//            }
//            else if ((chkMunicipio.IsChecked == true && Convert.ToInt16(cboxMunicipio.SelectedValue) <= 0) || chkMunicipio.IsChecked == false)
//            {
//                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                chkColonia.IsChecked = false;
//            }

//        }

//        private void chkNotario_Checked(object sender, RoutedEventArgs e)
//        {
//            cargarNotario();
//            cboxNotario.IsEnabled = true;

//        }


       

//        private void chkMunicipioG_Checked(object sender, RoutedEventArgs e)
//        {
//            cargarMunicipio();
//            cboxMunicipioG.IsEnabled = true;
//        }

//        private void chkColoniaG_Checked(object sender, RoutedEventArgs e)
//        {

//            if (chkMunicipioG.IsChecked == true && Convert.ToInt16(cboxMunicipioG.SelectedValue) > 0)
//            {
//                cboxColoniaG.IsEnabled = true;
//                cargarColonia();
//            }
//            else if ((chkMunicipioG.IsChecked == true && Convert.ToInt16(cboxMunicipioG.SelectedValue) <= 0) || chkMunicipioG.IsChecked == false)
//            {
//                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//            }
//        }

       
//        private void chkMunicipioA_Checked(object sender, RoutedEventArgs e)
//        {
//            cargarMunicipio();
//            cboxMunicipioA.IsEnabled = true;
//        }

//        private void chkColoniaA_Checked(object sender, RoutedEventArgs e)
//        {

//            if (chkMunicipioA.IsChecked == true && Convert.ToInt16(cboxMunicipioA.SelectedValue) > 0)
//            {
//                cboxColoniaA.IsEnabled = true;
//                cargarColonia();
//            }
//            else if ((chkMunicipioA.IsChecked == true && Convert.ToInt16(cboxMunicipioA.SelectedValue) <= 0) || chkMunicipioA.IsChecked == false)
//            {
//                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
//                chkColoniaA.IsChecked = false;
//            }
//        }

//        private void chkNotarioA_Checked(object sender, RoutedEventArgs e)
//        {

//            cargarNotario();
//            cboxNotarioA.IsEnabled = true;
//        }



//        private void chkMunicipio_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxMunicipio.SelectedIndex = -1;
//            cboxMunicipio.IsEnabled = false;
//        }

//        private void chkColonia_Unchecked(object sender, RoutedEventArgs e)
//        {
//            intIdColonia = 0;
//            cboxColonia.SelectedIndex = -1;
//            cboxColonia.IsEnabled = false;
            
//        }

//        private void chkNotario_Unchecked(object sender, RoutedEventArgs e)
//        {
            
//            cboxNotario.SelectedIndex = -1;
//            cboxNotario.IsEnabled = false;
//            intIdColonia = 0;
//        }

//        private void chkColoniaG_Unchecked(object sender, RoutedEventArgs e)
//        {
           
//            cboxColoniaG.SelectedIndex = -1;
//            cboxColoniaG.IsEnabled = false;
//            intIdColonia = 0;
//        }

//        private void chkMunicipioG_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxMunicipioG.SelectedIndex = -1;
//            cboxMunicipioG.IsEnabled = false;
//            intIdmunicipio = 0;
//        }


//        private void chkNotarioA_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxNotarioA.SelectedIndex = -1;
//            cboxNotarioA.IsEnabled = false;
//            intIdColonia = 0;
//        }

//        private void chkColoniaA_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxColoniaA.SelectedIndex =-1;
//            cboxColoniaA.IsEnabled = false;
//            intIdColonia = 0;
//        }

//        private void chkMunicipioA_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxMunicipioA.SelectedIndex = -1;
//            cboxMunicipioA.IsEnabled = false;
//        }



//        private void chkColoniaArea_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxColoniaArea.SelectedIndex = -1;
//            cboxColoniaArea.IsEnabled = false;
//            intIdColonia = 0;
//        }

//        private void chkMunicipioArea_Unchecked(object sender, RoutedEventArgs e)
//        {
//            cboxMunicipioArea.SelectedIndex = -1;
//            cboxMunicipioArea.IsEnabled = false;
//        }

//        private void chkDelegacionPorArea_Unchecked(object sender, RoutedEventArgs e)
//        {
           
//            cboxDelegacionArea.SelectedIndex = -1;
//            cboxDelegacionArea.IsEnabled = false;
//            intIdDelegacion = 0;
//        }



//        //RADIOBUTTON CHECKED
//        private void rbOficio_Checked(object sender, RoutedEventArgs e)
//        {
//            txtOficio.IsEnabled = true;
//            dtpFechaInicio.IsEnabled = false;
//            dtpFechaTermino.IsEnabled = false;
//        }

//        private void rbFecha_Checked(object sender, RoutedEventArgs e)
//        {
//            dtpFechaInicio.Text = "14-05-2012";
//            dtpFechaInicio.IsEnabled = true;
//            dtpFechaTermino.IsEnabled = true;
//            txtOficio.IsEnabled = false;

//            if (rbRecibidas.IsChecked == true && rbFecha.IsChecked == true)
//            {
//                chkerror.Visibility = Visibility.Visible;
//            }
//        }

//        private void rbCronologia_Checked(object sender, RoutedEventArgs e)
//        {
//            rbSolicitudesAprobadas.IsChecked = false;
//            rbSolicitudesCapturadas.IsChecked = false;
//            rbSolicitudesCapturadas2.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbActividadesDel.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
            
//            rbCronologiaTiempo.Visibility = Visibility.Visible;
//            rbCronologiaSimple.Visibility = Visibility.Visible;
//            rbDetallado.Visibility = Visibility.Hidden;
//            rbGeneral.Visibility = Visibility.Hidden;

//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Cronologia";
           
//        }

//        private void rbTramiteJuridico_Checked(object sender, RoutedEventArgs e)
//        {
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
            
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Tramite juridico";
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            
//        }

//        private void rbImpresas_Checked(object sender, RoutedEventArgs e)
//        {
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
            
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            //rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras impresas";
//        }

//        private void rbEnviadas_Checked(object sender, RoutedEventArgs e)
//        {
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;


//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;
           
//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            //rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras enviadas";
//        }

//        private void rbRecibidas_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            //rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras recibidas";

//        }

//        private void rbConFinca_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;
//            rbGeneralxMes.Visibility = Visibility.Visible;
//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            //rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Escrituras finalizadas con finca";
//        }

//        private void rbActualmenteEn_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            //rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras que estan actualmente en";
//        }

//        private void rbActividades_Checked(object sender, RoutedEventArgs e)
//        {
//            rbSolicitudesAprobadas.IsChecked = false;
//            rbSolicitudesCapturadas.IsChecked = false;
//            rbSolicitudesCapturadas2.IsChecked = false;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Hidden;
//            rbGeneral.Visibility = Visibility.Hidden;
//            rbCronologiaDel.IsChecked = false;
//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            //rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content ="Reporte: Actividades por usuario";
//        }

//        private void rbPorArea_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;
         
//            rbGeneral.Visibility = Visibility.Hidden;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//           // rbPorArea.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras por Area";
//        }


//        private void rbCronologiaTiempo_Checked(object sender, RoutedEventArgs e)
//        {

//            rbCronologiaSimple.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            lblBarra.Content = lblBarra.Content + " > Con Tiempo";
//            if (lblBarra.Content.ToString().IndexOf(">") > 0)
//            {
//                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//            }

//        }

//        private void rbCronologiaSimple_Checked(object sender, RoutedEventArgs e)
//        {
//            rbCronologiaTiempo.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            lblBarra.Content = lblBarra.Content + " > Simple";
//            if (lblBarra.Content.ToString().IndexOf(">") > 0)
//            {
//                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//            }

//        }

      

//        private void rbGeneral_Checked(object sender, RoutedEventArgs e)
//        {
            
//            rbDetallado.IsChecked = false;
//            rbGeneralxMes.IsChecked = false;

//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;

//            try
//            {
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
//            }
//            catch { }
//            rbCronologiaTiempo.IsChecked = false;
//            rbCronologiaSimple.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            lblBarra.Content = lblBarra.Content + " > General";

//        }

//        private void rbDetallado_Checked(object sender, RoutedEventArgs e)
//        {
//            rbGeneralxMes.IsChecked = false;          
//            rbGeneral.IsChecked = false;

//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;

//            if (lblBarra.Content.ToString().IndexOf(">") > 0)
//            {
//                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//            }
//            rbCronologiaTiempo.IsChecked = false;
//            rbCronologiaSimple.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            lblBarra.Content = lblBarra.Content + " > Detallado";
//        }

//        private void rbSolicitudesCapturadas_Checked(object sender, RoutedEventArgs e)
//        {
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbSolicitudesAprobadas.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras capturadas";
//        }

//        private void rbSolicitudesAprobadas_Checked(object sender, RoutedEventArgs e)
//        {
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbSolicitudesCapturadas.IsChecked = false;
//            rbSolicitudesCapturadas2.IsChecked = false;
//            rbGeneralxMes.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Escrituras aprobadas";

//        }

//        private void rbActividadesUsuario_Checked(object sender, RoutedEventArgs e)
//        {
//            rbCronologiaTiempo.IsChecked = false;
//            rbCronologiaSimple.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbCronologia.IsChecked = false;
          
//            lblBarra.Content = lblBarra.Content + " > Actividades";
//        }


//        //RADIOBUTTON UNCHEKED

//        private void rbOficio_Unchecked(object sender, RoutedEventArgs e)
//        {
//            txtOficio.Text = "";
//            txtOficio.IsEnabled = false;
//            dtpFechaInicio.IsEnabled = false;
//            dtpFechaTermino.IsEnabled = false;
            
//        }

//        private void rbFecha_Unchecked(object sender, RoutedEventArgs e)
//        {
//            dtpFechaInicio.Text = "14-05-2012";
//            dtpFechaInicio.IsEnabled = false;
//            dtpFechaTermino.IsEnabled = false;
//            txtOficio.Text = "";
//            txtOficio.IsEnabled = false;
//        }


//        //COMBOBOX

//        private void cboxDelegacionArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdDelegacion = Convert.ToInt32(cboxDelegacionArea.SelectedValue);
//            cargarMunicipioDelegacion();


//            if (intIdDelegacion == 6 || intIdDelegacion == 0)
//                dtpFechaInicioArea.Text = "14/05/2012";
//            else if (intIdDelegacion == 1)
//                dtpFechaInicioArea.Text = "03/12/2012";
//            else if (intIdDelegacion == 03 || intIdDelegacion == 5 || intIdDelegacion == 20)
//                dtpFechaInicioArea.Text = "01/02/2013";
//            else if (intIdDelegacion == 10 || intIdDelegacion == 9 || intIdDelegacion == 15)
//                dtpFechaInicio.Text = "17/09/2013";
//            else if (intIdDelegacion == 11 || intIdDelegacion == 13)
//                dtpFechaInicioArea.Text = "07/10/2013";
//            else if (intIdDelegacion == 12 || intIdDelegacion == 7 || intIdDelegacion == 8 || intIdDelegacion == 2 || intIdDelegacion == 65
//                  || intIdDelegacion == 19 || intIdDelegacion == 17 || intIdDelegacion == 18
//                  || intIdDelegacion == 4 || intIdDelegacion == 66 || intIdDelegacion == 14 || intIdDelegacion == 67 || intIdDelegacion == 68 || intIdDelegacion == 04 ||intIdDelegacion == 69
//                )
//                dtpFechaInicioArea.Text = "02/12/2013";
//            intIdmunicipio = 0;
//        }
        
//        private void cboxMunicipioArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdmunicipio = Convert.ToInt32(cboxMunicipioArea.SelectedValue);
//            cargarColonia();
//        }


//        private void cboxArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            if (cboxArea.SelectedIndex==0)
//            {
              
//                tipoUsuarioReporte = 58;
//            }
//            else if (cboxArea.SelectedIndex == 1)
//            {

//                tipoUsuarioReporte = 59;
//            }
//            else if ( cboxArea.SelectedIndex==2)
//            {

//                tipoUsuarioReporte = 60;
//            }   
//            else 
//            {

//                tipoUsuarioReporte = 61;
//            }
           

//        }

//        private void cboxEstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            //strOperacion = cboxEstatus.Text; 
           

//        }


      
//        private void cboxColoniaArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdColonia = Convert.ToInt32(cboxColoniaArea.SelectedValue);
//        }

//        private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
//            cargarColonia();
//        }
//        private void cboxColonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
//        }


//        private void cboxMunicipioG_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdmunicipio = Convert.ToInt32(cboxMunicipioG.SelectedValue);
//            cargarColonia();
//        }
//        private void cboxColoniaG_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdColonia = Convert.ToInt32(cboxColoniaG.SelectedValue);
//        }

//        private void cboxMunicipioA_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdmunicipio = Convert.ToInt32(cboxMunicipioA.SelectedValue);
//            cargarColonia();

//        }

//        private void cboxColoniaA_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            intIdColonia = Convert.ToInt32(cboxColoniaA.SelectedValue);
//        }

//        private void cboxEnvio_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            try
//            {

//                 if (rbEnviadas.IsChecked == true)
//                {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras enviadas > Detallado > " + cboxEnvio.SelectedValue.ToString();
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnvio.SelectedValue.ToString();
//                    }
//                }
//                else {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas > Detallado > " + cboxEnvio.SelectedValue.ToString();
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas > General > " + cboxEnvio.SelectedValue.ToString();
//                    }
//                }
            
//                if (cboxEnvio.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvio.SelectedValue.ToString() == "SELLO Y FIRMA")
//                {

//                    chkNotario.Visibility = Visibility.Visible;
//                    cboxNotario.Visibility = Visibility.Visible;

//                }
//                else
//                {

//                    chkNotario.Visibility = Visibility.Hidden;
//                    cboxNotario.Visibility = Visibility.Hidden;
//                }
//            }
//            catch { }
//        }

//        private void cboxEnviosGral_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            try
//            {
//                //strEnvio = cboxEnviosGral.SelectedValue.ToString();
//                //lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnviosGral.SelectedValue.ToString();
//                if (rbEnviadas.IsChecked == true)
//                {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras enviadas > Detallado > " + cboxEnviosGral.SelectedValue.ToString();
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnviosGral.SelectedValue.ToString();
//                    }
//                }
               
//                else
//                {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas > Detallado > " + cboxEnviosGral.SelectedValue.ToString();
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas > General > " + cboxEnviosGral.SelectedValue.ToString();
//                    }
//                }
//            }
//            catch
//            {
//            }
//        }

//       private void cboxEnvioA_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {
//            try
//            {

//                if (rbActualmenteEn.IsChecked == true)
//                {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras actualmente en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
//                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
//                        {

//                            cboxNotarioA.Visibility = Visibility.Visible;
//                            chkNotarioA.Visibility = Visibility.Visible;

//                        }
//                        else
//                        {

//                            cboxNotarioA.Visibility = Visibility.Hidden;
//                            chkNotarioA.Visibility = Visibility.Hidden;
//                        }
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras actualmente en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
//                    }
//                }
//                else if(rbEnviadas.IsChecked==true) {  if (rbDetallado.IsChecked == true)
//                    {
                       
//                        lblBarra.Content = "Reporte: Escrituras enviadas en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
//                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
//                        {

//                            cboxNotarioA.Visibility = Visibility.Visible;
//                            chkNotarioA.Visibility = Visibility.Visible;

//                        }
//                        else
//                        {

//                            cboxNotarioA.Visibility = Visibility.Hidden;
//                            chkNotarioA.Visibility = Visibility.Hidden;
//                        }
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras enviadas en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
//                    }
//                }
//                else if (rbRecibidas.IsChecked == true)
//                {
//                    if (rbDetallado.IsChecked == true)
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
//                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
//                        {

//                            cboxNotarioA.Visibility = Visibility.Visible;
//                            chkNotarioA.Visibility = Visibility.Visible;

//                        }
//                        else
//                        {

//                            cboxNotarioA.Visibility = Visibility.Hidden;
//                            chkNotarioA.Visibility = Visibility.Hidden;
//                        }
//                    }
//                    else
//                    {
//                        lblBarra.Content = "Reporte: Escrituras recibidas en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
//                    }
//                }
                
             


//            }
//            catch { }
//        }

//        void cargarNotario()
//        {
//            SqlDataAdapter ad = new SqlDataAdapter();


//            DataSet ds = new DataSet();
//            SqlConnection con = new SqlConnection(cadena_conexion);
//            SqlCommand cmd = new SqlCommand("select RTRIM(lTRIM(Nombre)) as Nombre, idNotario from CatNotarios where Estatus=1 order by IdNotario", con);
//            SqlDataAdapter sqlDa = new SqlDataAdapter();


//            sqlDa.SelectCommand = cmd;
//            sqlDa.Fill(ds);
//            cboxNotario.DataContext = ds.Tables[0].DefaultView;
//            cboxNotario.DisplayMemberPath = "Nombre";
//            cboxNotario.SelectedValuePath = "idNotario";


//            cboxNotarioA.DataContext = ds.Tables[0].DefaultView;
//            cboxNotarioA.DisplayMemberPath = "Nombre";
//            cboxNotarioA.SelectedValuePath = "idNotario";
//            //cboxNotario.SelectedIndex = 0;
//        }
//        void EstablecerFiltro()
//        {
//             //Evaluar Filtros
//                    //SIN FLITRO
//            if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false && (cboxEnvio.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvio.SelectedValue.ToString() == "SELLO Y FIRMA"))
//                    {
//                        intOperacion = 0;
//                        dtpFechaInicio.SelectedDate = Convert.ToDateTime("15/05/2012");
//                        dtpFechaTermino.SelectedDate = DateTime.Now;
//                    }
//            else if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false && rbFecha.IsChecked == false && (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false ))
//                        intOperacion = 0;
//                    //POR MUNICIPIO
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false 
//                ))
//                        intOperacion = 1;
//                    //POR COLONIA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == false && rbFecha.IsChecked == false) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false))
//                        intOperacion = 2;

//                        //POR NOTARIO
//            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false  && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
//                        intOperacion = 3;
//                    //NOTARIO POR MUNICIPIO
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false  && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
//                        intOperacion = 4;
//                    //NOTARIO POR COLONIA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false  && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
//                        intOperacion = 5;

//                          // POR  FECHA
//            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
//                        intOperacion = 6;

//                        //MUNICIPIO POR  FECHA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
//                        intOperacion = 7;
//                    //COLONIA POR  FECHA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
//                        intOperacion = 8;

//                        //POR NOTARIO POR FECHA
//            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == true))
//                        intOperacion = 9;

//                    //NOTARIO POR MUNICIPIO Y FECHA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == true))
//                        intOperacion = 10;

//                    //NOTARIO POR COLONIA
//            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == true &&  rbFechaA.IsChecked == true))
//                        intOperacion = 11;
//        }
//        void cargarEnvio()
//        {
//            cboxEnvio.Items.Clear();
//            cboxEnvio.Items.Add("SELECCIONAR");
//            cboxEnvio.Items.Add("CERTIFICACION");
//            cboxEnvio.Items.Add("FIRMAS INTERNAS");
//            cboxEnvio.Items.Add("FIRMAS DIRECTOR JURIDICO");
//            cboxEnvio.Items.Add("FIRMAS DIRECTOR GENERAL");
//            cboxEnvio.Items.Add("SELLO Y FIRMA");
//            cboxEnvio.Items.Add("REGISTRO PUBLICO");
//           // cboxEnvio.Items.Add("RESGUARDO");
//             cboxEnvio.SelectedIndex = 0;

//           cboxEnviosGral.Items.Clear();
//           cboxEnviosGral.Items.Add("SELECCIONAR");
//           cboxEnviosGral.Items.Add("CERTIFICACION");
//           cboxEnviosGral.Items.Add("FIRMAS INTERNAS");
//           cboxEnviosGral.Items.Add("FIRMAS DIRECTOR JURIDICO");
//           cboxEnviosGral.Items.Add("FIRMAS DIRECTOR GENERAL");
//           cboxEnviosGral.Items.Add("SELLO Y FIRMA");
//           cboxEnviosGral.Items.Add("REGISTRO PUBLICO");
//           //cboxEnviosGral.Items.Add("RESGUARDO");          
//           cboxEnvio.SelectedIndex = 0;

            
//           cboxEnvioA.Items.Clear();
//           cboxEnvioA.Items.Add("SELECCIONAR");
//           cboxEnvioA.Items.Add("CERTIFICACION");
//           cboxEnvioA.Items.Add("FIRMAS INTERNAS");
//           cboxEnvioA.Items.Add("FIRMAS DIRECTOR JURIDICO");
//           cboxEnvioA.Items.Add("FIRMAS DIRECTOR GENERAL");
//           cboxEnvioA.Items.Add("SELLO Y FIRMA");
//           cboxEnvioA.Items.Add("REGISTRO PUBLICO");
//           cboxEnvioA.Items.Add("RESGUARDO");
        
//           cboxEnvioA.SelectedIndex = 0;
          
//        }

//        void cargarEstatus()
//        {

   

//            cboxEstatus.Items.Add("PENDIENTES");
//            cboxEstatus.Items.Add("APROBADAS");
//            cboxEstatus.Items.Add("EN PAUSA Y/O DEVUELTAS");
//            cboxEstatus.Items.Add("FINALIZADAS");
//            cboxEstatus.Items.Add("CANCELADAS");
//            cboxEstatus.Items.Add("ENTREGADAS");
//            //cboxEstatus.Items.Add("EN TRAMITE");
 
//        }
//        void cargarMunicipioDelegacion()
//        {

//            SqlDataAdapter ad = new SqlDataAdapter();
//            DataSet ds = new DataSet();
//            SqlConnection con = new SqlConnection(cadena_conexion);
//            string str="select MUNICIPIOS.Municipio, MUNICIPIOS.idmunicipio from municipios inner join ";
//            str=str+" CATDELMUN on CATDELMUN.IdMunicipio=MUNICIPIOS.IdMunicipio";
//            str = str + " where IdDelegacion=" + intIdDelegacion + " order by MUNICIPIOS.idmunicipio";
//            SqlCommand cmd = new SqlCommand(str, con);
//            SqlDataAdapter sqlDa = new SqlDataAdapter();
//            sqlDa.SelectCommand = cmd;
//            sqlDa.Fill(ds);
           

//            cboxMunicipioArea.DataContext = ds.Tables[0].DefaultView;
//            cboxMunicipioArea.DisplayMemberPath = "Municipio";
//            cboxMunicipioArea.SelectedValuePath = "idmunicipio";
//            cboxMunicipioArea.SelectedIndex = 0;
//        }
        
//        void cargarMunicipio()
//        {

//            SqlDataAdapter ad = new SqlDataAdapter();
//            DataSet ds = new DataSet();
//            SqlConnection con = new SqlConnection(cadena_conexion);
//            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);
//            SqlDataAdapter sqlDa = new SqlDataAdapter();
//            sqlDa.SelectCommand = cmd;
//            sqlDa.Fill(ds);
//            cboxMunicipio.DataContext = ds.Tables[0].DefaultView;
//            cboxMunicipio.DisplayMemberPath = "Municipio";
//            cboxMunicipio.SelectedValuePath = "idmunicipio";
//            cboxMunicipio.SelectedIndex = 0;

//            cboxMunicipioG.DataContext = ds.Tables[0].DefaultView;
//            cboxMunicipioG.DisplayMemberPath = "Municipio";
//            cboxMunicipioG.SelectedValuePath = "idmunicipio";
//            cboxMunicipioG.SelectedIndex = 0;

//            cboxMunicipioA.DataContext = ds.Tables[0].DefaultView;
//            cboxMunicipioA.DisplayMemberPath = "Municipio";
//            cboxMunicipioA.SelectedValuePath = "idmunicipio";
//            cboxMunicipioA.SelectedIndex = 0;


//            cboxMunicipioArea.DataContext = ds.Tables[0].DefaultView;
//            cboxMunicipioArea.DisplayMemberPath = "Municipio";
//            cboxMunicipioArea.SelectedValuePath = "idmunicipio";
//            cboxMunicipioArea.SelectedIndex = 0;
//        }
//        void cargarColonia()
//        {

//            SqlDataAdapter ad = new SqlDataAdapter();
//            DataSet ds = new DataSet();
//            SqlConnection con = new SqlConnection(cadena_conexion);
//            SqlCommand cmd = new SqlCommand("select Colonia, IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia", con);
//            SqlDataAdapter sqlDa = new SqlDataAdapter();
//            sqlDa.SelectCommand = cmd;
//            sqlDa.Fill(ds);
//            cboxColonia.DataContext = ds.Tables[0].DefaultView;
//            cboxColonia.DisplayMemberPath = "Colonia";
//            cboxColonia.SelectedValuePath = "IdColonia";
//            ///  cboxColonia.SelectedIndex = 0;
//            ///  
//            cboxColoniaG.DataContext = ds.Tables[0].DefaultView;
//            cboxColoniaG.DisplayMemberPath = "Colonia";
//            cboxColoniaG.SelectedValuePath = "IdColonia";

//            cboxColoniaA.DataContext = ds.Tables[0].DefaultView;
//            cboxColoniaA.DisplayMemberPath = "Colonia";
//            cboxColoniaA.SelectedValuePath = "IdColonia";

//            cboxColoniaArea.DataContext = ds.Tables[0].DefaultView;
//            cboxColoniaArea.DisplayMemberPath = "Colonia";
//            cboxColoniaArea.SelectedValuePath = "IdColonia";
//            ///  cboxColonia.SelectedIndex = 0;
//        }
//        void cargarDelegacion()
//        {
//            DataSet ds = new DataSet();
//            SqlConnection con = new SqlConnection();
//            SqlCommand cmd = new SqlCommand();
//            SqlDataAdapter ad = new SqlDataAdapter();
//            con.ConnectionString = cadena_conexion;
//            cmd = new SqlCommand("SELECT IDDELEGACION, DELEGACION FROM DELEGACIONES WHERE TIPO=0 ORDER BY DELEGACION", con);
//            SqlDataAdapter sqlDa = new SqlDataAdapter();
//            sqlDa.SelectCommand = cmd;
//            sqlDa.Fill(ds);
//            cboxDelegacionArea.DataContext = ds.Tables[0].DefaultView;
//            cboxDelegacionArea.DisplayMemberPath = "DELEGACION";
//            cboxDelegacionArea.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
//        }
               
//        void RepCronologia()
//        {
//            try
//            {
//                string str = "";
//                Window2 window2 = new Window2();
//                WindowsFormsHost host = new WindowsFormsHost();
//                SqlCommand cmd = new SqlCommand();
//                SqlConnection con = new SqlConnection();

//                SqlDataAdapter ad = new SqlDataAdapter();
//                DataSet dsCronologia = new DataSet();
//                dsCronologia.Clear();
//                str = "SP_SeguimientoEscritura";
//                cmd.CommandText = str;
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.Add(new SqlParameter("@NumContrato", txtNumContrato.Text));
//                ad.SelectCommand = cmd;
//                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                ClsConfiguracion.Cargar_Datos();
//                con.ConnectionString = (cadena_conexion);
//                cmd.Connection = con;
//                con.Open();
//                ad.Fill(dsCronologia);
//                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//                ReporteCronologia RCronologia = new ReporteCronologia();

//                RCronologia.SetDataSource(dsCronologia.Tables[0]);

//                ReportObject rptObjectTxtContrato = RCronologia.Section1.ReportObjects["TxtContrato"];
//                TextObject opTxtContrato = (TextObject)rptObjectTxtContrato;
//                opTxtContrato.Text = txtNumContrato.Text;

//                ReportObject rpUsuario = RCronologia.Section2.ReportObjects["TextUsuario"];
//                TextObject opUsuario = (TextObject)rpUsuario;
//                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                crystalReportViewer2.ReportSource = RCronologia;
//                host.Child = crystalReportViewer2;
//                window2.Master.Children.Add(host);
//                try
//                {
//                    ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con = new SqlConnection();
//                    cmd = new SqlCommand();
//                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();
//                    // Registrar las escrituras como empaquetada paqenv = 1
//                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de la Cronología de un trámite de escrituracion', NULL)";
//                    cmd.CommandText = str;
//                    cmd.ExecuteNonQuery();
//                    con.Close();
//                }
//                catch { }
//                window2.ShowDialog();
              
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }
   
//        void RepHistorial()
//        {
//            try
//            {
//                string str = "";
//                Window2 window2 = new Window2();
//                WindowsFormsHost host = new WindowsFormsHost();
//                SqlCommand cmd = new SqlCommand();
//                SqlConnection con = new SqlConnection();

//                SqlDataAdapter ad = new SqlDataAdapter();
//                DataSet dsCronologia = new DataSet();
//                dsCronologia.Clear();
//                str = "SP_ConsultaCronologia";
//                cmd.CommandText = str;
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.Add(new SqlParameter("@NumContrato", txtNumContrato.Text));
//                cmd.Parameters.Add(new SqlParameter("@tipo_usuario", tipoUsuario));
//                ad.SelectCommand = cmd;
//                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                ClsConfiguracion.Cargar_Datos();
//                con.ConnectionString = (cadena_conexion);
//                cmd.Connection = con;
//                con.Open();
//                ad.Fill(dsCronologia);
//                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                ReporteHistorial RHistorial = new ReporteHistorial();
//                RHistorial.SetDataSource(dsCronologia.Tables[0]);

//                ReportObject rptObject = RHistorial.Section2.ReportObjects["TextNumContrato"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = txtNumContrato.Text;

//                ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
//                TextObject opUsuario = (TextObject)rpUsuario;
//                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc+ " ID " + claveUsuario;

//                crystalReportViewer2.ReportSource = RHistorial;
//                host.Child = crystalReportViewer2;
//                window2.Master.Children.Add(host);
//                try
//                {
//                    ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con = new SqlConnection();
//                    cmd = new SqlCommand();
//                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();
//                    // Registrar las escrituras como empaquetada paqenv = 1
//                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte del historial de un trámite de escrituracion', NULL)";
//                    cmd.CommandText = str;
//                    cmd.ExecuteNonQuery();
//                    con.Close();
//                }
//                catch { }
//                window2.ShowDialog();
            
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }
//        void RepOperacionesUsuario()
//        {
//            try{
//            this.Dispatcher.Invoke((ThreadStart)delegate
//            {
               
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();

//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    DataSet dsCronologia = new DataSet();
//                    dsCronologia.Clear();
//                    str = "SP_ReporteOperacionesUsuario";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@USUARIO", txtUsuario.Text));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioU.Text)));

//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoU.Text)));
//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = (cadena_conexion);
//                    cmd.Connection = con;
//                    con.Open();
//                    ad.Fill(dsCronologia);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    Copia_de_ReporteSolicitudesEnviadasCert RHistorial = new Copia_de_ReporteSolicitudesEnviadasCert();
//                    RHistorial.SetDataSource(dsCronologia.Tables[0]);

//                    ReportObject rptObject = RHistorial.Section2.ReportObjects["txtTotal"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = dsCronologia.Tables[0].Rows.Count.ToString();


//                    ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RHistorial;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de operaciónes por usuario', NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();                  
//                    stpMensaje.Children.Remove(uc_image);
                
               
//            });
//        } catch (Exception error)
//                {
//                    MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//                }

//        }
//        void ResumenEscriturasEnTramiteJuridico()
//        {
//            try
//            {

//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string titulo = "LISTADO ESCRITURAS EN TRAMITE JURIDICO";

//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasEnTramite";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE JURIDICO"));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = titulo;

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen de escrituras en trámite júridico','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();                 
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }
//        void EscriturasEnTramiteJuridico()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string strEnvio = "TRAMITE JURIDICO";


//                    string titulo = "LISTADO DE ESCRITURAS EN " + strEnvio;



//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                    cmd.CommandText = "SP_ReporteEscriturasEnTramite";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteSolicitudes RSolicitudesEn = new ReporteSolicitudes();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = strEnvio;


//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();
//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite júridico','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();                
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }
//        void ResumenEscriturasEnTramiteImpresas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string titulo = "LISTADO DE ESCRITURAS EN TRAMITE IMPRESAS";

//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasImpresas";
//                    //str = "SP_ResumenEscriturasEnTramite";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE IMPRESAS"));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = titulo;
                    
//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen de escrituras en trámite impresas','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();                 
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }


//        void EscriturasEnTramiteDevueltosADelegacion()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {


//                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                    cmd.CommandText = "SP_ReporteEscriturasDevueltosADelegacion";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteSolicitudesEscrituracionCanceladas RSolicitudesEn = new ReporteSolicitudesEscrituracionCanceladas();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";


//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;


//                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


//                    //ReportObject rptObject1 = RSolicitudesEn.Section1.ReportObjects["Text16"];
//                    //TextObject op1 = (TextObject)rptObject1;
//                    //op1.Text = "FECHA IMPRESION";

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de listado de tramites de escritura cancelados','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();

//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }

//        void EscriturasEnTramiteImpresas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {


//                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                    cmd.CommandText = "SP_ReporteEscriturasImpresas";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteSolicitudesImpresas RSolicitudesEn = new ReporteSolicitudesImpresas();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS EN TRAMITE IMPRESAS";


//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;


//                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


//                    //ReportObject rptObject1 = RSolicitudesEn.Section1.ReportObjects["Text16"];
//                    //TextObject op1 = (TextObject)rptObject1;
//                    //op1.Text = "FECHA IMPRESION";

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite impresas','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
                    
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }

//        void EscriturasEnvidas()
//        {
//            //try
//            //{
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string strNotario = "";
//                    if (cboxNotario.SelectedIndex >= 0)
//                    {
//                        strNotario = cboxNotario.Text;
//                    }

//                    string titulo = "";
//                    if (intTipoReporte == 5)
//                    {
//                        titulo = "LISTADO DE ESCRITURAS ENVIADAS A " + strEnvio;

//                    }
//                    else
//                    {
//                        titulo = "LISTADO DE ESCRITURAS RECIBIDAS DE " + strEnvio;

//                    }
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    if (chktodoslosenvios.IsChecked == true)
//                    {
//                        str = "SP_ReporteEscriturasEnviadasRecibidas2";
//                    }
//                    else
//                    {
//                        str = "SP_ReporteEscriturasEnviadasRecibidaUltimoEnvio";
//                    }
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//                    cmd.Parameters.Add(new SqlParameter("@TIPOREPORTE", intTipoReporte));
//                    cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@NOTARIO", strNotario));
//                    cmd.Parameters.Add(new SqlParameter("@OFICIO", txtOficio.Text));
//                    cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicio.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTermino.Text)));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    // ReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidas();
//                   // CopiaReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new CopiaReporteSolicitudesEnviadasRecibidas();
                   

//                    if (strEnvio == "RESGUARDO")
//                    {
//                        ReporteSolicitudesEnviadasRecibidasResguardo RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidasResguardo();
//                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = titulo;


//                        if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
//                        {
//                            rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                            TextObject op1 = (TextObject)rptObject;
//                            op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
//                        }

//                        if (chkNotario.IsChecked == true)
//                        {
//                            ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                            TextObject Filtro = (TextObject)rptFiltro;
//                            //   Filtro.Text = "NOTARIO: " + "";
//                            Filtro.Text = "";
//                        }
//                        if (rbFecha.IsChecked == true)
//                        {



//                            ReportObject rptObjectTxtDe = RSolicitudesEn.Section2.ReportObjects["Text10"];
//                            TextObject opTxtDe = (TextObject)rptObjectTxtDe;
//                            opTxtDe.Text = "DE:";

//                            ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
//                            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
//                            opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

//                            ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
//                            TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
//                            opTxtHasta.Text = "HASTA:";

//                            ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
//                            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
//                            opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

//                            //FieldObject field = RSolicitudesEn.ReportDefinition.ReportObjects["FechaOperacion1"] as FieldObject;
//                            //field.Width = 0;
//                            //field.Height = 0;

//                            ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
//                            TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
//                            opTxtFECHA.Text = "";
//                        }
//                        else
//                        {
//                            //if (txtOficio.Text != "")
//                            //{

                               
//                            //    RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
//                            //    ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                            //    TextObject Filtro2 = (TextObject)rptFiltro2;
//                            //    Filtro2.Text = "OFICIO: " + txtOficio.Text;



//                            //}




//                            ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
//                            TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
//                            opTxtFECHA.Text = "FECHA DE ENVIO:";

//                            ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
//                            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
//                            opTxtFechaInicio.Text = "";

//                            ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
//                            TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
//                            opTxtHasta.Text = "";

//                            ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
//                            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
//                            opTxtFechaTermino.Text = "";

//                        }

//                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                        crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    }
//                    else
//                    {
//                        CopiaReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new CopiaReporteSolicitudesEnviadasRecibidas();

//                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = titulo;


//                        if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
//                        {
//                            rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                            TextObject op1 = (TextObject)rptObject;
//                            op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
//                        }

//                        if (chkNotario.IsChecked == true)
//                        {
//                            ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                            TextObject Filtro = (TextObject)rptFiltro;
//                            //   Filtro.Text = "NOTARIO: " + "";
//                            Filtro.Text = "";
//                        }
//                        if (rbFecha.IsChecked == true)
//                        {



//                            ReportObject rptObjectTxtDe = RSolicitudesEn.Section2.ReportObjects["Text10"];
//                            TextObject opTxtDe = (TextObject)rptObjectTxtDe;
//                            opTxtDe.Text = "DE:";

//                            ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
//                            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
//                            opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

//                            ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
//                            TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
//                            opTxtHasta.Text = "HASTA:";

//                            ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
//                            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
//                            opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

//                            FieldObject field = RSolicitudesEn.ReportDefinition.ReportObjects["FechaOperacion1"] as FieldObject;
//                            field.Width = 0;
//                            field.Height = 0;

//                            ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
//                            TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
//                            opTxtFECHA.Text = "";
//                        }
//                        else
//                        {
//                            if (txtOficio.Text != "")
//                            {


//                                RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
//                                ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                                TextObject Filtro2 = (TextObject)rptFiltro2;
//                                Filtro2.Text = "OFICIO: " + txtOficio.Text;



//                            }




//                            ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
//                            TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
//                            opTxtFECHA.Text = "FECHA DE ENVIO:";

//                            ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
//                            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
//                            opTxtFechaInicio.Text = "";

//                            ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
//                            TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
//                            opTxtHasta.Text = "";

//                            ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
//                            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
//                            opTxtFechaTermino.Text = "";

//                        }

//                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                        crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    }

                    
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras enviadas a " + strEnvio + "'," + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();                  
//                    stpMensaje.Children.Remove(uc_image);
//                });
//           /// }
//            //catch (Exception error)
//            //{
//              //  MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            //}
//        }


//        void EscriturasRecibidasConError()
//        {
//            //try
//            //{
//            this.Dispatcher.Invoke((ThreadStart)delegate
//            {
//                string strNotario = "";
//                if (cboxNotario.SelectedIndex >= 0)
//                {
//                    strNotario = cboxNotario.Text;
//                }

//                string titulo = "";
               
                
//                    titulo = "LISTADO DE ESCRITURAS RECIBIDAS DE " + strEnvio;

                
//                string str = "";
//                Window2 window2 = new Window2();
//                WindowsFormsHost host = new WindowsFormsHost();
//                SqlCommand cmd = new SqlCommand();
//                SqlConnection con = new SqlConnection();
//                DataSet dsEscriturasEN = new DataSet();
//                SqlDataAdapter ad = new SqlDataAdapter();
//                dsEscriturasEN.Clear();

//                str = "SP_ReporteEscriturasRecibidaUltimoEnvioError";
                
//                cmd.CommandText = str;
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.Clear();
//                cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//               // cmd.Parameters.Add(new SqlParameter("@TIPOREPORTE", 0));
//                cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
//                cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                cmd.Parameters.Add(new SqlParameter("@NOTARIO", strNotario));
//                cmd.Parameters.Add(new SqlParameter("@OFICIO", txtOficio.Text));
//                cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
//                cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicio.Text)));
//                cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTermino.Text)));

//                cmd.CommandTimeout = 0;
//                ad.SelectCommand = cmd;
//                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                ClsConfiguracion.Cargar_Datos();
//                con.ConnectionString = cadena_conexion;
//                cmd.Connection = con;
//                con.Open();

//                ad.Fill(dsEscriturasEN);
//                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                // ReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidas();
//                ReporteSolicitudesError RSolicitudesEn = new ReporteSolicitudesError();

//                RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                TextObject Total = (TextObject)rptTotal;
//                Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


//                ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = titulo;
                

//                if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
//                {
//                    rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                    TextObject op1 = (TextObject)rptObject;
//                    op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
//                }

//                if (chkNotario.IsChecked == true)
//                {
//                    ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                    TextObject Filtro = (TextObject)rptFiltro;
//                    //   Filtro.Text = "NOTARIO: " + "";
//                    Filtro.Text = "";
//                }
                
                
//                //else
//                //{
//                //    if (txtOficio.Text != "")
//                //    {


//                //        RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
//                //        ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                //        TextObject Filtro2 = (TextObject)rptFiltro2;
//                //        Filtro2.Text = "OFICIO: " + txtOficio.Text;



//                //    }




//                //    ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
//                //    TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
//                //    opTxtFECHA.Text = "FECHA DE ENVIO:";

//                ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
//                TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
//                opTxtFechaInicio.Text = dtpFechaInicio.Text;

//                //    ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
//                //    TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                

//                ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
//                TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
//                opTxtFechaTermino.Text = dtpFechaTermino.Text;

//                //}

//                ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                TextObject opUsuario = (TextObject)rpUsuario;
//                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                crystalReportViewer2.ReportSource = RSolicitudesEn;
//                host.Child = crystalReportViewer2;
//                window2.Master.Children.Add(host);
//                try
//                {
//                    ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con = new SqlConnection();
//                    cmd = new SqlCommand();
//                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();
//                    // Registrar las escrituras como empaquetada paqenv = 1
//                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras enviadas a " + strEnvio + "'," + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                    cmd.CommandText = str;
//                    cmd.ExecuteNonQuery();
//                    con.Close();
//                }
//                catch { }
//                window2.ShowDialog();
//                stpMensaje.Children.Remove(uc_image);
//            });
//            /// }
//            //catch (Exception error)
//            //{
//            //  MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            //}
//        }
//        void ResumenEscriturasEnviosRecibidas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string titulo;
//                    if (intOperacion == 1)
//                        titulo = "LISTADO ESCRITURAS ENVIADAS A " + strEnvio;
//                    else
//                        titulo = "LISTADO ESCRITURAS RECIBIDAS DE " + strEnvio;

//                    // string str = "";


//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                    cmd.CommandText = "SP_ResumenEscriturasEnviasRecibidas1";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioGralEnvios.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoGralEnvios.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = titulo;


//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioGralEnvios.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoGralEnvios.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);

                 
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen " + titulo + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                    cmdSiguiente.IsEnabled = true;
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }

//        void EscriturasFinalizadas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {


//                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                     cmd.CommandText = "SP_ReporteEscriturasFinalizadas";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    

//                    if (chkReporte.IsChecked == true)
//                    {
                        
//                       // ReporteFinalizadasDatosRegistro RSolicitudesEn = new ReporteFinalizadasDatosRegistro();
//                        ReporteFinalizadasConFecha RSolicitudesEn = new ReporteFinalizadasConFecha();
//                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);
//                        if (chkEntregadas.IsChecked == true)
//                        {

//                            ReportObject rptObject = RSolicitudesEn.Section2.ReportObjects["txtEnvio"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
//                        }
//                        else
//                        {

//                            ReportObject rptObject = RSolicitudesEn.Section2.ReportObjects["txtEnvio"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
//                        }


//                        ReportObject rptFechaInicio = RSolicitudesEn.Section2.ReportObjects["txtFechaInicio"];
//                        TextObject FechaInicio = (TextObject)rptFechaInicio;
//                        FechaInicio.Text = dtpFechaInicioG.Text;

//                        ReportObject rptFechaTermino = RSolicitudesEn.Section2.ReportObjects["txtFechaTermino"];
//                        TextObject FechaTermino = (TextObject)rptFechaTermino;
//                        FechaTermino.Text = dtpFechaTerminoG.Text;

//                        ReportObject rptTotal = RSolicitudesEn.Section2.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

//                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
//                        crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    }
//                    else
//                    {
                        
//                        ReporteSolicitudesConFinca RSolicitudesEn1 = new ReporteSolicitudesConFinca();
//                        RSolicitudesEn1.SetDataSource(dsEscriturasEN.Tables[0]);
//                        if (chkEntregadas.IsChecked == true)
//                        {

//                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["txtEnvio"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
//                        }
//                        else
//                        {

//                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["txtEnvio"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
//                        }


//                        ReportObject rptFechaInicio = RSolicitudesEn1.Section2.ReportObjects["txtFechaInicio"];
//                        TextObject FechaInicio = (TextObject)rptFechaInicio;
//                        FechaInicio.Text = dtpFechaInicioG.Text;

//                        ReportObject rptFechaTermino = RSolicitudesEn1.Section2.ReportObjects["txtFechaTermino"];
//                        TextObject FechaTermino = (TextObject)rptFechaTermino;
//                        FechaTermino.Text = dtpFechaTerminoG.Text;

//                        ReportObject rptTotal = RSolicitudesEn1.Section2.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

//                        ReportObject rpUsuario = RSolicitudesEn1.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
//                        crystalReportViewer2.ReportSource = RSolicitudesEn1;
//                    }

//                   // RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);
                  
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras finalizadas','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
                   
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }



//        void EscriturasEntregadas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {


//                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();

//                    cmd.CommandText = "SP_ReporteEscriturasFinalizadas";
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();





//                    ReporteSolicitudesEntregadas RSolicitudesEn1 = new ReporteSolicitudesEntregadas();
//                        RSolicitudesEn1.SetDataSource(dsEscriturasEN.Tables[0]);
//                        if (chkEntregadas.IsChecked == true)
//                        {

//                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["texTitulo"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
//                        }
//                        else
//                        {

//                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["texTitulo"];
//                            TextObject op = (TextObject)rptObject;
//                            op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
//                        }


//                        ReportObject rptFechaInicio = RSolicitudesEn1.Section2.ReportObjects["txtFechaInicio"];
//                        TextObject FechaInicio = (TextObject)rptFechaInicio;
//                        FechaInicio.Text = dtpFechaInicioG.Text;

//                        ReportObject rptFechaTermino = RSolicitudesEn1.Section2.ReportObjects["txtFechaTermino"];
//                        TextObject FechaTermino = (TextObject)rptFechaTermino;
//                        FechaTermino.Text = dtpFechaTerminoG.Text;

//                        ReportObject rptTotal = RSolicitudesEn1.Section2.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

//                        ReportObject rpUsuario = RSolicitudesEn1.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
//                        crystalReportViewer2.ReportSource = RSolicitudesEn1;
                    

//                    // RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras finalizadas','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();

//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }


//        //

//        void ResumenEscriturasRecibidasExpPrimeraVez()
//        {
//            try
//            {
//                string titulo = "";

//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    //if (tipoUsuario == 58)
//                    //{
//                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
//                    //}
//                    //else if (tipoUsuario == 59)
//                    //{
//                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
//                    //}
//                    //else if (tipoUsuario == 60)
//                    //{
//                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
//                    //}
//                    //if (tipoUsuario == 61)
//                    //{
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
//                   // }


//                    string tituloReporte = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasRecExpedientesPrimeraVez";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FechaTermino", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@tipo_usuario1", tipoUsuario));
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = titulo;
//                    tituloReporte = op.Text;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();

//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }



//        void ResumenEscriturasRecibidasExp()
//        {
//            try
//            {
//                string titulo="";

//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    if (tipoUsuario == 58)
//                    {
//                         titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
//                    }
//                    else if (tipoUsuario == 59) 
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
//                    }
//                    else if (tipoUsuario == 60)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
//                    }
//                     if (tipoUsuario == 61)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
//                    }

               
//                    string tituloReporte = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasRecExpedientes";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FechaTermino", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@tipo_usuario1", tipoUsuario));
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                    
//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = titulo;
//                    tituloReporte = op.Text;
                                      
//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();

//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }
//        void ResumenEscriturasFinalizadas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                   // string titulo = "LISTADO ESCRITURAS EN TRAMITE IMPRESAS";
//                    string tituloReporte = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasFinalizadas";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    //cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE IMPRESAS"));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    if (chkEntregadas.IsChecked == true)
//                    {

//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
//                        tituloReporte = op.Text;
//                    }
//                    else
//                    {

//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
//                        tituloReporte = op.Text;
//                    }

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
                   
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }

//        void EscriturasEn()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string str = "";
//                    string strFiltro = "";
//                    string strNotario = "";
//                    if (cboxNotario.SelectedIndex > 0)
//                    {
//                        strNotario = cboxNotario.Text;
//                    }
//                    string titulo = "LISTADO ESCRITURAS EN " + strEnvio;

//                    if (intOperacion > 2)
//                    { strFiltro = strNotario = cboxNotario.Text; }

//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ReporteEscriturasEn4";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//                    cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("@NOTARIO", cboxNotarioA.Text));
//                    cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));                  
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioA.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoA.Text)));

//                    ////cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", strFechaInicio));
//                    ////cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", strFechaTermino));

//                    cmd.CommandTimeout = 0;
//                    ad.SelectCommand = cmd;
//                    //ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
//                    //ClsConfiguracion.Cargar_Datos();
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();


//                    if (strEnvio != "ENTREGADAS")
//                    {

//                        ReporteSolicitudesEn RSolicitudesEn = new ReporteSolicitudesEn();
//                        if (cboxEnvioA.Text == "RESGUARDO")
//                        {
//                            RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;

//                        }
//                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                        if (intOperacion == 6 || intOperacion == 7 || intOperacion ==8 )
//                        {


//                            ReportObject rptFechaInicioArea = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                            TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                            FechaInicioArea.Text = dtFechaInicioA.Text;

//                            ReportObject rptFechaTerminoArea = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                            TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                            FechaTerminoArea.Text = dtFechaTerminoA.Text;

//                        }
//                        else {
//                            ReportObject rptText10 = RSolicitudesEn.Section1.ReportObjects["Text10"];
//                            TextObject Text10 = (TextObject)rptText10;
//                            Text10.Text = "";

//                            ReportObject rptText12 = RSolicitudesEn.Section1.ReportObjects["Text12"];
//                            TextObject Text12 = (TextObject)rptText12;
//                            Text12.Text = "";

//                            ReportObject rptText14 = RSolicitudesEn.Section1.ReportObjects["Text14"];
//                            TextObject Text14 = (TextObject)rptText14;
//                            Text14.Text = "";

//                            ReportObject rptFechaInicioArea = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                            TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                            FechaInicioArea.Text = "";

//                            ReportObject rptFechaTerminoArea = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                            TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                            FechaTerminoArea.Text = "";
//                        }


//                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = "LISTADO DE ESCRITURAS EN " + strEnvio; ;


//                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                        TextObject Filtro = (TextObject)rptFiltro;
//                        Filtro.Text = strFiltro;

//                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
//                        crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    }
//                    else
//                    {

//                        ReporteSolicitudesEnviadas RSolicitudesEn = new ReporteSolicitudesEnviadas();

//                        if (cboxEnvioA.Text == "RESGUARDO" || cboxEnvioA.Text == "RESGUARDO-DELEGACION")
//                        {
//                            RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
//                        }


//                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);
//                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                        TextObject Total = (TextObject)rptTotal;
//                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

//                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = titulo;


//                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
//                        TextObject Filtro = (TextObject)rptFiltro;
//                        Filtro.Text = strFiltro;

//                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                        TextObject opUsuario = (TextObject)rpUsuario;
//                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
//                        crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    }

//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    //try
//                    //{
//                    //    ClsConfiguracion = new ClassConfiguracion();
//                    //    ClsConfiguracion.Cargar_Datos();
//                    //    con = new SqlConnection();
//                    //    cmd = new SqlCommand();
//                    //    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                    //    cmd.Connection = con;
//                    //    con.Open();
//                    //    // Registrar las escrituras como empaquetada paqenv = 1
//                    //    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en " + strEnvio + "',NULL)";
//                    //    cmd.CommandText = str;
//                    //    cmd.ExecuteNonQuery();
//                    //    con.Close();
//                    //}
//                    //catch { }
//                    window2.ShowDialog();

//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }


//        void ResumenPorMesRecibidas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "select * from SF_@RecibidasxMes(" + txtAño.Text + ")";
//                    cmd.CommandText = str;

//                    //cmd.CommandType = CommandType.StoredProcedure;
//                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS RECIBIDAS RESUMIDAS POR MES EN EL " + txtAño.Text;
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }

//        void ResumenPorMesRecibidasPrimeraVez()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "select * from SF_@RecibidasxMesPrimeraVez(" + txtAño.Text + ")";
//                    cmd.CommandText = str;

//                    //cmd.CommandType = CommandType.StoredProcedure;
//                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS RECIBIDAS RESUMIDAS POR MES EN EL " + txtAño.Text;
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }    


//        void ResumenEscriturasAprobadasJurPorMes()
          
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "select * from dbo.SF_@AprobadasJuridicoxMes(" + txtAño.Text + ")";
//                    cmd.CommandText = str;

//                    //cmd.CommandType = CommandType.StoredProcedure;
//                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));
                  

//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                   


//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS APROBADAS JURIDICO RESUMIDAS POR MES EN EL "+txtAño.Text;
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }    
//        void ResumenPorMes()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "select * from dbo.SF_@FinalizadasxMes("+txtAño.Text+")";
//                    cmd.CommandText = str;

//                    //cmd.CommandType = CommandType.StoredProcedure;
//                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));
                  

//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                   


//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS FINALIZADAS RESUMIDAS POR MES EN EL "+txtAño.Text;
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }    
//        void ResumenEscriturasAprobadasJur()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo = "";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasAprobadasJuridico";
//                    cmd.CommandText = str;
                    
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE JURIDICO"));
//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));

//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    //ReportObject rptFecha1 = RSolicitudesEn.Section1.ReportObjects["Text12"];
//                    //TextObject Fecha1 = (TextObject)rptFecha1;
//                    //Fecha1.Text = "";

//                    //ReportObject rptFecha2 = RSolicitudesEn.Section1.ReportObjects["Text6"];
//                    //TextObject Fecha2 = (TextObject)rptFecha2;
//                    //Fecha2.Text = "";

//                    //ReportObject rptFecha3 = RSolicitudesEn.Section1.ReportObjects["Text10"];
//                    //TextObject Fecha3 = (TextObject)rptFecha3;
//                    //Fecha3.Text = "";

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtpFechaInicioG.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtpFechaTerminoG.Text;


//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS APROBADAS POR JURIDICO";
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }    
//        void ResumenEscriturasEn()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    string reporteTitulo="";
//                    string str = "";
//                    Window2 window2 = new Window2();
//                    WindowsFormsHost host = new WindowsFormsHost();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    DataSet dsEscriturasEN = new DataSet();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    dsEscriturasEN.Clear();
//                    str = "SP_ResumenEscriturasEnActual1";
//                    cmd.CommandText = str;
//                    cmd.CommandType = CommandType.StoredProcedure;
//                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
//                    if (rbFechaA.IsChecked==false)
//                    {
//                        dtFechaInicioA.Text = "14-05-2012";
//                        dtFechaTerminoA.Text = DateTime.Today.ToString();
//                    }

//                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioA.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoA.Text)));
//                    cmd.Parameters.Add(new SqlParameter("@fecha", rbFechaA.IsChecked));
                 
              
//                    cmd.CommandTimeout = 0;

//                    ad.SelectCommand = cmd;
//                    con.ConnectionString = cadena_conexion;
//                    cmd.Connection = con;
//                    con.Open();

//                    ad.Fill(dsEscriturasEN);
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                    ReporteResumen RSolicitudesEn = new ReporteResumen();
//                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                    //ReportObject rptFecha1 = RSolicitudesEn.Section1.ReportObjects["Text12"];
//                    //TextObject Fecha1 = (TextObject)rptFecha1;
//                    //Fecha1.Text = "";

//                    //ReportObject rptFecha2 = RSolicitudesEn.Section1.ReportObjects["Text6"];
//                    //TextObject Fecha2 = (TextObject)rptFecha2;
//                    //Fecha2.Text = "";

//                    //ReportObject rptFecha3 = RSolicitudesEn.Section1.ReportObjects["Text10"];
//                    //TextObject Fecha3 = (TextObject)rptFecha3;
//                    //Fecha3.Text = "";

//                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicio = (TextObject)rptFechaInicio;
//                    FechaInicio.Text = dtFechaInicioA.Text;

//                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTermino = (TextObject)rptFechaTermino;
//                    FechaTermino.Text = dtFechaTerminoA.Text;


//                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
//                    TextObject op = (TextObject)rptObject;
//                    op.Text = "LISTADO ESCRITURAS EN " + strEnvio;
//                    reporteTitulo = op.Text;

//                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//                    crystalReportViewer2.ReportSource = RSolicitudesEn;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }    
//        public void PorArea ()
//        {
//            try
//            { 
//             this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//            ReporteSolicitudes objRpt = new ReporteSolicitudes();
//            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//            Window2 window2 = new Window2();
//            string str;
//            string reporteTitulo = "";
//            strOperacion=cboxEstatus.Text;
//            if (rbSolicitudesAprobadas.IsChecked == true )
//            {
//                strOperacion = "APROBADOS";
//                tipoUsuarioReporte = 58;
//            } 
           
           
//            if(strOperacion=="PENDIENTES" && cboxArea.Text=="JURIDICO")
//            {
//                strOperacion="POR APROBAR";
//            }

//             if (cboxEstatus.Text == "PARA REVISIÓN")
//            {
//                strOperacion = "DEVUELTOS";
//            }

//             if (cboxEstatus.Text == "APROBADAS")
//             {
//                 strOperacion = "APROBADOS";
//             }

//             if (cboxEstatus.Text == "FINALIZADAS")
//            {
//                strOperacion = "FINALIZADOS";
//            }
//             if (cboxEstatus.Text == "EN PAUSA Y/O DEVUELTAS")
//            {
//                strOperacion = "DETENIDOS";
//            }
//             if (cboxEstatus.Text == "APROBADAS POR DELEGACION-SIN FINALIZAR" || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
//             {
//                 tipoUsuarioReporte = 58;
//                 strOperacion = "VOBODEL_SINFINALIZAR";
//             }
             
           

//            WindowsFormsHost host = new WindowsFormsHost();

//            DataSet ds = new DataSet();
//            SqlCommand cmd = new SqlCommand();
//            SqlConnection con = new SqlConnection();

//            SqlDataAdapter ad = new SqlDataAdapter();

//            str = "SP_ImprimirSolicitudes1";
//            cmd.CommandType = CommandType.StoredProcedure;

//            cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
//            //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
//            //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
//            cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
//            cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
//            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
//            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
//            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
//            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
//            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


//            cmd.CommandText = str;

//            ad.SelectCommand = cmd;

//            con.ConnectionString = cadena_conexion;

//            cmd.Connection = con;
//            con.Open();


//            ad.Fill(ds);
//            objRpt.SetDataSource(ds.Tables[0]);

//            if (tipoUsuarioReporte == 58)
//            {
//                ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = "AREA: DELEGACION";
//            }
//            if (tipoUsuarioReporte == 59)
//            {
//                ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = "AREA: TECNICA";
//            }
//            if (tipoUsuarioReporte == 60)
//            {
//                ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = "AREA: FINANZAS";
//            }
//            if (tipoUsuarioReporte == 61)
//            {
//                ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                TextObject op = (TextObject)rptObject;
//                op.Text = "AREA: JURIDICO";
//            }


//            ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
//            TextObject opTitulo = (TextObject)rptObjectTitulo;
//            if (strOperacion == "POR APROBAR")
//            { strOperacion = "PENDIENTES"; }

//            else if (strOperacion == "DEVOLUCIONES")
//            {
                
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";
//            }
//           else if (strOperacion == "DETENIDOS")
//            {
               
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA EN PAUSA Y/O DEVUELTAS";
//            }
//            else if (strOperacion == "DEVUELTOS")
//            {
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA PARA REVISIÓN";
//                 reporteTitulo=opTitulo.Text;
//            }

//            else if (strOperacion == "FINALIZADOS")
//            {
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA FINALIZADAS";
//                reporteTitulo = opTitulo.Text;
//            }
//            else if (strOperacion == "APROBADOS")
//            {
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA APROBADAS";
//                reporteTitulo = opTitulo.Text;
//            }
//            if (strOperacion == "VOBODEL_SINFINALIZAR")
//            {
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CON VOBO DE DELEGACION SIN FINALIZAR";
             
//               // opTitulo.Text = strOperacion;
//            }
//            else
//            {
//                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA " + strOperacion;
             
//               // opTitulo.Text = strOperacion;
//            }
           
//            reporteTitulo=opTitulo.Text;
//            ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
//            TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//            FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

//            ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
//            TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//            FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

//            ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
//            TextObject Total = (TextObject)rptTotal;
//            Total.Text = ds.Tables[0].Rows.Count.ToString();

//            ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
//            TextObject opUsuario = (TextObject)rpUsuario;
//            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

//            crystalReportViewer2.ReportSource = objRpt;
//            host.Child = crystalReportViewer2;
//            window2.Master.Children.Add(host);
//            try
//            {
//                ClsConfiguracion = new ClassConfiguracion();
//                ClsConfiguracion.Cargar_Datos();
//                con = new SqlConnection();
//                cmd = new SqlCommand();
//                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                cmd.Connection = con;
//                con.Open();
//                // Registrar las escrituras como empaquetada paqenv = 1
//                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte " + reporteTitulo + "',NULL)";
//                cmd.CommandText = str;
//                cmd.ExecuteNonQuery();
//                con.Close();
//            }
//            catch { }
//            window2.ShowDialog(); 
//                    stpMensaje.Children.Remove(uc_image);
//                });      }
        
//        catch (Exception error)
//                {
//                    MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//                }

//}
//        public void SolicitudesCapturadas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    ReporteSolicitudes objRpt = new ReporteSolicitudes();
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//                    Window2 window2 = new Window2();
//                    string str;
//                    strOperacion = cboxEstatus.Text;                  
//                    WindowsFormsHost host = new WindowsFormsHost();

//                    DataSet ds = new DataSet();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    str = "SP_DatosSolicitudesCapturadas";
//                    cmd.CommandType = CommandType.StoredProcedure;

                  
//                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
//                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
//                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
//                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
//                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
//                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
//                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


//                    cmd.CommandText = str;

//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;

//                    cmd.Connection = con;
//                    con.Open();


//                    ad.Fill(ds);
//                    objRpt.SetDataSource(ds.Tables[0]);

//                    if (tipoUsuarioReporte == 58)
//                    {
//                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = "AREA: DELEGACION";
//                    }
                   

//                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
//                    TextObject opTitulo = (TextObject)rptObjectTitulo;
//                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CAPTURADAS";

//                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                    FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

//                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                    FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

//                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = ds.Tables[0].Rows.Count.ToString();

//                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length-4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                    crystalReportViewer2.ReportSource = objRpt;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes capturasdas',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }

//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }

//        public void SolicitudesVencidas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    ReporteSolicitudesVencidas objRpt = new ReporteSolicitudesVencidas();
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//                    Window2 window2 = new Window2();
//                    string str;
//                    strOperacion = cboxEstatus.Text;
//                    WindowsFormsHost host = new WindowsFormsHost();

//                    DataSet ds = new DataSet();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    str = "SP_DatosSolicitudesVencidas";
//                    cmd.CommandType = CommandType.StoredProcedure;


//                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
//                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
//                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
//                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
//                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
//                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
//                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


//                    cmd.CommandText = str;

//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;

//                    cmd.Connection = con;
//                    con.Open();


//                    ad.Fill(ds);
//                    objRpt.SetDataSource(ds.Tables[0]);

//                    if (tipoUsuarioReporte == 58)
//                    {
//                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                        TextObject op = (TextObject)rptObject;
//                        op.Text = "AREA: DELEGACION";
//                    }


//                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
//                    TextObject opTitulo = (TextObject)rptObjectTitulo;
//                    opTitulo.Text = "LISTADO DE ESCRITURAS VENCIDAS";

//                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                    FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

//                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                    FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

//                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = ds.Tables[0].Rows.Count.ToString();

//                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                    crystalReportViewer2.ReportSource = objRpt;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes capturasdas',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }

//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }

//        public void SolicitudesRecibidasExpPrimeraVez()
//        {
//            try
//            {
//                string titulo = "";
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    if (tipoUsuario == 58)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
//                    }
//                    else if (tipoUsuario == 59)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
//                    }
//                    else if (tipoUsuario == 60)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
//                    }
//                    if (tipoUsuario == 61)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
//                    }


//                    ReporteSolicitudesRecibidasExp objRpt = new ReporteSolicitudesRecibidasExp();
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//                    Window2 window2 = new Window2();
//                    string str;
//                    strOperacion = cboxEstatus.Text;
//                    WindowsFormsHost host = new WindowsFormsHost();

//                    DataSet ds = new DataSet();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    str = "SP_DatosSolicitudesRecExpPrimeraVez";
//                    cmd.CommandType = CommandType.StoredProcedure;


//                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
//                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
//                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioG.Text));
//                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoG.Text));
//                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
//                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
//                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


//                    cmd.CommandText = str;

//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;

//                    cmd.Connection = con;
//                    con.Open();


//                    ad.Fill(ds);
//                    objRpt.SetDataSource(ds.Tables[0]);

//                    //if (tipoUsuarioReporte == 58)
//                    //{
//                    //    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                    //    TextObject op = (TextObject)rptObject;
//                    //    op.Text = "AREA: DELEGACION";
//                    //}


//                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
//                    TextObject opTitulo = (TextObject)rptObjectTitulo;
//                    opTitulo.Text = titulo;
//                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                    FechaInicioArea.Text = dtpFechaInicioG.Text; ;

//                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                    FechaTerminoArea.Text = dtpFechaTerminoG.Text; ;

//                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = ds.Tables[0].Rows.Count.ToString();

//                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                    crystalReportViewer2.ReportSource = objRpt;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes recibidas area juridica(exp)',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }

//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }
//        public void SolicitudesRecibidasExp()
//        {
//            try
//            {
//                string titulo="";
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {
//                    if (tipoUsuario == 58)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
//                    }
//                    else if (tipoUsuario == 59)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
//                    }
//                    else if (tipoUsuario == 60)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
//                    }
//                    if (tipoUsuario == 61)
//                    {
//                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
//                    }


//                    ReporteSolicitudesRecibidasExp objRpt = new ReporteSolicitudesRecibidasExp();
//                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

//                    Window2 window2 = new Window2();
//                    string str;
//                    strOperacion = cboxEstatus.Text;
//                    WindowsFormsHost host = new WindowsFormsHost();

//                    DataSet ds = new DataSet();
//                    SqlCommand cmd = new SqlCommand();
//                    SqlConnection con = new SqlConnection();
//                    SqlDataAdapter ad = new SqlDataAdapter();
//                    str = "SP_DatosSolicitudesRecExp";
//                    cmd.CommandType = CommandType.StoredProcedure;


//                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
//                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
//                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioG.Text));
//                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoG.Text));
//                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
//                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
//                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
//                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
//                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


//                    cmd.CommandText = str;

//                    ad.SelectCommand = cmd;

//                    con.ConnectionString = cadena_conexion;

//                    cmd.Connection = con;
//                    con.Open();


//                    ad.Fill(ds);
//                    objRpt.SetDataSource(ds.Tables[0]);

//                    //if (tipoUsuarioReporte == 58)
//                    //{
//                    //    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
//                    //    TextObject op = (TextObject)rptObject;
//                    //    op.Text = "AREA: DELEGACION";
//                    //}


//                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
//                    TextObject opTitulo = (TextObject)rptObjectTitulo;
//                    opTitulo.Text = titulo;
//                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
//                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
//                    FechaInicioArea.Text = dtpFechaInicioG.Text; ;

//                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
//                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
//                    FechaTerminoArea.Text = dtpFechaTerminoG.Text; ;

//                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
//                    TextObject Total = (TextObject)rptTotal;
//                    Total.Text = ds.Tables[0].Rows.Count.ToString();

//                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
//                    TextObject opUsuario = (TextObject)rpUsuario;
//                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                    crystalReportViewer2.ReportSource = objRpt;
//                    host.Child = crystalReportViewer2;
//                    window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes recibidas area juridica(exp)',NULL)";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                    window2.ShowDialog();
//                    stpMensaje.Children.Remove(uc_image);
//                });
//            }

//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }

//        }
//        void SP_ReporteEscriturasEnTramitesAreas()
//        {
//            try
//            {
//                this.Dispatcher.Invoke((ThreadStart)delegate
//                {

//                    //if (cboxAreaSol.SelectedIndex > 0)
//                    //{
//                        strEnvioSol = cboxAreaSol.Text;
//                    //}

                   


//                     string titulo = "LISTADO DE SOLICITUDES DE ESCRITURAS QUE ESTAN EN TRAMITE  EN EL ÁREA " + strEnvioSol;

//                     int iddelegacion = Convert.ToInt16(cboxDelegacionArea.SelectedValue);

//                     Window2 window2 = new Window2();
//                     WindowsFormsHost host = new WindowsFormsHost();
//                     SqlCommand cmd = new SqlCommand();
//                     SqlConnection con = new SqlConnection();
//                     DataSet dsEscriturasEN = new DataSet();
//                     SqlDataAdapter ad = new SqlDataAdapter();
//                     dsEscriturasEN.Clear();

//                     cmd.CommandText = "SP_ReporteEscriturasEnTramitesAreas";
//                     cmd.CommandType = CommandType.StoredProcedure;
//                     cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE " + strEnvioSol));
//                     cmd.Parameters.Add(new SqlParameter("@IDDELEGACION", iddelegacion));
//                     cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
//                     cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
//                     cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioArea.Text)));
//                     cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoArea.Text)));
//                     cmd.CommandTimeout = 0;
//                     ad.SelectCommand = cmd;
//                     con.ConnectionString = cadena_conexion;
//                     cmd.Connection = con;
//                     con.Open();

//                 ad.Fill(dsEscriturasEN);
//                 CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
//                 ReporteSolicitudes RSolicitudesEn = new ReporteSolicitudes();
//                 RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

//                 ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
//                 TextObject op = (TextObject)rptObject;
//                 op.Text = titulo;


//                 ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
//                 TextObject FechaInicio = (TextObject)rptFechaInicio;
//                 FechaInicio.Text = dtpFechaInicioG.Text;

//                 ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
//                 TextObject FechaTermino = (TextObject)rptFechaTermino;
//                 FechaTermino.Text = dtpFechaTerminoG.Text;

//                 ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
//                 TextObject opUsuario = (TextObject)rpUsuario;
//                 opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


//                 ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
//                 TextObject Total = (TextObject)rptTotal;
//                 Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();
//                 crystalReportViewer2.ReportSource = RSolicitudesEn;
//                 host.Child = crystalReportViewer2;
//                 window2.Master.Children.Add(host);
//                    try
//                    {
//                        ClsConfiguracion = new ClassConfiguracion();
//                        ClsConfiguracion.Cargar_Datos();
//                        con = new SqlConnection();
//                        cmd = new SqlCommand();
//                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
//                        cmd.Connection = con;
//                        con.Open();
//                        // Registrar las escrituras como empaquetada paqenv = 1
//                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite por diferentes áreas!','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
//                        cmd.CommandText = str;
//                        cmd.ExecuteNonQuery();
//                        con.Close();
//                    }
//                    catch { }
//                   window2.ShowDialog();
//                   stpMensaje.Children.Remove(uc_image);
//                });
//            }
//            catch (Exception error)
//            {
//                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
//            }
//        }


//        private void rbFechaA_Checked(object sender, RoutedEventArgs e)
//        {
//            dtFechaInicioA.IsEnabled = true;
//            dtFechaTerminoA.IsEnabled = true;
//            dtFechaInicioA.Text = "14-05-2012";
//        }

//        private void rbFechaA_Unchecked(object sender, RoutedEventArgs e)
//        {
//            dtFechaInicioA.Text = "14-05-2012";
//            dtFechaInicioA.IsEnabled = false;
//            dtFechaTerminoA.IsEnabled = false;
//        }

//        private void chktodoslosenvios_Checked(object sender, RoutedEventArgs e)
//        {

//        }

//        private void chktodoslosenvios_Unchecked(object sender, RoutedEventArgs e)
//        {

//        }

//        private void rbDevueltosDelegacion_Checked(object sender, RoutedEventArgs e)
//        {
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Hidden;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Solcitudes de escritura canceladas";
//        }

//        private void rbRecExp_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;

//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;
//            groupBoxRecibidasExp.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            //rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Solicitudes Recibidas (Expedientes)";
//        }

//        private void rbRecExp2_Checked(object sender, RoutedEventArgs e)
//        {
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;
//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            //rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Solicitudes Recibidas (Expedientes)";
//        }

//        private void rbEscritruasEntregadasDel_Checked(object sender, RoutedEventArgs e)
//        {

//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Hidden;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte:Escrituras Entregadas";

//        }

//        private void rbVencidas_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            //rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Solicitudes Vencidas";

//        }

//        private void rbSolicitudesAprobadasSinFinalizar_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbSolicitudesCapturadas.IsChecked = false;
//            rbSolicitudesCapturadas2.IsChecked = false;
//            lblBarra.Content = "Reporte: Escrituras aprobadas sin Finalizar";
//        }

//        private void rbSolicitudesAprobadasSinFin_Checked(object sender, RoutedEventArgs e)
//        {
//               rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Visible;

//            rbCronologia.IsChecked = false;
//            //rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            lblBarra.Content = "Reporte: Escrituras aprobadas sin Finalizar";
//        }

//        private void rbSolicitudesCapturadas2_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            rbCronologiaTiempo.Visibility = Visibility.Hidden;
//            rbCronologiaSimple.Visibility = Visibility.Hidden;
//            rbDetallado.Visibility = Visibility.Visible;
//            rbGeneral.Visibility = Visibility.Hidden;

//            rbCronologia.IsChecked = false;
//            rbTramiteJuridico.IsChecked = false;
//            rbImpresas.IsChecked = false;
//            rbEnviadas.IsChecked = false;
//            rbRecibidas.IsChecked = false;
//            rbConFinca.IsChecked = false;
//            rbActualmenteEn.IsChecked = false;
//            rbActividades.IsChecked = false;
//            rbPorArea.IsChecked = false;
//            rbSolicitudesAprobadas.IsChecked = false;

//            lblBarra.Content = "Reporte: Escrituras capturadas";
//        }

        

//        private void rbSolicitudesEnDel_Checked(object sender, RoutedEventArgs e)
//        {
//            lblBarra.Content = "Reporte: Solicitudes de Escritura En:";
//        }

//        private void cboxAreaSol_SelectionChanged(object sender, SelectionChangedEventArgs e)
//        {

//        }

//        private void rbResumenEscriturasAprobadasJur_Checked(object sender, RoutedEventArgs e)
//        {
            
//        }

//        private void rbGeneralxMes_Checked(object sender, RoutedEventArgs e)
//        {
           
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;
//            rbGeneralR.IsChecked = false;

//            lblBarra.Content = lblBarra.Content + " > General Por Mes:";


//        }

//        private void rbResumenEscriturasAprobadasJur_Checked_1(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//            lblBarra.Content = "Reporte: Resumen de Escrituras Aprobadas-Juridico:";
//        }

//        private void rbGeneral_Unchecked(object sender, RoutedEventArgs e)
//        {

//        }

//        private void rbGeneralxMes_Unchecked(object sender, RoutedEventArgs e)
//        {

//        }

//        private void rbGeneralR_Checked(object sender, RoutedEventArgs e)
//        {
//            rbGeneralxMes.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbGeneralporMesR.IsChecked = false;
//            rbDetalladoR.IsChecked = false;

//            try
//            {
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
//            }
//            catch { }

//            lblBarra.Content = lblBarra.Content + " > General (Primera Vez)";
           
//        }


//        private void rbDetalladoR_Checked(object sender, RoutedEventArgs e)
//        {
//            rbGeneralxMes.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

//            rbGeneralporMesR.IsChecked = false;          
//            rbGeneralR.IsChecked = false;

//            try
//            {
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
//            }
//            catch { }

//            lblBarra.Content = lblBarra.Content + " > Detallado (Primera Vez)";
//        }

//        private void rbGeneralporMesR_Checked(object sender, RoutedEventArgs e)
//        {
//            rbGeneralxMes.IsChecked = false;
//            rbDetallado.IsChecked = false;
//            rbGeneral.IsChecked = false;

           
//            rbDetallado.IsChecked = false;
//            rbGeneralR.IsChecked = false;


//            try
//            {
//                if (lblBarra.Content.ToString().IndexOf(">") > 0)
//                {
//                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
//                }
//            }
//            catch { }
//            lblBarra.Content = lblBarra.Content + " > General Por Mes:";
//        }

//        private void radioButton3_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//        }

//        private void rbIndicadoresDetallado_Checked(object sender, RoutedEventArgs e)
//        {
//            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
//        }

        

       
//    }
    public partial class wAsistenteReportes : Window
    {
        UMensaje2 uc_image = new UMensaje2();
        //string strReporte = "";
        int intIdmunicipio = 0;
        int intIdDelegacion = 0;
        int intIdColonia = 0;
        int intOperacion = 0;
        int intTipoReporte = 0;
        string cadena_conexion = "";
        string strEnvio = "";
        public int tipoUsuario;
        public int tipoUsuarioReporte = 0;
        public int claveUsuario = 0;
        string strOperacion = "";
        int intLiberaciones = 0;
        string strEnvioSol = "";
        Boolean mostrar = false;
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public wAsistenteReportes()
        {

            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            gBienvenida.Visibility = Visibility.Visible;
            cmdAnterior.IsEnabled = false;
            rectangle1.Visibility = Visibility.Hidden;
            rectangle2.Visibility = Visibility.Hidden;


            ClsConfiguracion.Cargar_Datos();
            cadena_conexion = ClsConfiguracion.Cadena_conexion;
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;
            dtpFechaInicioArea.Text = "14/05/2012";



            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','','Accesó a la ventana de asisitente de reportes', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            ValidarPermisos();
        }


        void ValidarPermisos()
        {

            int clave_permiso;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            string str; str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + "and IdEstatus=0 order by idactividad asc";
            cmd.CommandText = str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            // cadenaConexion = ((Menu)this.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            lectura = cmd.ExecuteReader();
            bool continuar;
            continuar = lectura.HasRows;
            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);
                    switch (clave_permiso)
                    {


                        case 145:
                            rbRecExp.Visibility = Visibility.Visible;
                            rbRecExp2.Visibility = Visibility.Visible;
                            mostrar = true;
                            continuar = false;
                            break;
                        default:

                            rbRecExp.Visibility = Visibility.Hidden;
                            rbRecExp2.Visibility = Visibility.Hidden;
                            mostrar = false;
                            break;


                    }
                }

                else
                {
                    continuar = false;
                    break;
                }
            }


        }

        void LimpiarCampos()
        {
            lblBarra.Content = "";
            txtNumContrato.Text = "";
            txtOficio.Text = "";
            rbCronologiaTiempo.IsChecked = false;
            rbCronologiaSimple.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbSolicitudesAprobadas.IsChecked = false;
            rbSolicitudesAprobadasSinFinalizar.IsChecked = false;
            rbSolicitudesCapturadas.IsChecked = false;
            rbSolicitudesCapturadas2.IsChecked = false;
            rbCronologiaDel.IsChecked = false;
            rbActividadesUsuario.IsChecked = false;
            rbActividadesDel.IsChecked = false;
            rbRecExp.IsChecked = false;
            rbRecExp2.IsChecked = false;
            chkEntregadas.IsChecked = false;
            chkReporte.IsChecked = false;
            chkEntregadas.Visibility = Visibility.Hidden;
            chkReporte.Visibility = Visibility.Hidden;
            chktodoslosenvios.IsChecked = false;
            rbGeneralxMes.IsChecked = false;
            txtAño.Text = "";
            txtAño.Visibility = Visibility.Hidden;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            rbResumenEscriturasAprobadasJur.IsChecked = false;
            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
        }


        //BOTONES
        private void cmdSiguiente_Click(object sender, RoutedEventArgs e)
        {

            if (lblVista.Content.ToString() == "Bienvenida")
            {
                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;

                gTipoReporte.Visibility = Visibility.Hidden;

                gGenerar.Visibility = Visibility.Hidden;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;

                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
                {

                    gSeleccionReporteDel.Visibility = Visibility.Visible;
                    gSeleccionReporte.Visibility = Visibility.Hidden;
                    if (tipoUsuario == 59 || tipoUsuario == 60)
                    {
                        gboxListadosDelegacion.Visibility = Visibility.Hidden;

                        //valida si tiene el permiso para mostrar el listado de solicitudes recibidas(expedientes)
                        if (mostrar == false)
                        {
                            gboxListadosFinanzasTecnica.Visibility = Visibility.Hidden;
                        }
                        else { gboxListadosFinanzasTecnica.Visibility = Visibility.Visible; }

                    }
                    else
                    {
                        gboxListadosDelegacion.Visibility = Visibility.Visible;
                        gboxListadosFinanzasTecnica.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    gSeleccionReporteDel.Visibility = Visibility.Hidden;
                    gSeleccionReporte.Visibility = Visibility.Visible;
                }

                rbCronologia.IsChecked = false;
                rbTramiteJuridico.IsChecked = false;
                rbImpresas.IsChecked = false;
                rbEnviadas.IsChecked = false;
                rbRecibidas.IsChecked = false;
                rbConFinca.IsChecked = false;
                rbGeneralxMes.IsChecked = false;
                rbActualmenteEn.IsChecked = false;
                rbActividades.IsChecked = false;
                rbGeneralporMesR.IsChecked = false;
                rbDetalladoR.IsChecked = false;
                rbGeneralR.IsChecked = false;
                rbResumenEscriturasAprobadasJur.IsChecked = false;


                lblVista.Content = "1.- Seleccion de Reporte";
                lblSeleccionReporte.FontWeight = FontWeights.Bold;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Normal;
                cmdAnterior.IsEnabled = true;


            }
            else if (lblVista.Content.ToString() == "1.- Seleccion de Reporte")
            {
                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
                {

                    if (tipoUsuario == 58)
                    {
                        if (rbCronologiaDel.IsChecked == false && rbActividadesDel.IsChecked == false && rbSolicitudesCapturadas.IsChecked == false && rbSolicitudesAprobadas.IsChecked == false && rbSolicitudesAprobadasSinFinalizar.IsChecked == false && rbCronologia.IsChecked == false && rbActividadesDel.IsChecked == false && rbSolicitudesCanceladas.IsChecked == false && rbEscritruasEntregadasDel.IsChecked == false && rbSolicitudesEnDel.IsChecked == false)
                        {
                            MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    else
                    {
                        if (rbCronologiaDel.IsChecked == false && rbActividadesDel.IsChecked == false && rbRecExp2.IsChecked == false)
                        {
                            MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                }
                else
                {
                    if (rbCronologia.IsChecked == false && rbActividades.IsChecked == false && rbTramiteJuridico.IsChecked == false
                        && rbImpresas.IsChecked == false && rbEnviadas.IsChecked == false && rbRecibidas.IsChecked == false
                        && rbConFinca.IsChecked == false && rbActualmenteEn.IsChecked == false && rbActividades.IsChecked == false
                        && rbPorArea.IsChecked == false && rbDevueltosDelegacion.IsChecked == false && rbRecExp.IsChecked == false
                        && rbVencidas.IsChecked == false && rbSolicitudesAprobadasSinFin.IsChecked == false && rbSolicitudesCapturadas2.IsChecked == false
                        && rbResumenEscriturasAprobadasJur.IsChecked == false && rbListado69.IsChecked == false)
                    {
                        MessageBox.Show("Por favor seleccione un reporte", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                }


                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Visible;
                gGenerar.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;




                lblVista.Content = "2.-Tipo Reporte";

                rbGeneralporMesR.IsChecked = false;
                rbDetalladoR.IsChecked = false;
                rbGeneralR.IsChecked = false;

                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Bold;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Normal;
                cmdAnterior.IsEnabled = true;

                if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked == true)
                {
                    rbActividadesUsuario.Visibility = Visibility.Visible;
                    rbActividadesUsuario.IsChecked = true;
                }
                else
                {
                    rbGeneralxMes.IsChecked = false;
                    rbCronologiaSimple.IsChecked = false;
                    rbCronologiaTiempo.IsChecked = false;

                    rbActividadesUsuario.IsChecked = false;
                    rbActividadesUsuario.Visibility = Visibility.Hidden;



                    rbGeneral.IsChecked = false;
                    rbDetallado.IsChecked = false;
                    if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbVencidas.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
                    {
                        rbDetallado.IsChecked = true;
                        rbGeneral.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                    }
                    else if (rbEnviadas.IsChecked == true)
                    {
                        intTipoReporte = 5;
                        rbDetallado.IsChecked = false;
                    }
                    else if (rbRecibidas.IsChecked == true)
                    {
                        intTipoReporte = 6;
                        rbDetallado.IsChecked = false;
                    }
                    else if (rbSolicitudesEnDel.IsChecked == true)
                    {
                        rbDetallado.IsChecked = false;
                        rbGeneral.Visibility = Visibility.Hidden;
                    }
                    else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
                    {
                        //rbGeneral.IsChecked = true;
                        rbGeneral.Visibility = Visibility.Visible;
                        rbGeneralxMes.Visibility = Visibility.Visible;
                        rbDetallado.Visibility = Visibility.Hidden;
                    }
                    else if (rbConFinca.IsChecked == true)
                    {
                        rbGeneralxMes.Visibility = Visibility.Visible;
                    }
                    else if (rbRecExp.IsChecked == true)
                    {

                        rbGeneralxMes.Visibility = Visibility.Visible;
                    }
                    else if (rbListado69.IsChecked == true)
                    {

                        rbDetallado.IsChecked = false;
                        rbGeneral.Visibility = Visibility.Hidden;
                    }

                    else
                    {
                        intTipoReporte = 0;
                        rbDetallado.IsChecked = false;
                    }
                }



            }

            else if (lblVista.Content.ToString() == "2.-Tipo Reporte")
            {

                if (rbCronologiaTiempo.IsChecked == false && rbCronologiaSimple.IsChecked == false && rbGeneral.IsChecked == false && rbDetallado.IsChecked == false && rbActividadesUsuario.IsChecked == false && rbGeneralxMes.IsChecked == false && rbGeneralporMesR.IsChecked == false && rbDetalladoR.IsChecked == false && rbGeneralR.IsChecked == false)
                {
                    MessageBox.Show("Por favor seleccione el tipo de reporte que desea", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                lblVista.Content = "3.- Filtros de Información";
                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Bold;
                lblGenerar.FontWeight = FontWeights.Normal;
                cmdAnterior.IsEnabled = true;

                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;
                gGenerar.Visibility = Visibility.Hidden;

                cmdAnterior.IsEnabled = true;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;

                rbFechaA.IsChecked = false;
                chkMunicipioA.IsChecked = false;
                chkColoniaA.IsChecked = false;
                dtFechaTerminoA.IsEnabled = false;
                dtFechaInicioA.IsEnabled = false;

                if (rbCronologia.IsChecked == true || rbCronologiaDel.IsChecked == true)
                {
                    txtNumContrato.Text = "";
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Visible;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    txtAño.Visibility = Visibility.Hidden;
                    rbGeneralxMes.Visibility = Visibility.Hidden;
                    lblAño.Visibility = Visibility.Hidden;
                }
                else if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked == true)
                {
                    txtUsuario.Text = "";
                    txtNumContrato.Text = "";
                    dtpFechaInicio.Text = "14/05/2012";
                    dtpFechaTermino.Text = DateTime.Now.ToString();

                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Visible;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    txtAño.Visibility = Visibility.Hidden;
                    rbGeneralxMes.Visibility = Visibility.Hidden;
                    lblAño.Visibility = Visibility.Hidden;


                }
                else if (rbSolicitudesEnDel.IsChecked == true)
                {


                    cboxArea.SelectedIndex = -1;
                    lblEstatus.Visibility = Visibility.Hidden;
                    cboxAreaSol.Visibility = Visibility.Hidden;
                    cboxEstatus.SelectedIndex = -1;
                    cboxEstatus.Visibility = Visibility.Hidden;
                    cboxAreaSol.Visibility = Visibility.Visible;
                    chkDelegacionPorArea.IsChecked = false;
                    chkMunicipioArea.IsChecked = false;
                    chkColoniaArea.IsChecked = false;

                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                    txtAño.Visibility = Visibility.Hidden;
                    rbGeneralxMes.Visibility = Visibility.Hidden;
                    lblAño.Visibility = Visibility.Hidden;

                }
                else if (rbTramiteJuridico.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;

                    if (rbGeneral.IsChecked == true || rbGeneralR.IsChecked == true)
                    {
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        dtpFechaInicioG.Visibility = Visibility.Visible;
                        dtpFechaTerminoG.Visibility = Visibility.Visible;
                        label14.Visibility = Visibility.Visible;
                        label15.Visibility = Visibility.Visible;

                    }
                    else if (rbGeneralxMes.IsChecked == true || rbGeneralporMesR.IsChecked == true)
                    {
                        txtAño.Text = "";
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;


                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        dtpFechaInicioG.Visibility = Visibility.Hidden;
                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;
                        textBlock7.Visibility = Visibility.Hidden;
                        label14.Visibility = Visibility.Hidden;
                        label15.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Visible;
                        rbGeneralxMes.Visibility = Visibility.Visible;
                        lblAño.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        dtpFechaInicioG.Visibility = Visibility.Visible;
                        dtpFechaTerminoG.Visibility = Visibility.Visible;
                        label14.Visibility = Visibility.Visible;
                        label15.Visibility = Visibility.Visible;
                        chkMunicipioG.Visibility = Visibility.Visible;
                        cboxMunicipioG.Visibility = Visibility.Visible;
                        chkColoniaG.Visibility = Visibility.Visible;
                        cboxColoniaG.Visibility = Visibility.Visible;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }
                }
                else if (rbImpresas.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;

                    chkMunicipio.IsChecked = false;


                    if (rbGeneral.IsChecked == true)
                    {
                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                        dtpFechaInicioG.Visibility = Visibility.Visible;
                        dtpFechaTerminoG.Visibility = Visibility.Visible;
                        label14.Visibility = Visibility.Visible;
                        label15.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        chkMunicipioG.Visibility = Visibility.Visible;
                        cboxMunicipioG.Visibility = Visibility.Visible;
                        chkColoniaG.Visibility = Visibility.Visible;
                        cboxColoniaG.Visibility = Visibility.Visible;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }



                }
                else if (rbConFinca.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    chkEntregadas.IsChecked = false;
                    chkEntregadas.Visibility = Visibility.Visible;
                    chkReporte.IsChecked = false;
                    chkReporte.Visibility = Visibility.Visible;

                    if (rbGeneral.IsChecked == true)
                    {
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;

                    }
                    if (rbGeneralxMes.IsChecked == true)
                    {
                        txtAño.Text = "";
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;


                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        dtpFechaInicioG.Visibility = Visibility.Hidden;
                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;
                        textBlock7.Visibility = Visibility.Hidden;
                        label14.Visibility = Visibility.Hidden;
                        label15.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        chkMunicipioG.IsChecked = false;
                        chkColonia.IsChecked = false;
                        chkMunicipioG.Visibility = Visibility.Visible;
                        cboxMunicipioG.Visibility = Visibility.Visible;
                        chkColoniaG.Visibility = Visibility.Visible;
                        cboxColoniaG.Visibility = Visibility.Visible;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }

                }
                else if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true)
                {
                    rbFecha.IsChecked = false;
                    chkMunicipio.IsChecked = false;
                    chkColonia.IsChecked = false;
                    rbFechaA.IsChecked = false;
                    chkMunicipioA.IsChecked = false;
                    chkColoniaA.IsChecked = false;
                    dtFechaTerminoA.IsEnabled = false;
                    dtFechaInicioA.IsEnabled = false;

                    dtpFechaInicio.Text = "14/05/2012";
                    dtpFechaTermino.Text = DateTime.Now.ToString();
                    rbOficio.IsChecked = false;
                    rbFecha.IsChecked = false;
                    chkMunicipio.IsChecked = false;
                    chkColonia.IsChecked = false;
                    txtOficio.Text = "";
                    cargarEnvio();

                    if (rbEnviadas.IsChecked == true)
                    {
                        cboxEnvio.Items.Add("RESGUARDO");
                        cboxEnvio.Items.Add("RESGUARDO-JURIDICO INTERNO");

                    }



                    if (rbGeneral.IsChecked == true)
                    {
                        if (rbEnviadas.IsChecked == true)
                        {
                            cboxEnviosGral.Items.Add("RESGUARDO");



                        }

                        gFiltros.Visibility = Visibility.Hidden;
                        gFiltrosCronologia.Visibility = Visibility.Hidden;
                        gFiltrosEnviadas.Visibility = Visibility.Visible;
                        gFiltroUsuario.Visibility = Visibility.Hidden;
                        cboxEnviosGral.SelectedIndex = 0;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        gFiltros.Visibility = Visibility.Visible;
                        gFiltrosCronologia.Visibility = Visibility.Hidden;
                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
                        gFiltroUsuario.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;

                    }
                }
                else if (rbActualmenteEn.IsChecked == true)
                {

                    rbFecha.IsChecked = false;
                    chkMunicipio.IsChecked = false;
                    chkColonia.IsChecked = false;
                    rbFechaA.IsChecked = false;
                    chkMunicipioA.IsChecked = false;
                    chkColoniaA.IsChecked = false;
                    dtFechaTerminoA.IsEnabled = false;
                    dtFechaInicioA.IsEnabled = false;

                    cargarEnvio();
                    cboxEnvioA.Items.Add("RESGUARDO-DELEGACION");

                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Visible;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;


                    if (rbGeneral.IsChecked == true)
                    {
                        chkMunicipioA.Visibility = Visibility.Hidden;
                        cboxMunicipioA.Visibility = Visibility.Hidden;
                        chkColoniaA.Visibility = Visibility.Hidden;
                        cboxColoniaA.Visibility = Visibility.Hidden;
                        chkNotarioA.Visibility = Visibility.Hidden;
                        cboxNotarioA.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;

                    }
                    else
                    {
                        chkMunicipioA.Visibility = Visibility.Visible;
                        cboxMunicipioA.Visibility = Visibility.Visible;
                        chkColoniaA.Visibility = Visibility.Visible;
                        cboxColoniaA.Visibility = Visibility.Visible;
                        chkNotarioA.Visibility = Visibility.Hidden;
                        cboxNotarioA.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;

                    }
                }
                else if (rbPorArea.IsChecked == true)
                {
                    cboxArea.SelectedIndex = -1;
                    cboxEstatus.SelectedIndex = -1;
                    chkDelegacionPorArea.IsChecked = false;
                    chkMunicipioArea.IsChecked = false;
                    chkColoniaArea.IsChecked = false;

                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                    txtAño.Visibility = Visibility.Hidden;
                    rbGeneralxMes.Visibility = Visibility.Hidden;
                    lblAño.Visibility = Visibility.Hidden;


                }
                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
                {


                    //gFiltros.Visibility = Visibility.Hidden;
                    //gFiltrosCronologia.Visibility = Visibility.Hidden;
                    //gFiltrosGeneral.Visibility = Visibility.Visible;
                    //gFiltroUsuario.Visibility = Visibility.Hidden;
                    //gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    //gFiltrosEn.Visibility = Visibility.Hidden;
                    //gFiltrosPorArea.Visibility = Visibility.Hidden;
                    //chkMunicipioG.Visibility = Visibility.Hidden;
                    //chkColoniaG.Visibility = Visibility.Hidden;
                    //cboxMunicipioG.Visibility = Visibility.Hidden;
                    //cboxColoniaG.Visibility = Visibility.Hidden;
                    //txtAño.Visibility = Visibility.Hidden;
                    //lblAño.Visibility = Visibility.Hidden;


                    if (rbGeneral.IsChecked == true)
                    {
                        gFiltros.Visibility = Visibility.Hidden;
                        gFiltrosCronologia.Visibility = Visibility.Hidden;
                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        gFiltroUsuario.Visibility = Visibility.Hidden;
                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
                        gFiltrosEn.Visibility = Visibility.Hidden;
                        gFiltrosPorArea.Visibility = Visibility.Hidden;
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                        label14.Visibility = Visibility.Visible;
                        label15.Visibility = Visibility.Visible;
                        dtpFechaInicioG.Visibility = Visibility.Visible;
                        dtpFechaTerminoG.Visibility = Visibility.Visible;

                    }
                    else if (rbGeneralxMes.IsChecked == true)
                    {
                        txtAño.Text = "";
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;


                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        dtpFechaInicioG.Visibility = Visibility.Hidden;
                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkReporte.Visibility = Visibility.Hidden;
                        textBlock7.Visibility = Visibility.Hidden;
                        label14.Visibility = Visibility.Hidden;
                        label15.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Visible;
                        rbGeneralxMes.Visibility = Visibility.Visible;
                        lblAño.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        gFiltros.Visibility = Visibility.Hidden;
                        gFiltrosCronologia.Visibility = Visibility.Hidden;
                        gFiltrosGeneral.Visibility = Visibility.Visible;
                        gFiltroUsuario.Visibility = Visibility.Hidden;
                        gFiltrosEnviadas.Visibility = Visibility.Hidden;
                        gFiltrosEn.Visibility = Visibility.Hidden;
                        gFiltrosPorArea.Visibility = Visibility.Hidden;
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }



                }
                else if (rbSolicitudesCapturadas2.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true || rbVencidas.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
                {

                    // intIdDelegacion=ClsConfiguracion.iddelegacion;
                    rbGeneral.Visibility = Visibility.Hidden;
                    cboxArea.SelectedIndex = -1;
                    cboxEstatus.SelectedIndex = -1;
                    chkDelegacionPorArea.IsChecked = false;
                    chkMunicipioArea.IsChecked = false;
                    chkColoniaArea.IsChecked = false;
                    cboxArea.Visibility = Visibility.Hidden;
                    cboxEstatus.Visibility = Visibility.Hidden;
                    lblEstatus.Visibility = Visibility.Hidden;
                    lblArea.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                }
                else if (rbSolicitudesAprobadas.IsChecked == true)
                {
                    // intIdDelegacion = ClsConfiguracion.iddelegacion;
                    rbGeneral.Visibility = Visibility.Hidden;
                    cboxArea.SelectedIndex = -1;
                    cboxEstatus.SelectedIndex = -1;
                    chkDelegacionPorArea.IsChecked = false;
                    chkMunicipioArea.IsChecked = false;
                    chkColoniaArea.IsChecked = false;
                    cboxArea.Visibility = Visibility.Hidden;
                    cboxEstatus.Visibility = Visibility.Hidden;
                    lblEstatus.Visibility = Visibility.Hidden;
                    lblArea.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                }
                else if (rbSolicitudesAprobadasSinFinalizar.IsChecked == true)
                {
                    // intIdDelegacion = ClsConfiguracion.iddelegacion;
                    rbGeneral.Visibility = Visibility.Hidden;
                    cboxArea.SelectedIndex = -1;
                    cboxEstatus.SelectedIndex = -1;
                    chkDelegacionPorArea.IsChecked = false;
                    chkMunicipioArea.IsChecked = false;
                    chkColoniaArea.IsChecked = false;
                    cboxArea.Visibility = Visibility.Hidden;
                    cboxEstatus.Visibility = Visibility.Hidden;
                    lblEstatus.Visibility = Visibility.Hidden;
                    lblArea.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                }
                else if (rbDevueltosDelegacion.IsChecked == true || rbDevueltosDelegacion.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    chkMunicipio.IsChecked = false;
                    chkMunicipioG.Visibility = Visibility.Visible;
                    cboxMunicipioG.Visibility = Visibility.Visible;
                    chkColoniaG.Visibility = Visibility.Visible;
                    cboxColoniaG.Visibility = Visibility.Visible;
                    chkReporte.Visibility = Visibility.Hidden;
                    lblAño.Visibility = Visibility.Hidden;
                    txtAño.Visibility = Visibility.Hidden;




                }
                else if (rbEscritruasEntregadasDel.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    chkEntregadas.IsChecked = false;
                    chkEntregadas.Visibility = Visibility.Visible;
                    chkReporte.IsChecked = false;
                    chkReporte.Visibility = Visibility.Hidden;

                    if (rbGeneral.IsChecked == true)
                    {
                        chkMunicipioG.Visibility = Visibility.Hidden;
                        cboxMunicipioG.Visibility = Visibility.Hidden;
                        chkColoniaG.Visibility = Visibility.Hidden;
                        cboxColoniaG.Visibility = Visibility.Hidden;
                        txtAño.Visibility = Visibility.Hidden;
                        rbGeneralxMes.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        chkEntregadas.Visibility = Visibility.Hidden;
                        chkEntregadas.IsChecked = true; ;
                        chkMunicipioG.IsChecked = false;
                        chkColonia.IsChecked = false;
                        chkMunicipioG.Visibility = Visibility.Visible;
                        cboxMunicipioG.Visibility = Visibility.Visible;
                        chkColoniaG.Visibility = Visibility.Visible;
                        cboxColoniaG.Visibility = Visibility.Visible;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }
                }
                if (rbListado69.IsChecked == true)
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        gFiltros69Meses.Visibility = Visibility.Visible;
                    }
                }


            }

            else if (lblVista.Content.ToString() == "3.- Filtros de Información")
            {



                if (rbCronologia.IsChecked == true)
                {
                    if (txtNumContrato.Text == "")
                    {
                        MessageBox.Show("Especifique por favor el numero de contrato. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        lblBarra.Content = lblBarra.Content + " > " + txtNumContrato.Text;
                    }

                }
                else if (rbPorArea.IsChecked == true)
                {
                    if (cboxArea.SelectedIndex == -1)
                    {
                        MessageBox.Show("Especifique por favor el área de la cual desea generar el reporte. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (cboxEstatus.SelectedIndex == -1)
                    {
                        MessageBox.Show("Especifique por favor el estatus de las escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                }
                else if (rbActividades.IsChecked == true)
                {
                    if (txtUsuario.Text == "")
                    {
                        MessageBox.Show("Especifique por favor el usuario del cual desea generar el reporte. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        lblBarra.Content = lblBarra.Content + " > " + txtUsuario.Text;
                    }

                }
                else if (rbTramiteJuridico.IsChecked == true)
                {
                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;
                }
                else if (rbImpresas.IsChecked == true)
                {
                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;
                }
                else if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true || rbActualmenteEn.IsChecked == true)
                {

                    if (rbEnviadas.IsChecked == true)
                    {
                        intOperacion = 1;
                    }
                    else { intOperacion = 2; }

                    if (rbGeneral.IsChecked == true)
                    {
                        if (rbActualmenteEn.IsChecked == true)
                        {
                            if (cboxEnvioA.SelectedIndex <= 0)
                            {
                                MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                        }
                        else
                        {
                            if (cboxEnviosGral.SelectedIndex <= 0)
                            {
                                MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                        }
                    }

                    else
                    {
                        if (
                            rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true)
                        {

                            if (rbOficio.IsChecked == false && rbFecha.IsChecked == false)
                            {
                                MessageBox.Show("Por favor especifique si la busqueda se realizará por oficio o por fecha.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }
                            else
                            {
                                if (rbOficio.IsChecked == true && (txtOficio.Text == "" || txtOficio.Text.Length < 2))
                                {
                                    MessageBox.Show("Se menciona que la busqueda se hará por oficio, pero no se ha especificado un número de oficio valido.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }
                            }
                        }
                        if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true || rbActualmenteEn.IsChecked == true)
                        {
                            if (rbActualmenteEn.IsChecked == true)
                            {
                                if (cboxEnvioA.SelectedIndex <= 0)
                                {

                                    MessageBox.Show("Especifique por favor la etapa o proceso de escrituras que desea consultar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }
                            }
                            else
                            {
                                if (cboxEnvio.SelectedIndex <= 0)
                                {

                                    MessageBox.Show("Especifique por favor a donde fueron enviadas las escrituras.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;
                                }


                                if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && Convert.ToInt16(cboxColonia.SelectedValue) <= 0)
                                {
                                    MessageBox.Show("Porfavor, Especifique el la colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;

                                }
                                if (chkColonia.IsChecked == true && Convert.ToInt16(cboxColonia.SelectedValue) <= 0)
                                {
                                    MessageBox.Show("Porfavor, Especifique el la colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                    return;

                                }
                                if (chkNotario.IsChecked == true
                                     && chkMunicipio.IsChecked == false && chkColonia.IsChecked == false
                                     && Convert.ToInt16(cboxNotario.SelectedValue) <= 0)
                                {
                                    MessageBox.Show("Porfavor, Especifique el nombre del notario.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

                                    return;
                                }
                                if (rbOficio.IsChecked == true)
                                {
                                    lblBarra.Content = lblBarra.Content + " > " + txtOficio.Text;

                                }
                                else
                                {
                                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text;
                                }

                            }
                        }

                    }

                }
                else if (rbConFinca.IsChecked == true)
                {

                    if (rbGeneralxMes.IsChecked == true)
                    {


                        if (txtAño.Text == "")
                        {
                            MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

                            return;
                        }

                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
                    }
                    else
                    {
                        lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;

                    }
                }

                else if (rbRecExp.IsChecked == true)
                {
                    if (rbGeneralxMes.IsChecked == true || rbGeneralporMesR.IsChecked == true)
                    {
                        if (txtAño.Text == "")
                        {
                            MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

                            return;
                        }
                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
                    }
                    else
                    {
                        lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;

                    }
                }
                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
                {
                    if (rbGeneralxMes.IsChecked == true)
                    {
                        if (txtAño.Text == "")
                        {
                            MessageBox.Show("Porfavor, Especifique el año.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

                            return;
                        }
                        lblBarra.Content = lblBarra.Content + " > " + "Año: > " + txtAño.Text; ;
                    }
                    else
                    {
                        lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioG.Text + "-" + dtpFechaTerminoG.Text;

                    }
                }
                if (rbListado69.IsChecked == true)
                {

                    if (rb6Meses.IsChecked == false && rb9Meses.IsChecked == false)
                    {
                        MessageBox.Show("Especifique por favor el usuario del cual desea generar el reporte. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        if (rb6Meses.IsChecked == true)
                        {
                            lblVista.Content = "3.- Filtros de Información";
                            lblBarra.Content = lblBarra.Content + " > " + "6 Meses";

                        }
                        else
                        {
                            lblVista.Content = "3.- Filtros de Información";
                            lblBarra.Content = lblBarra.Content + " > " + "9 Meses";
                        }
                    }
                    gFiltros69Meses.Visibility = Visibility.Visible;

                }



                if (rbPorArea.IsChecked == true)
                {

                    lblBarra.Content = lblBarra.Content.ToString() + ">" + cboxArea.Text + "-" + cboxEstatus.Text;
                    lblBarra.Content = lblBarra.Content + " > " + dtpFechaInicioArea.Text + "-" + dtpFechaTerminoArea.Text;
                }





                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;

                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;
                gGenerar.Visibility = Visibility.Visible;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                gFiltroUsuario.Visibility = Visibility.Hidden;
                gFiltros69Meses.Visibility = Visibility.Hidden;

                lblVista.Content = "4.- Generar Reporte";
                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Bold;
                txtBtnSiguiente.Text = "Vista previa";
                cmdAnterior.IsEnabled = true;


            }
            else if (lblVista.Content.ToString() == "4.- Generar Reporte")
            {

                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltroUsuario.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;
                gGenerar.Visibility = Visibility.Visible;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                gFiltros69Meses.Visibility = Visibility.Hidden;



                lblVista.Content = "4.- Generar Reporte";
                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Bold;
                txtBtnSiguiente.Text = "Vista previa";
                cmdAnterior.IsEnabled = true;
                try
                {
                    this.stpMensaje.Children.Add(uc_image);
                }
                catch { }
                if (rbCronologia.IsChecked == true || rbCronologiaDel.IsChecked == true)
                {
                    if (rbCronologiaTiempo.IsChecked == true)
                    {
                        RepCronologia();
                    }
                    else
                    {
                        RepHistorial();
                    }
                }
                else if (rbActividadesUsuario.IsChecked == true || rbActividadesUsuario.IsChecked == true)
                {
                    new System.Threading.Thread(RepOperacionesUsuario).Start();


                }
                else if (rbTramiteJuridico.IsChecked == true)
                {
                    if (rbGeneral.IsChecked == true)
                    {
                        new System.Threading.Thread(ResumenEscriturasEnTramiteJuridico).Start();
                    }
                    else
                    { new System.Threading.Thread(EscriturasEnTramiteJuridico).Start(); }
                }
                else if (rbImpresas.IsChecked == true)
                {
                    if (rbGeneral.IsChecked == true)
                    {
                        new System.Threading.Thread(ResumenEscriturasEnTramiteImpresas).Start();
                    }
                    else
                    { new System.Threading.Thread(EscriturasEnTramiteImpresas).Start(); }
                }
                else if (rbEnviadas.IsChecked == true)
                {

                    if (rbGeneral.IsChecked == true)
                    {
                        strEnvio = cboxEnviosGral.SelectedValue.ToString();
                        new System.Threading.Thread(ResumenEscriturasEnviosRecibidas).Start();

                    }
                    else
                    {
                        strEnvio = cboxEnvio.SelectedValue.ToString();
                        EstablecerFiltro();

                        new System.Threading.Thread(EscriturasEnvidas).Start();

                    }
                }
                else if (rbRecibidas.IsChecked == true)
                {

                    if (rbGeneral.IsChecked == true)
                    {
                        strEnvio = cboxEnviosGral.SelectedValue.ToString();
                        new System.Threading.Thread(ResumenEscriturasEnviosRecibidas).Start();

                    }
                    else
                    {
                        strEnvio = cboxEnvio.SelectedValue.ToString();
                        EstablecerFiltro();
                        if (chkerror.IsChecked == true)
                        {
                            new System.Threading.Thread(EscriturasRecibidasConError).Start();
                        }
                        else
                        {
                            new System.Threading.Thread(EscriturasEnvidas).Start();
                        }




                    }
                }
                else if (rbConFinca.IsChecked == true)
                {
                    if (rbGeneral.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenEscriturasFinalizadas).Start();
                    }
                    else if (rbGeneralxMes.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenPorMes).Start();

                    }
                    else
                    {
                        new System.Threading.Thread(EscriturasFinalizadas).Start();
                    }

                }
                else if (rbActualmenteEn.IsChecked == true)
                {
                    if (rbGeneral.IsChecked == true)
                    {
                        strEnvio = cboxEnvioA.SelectedValue.ToString();

                        new System.Threading.Thread(ResumenEscriturasEn).Start();
                    }
                    else
                    {
                        strEnvio = cboxEnvioA.SelectedValue.ToString();
                        EstablecerFiltro();
                        new System.Threading.Thread(EscriturasEn).Start();
                    }

                }
                else if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
                {
                    PorArea();
                }
                else if (rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesCapturadas2.IsChecked == true)
                {
                    new System.Threading.Thread(SolicitudesCapturadas).Start();
                }
                else if (rbDevueltosDelegacion.IsChecked == true || rbSolicitudesCanceladas.IsChecked == true)
                {
                    new System.Threading.Thread(EscriturasEnTramiteDevueltosADelegacion).Start();
                }
                else if (rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
                {
                    if (rbGeneral.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenEscriturasRecibidasExp).Start();
                    }
                    else if (rbGeneralxMes.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenPorMesRecibidas).Start();
                    }
                    if (rbGeneralR.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenEscriturasRecibidasExpPrimeraVez).Start();
                    }

                    else if (rbGeneralporMesR.IsChecked == true)
                    {
                        new System.Threading.Thread(ResumenPorMesRecibidasPrimeraVez).Start();
                    }
                    else if (rbDetalladoR.IsChecked == true)
                    {
                        new System.Threading.Thread(SolicitudesRecibidasExpPrimeraVez).Start();
                    }

                    else
                    {
                        new System.Threading.Thread(SolicitudesRecibidasExp).Start();
                    }




                }
                else if (rbEscritruasEntregadasDel.IsChecked == true)
                {

                    new System.Threading.Thread(EscriturasEntregadas).Start();


                }
                else if (rbVencidas.IsChecked == true)
                {
                    new System.Threading.Thread(SolicitudesVencidas).Start();
                }
                else if (rbSolicitudesEnDel.IsChecked == true)
                {
                    //SP_ReporteEscriturasEnTramitesAreas();
                    new System.Threading.Thread(SP_ReporteEscriturasEnTramitesAreas).Start();


                }
                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
                {
                    // if (rbGeneral.IsChecked == true)
                    //{

                    //    new System.Threading.Thread(ResumenEscriturasAprobadasJur).Start();

                    //}



                    if (rbGeneral.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenEscriturasAprobadasJur).Start();
                    }
                    else if (rbGeneralxMes.IsChecked == true)
                    {

                        new System.Threading.Thread(ResumenEscriturasAprobadasJurPorMes).Start();
                    }



                }
                else if (rb6Meses.IsChecked == true || rb9Meses.IsChecked == true)
                {
                    new System.Threading.Thread(SolicitudesRecibidas69Meses).Start();

                }



                cmdSiguiente.IsEnabled = true;
            }
        }

        private void cmdAnterior_Click(object sender, RoutedEventArgs e)
        {

            if (lblVista.Content.ToString() == "1.- Seleccion de Reporte")
            {
                rbActividades.IsChecked = false;



                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Visible;
                gPasos.Visibility = Visibility.Hidden;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gGenerar.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;
                lblVista.Content = "Bienvenida";
                txtBtnSiguiente.Text = "Siguiente";
                cmdAnterior.IsEnabled = false;
                rectangle1.Visibility = Visibility.Hidden;
                rectangle2.Visibility = Visibility.Hidden;
                LimpiarCampos();
                lblBarra.Content = "Inicio";


            }

            else if (lblVista.Content.ToString() == "2.-Tipo Reporte")
            {
                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;

                gTipoReporte.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gGenerar.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;

                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                if (tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60)
                {

                    gSeleccionReporteDel.Visibility = Visibility.Visible;
                    gSeleccionReporte.Visibility = Visibility.Hidden;
                    if (tipoUsuario == 59 || tipoUsuario == 60)

                    { gboxListadosDelegacion.Visibility = Visibility.Hidden; }
                }
                else
                {
                    gSeleccionReporteDel.Visibility = Visibility.Hidden;
                    gSeleccionReporte.Visibility = Visibility.Visible;
                }


                lblVista.Content = "1.- Seleccion de Reporte";
                lblSeleccionReporte.FontWeight = FontWeights.Bold;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Normal;
                txtBtnSiguiente.Text = "Siguiente";
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }
            }

            else if (lblVista.Content.ToString() == "3.- Filtros de Información")
            {
                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Visible;
                gGenerar.Visibility = Visibility.Hidden;
                gFiltros.Visibility = Visibility.Hidden;
                gFiltrosGeneral.Visibility = Visibility.Hidden;
                gFiltrosEnviadas.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                gFiltrosEn.Visibility = Visibility.Hidden;
                gFiltrosPorArea.Visibility = Visibility.Hidden;

                if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked == true)
                {
                    rbGeneral.Visibility = Visibility.Hidden;
                    rbDetallado.Visibility = Visibility.Hidden;
                    rbActividadesUsuario.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;

                }
                if (rbPorArea.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesCapturadas2.IsChecked == true)
                {
                    rbGeneral.Visibility = Visibility.Hidden;
                    rbDetallado.Visibility = Visibility.Visible;

                }
                if (rbRecExp.IsChecked == true)
                {
                    rbGeneralxMes.Visibility = Visibility.Visible;
                }

                if (rbListado69.IsChecked == true)
                {
                    gFiltros69Meses.Visibility = Visibility.Hidden;
                }

                chktodoslosenvios.IsChecked = false;
                lblVista.Content = "2.-Tipo Reporte";
                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Bold;
                lblFiltros.FontWeight = FontWeights.Normal;
                lblGenerar.FontWeight = FontWeights.Normal;
                txtBtnSiguiente.Text = "Siguiente";
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }

            }
            else if (lblVista.Content.ToString() == "4.- Generar Reporte")
            {
                //GRID OCULTOS
                gBienvenida.Visibility = Visibility.Hidden;
                gPasos.Visibility = Visibility.Visible;
                gSeleccionReporte.Visibility = Visibility.Hidden;
                gSeleccionReporteDel.Visibility = Visibility.Hidden;
                gTipoReporte.Visibility = Visibility.Hidden;

                gGenerar.Visibility = Visibility.Hidden;
                gFiltrosCronologia.Visibility = Visibility.Hidden;
                gFiltrosEn.Visibility = Visibility.Hidden;
                rectangle1.Visibility = Visibility.Visible;
                rectangle2.Visibility = Visibility.Visible;
                txtBtnSiguiente.Text = "Siguiente";

                if (rbCronologia.IsChecked == true || rbCronologiaDel.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Visible;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;

                }
                else if (rbActividades.IsChecked == true || rbActividadesDel.IsChecked == true)
                {

                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Visible;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;

                }
                else if (rbTramiteJuridico.IsChecked == true || rbRecExp.IsChecked == true || rbRecExp2.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    dtpFechaInicioG.Visibility = Visibility.Visible;
                    dtpFechaTerminoG.Visibility = Visibility.Visible;
                    label14.Visibility = Visibility.Visible;
                    label15.Visibility = Visibility.Visible;
                    if (rbGeneralporMesR.IsChecked == true)
                    {
                        dtpFechaInicioG.Visibility = Visibility.Hidden;
                        dtpFechaTerminoG.Visibility = Visibility.Hidden;
                        label14.Visibility = Visibility.Hidden;
                        label15.Visibility = Visibility.Hidden;
                    }



                }
                else if (rbImpresas.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                }
                else if (rbEnviadas.IsChecked == true || rbRecibidas.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;

                    if (rbGeneral.IsChecked == true)
                    {
                        gFiltrosEnviadas.Visibility = Visibility.Visible;
                    }
                    else
                    {

                        gFiltros.Visibility = Visibility.Visible;

                    }

                    if (rbRecibidas.IsChecked == true)
                    {
                        chktodoslosenvios.Visibility = Visibility.Hidden;
                    }


                }
                else if (rbConFinca.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;


                }
                else if (rbActualmenteEn.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Visible;

                    if (rbGeneral.IsChecked == true)
                    {

                        chkMunicipioA.Visibility = Visibility.Hidden;
                        cboxMunicipioA.Visibility = Visibility.Hidden;
                        chkColoniaA.Visibility = Visibility.Hidden;
                        cboxColoniaA.Visibility = Visibility.Hidden;
                        chkNotarioA.Visibility = Visibility.Hidden;
                        cboxNotarioA.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        chkMunicipioA.Visibility = Visibility.Visible;
                        cboxMunicipioA.Visibility = Visibility.Visible;
                        chkColoniaA.Visibility = Visibility.Visible;
                        cboxColoniaA.Visibility = Visibility.Visible;
                        chkNotarioA.Visibility = Visibility.Visible;
                        cboxNotarioA.Visibility = Visibility.Visible;
                        txtAño.Visibility = Visibility.Hidden;
                        lblAño.Visibility = Visibility.Hidden;
                    }

                }
                else if (rbPorArea.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                    if (rbGeneral.IsChecked == true)
                    {


                    }
                    else
                    {

                    }

                }
                else if (rbSolicitudesCapturadas2.IsChecked == true || rbSolicitudesCapturadas.IsChecked == true || rbSolicitudesAprobadas.IsChecked == true || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbVencidas.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
                {
                    rbGeneral.Visibility = Visibility.Hidden;
                    cboxArea.Visibility = Visibility.Hidden;
                    cboxEstatus.Visibility = Visibility.Hidden;
                    lblEstatus.Visibility = Visibility.Hidden;
                    lblArea.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;
                }
                else if (rbDevueltosDelegacion.IsChecked == true || rbSolicitudesCanceladas.IsChecked == true)
                {
                    dtpFechaInicioG.Text = "14/05/2012";
                    dtpFechaTerminoG.Text = DateTime.Now.ToString();
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    chkReporte.Visibility = Visibility.Hidden;
                    chkMunicipio.IsChecked = false;

                    chkMunicipioG.Visibility = Visibility.Visible;
                    cboxMunicipioG.Visibility = Visibility.Visible;
                    chkColoniaG.Visibility = Visibility.Visible;
                    cboxColoniaG.Visibility = Visibility.Visible;




                }
                else if (rbSolicitudesEnDel.IsChecked == true)
                {
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Visible;


                }


                else if (rbEscritruasEntregadasDel.IsChecked == true)
                {
                    rbGeneral.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;


                }
                else if (rbResumenEscriturasAprobadasJur.IsChecked == true)
                {


                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Visible;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                    chkMunicipioG.Visibility = Visibility.Hidden;
                    chkColoniaG.Visibility = Visibility.Hidden;
                    cboxMunicipioG.Visibility = Visibility.Hidden;
                    cboxColoniaG.Visibility = Visibility.Hidden;
                    rbGeneralxMes.Visibility = Visibility.Visible;




                }
                else
                {
                    rbGeneral.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Visible;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;

                }
                if (rbListado69.IsChecked == true)
                {
                    gFiltros69Meses.Visibility = Visibility.Visible;
                    rbGeneral.Visibility = Visibility.Hidden;
                    gFiltros.Visibility = Visibility.Hidden;
                    gFiltrosCronologia.Visibility = Visibility.Hidden;
                    gFiltrosGeneral.Visibility = Visibility.Hidden;
                    gFiltroUsuario.Visibility = Visibility.Hidden;
                    gFiltrosEnviadas.Visibility = Visibility.Hidden;
                    gFiltrosEn.Visibility = Visibility.Hidden;
                    gFiltrosPorArea.Visibility = Visibility.Hidden;
                }


                lblVista.Content = "3.- Filtros de Información";
                lblSeleccionReporte.FontWeight = FontWeights.Normal;
                lblTipoReporte.FontWeight = FontWeights.Normal;
                lblFiltros.FontWeight = FontWeights.Bold;
                lblGenerar.FontWeight = FontWeights.Normal;
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }

            }
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }




        //CHECKBOX
        private void chkDelegacionPorArea_Checked(object sender, RoutedEventArgs e)
        {


            cargarDelegacion();
            cboxDelegacionArea.IsEnabled = true;
        }
        private void chkMunicipioArea_Checked(object sender, RoutedEventArgs e)
        {
            if (chkDelegacionPorArea.IsChecked == true && Convert.ToInt16(cboxDelegacionArea.SelectedValue) > 0)
            {
                cargarMunicipioDelegacion();
                cboxMunicipioArea.IsEnabled = true;
            }
            else if ((chkDelegacionPorArea.IsChecked == true && Convert.ToInt16(cboxDelegacionArea.SelectedValue) <= 0) || chkDelegacionPorArea.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor la delegacion al cual peretenece la Municipio. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                chkMunicipioArea.IsChecked = false;
            }


        }

        private void chkColoniaArea_Checked(object sender, RoutedEventArgs e)
        {
            if (chkMunicipioArea.IsChecked == true && Convert.ToInt16(cboxMunicipioArea.SelectedValue) > 0)
            {
                cboxColoniaArea.IsEnabled = true;
                cargarColonia();
            }
            else if ((chkMunicipioArea.IsChecked == true && Convert.ToInt16(cboxMunicipioArea.SelectedValue) <= 0) || chkMunicipioArea.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                chkColoniaArea.IsChecked = false;
            }
        }

        private void chkMunicipio_Checked(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
            cboxMunicipio.IsEnabled = true;

        }
        private void chkColonia_Checked(object sender, RoutedEventArgs e)
        {





            if (chkMunicipio.IsChecked == true && Convert.ToInt16(cboxMunicipio.SelectedValue) > 0)
            {
                cboxColonia.IsEnabled = true;
                cargarColonia();
            }
            else if ((chkMunicipio.IsChecked == true && Convert.ToInt16(cboxMunicipio.SelectedValue) <= 0) || chkMunicipio.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                chkColonia.IsChecked = false;
            }

        }

        private void chkNotario_Checked(object sender, RoutedEventArgs e)
        {
            cargarNotario();
            cboxNotario.IsEnabled = true;

        }




        private void chkMunicipioG_Checked(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
            cboxMunicipioG.IsEnabled = true;
        }

        private void chkColoniaG_Checked(object sender, RoutedEventArgs e)
        {

            if (chkMunicipioG.IsChecked == true && Convert.ToInt16(cboxMunicipioG.SelectedValue) > 0)
            {
                cboxColoniaG.IsEnabled = true;
                cargarColonia();
            }
            else if ((chkMunicipioG.IsChecked == true && Convert.ToInt16(cboxMunicipioG.SelectedValue) <= 0) || chkMunicipioG.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void chkMunicipioA_Checked(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
            cboxMunicipioA.IsEnabled = true;
        }

        private void chkColoniaA_Checked(object sender, RoutedEventArgs e)
        {

            if (chkMunicipioA.IsChecked == true && Convert.ToInt16(cboxMunicipioA.SelectedValue) > 0)
            {
                cboxColoniaA.IsEnabled = true;
                cargarColonia();
            }
            else if ((chkMunicipioA.IsChecked == true && Convert.ToInt16(cboxMunicipioA.SelectedValue) <= 0) || chkMunicipioA.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                chkColoniaA.IsChecked = false;
            }
        }

        private void chkNotarioA_Checked(object sender, RoutedEventArgs e)
        {

            cargarNotario();
            cboxNotarioA.IsEnabled = true;
        }



        private void chkMunicipio_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxMunicipio.SelectedIndex = -1;
            cboxMunicipio.IsEnabled = false;
        }

        private void chkColonia_Unchecked(object sender, RoutedEventArgs e)
        {
            intIdColonia = 0;
            cboxColonia.SelectedIndex = -1;
            cboxColonia.IsEnabled = false;

        }

        private void chkNotario_Unchecked(object sender, RoutedEventArgs e)
        {

            cboxNotario.SelectedIndex = -1;
            cboxNotario.IsEnabled = false;
            intIdColonia = 0;
        }

        private void chkColoniaG_Unchecked(object sender, RoutedEventArgs e)
        {

            cboxColoniaG.SelectedIndex = -1;
            cboxColoniaG.IsEnabled = false;
            intIdColonia = 0;
        }

        private void chkMunicipioG_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxMunicipioG.SelectedIndex = -1;
            cboxMunicipioG.IsEnabled = false;
            intIdmunicipio = 0;
        }


        private void chkNotarioA_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxNotarioA.SelectedIndex = -1;
            cboxNotarioA.IsEnabled = false;
            intIdColonia = 0;
        }

        private void chkColoniaA_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxColoniaA.SelectedIndex = -1;
            cboxColoniaA.IsEnabled = false;
            intIdColonia = 0;
        }

        private void chkMunicipioA_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxMunicipioA.SelectedIndex = -1;
            cboxMunicipioA.IsEnabled = false;
        }



        private void chkColoniaArea_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxColoniaArea.SelectedIndex = -1;
            cboxColoniaArea.IsEnabled = false;
            intIdColonia = 0;
        }

        private void chkMunicipioArea_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxMunicipioArea.SelectedIndex = -1;
            cboxMunicipioArea.IsEnabled = false;
        }

        private void chkDelegacionPorArea_Unchecked(object sender, RoutedEventArgs e)
        {

            cboxDelegacionArea.SelectedIndex = -1;
            cboxDelegacionArea.IsEnabled = false;
            intIdDelegacion = 0;
        }



        //RADIOBUTTON CHECKED
        private void rbOficio_Checked(object sender, RoutedEventArgs e)
        {
            txtOficio.IsEnabled = true;
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;
        }

        private void rbFecha_Checked(object sender, RoutedEventArgs e)
        {
            dtpFechaInicio.Text = "14-05-2012";
            dtpFechaInicio.IsEnabled = true;
            dtpFechaTermino.IsEnabled = true;
            txtOficio.IsEnabled = false;

            if (rbRecibidas.IsChecked == true && rbFecha.IsChecked == true)
            {
                chkerror.Visibility = Visibility.Visible;
            }
        }

        private void rbCronologia_Checked(object sender, RoutedEventArgs e)
        {
            rbSolicitudesAprobadas.IsChecked = false;
            rbSolicitudesCapturadas.IsChecked = false;
            rbSolicitudesCapturadas2.IsChecked = false;
            rbActividades.IsChecked = false;
            rbActividadesDel.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Visible;
            rbCronologiaSimple.Visibility = Visibility.Visible;
            rbDetallado.Visibility = Visibility.Hidden;
            rbGeneral.Visibility = Visibility.Hidden;

            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Cronologia";

        }

        private void rbTramiteJuridico_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            //rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Tramite juridico";
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;

        }

        private void rbImpresas_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            //rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras impresas";
        }

        private void rbEnviadas_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;


            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            //rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras enviadas";
        }

        private void rbRecibidas_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            //rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras recibidas";

        }

        private void rbConFinca_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;
            rbGeneralxMes.Visibility = Visibility.Visible;
            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            //rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Escrituras finalizadas con finca";
        }

        private void rbActualmenteEn_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbGeneralxMes.Visibility = Visibility.Hidden;
            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            //rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras que estan actualmente en";
        }

        private void rbActividades_Checked(object sender, RoutedEventArgs e)
        {
            rbSolicitudesAprobadas.IsChecked = false;
            rbSolicitudesCapturadas.IsChecked = false;
            rbSolicitudesCapturadas2.IsChecked = false;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Hidden;
            rbGeneral.Visibility = Visibility.Hidden;
            rbCronologiaDel.IsChecked = false;
            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            //rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Actividades por usuario";
        }

        private void rbPorArea_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbGeneral.Visibility = Visibility.Hidden;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            // rbPorArea.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras por Area";
        }


        private void rbCronologiaTiempo_Checked(object sender, RoutedEventArgs e)
        {

            rbCronologiaSimple.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;
            lblBarra.Content = lblBarra.Content + " > Con Tiempo";
            if (lblBarra.Content.ToString().IndexOf(">") > 0)
            {
                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
            }

        }

        private void rbCronologiaSimple_Checked(object sender, RoutedEventArgs e)
        {
            rbCronologiaTiempo.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;
            lblBarra.Content = lblBarra.Content + " > Simple";
            if (lblBarra.Content.ToString().IndexOf(">") > 0)
            {
                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
            }

        }



        private void rbGeneral_Checked(object sender, RoutedEventArgs e)
        {

            rbDetallado.IsChecked = false;
            rbGeneralxMes.IsChecked = false;

            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;

            try
            {
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }
            }
            catch { }
            rbCronologiaTiempo.IsChecked = false;
            rbCronologiaSimple.IsChecked = false;
            rbDetallado.IsChecked = false;
            lblBarra.Content = lblBarra.Content + " > General";

        }

        private void rbDetallado_Checked(object sender, RoutedEventArgs e)
        {
            rbGeneralxMes.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;

            if (lblBarra.Content.ToString().IndexOf(">") > 0)
            {
                lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
            }
            rbCronologiaTiempo.IsChecked = false;
            rbCronologiaSimple.IsChecked = false;
            rbGeneral.IsChecked = false;
            lblBarra.Content = lblBarra.Content + " > Detallado";

        }

        private void rbSolicitudesCapturadas_Checked(object sender, RoutedEventArgs e)
        {
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbSolicitudesAprobadas.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras capturadas";
        }

        private void rbSolicitudesAprobadas_Checked(object sender, RoutedEventArgs e)
        {
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbSolicitudesCapturadas.IsChecked = false;
            rbSolicitudesCapturadas2.IsChecked = false;
            rbGeneralxMes.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Escrituras aprobadas";

        }

        private void rbActividadesUsuario_Checked(object sender, RoutedEventArgs e)
        {
            rbCronologiaTiempo.IsChecked = false;
            rbCronologiaSimple.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbCronologia.IsChecked = false;

            lblBarra.Content = lblBarra.Content + " > Actividades";
        }


        //RADIOBUTTON UNCHEKED

        private void rbOficio_Unchecked(object sender, RoutedEventArgs e)
        {
            txtOficio.Text = "";
            txtOficio.IsEnabled = false;
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;

        }

        private void rbFecha_Unchecked(object sender, RoutedEventArgs e)
        {
            dtpFechaInicio.Text = "14-05-2012";
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;
            txtOficio.Text = "";
            txtOficio.IsEnabled = false;
        }


        //COMBOBOX

        private void cboxDelegacionArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdDelegacion = Convert.ToInt32(cboxDelegacionArea.SelectedValue);
            cargarMunicipioDelegacion();


            if (intIdDelegacion == 6 || intIdDelegacion == 0)
                dtpFechaInicioArea.Text = "14/05/2012";
            else if (intIdDelegacion == 1)
                dtpFechaInicioArea.Text = "03/12/2012";
            else if (intIdDelegacion == 03 || intIdDelegacion == 5 || intIdDelegacion == 20)
                dtpFechaInicioArea.Text = "01/02/2013";
            else if (intIdDelegacion == 10 || intIdDelegacion == 9 || intIdDelegacion == 15)
                dtpFechaInicio.Text = "17/09/2013";
            else if (intIdDelegacion == 11 || intIdDelegacion == 13)
                dtpFechaInicioArea.Text = "07/10/2013";
            else if (intIdDelegacion == 12 || intIdDelegacion == 7 || intIdDelegacion == 8 || intIdDelegacion == 2 || intIdDelegacion == 65
                  || intIdDelegacion == 19 || intIdDelegacion == 17 || intIdDelegacion == 18
                  || intIdDelegacion == 4 || intIdDelegacion == 66 || intIdDelegacion == 14 || intIdDelegacion == 67 || intIdDelegacion == 68 || intIdDelegacion == 04 || intIdDelegacion == 69
                )
                dtpFechaInicioArea.Text = "02/12/2013";
            intIdmunicipio = 0;
        }

        private void cboxMunicipioArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipioArea.SelectedValue);
            cargarColonia();
        }


        private void cboxArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboxArea.SelectedIndex == 0)
            {

                tipoUsuarioReporte = 58;
            }
            else if (cboxArea.SelectedIndex == 1)
            {

                tipoUsuarioReporte = 59;
            }
            else if (cboxArea.SelectedIndex == 2)
            {

                tipoUsuarioReporte = 60;
            }
            else
            {

                tipoUsuarioReporte = 61;
            }


        }

        private void cboxEstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //strOperacion = cboxEstatus.Text; 


        }



        private void cboxColoniaArea_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColoniaArea.SelectedValue);
        }

        private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
            cargarColonia();
        }
        private void cboxColonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
        }


        private void cboxMunicipioG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipioG.SelectedValue);
            cargarColonia();
        }
        private void cboxColoniaG_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColoniaG.SelectedValue);
        }

        private void cboxMunicipioA_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipioA.SelectedValue);
            cargarColonia();

        }

        private void cboxColoniaA_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColoniaA.SelectedValue);
        }

        private void cboxEnvio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

                if (rbEnviadas.IsChecked == true)
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras enviadas > Detallado > " + cboxEnvio.SelectedValue.ToString();
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnvio.SelectedValue.ToString();
                    }
                }
                else
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas > Detallado > " + cboxEnvio.SelectedValue.ToString();
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas > General > " + cboxEnvio.SelectedValue.ToString();
                    }
                }

                if (cboxEnvio.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvio.SelectedValue.ToString() == "SELLO Y FIRMA")
                {

                    chkNotario.Visibility = Visibility.Visible;
                    cboxNotario.Visibility = Visibility.Visible;

                }
                else
                {

                    chkNotario.Visibility = Visibility.Hidden;
                    cboxNotario.Visibility = Visibility.Hidden;
                }
            }
            catch { }
        }

        private void cboxEnviosGral_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                //strEnvio = cboxEnviosGral.SelectedValue.ToString();
                //lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnviosGral.SelectedValue.ToString();
                if (rbEnviadas.IsChecked == true)
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras enviadas > Detallado > " + cboxEnviosGral.SelectedValue.ToString();
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras enviadas > General > " + cboxEnviosGral.SelectedValue.ToString();
                    }
                }

                else
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas > Detallado > " + cboxEnviosGral.SelectedValue.ToString();
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas > General > " + cboxEnviosGral.SelectedValue.ToString();
                    }
                }
            }
            catch
            {
            }
        }

        private void cboxEnvioA_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {

                if (rbActualmenteEn.IsChecked == true)
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras actualmente en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
                        {

                            cboxNotarioA.Visibility = Visibility.Visible;
                            chkNotarioA.Visibility = Visibility.Visible;

                        }
                        else
                        {

                            cboxNotarioA.Visibility = Visibility.Hidden;
                            chkNotarioA.Visibility = Visibility.Hidden;
                        }
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras actualmente en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
                    }
                }
                else if (rbEnviadas.IsChecked == true)
                {

                    if (rbDetallado.IsChecked == true)
                    {

                        lblBarra.Content = "Reporte: Escrituras enviadas en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
                        {

                            cboxNotarioA.Visibility = Visibility.Visible;
                            chkNotarioA.Visibility = Visibility.Visible;

                        }
                        else
                        {

                            cboxNotarioA.Visibility = Visibility.Hidden;
                            chkNotarioA.Visibility = Visibility.Hidden;
                        }
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras enviadas en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
                    }
                }
                else if (rbRecibidas.IsChecked == true)
                {
                    if (rbDetallado.IsChecked == true)
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas en >" + cboxEnvioA.SelectedValue.ToString() + " > Detallado";
                        if (cboxEnvioA.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvioA.SelectedValue.ToString() == "SELLO Y FIRMA")
                        {

                            cboxNotarioA.Visibility = Visibility.Visible;
                            chkNotarioA.Visibility = Visibility.Visible;

                        }
                        else
                        {

                            cboxNotarioA.Visibility = Visibility.Hidden;
                            chkNotarioA.Visibility = Visibility.Hidden;
                        }
                    }
                    else
                    {
                        lblBarra.Content = "Reporte: Escrituras recibidas en >" + cboxEnvioA.SelectedValue.ToString() + " > General";
                    }
                }




            }
            catch { }
        }

        void cargarNotario()
        {
            SqlDataAdapter ad = new SqlDataAdapter();


            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadena_conexion);
            SqlCommand cmd = new SqlCommand("select RTRIM(lTRIM(Nombre)) as Nombre, idNotario from CatNotarios where Estatus=1 order by IdNotario", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();


            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxNotario.DataContext = ds.Tables[0].DefaultView;
            cboxNotario.DisplayMemberPath = "Nombre";
            cboxNotario.SelectedValuePath = "idNotario";


            cboxNotarioA.DataContext = ds.Tables[0].DefaultView;
            cboxNotarioA.DisplayMemberPath = "Nombre";
            cboxNotarioA.SelectedValuePath = "idNotario";
            //cboxNotario.SelectedIndex = 0;
        }
        void EstablecerFiltro()
        {
            //Evaluar Filtros
            //SIN FLITRO
            if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false && (cboxEnvio.SelectedValue.ToString() == "CERTIFICACION" || cboxEnvio.SelectedValue.ToString() == "SELLO Y FIRMA"))
            {
                intOperacion = 0;
                dtpFechaInicio.SelectedDate = Convert.ToDateTime("15/05/2012");
                dtpFechaTermino.SelectedDate = DateTime.Now;
            }
            else if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false && rbFecha.IsChecked == false && (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false))
                intOperacion = 0;
            //POR MUNICIPIO
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == false) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false
                ))
                intOperacion = 1;
            //POR COLONIA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == false && rbFecha.IsChecked == false) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == false))
                intOperacion = 2;

                        //POR NOTARIO
            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
                intOperacion = 3;
            //NOTARIO POR MUNICIPIO
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
                intOperacion = 4;
            //NOTARIO POR COLONIA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == true && rbFecha.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == false && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")))
                intOperacion = 5;

                          // POR  FECHA
            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
                intOperacion = 6;

                        //MUNICIPIO POR  FECHA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
                intOperacion = 7;
            //COLONIA POR  FECHA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == false && rbFecha.IsChecked == true) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == false && rbFechaA.IsChecked == true))
                intOperacion = 8;

                        //POR NOTARIO POR FECHA
            else if ((chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == false && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == true))
                intOperacion = 9;

                    //NOTARIO POR MUNICIPIO Y FECHA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == false && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == true))
                intOperacion = 10;

                    //NOTARIO POR COLONIA
            else if ((chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && chkNotario.IsChecked == true && rbFecha.IsChecked == true && (strEnvio == "CERTIFICACION" || strEnvio == "SELLO Y FIRMA")) || (chkMunicipioA.IsChecked == true && chkColoniaA.IsChecked == true && chkNotarioA.IsChecked == true && rbFechaA.IsChecked == true))
                intOperacion = 11;
        }
        void cargarEnvio()
        {
            cboxEnvio.Items.Clear();
            cboxEnvio.Items.Add("SELECCIONAR");
            cboxEnvio.Items.Add("CERTIFICACION");
            cboxEnvio.Items.Add("FIRMAS INTERNAS");
            cboxEnvio.Items.Add("FIRMAS DIRECTOR JURIDICO");
            cboxEnvio.Items.Add("FIRMAS DIRECTOR GENERAL");
            cboxEnvio.Items.Add("SELLO Y FIRMA");
            cboxEnvio.Items.Add("REGISTRO PUBLICO");
            // cboxEnvio.Items.Add("RESGUARDO");
            cboxEnvio.SelectedIndex = 0;

            cboxEnviosGral.Items.Clear();
            cboxEnviosGral.Items.Add("SELECCIONAR");
            cboxEnviosGral.Items.Add("CERTIFICACION");
            cboxEnviosGral.Items.Add("FIRMAS INTERNAS");
            cboxEnviosGral.Items.Add("FIRMAS DIRECTOR JURIDICO");
            cboxEnviosGral.Items.Add("FIRMAS DIRECTOR GENERAL");
            cboxEnviosGral.Items.Add("SELLO Y FIRMA");
            cboxEnviosGral.Items.Add("REGISTRO PUBLICO");
            //cboxEnviosGral.Items.Add("RESGUARDO");          
            cboxEnvio.SelectedIndex = 0;


            cboxEnvioA.Items.Clear();
            cboxEnvioA.Items.Add("SELECCIONAR");
            cboxEnvioA.Items.Add("CERTIFICACION");
            cboxEnvioA.Items.Add("FIRMAS INTERNAS");
            cboxEnvioA.Items.Add("FIRMAS DIRECTOR JURIDICO");
            cboxEnvioA.Items.Add("FIRMAS DIRECTOR GENERAL");
            cboxEnvioA.Items.Add("SELLO Y FIRMA");
            cboxEnvioA.Items.Add("REGISTRO PUBLICO");
            cboxEnvioA.Items.Add("RESGUARDO");

            cboxEnvioA.SelectedIndex = 0;

        }

        void cargarEstatus()
        {



            cboxEstatus.Items.Add("PENDIENTES");
            cboxEstatus.Items.Add("APROBADAS");
            cboxEstatus.Items.Add("EN PAUSA Y/O DEVUELTAS");
            cboxEstatus.Items.Add("FINALIZADAS");
            cboxEstatus.Items.Add("CANCELADAS");
            cboxEstatus.Items.Add("ENTREGADAS");
            //cboxEstatus.Items.Add("EN TRAMITE");

        }
        void cargarMunicipioDelegacion()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadena_conexion);
            string str = "select MUNICIPIOS.Municipio, MUNICIPIOS.idmunicipio from municipios inner join ";
            str = str + " CATDELMUN on CATDELMUN.IdMunicipio=MUNICIPIOS.IdMunicipio";
            str = str + " where IdDelegacion=" + intIdDelegacion + " order by MUNICIPIOS.idmunicipio";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);


            cboxMunicipioArea.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipioArea.DisplayMemberPath = "Municipio";
            cboxMunicipioArea.SelectedValuePath = "idmunicipio";
            cboxMunicipioArea.SelectedIndex = 0;
        }

        void cargarMunicipio()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadena_conexion);
            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxMunicipio.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipio.DisplayMemberPath = "Municipio";
            cboxMunicipio.SelectedValuePath = "idmunicipio";
            cboxMunicipio.SelectedIndex = 0;

            cboxMunicipioG.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipioG.DisplayMemberPath = "Municipio";
            cboxMunicipioG.SelectedValuePath = "idmunicipio";
            cboxMunicipioG.SelectedIndex = 0;

            cboxMunicipioA.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipioA.DisplayMemberPath = "Municipio";
            cboxMunicipioA.SelectedValuePath = "idmunicipio";
            cboxMunicipioA.SelectedIndex = 0;


            cboxMunicipioArea.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipioArea.DisplayMemberPath = "Municipio";
            cboxMunicipioArea.SelectedValuePath = "idmunicipio";
            cboxMunicipioArea.SelectedIndex = 0;
        }
        void cargarColonia()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadena_conexion);
            SqlCommand cmd = new SqlCommand("select Colonia, IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxColonia.DataContext = ds.Tables[0].DefaultView;
            cboxColonia.DisplayMemberPath = "Colonia";
            cboxColonia.SelectedValuePath = "IdColonia";
            ///  cboxColonia.SelectedIndex = 0;
            ///  
            cboxColoniaG.DataContext = ds.Tables[0].DefaultView;
            cboxColoniaG.DisplayMemberPath = "Colonia";
            cboxColoniaG.SelectedValuePath = "IdColonia";

            cboxColoniaA.DataContext = ds.Tables[0].DefaultView;
            cboxColoniaA.DisplayMemberPath = "Colonia";
            cboxColoniaA.SelectedValuePath = "IdColonia";

            cboxColoniaArea.DataContext = ds.Tables[0].DefaultView;
            cboxColoniaArea.DisplayMemberPath = "Colonia";
            cboxColoniaArea.SelectedValuePath = "IdColonia";
            ///  cboxColonia.SelectedIndex = 0;
        }
        void cargarDelegacion()
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = cadena_conexion;
            cmd = new SqlCommand("SELECT IDDELEGACION, DELEGACION FROM DELEGACIONES WHERE TIPO=0 ORDER BY DELEGACION", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxDelegacionArea.DataContext = ds.Tables[0].DefaultView;
            cboxDelegacionArea.DisplayMemberPath = "DELEGACION";
            cboxDelegacionArea.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
        }

        void RepCronologia()
        {
            try
            {
                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();

                SqlDataAdapter ad = new SqlDataAdapter();
                DataSet dsCronologia = new DataSet();
                dsCronologia.Clear();
                str = "SP_SeguimientoEscritura";
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@NumContrato", txtNumContrato.Text));
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = (cadena_conexion);
                cmd.Connection = con;
                con.Open();
                ad.Fill(dsCronologia);
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                ReporteCronologia RCronologia = new ReporteCronologia();

                RCronologia.SetDataSource(dsCronologia.Tables[0]);

                ReportObject rptObjectTxtContrato = RCronologia.Section1.ReportObjects["TxtContrato"];
                TextObject opTxtContrato = (TextObject)rptObjectTxtContrato;
                opTxtContrato.Text = txtNumContrato.Text;

                ReportObject rpUsuario = RCronologia.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario = (TextObject)rpUsuario;
                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                crystalReportViewer2.ReportSource = RCronologia;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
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
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de la Cronología de un trámite de escrituracion', NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void RepHistorial()
        {
            try
            {
                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();

                SqlDataAdapter ad = new SqlDataAdapter();
                DataSet dsCronologia = new DataSet();
                dsCronologia.Clear();
                str = "SP_ConsultaCronologia";
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@NumContrato", txtNumContrato.Text));
                cmd.Parameters.Add(new SqlParameter("@tipo_usuario", tipoUsuario));
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = (cadena_conexion);
                cmd.Connection = con;
                con.Open();
                ad.Fill(dsCronologia);
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                ReporteHistorial RHistorial = new ReporteHistorial();
                RHistorial.SetDataSource(dsCronologia.Tables[0]);

                ReportObject rptObject = RHistorial.Section2.ReportObjects["TextNumContrato"];
                TextObject op = (TextObject)rptObject;
                op.Text = txtNumContrato.Text;

                ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario = (TextObject)rpUsuario;
                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                crystalReportViewer2.ReportSource = RHistorial;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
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
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte del historial de un trámite de escrituracion', NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();

            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void RepOperacionesUsuario()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {

                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();

                    SqlDataAdapter ad = new SqlDataAdapter();
                    DataSet dsCronologia = new DataSet();
                    dsCronologia.Clear();
                    str = "SP_ReporteOperacionesUsuario";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@USUARIO", txtUsuario.Text));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioU.Text)));

                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoU.Text)));
                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = (cadena_conexion);
                    cmd.Connection = con;
                    con.Open();
                    ad.Fill(dsCronologia);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    Copia_de_ReporteSolicitudesEnviadasCert RHistorial = new Copia_de_ReporteSolicitudesEnviadasCert();
                    RHistorial.SetDataSource(dsCronologia.Tables[0]);

                    ReportObject rptObject = RHistorial.Section2.ReportObjects["txtTotal"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = dsCronologia.Tables[0].Rows.Count.ToString();


                    ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RHistorial;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de operaciónes por usuario', NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);


                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void ResumenEscriturasEnTramiteJuridico()
        {
            try
            {

                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string titulo = "LISTADO ESCRITURAS EN TRAMITE JURIDICO";

                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasEnTramite";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE JURIDICO"));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen de escrituras en trámite júridico','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void EscriturasEnTramiteJuridico()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string strEnvio = "TRAMITE JURIDICO";


                    string titulo = "LISTADO DE ESCRITURAS EN " + strEnvio;



                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasEnTramite";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteSolicitudes RSolicitudesEn = new ReporteSolicitudes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = strEnvio;


                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();
                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite júridico','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ResumenEscriturasEnTramiteImpresas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string titulo = "LISTADO DE ESCRITURAS EN TRAMITE IMPRESAS";

                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasImpresas";
                    //str = "SP_ResumenEscriturasEnTramite";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE IMPRESAS"));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen de escrituras en trámite impresas','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        void EscriturasEnTramiteDevueltosADelegacion()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {


                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasDevueltosADelegacion";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteSolicitudesEscrituracionCanceladas RSolicitudesEn = new ReporteSolicitudesEscrituracionCanceladas();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";


                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;


                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


                    //ReportObject rptObject1 = RSolicitudesEn.Section1.ReportObjects["Text16"];
                    //TextObject op1 = (TextObject)rptObject1;
                    //op1.Text = "FECHA IMPRESION";

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de listado de tramites de escritura cancelados','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void EscriturasEnTramiteImpresas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {


                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasImpresas";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteSolicitudesImpresas RSolicitudesEn = new ReporteSolicitudesImpresas();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS EN TRAMITE IMPRESAS";


                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;


                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


                    //ReportObject rptObject1 = RSolicitudesEn.Section1.ReportObjects["Text16"];
                    //TextObject op1 = (TextObject)rptObject1;
                    //op1.Text = "FECHA IMPRESION";

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite impresas','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void EscriturasEnvidas()
        {
            //try
            //{
            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                string strNotario = "";
                if (cboxNotario.SelectedIndex >= 0)
                {
                    strNotario = cboxNotario.Text;
                }

                string titulo = "";
                if (intTipoReporte == 5)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A " + strEnvio;

                }
                else
                {
                    titulo = "LISTADO DE ESCRITURAS RECIBIDAS DE " + strEnvio;

                }
                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();
                DataSet dsEscriturasEN = new DataSet();
                SqlDataAdapter ad = new SqlDataAdapter();
                dsEscriturasEN.Clear();
                if (chktodoslosenvios.IsChecked == true)
                {
                    str = "SP_ReporteEscriturasEnviadasRecibidas2";
                }
                else
                {
                    str = "SP_ReporteEscriturasEnviadasRecibidaUltimoEnvio";
                }
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                cmd.Parameters.Add(new SqlParameter("@TIPOREPORTE", intTipoReporte));
                cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("@NOTARIO", strNotario));
                cmd.Parameters.Add(new SqlParameter("@OFICIO", txtOficio.Text));
                cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
                cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicio.Text)));
                cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTermino.Text)));
                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = cadena_conexion;
                cmd.Connection = con;
                con.Open();

                ad.Fill(dsEscriturasEN);
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                // ReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidas();
                // CopiaReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new CopiaReporteSolicitudesEnviadasRecibidas();


                if (strEnvio == "RESGUARDO")
                {
                    ReporteSolicitudesEnviadasRecibidasResguardo RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidasResguardo();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;


                    if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
                    {
                        rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                        TextObject op1 = (TextObject)rptObject;
                        op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
                    }

                    if (chkNotario.IsChecked == true)
                    {
                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                        TextObject Filtro = (TextObject)rptFiltro;
                        //   Filtro.Text = "NOTARIO: " + "";
                        Filtro.Text = "";
                    }
                    if (rbFecha.IsChecked == true)
                    {



                        ReportObject rptObjectTxtDe = RSolicitudesEn.Section2.ReportObjects["Text10"];
                        TextObject opTxtDe = (TextObject)rptObjectTxtDe;
                        opTxtDe.Text = "DE:";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "HASTA:";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

                        //FieldObject field = RSolicitudesEn.ReportDefinition.ReportObjects["FechaOperacion1"] as FieldObject;
                        //field.Width = 0;
                        //field.Height = 0;

                        ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                        TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                        opTxtFECHA.Text = "";
                    }

                    else
                    {
                        //if (txtOficio.Text != "")
                        //{


                        //    RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
                        //    ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                        //    TextObject Filtro2 = (TextObject)rptFiltro2;
                        //    Filtro2.Text = "OFICIO: " + txtOficio.Text;



                        //}




                        ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                        TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                        opTxtFECHA.Text = "FECHA DE ENVIO:";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = "";

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = "";

                    }

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                }


                if (strEnvio == "RESGUARDO-JURIDICO INTERNO")
                {
                    
                    //  ReporteSolicitudesRecibidasExp RSolicitudesEn = new ReporteSolicitudesRecibidasExp();
                  
                    ReporteSolicitudesEnviadasRecibidasResguardo RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidasResguardo();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A " + strEnvio;
                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;


                    
                    


                    //ReportObject rptObjectTxt = RSolicitudesEn.Section2.ReportObjects["Text1"];
                    //TextObject opTxt = (TextObject)rptObjectTxt;
                    //opTxt.Text = "FECHA ENVIO:";

                    if (rbFecha.IsChecked == true)
                    {



                        ReportObject rptObjectTxtDe = RSolicitudesEn.Section2.ReportObjects["Text10"];
                        TextObject opTxtDe = (TextObject)rptObjectTxtDe;
                        opTxtDe.Text = "DE:";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "HASTA:";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();


                    }

                    else
                    {

                        ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                        TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                        opTxtFECHA.Text = "FECHA DE ENVIO";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = "";

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = "";

                    }

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                }
                else
                {
                    CopiaReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new CopiaReporteSolicitudesEnviadasRecibidas();

                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;


                    if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
                    {
                        rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                        TextObject op1 = (TextObject)rptObject;
                        op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
                    }

                    if (chkNotario.IsChecked == true)
                    {
                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                        TextObject Filtro = (TextObject)rptFiltro;
                        //   Filtro.Text = "NOTARIO: " + "";
                        Filtro.Text = "";
                    }
                    if (rbFecha.IsChecked == true)
                    {



                        ReportObject rptObjectTxtDe = RSolicitudesEn.Section2.ReportObjects["Text10"];
                        TextObject opTxtDe = (TextObject)rptObjectTxtDe;
                        opTxtDe.Text = "DE:";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "HASTA:";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

                        FieldObject field = RSolicitudesEn.ReportDefinition.ReportObjects["FechaOperacion1"] as FieldObject;
                        field.Width = 0;
                        field.Height = 0;

                        ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                        TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                        opTxtFECHA.Text = "";
                    }
                    else
                    {
                        if (txtOficio.Text != "")
                        {


                            RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
                            ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                            TextObject Filtro2 = (TextObject)rptFiltro2;
                            Filtro2.Text = "OFICIO: " + txtOficio.Text;



                        }




                        ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                        TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                        opTxtFECHA.Text = "FECHA DE ENVIO:";

                        ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                        TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                        opTxtFechaInicio.Text = "";

                        ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                        TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;
                        opTxtHasta.Text = "";

                        ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                        TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                        opTxtFechaTermino.Text = "";

                    }

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                }


                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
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
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras enviadas a " + strEnvio + "'," + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();
                stpMensaje.Children.Remove(uc_image);
            });
            /// }
            //catch (Exception error)
            //{
            //  MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }


        void EscriturasRecibidasConError()
        {
            //try
            //{
            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                string strNotario = "";
                if (cboxNotario.SelectedIndex >= 0)
                {
                    strNotario = cboxNotario.Text;
                }

                string titulo = "";


                titulo = "LISTADO DE ESCRITURAS RECIBIDAS DE " + strEnvio;


                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();
                DataSet dsEscriturasEN = new DataSet();
                SqlDataAdapter ad = new SqlDataAdapter();
                dsEscriturasEN.Clear();

                str = "SP_ReporteEscriturasRecibidaUltimoEnvioError";

                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                // cmd.Parameters.Add(new SqlParameter("@TIPOREPORTE", 0));
                cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("@NOTARIO", strNotario));
                cmd.Parameters.Add(new SqlParameter("@OFICIO", txtOficio.Text));
                cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
                cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicio.Text)));
                cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTermino.Text)));

                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = cadena_conexion;
                cmd.Connection = con;
                con.Open();

                ad.Fill(dsEscriturasEN);
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                // ReporteSolicitudesEnviadasRecibidas RSolicitudesEn = new ReporteSolicitudesEnviadasRecibidas();
                ReporteSolicitudesError RSolicitudesEn = new ReporteSolicitudesError();

                RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                TextObject Total = (TextObject)rptTotal;
                Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();


                ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                TextObject op = (TextObject)rptObject;
                op.Text = titulo;


                if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
                {
                    rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                    TextObject op1 = (TextObject)rptObject;
                    op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
                }

                if (chkNotario.IsChecked == true)
                {
                    ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                    TextObject Filtro = (TextObject)rptFiltro;
                    //   Filtro.Text = "NOTARIO: " + "";
                    Filtro.Text = "";
                }


                //else
                //{
                //    if (txtOficio.Text != "")
                //    {


                //        RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
                //        ReportObject rptFiltro2 = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                //        TextObject Filtro2 = (TextObject)rptFiltro2;
                //        Filtro2.Text = "OFICIO: " + txtOficio.Text;



                //    }




                //    ReportObject rptObjectTxtfECHA = RSolicitudesEn.Section2.ReportObjects["Text12"];
                //    TextObject opTxtFECHA = (TextObject)rptObjectTxtfECHA;
                //    opTxtFECHA.Text = "FECHA DE ENVIO:";

                ReportObject rptObjectTxtFechaInicio = RSolicitudesEn.Section2.ReportObjects["TxtFechaInicio"];
                TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                opTxtFechaInicio.Text = dtpFechaInicio.Text;

                //    ReportObject rptObjectTxtHasta = RSolicitudesEn.Section2.ReportObjects["Text11"];
                //    TextObject opTxtHasta = (TextObject)rptObjectTxtHasta;


                ReportObject rptObjectTxtFechaTermino = RSolicitudesEn.Section2.ReportObjects["TxtFechaTermino"];
                TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                opTxtFechaTermino.Text = dtpFechaTermino.Text;

                //}

                ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario = (TextObject)rpUsuario;
                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                crystalReportViewer2.ReportSource = RSolicitudesEn;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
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
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras enviadas a " + strEnvio + "'," + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();
                stpMensaje.Children.Remove(uc_image);
            });
            /// }
            //catch (Exception error)
            //{
            //  MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }
        void ResumenEscriturasEnviosRecibidas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string titulo;
                    if (intOperacion == 1)
                        titulo = "LISTADO ESCRITURAS ENVIADAS A " + strEnvio;
                    else
                        titulo = "LISTADO ESCRITURAS RECIBIDAS DE " + strEnvio;

                    // string str = "";


                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ResumenEscriturasEnviasRecibidas1";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioGralEnvios.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoGralEnvios.Text)));
                    cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;


                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioGralEnvios.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoGralEnvios.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);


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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen " + titulo + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                    cmdSiguiente.IsEnabled = true;
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void EscriturasFinalizadas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {


                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasFinalizadas";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();


                    if (chkReporte.IsChecked == true)
                    {

                        // ReporteFinalizadasDatosRegistro RSolicitudesEn = new ReporteFinalizadasDatosRegistro();
                        ReporteFinalizadasConFecha RSolicitudesEn = new ReporteFinalizadasConFecha();
                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);
                        if (chkEntregadas.IsChecked == true)
                        {

                            ReportObject rptObject = RSolicitudesEn.Section2.ReportObjects["txtEnvio"];
                            TextObject op = (TextObject)rptObject;
                            op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
                        }
                        else
                        {

                            ReportObject rptObject = RSolicitudesEn.Section2.ReportObjects["txtEnvio"];
                            TextObject op = (TextObject)rptObject;
                            op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
                        }


                        ReportObject rptFechaInicio = RSolicitudesEn.Section2.ReportObjects["txtFechaInicio"];
                        TextObject FechaInicio = (TextObject)rptFechaInicio;
                        FechaInicio.Text = dtpFechaInicioG.Text;

                        ReportObject rptFechaTermino = RSolicitudesEn.Section2.ReportObjects["txtFechaTermino"];
                        TextObject FechaTermino = (TextObject)rptFechaTermino;
                        FechaTermino.Text = dtpFechaTerminoG.Text;

                        ReportObject rptTotal = RSolicitudesEn.Section2.ReportObjects["txtTotal"];
                        TextObject Total = (TextObject)rptTotal;
                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                        TextObject opUsuario = (TextObject)rpUsuario;
                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                        crystalReportViewer2.ReportSource = RSolicitudesEn;
                    }
                    else
                    {

                        ReporteSolicitudesConFinca RSolicitudesEn1 = new ReporteSolicitudesConFinca();
                        RSolicitudesEn1.SetDataSource(dsEscriturasEN.Tables[0]);
                        if (chkEntregadas.IsChecked == true)
                        {

                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["txtEnvio"];
                            TextObject op = (TextObject)rptObject;
                            op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
                        }
                        else
                        {

                            ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["txtEnvio"];
                            TextObject op = (TextObject)rptObject;
                            op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
                        }


                        ReportObject rptFechaInicio = RSolicitudesEn1.Section2.ReportObjects["txtFechaInicio"];
                        TextObject FechaInicio = (TextObject)rptFechaInicio;
                        FechaInicio.Text = dtpFechaInicioG.Text;

                        ReportObject rptFechaTermino = RSolicitudesEn1.Section2.ReportObjects["txtFechaTermino"];
                        TextObject FechaTermino = (TextObject)rptFechaTermino;
                        FechaTermino.Text = dtpFechaTerminoG.Text;

                        ReportObject rptTotal = RSolicitudesEn1.Section2.ReportObjects["txtTotal"];
                        TextObject Total = (TextObject)rptTotal;
                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                        ReportObject rpUsuario = RSolicitudesEn1.Section2.ReportObjects["TextUsuario"];
                        TextObject opUsuario = (TextObject)rpUsuario;
                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                        crystalReportViewer2.ReportSource = RSolicitudesEn1;
                    }

                    // RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras finalizadas','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }






        public void SolicitudesRecibidas69Meses()
        {
            int opcion = 1;
            try
            {
                string titulo = "";
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    if (rb6Meses.IsChecked == true)
                    {
                        opcion = 1;
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS CON  6 MESES DE ANTIGÜEDAD SIN FINALIZAR";
                    }
                    else
                    {
                        opcion = 2;
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS CON  9 MESES O MÁS DE ANTIGÜEDAD SIN FINALIZAR";
                    }


                    ReporteSolicitudesRecibidasExpMeses objRpt = new ReporteSolicitudesRecibidasExpMeses();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    strOperacion = cboxEstatus.Text;
                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = "SP_ReporteEscrituras69Meses";
                    cmd.CommandType = CommandType.StoredProcedure;


                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("Opcion", opcion));



                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    //if (tipoUsuarioReporte == 58)
                    //{
                    //    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    //    TextObject op = (TextObject)rptObject;
                    //    op.Text = "AREA: DELEGACION";
                    //}


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = titulo;
                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioG.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoG.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes recibidas area juridica(exp)',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        void EscriturasEntregadas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {


                    //string titulo = "LISTADO ESCRITURAS IMPRESAS " + "TRAMITE IMPRESA";

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasFinalizadas";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();





                    ReporteSolicitudesEntregadas RSolicitudesEn1 = new ReporteSolicitudesEntregadas();
                    RSolicitudesEn1.SetDataSource(dsEscriturasEN.Tables[0]);
                    if (chkEntregadas.IsChecked == true)
                    {

                        ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["texTitulo"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
                    }
                    else
                    {

                        ReportObject rptObject = RSolicitudesEn1.Section2.ReportObjects["texTitulo"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
                    }


                    ReportObject rptFechaInicio = RSolicitudesEn1.Section2.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn1.Section2.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rptTotal = RSolicitudesEn1.Section2.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = RSolicitudesEn1.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                    crystalReportViewer2.ReportSource = RSolicitudesEn1;


                    // RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras finalizadas','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        //

        void ResumenEscriturasRecibidasExpPrimeraVez()
        {
            try
            {
                string titulo = "";

                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    //if (tipoUsuario == 58)
                    //{
                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
                    //}
                    //else if (tipoUsuario == 59)
                    //{
                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
                    //}
                    //else if (tipoUsuario == 60)
                    //{
                    //    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
                    //}
                    //if (tipoUsuario == 61)
                    //{
                    titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
                    // }


                    string tituloReporte = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasRecExpedientesPrimeraVez";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FechaTermino", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@tipo_usuario1", tipoUsuario));
                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;
                    tituloReporte = op.Text;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        void ResumenEscriturasRecibidasExp()
        {
            try
            {
                string titulo = "";

                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    if (tipoUsuario == 58)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
                    }
                    else if (tipoUsuario == 59)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
                    }
                    else if (tipoUsuario == 60)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
                    }
                    if (tipoUsuario == 61)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
                    }


                    string tituloReporte = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasRecExpedientes";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@FechaInicio", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FechaTermino", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@tipo_usuario1", tipoUsuario));
                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;
                    tituloReporte = op.Text;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        void ResumenEscriturasFinalizadas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    // string titulo = "LISTADO ESCRITURAS EN TRAMITE IMPRESAS";
                    string tituloReporte = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasFinalizadas";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE IMPRESAS"));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@entregada", chkEntregadas.IsChecked));
                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    if (chkEntregadas.IsChecked == true)
                    {

                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "LISTADO DE ESCRITURAS ENTREGADAS";
                        tituloReporte = op.Text;
                    }
                    else
                    {

                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "LISTADO DE ESCRITURAS FINALIZADAS";
                        tituloReporte = op.Text;
                    }

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen  " + tituloReporte + "','" + dtpFechaInicio.Text + "-" + dtpFechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void EscriturasEn()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string str = "";
                    string strFiltro = "";
                    string strNotario = "";
                    if (cboxNotario.SelectedIndex > 0)
                    {
                        strNotario = cboxNotario.Text;
                    }
                    string titulo = "LISTADO ESCRITURAS EN " + strEnvio;

                    if (intOperacion > 2)
                    { strFiltro = strNotario = cboxNotario.Text; }

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ReporteEscriturasEn4";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                    cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@NOTARIO", cboxNotarioA.Text));
                    cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioA.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoA.Text)));

                    ////cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", strFechaInicio));
                    ////cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", strFechaTermino));

                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;
                    //ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    //ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();


                    if (strEnvio != "ENTREGADAS")
                    {

                        ReporteSolicitudesEn RSolicitudesEn = new ReporteSolicitudesEn();
                        if (cboxEnvioA.Text == "RESGUARDO")
                        {
                            RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;

                        }
                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                        if (intOperacion == 6 || intOperacion == 7 || intOperacion == 8)
                        {


                            ReportObject rptFechaInicioArea = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                            TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                            FechaInicioArea.Text = dtFechaInicioA.Text;

                            ReportObject rptFechaTerminoArea = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                            TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                            FechaTerminoArea.Text = dtFechaTerminoA.Text;

                        }
                        else
                        {
                            ReportObject rptText10 = RSolicitudesEn.Section1.ReportObjects["Text10"];
                            TextObject Text10 = (TextObject)rptText10;
                            Text10.Text = "";

                            ReportObject rptText12 = RSolicitudesEn.Section1.ReportObjects["Text12"];
                            TextObject Text12 = (TextObject)rptText12;
                            Text12.Text = "";

                            ReportObject rptText14 = RSolicitudesEn.Section1.ReportObjects["Text14"];
                            TextObject Text14 = (TextObject)rptText14;
                            Text14.Text = "";

                            ReportObject rptFechaInicioArea = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                            TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                            FechaInicioArea.Text = "";

                            ReportObject rptFechaTerminoArea = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                            TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                            FechaTerminoArea.Text = "";
                        }


                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                        TextObject Total = (TextObject)rptTotal;
                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "LISTADO DE ESCRITURAS EN " + strEnvio; ;


                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                        TextObject Filtro = (TextObject)rptFiltro;
                        Filtro.Text = strFiltro;

                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                        TextObject opUsuario = (TextObject)rpUsuario;
                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                        crystalReportViewer2.ReportSource = RSolicitudesEn;
                    }
                    else
                    {

                        ReporteSolicitudesEnviadas RSolicitudesEn = new ReporteSolicitudesEnviadas();

                        if (cboxEnvioA.Text == "RESGUARDO" || cboxEnvioA.Text == "RESGUARDO-DELEGACION")
                        {
                            RSolicitudesEn.GroupHeaderSection3.SectionFormat.EnableSuppress = true;
                        }


                        RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);
                        ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                        TextObject Total = (TextObject)rptTotal;
                        Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();

                        ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = titulo;


                        ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                        TextObject Filtro = (TextObject)rptFiltro;
                        Filtro.Text = strFiltro;

                        ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                        TextObject opUsuario = (TextObject)rpUsuario;
                        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                        crystalReportViewer2.ReportSource = RSolicitudesEn;
                    }

                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
                    //try
                    //{
                    //    ClsConfiguracion = new ClassConfiguracion();
                    //    ClsConfiguracion.Cargar_Datos();
                    //    con = new SqlConnection();
                    //    cmd = new SqlCommand();
                    //    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    //    cmd.Connection = con;
                    //    con.Open();
                    //    // Registrar las escrituras como empaquetada paqenv = 1
                    //    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en " + strEnvio + "',NULL)";
                    //    cmd.CommandText = str;
                    //    cmd.ExecuteNonQuery();
                    //    con.Close();
                    //}
                    //catch { }
                    window2.ShowDialog();

                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        void ResumenPorMesRecibidas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "select * from SF_@RecibidasxMes(" + txtAño.Text + ")";
                    cmd.CommandText = str;

                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS RECIBIDAS RESUMIDAS POR MES EN EL " + txtAño.Text;
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        void ResumenPorMesRecibidasPrimeraVez()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "select * from SF_@RecibidasxMesPrimeraVez(" + txtAño.Text + ")";
                    cmd.CommandText = str;

                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS RECIBIDAS RESUMIDAS POR MES EN EL " + txtAño.Text;
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }


        void ResumenEscriturasAprobadasJurPorMes()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "select * from dbo.SF_@AprobadasJuridicoxMes(" + txtAño.Text + ")";
                    cmd.CommandText = str;

                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS APROBADAS JURIDICO RESUMIDAS POR MES EN EL " + txtAño.Text;
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void ResumenPorMes()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "select * from dbo.SF_@FinalizadasxMes(" + txtAño.Text + ")";
                    cmd.CommandText = str;

                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.Add(new SqlParameter("@Año", txtAño.Text));


                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumenMes RSolicitudesEn = new ReporteResumenMes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);




                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS FINALIZADAS RESUMIDAS POR MES EN EL " + txtAño.Text;
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void ResumenEscriturasAprobadasJur()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasAprobadasJuridico";
                    cmd.CommandText = str;

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE JURIDICO"));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoG.Text)));
                    cmd.Parameters.Add(new SqlParameter("@fecha", 1));

                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    //ReportObject rptFecha1 = RSolicitudesEn.Section1.ReportObjects["Text12"];
                    //TextObject Fecha1 = (TextObject)rptFecha1;
                    //Fecha1.Text = "";

                    //ReportObject rptFecha2 = RSolicitudesEn.Section1.ReportObjects["Text6"];
                    //TextObject Fecha2 = (TextObject)rptFecha2;
                    //Fecha2.Text = "";

                    //ReportObject rptFecha3 = RSolicitudesEn.Section1.ReportObjects["Text10"];
                    //TextObject Fecha3 = (TextObject)rptFecha3;
                    //Fecha3.Text = "";

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;


                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS APROBADAS POR JURIDICO";
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void ResumenEscriturasEn()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    string reporteTitulo = "";
                    string str = "";
                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();
                    str = "SP_ResumenEscriturasEnActual1";
                    cmd.CommandText = str;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                    if (rbFechaA.IsChecked == false)
                    {
                        dtFechaInicioA.Text = "14-05-2012";
                        dtFechaTerminoA.Text = DateTime.Today.ToString();
                    }

                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtFechaInicioA.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtFechaTerminoA.Text)));
                    cmd.Parameters.Add(new SqlParameter("@fecha", rbFechaA.IsChecked));


                    cmd.CommandTimeout = 0;

                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteResumen RSolicitudesEn = new ReporteResumen();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    //ReportObject rptFecha1 = RSolicitudesEn.Section1.ReportObjects["Text12"];
                    //TextObject Fecha1 = (TextObject)rptFecha1;
                    //Fecha1.Text = "";

                    //ReportObject rptFecha2 = RSolicitudesEn.Section1.ReportObjects["Text6"];
                    //TextObject Fecha2 = (TextObject)rptFecha2;
                    //Fecha2.Text = "";

                    //ReportObject rptFecha3 = RSolicitudesEn.Section1.ReportObjects["Text10"];
                    //TextObject Fecha3 = (TextObject)rptFecha3;
                    //Fecha3.Text = "";

                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtFechaInicioA.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtFechaTerminoA.Text;


                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["txtTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "LISTADO ESCRITURAS EN " + strEnvio;
                    reporteTitulo = op.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte-resumen" + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        public void PorArea()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    ReporteSolicitudes objRpt = new ReporteSolicitudes();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    string reporteTitulo = "";
                    strOperacion = cboxEstatus.Text;
                    if (rbSolicitudesAprobadas.IsChecked == true)
                    {
                        strOperacion = "APROBADOS";
                        tipoUsuarioReporte = 58;
                    }


                    if (strOperacion == "PENDIENTES" && cboxArea.Text == "JURIDICO")
                    {
                        strOperacion = "POR APROBAR";
                    }

                    if (cboxEstatus.Text == "PARA REVISIÓN")
                    {
                        strOperacion = "DEVUELTOS";
                    }

                    if (cboxEstatus.Text == "APROBADAS")
                    {
                        strOperacion = "APROBADOS";
                    }

                    if (cboxEstatus.Text == "FINALIZADAS")
                    {
                        strOperacion = "FINALIZADOS";
                    }
                    if (cboxEstatus.Text == "EN PAUSA Y/O DEVUELTAS")
                    {
                        strOperacion = "DETENIDOS";
                    }
                    if (cboxEstatus.Text == "APROBADAS POR DELEGACION-SIN FINALIZAR" || rbSolicitudesAprobadasSinFinalizar.IsChecked == true || rbSolicitudesAprobadasSinFin.IsChecked == true)
                    {
                        tipoUsuarioReporte = 58;
                        strOperacion = "VOBODEL_SINFINALIZAR";
                    }



                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();

                    SqlDataAdapter ad = new SqlDataAdapter();

                    str = "SP_ImprimirSolicitudes1";
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    if (tipoUsuarioReporte == 58)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: DELEGACION";
                    }
                    if (tipoUsuarioReporte == 59)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: TECNICA";
                    }
                    if (tipoUsuarioReporte == 60)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: FINANZAS";
                    }
                    if (tipoUsuarioReporte == 61)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: JURIDICO";
                    }


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    if (strOperacion == "POR APROBAR")
                    { strOperacion = "PENDIENTES"; }

                    else if (strOperacion == "DEVOLUCIONES")
                    {

                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";
                    }
                    else if (strOperacion == "DETENIDOS")
                    {

                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA EN PAUSA Y/O DEVUELTAS";
                    }
                    else if (strOperacion == "DEVUELTOS")
                    {
                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA PARA REVISIÓN";
                        reporteTitulo = opTitulo.Text;
                    }

                    else if (strOperacion == "FINALIZADOS")
                    {
                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA FINALIZADAS";
                        reporteTitulo = opTitulo.Text;
                    }
                    else if (strOperacion == "APROBADOS")
                    {
                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA APROBADAS";
                        reporteTitulo = opTitulo.Text;
                    }
                    if (strOperacion == "VOBODEL_SINFINALIZAR")
                    {
                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CON VOBO DE DELEGACION SIN FINALIZAR";

                        // opTitulo.Text = strOperacion;
                    }
                    else
                    {
                        opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA " + strOperacion;

                        // opTitulo.Text = strOperacion;
                    }

                    reporteTitulo = opTitulo.Text;
                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte " + reporteTitulo + "',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        public void SolicitudesCapturadas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    ReporteSolicitudes objRpt = new ReporteSolicitudes();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    strOperacion = cboxEstatus.Text;
                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = "SP_DatosSolicitudesCapturadas";
                    cmd.CommandType = CommandType.StoredProcedure;


                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    if (tipoUsuarioReporte == 58)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: DELEGACION";
                    }


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CAPTURADAS";

                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes capturasdas',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        public void SolicitudesVencidas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    ReporteSolicitudesVencidas objRpt = new ReporteSolicitudesVencidas();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    strOperacion = cboxEstatus.Text;
                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = "SP_DatosSolicitudesVencidas";
                    cmd.CommandType = CommandType.StoredProcedure;


                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioArea.Text));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoArea.Text));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuarioReporte));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    if (tipoUsuarioReporte == 58)
                    {
                        ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                        TextObject op = (TextObject)rptObject;
                        op.Text = "AREA: DELEGACION";
                    }


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE ESCRITURAS VENCIDAS";

                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioArea.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoArea.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes capturasdas',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        public void SolicitudesRecibidasExpPrimeraVez()
        {
            try
            {
                string titulo = "";
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    if (tipoUsuario == 58)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
                    }
                    else if (tipoUsuario == 59)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
                    }
                    else if (tipoUsuario == 60)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
                    }
                    if (tipoUsuario == 61)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
                    }


                    ReporteSolicitudesRecibidasExp objRpt = new ReporteSolicitudesRecibidasExp();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    strOperacion = cboxEstatus.Text;
                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = "SP_DatosSolicitudesRecExpPrimeraVez";
                    cmd.CommandType = CommandType.StoredProcedure;


                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioG.Text));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoG.Text));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    //if (tipoUsuarioReporte == 58)
                    //{
                    //    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    //    TextObject op = (TextObject)rptObject;
                    //    op.Text = "AREA: DELEGACION";
                    //}


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = titulo;
                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioG.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoG.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes recibidas area juridica(exp)',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        public void SolicitudesRecibidasExp()
        {
            try
            {
                string titulo = "";
                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    if (tipoUsuario == 58)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR DELEGACION";
                    }
                    else if (tipoUsuario == 59)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR TENICA";
                    }
                    else if (tipoUsuario == 60)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR FINANZAS";
                    }
                    if (tipoUsuario == 61)
                    {
                        titulo = "LISTADO SOLICITUDES DE ESCRITURAS RECIBIDAS POR JURIDICO";
                    }


                    ReporteSolicitudesRecibidasExp objRpt = new ReporteSolicitudesRecibidasExp();
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                    Window2 window2 = new Window2();
                    string str;
                    strOperacion = cboxEstatus.Text;
                    WindowsFormsHost host = new WindowsFormsHost();

                    DataSet ds = new DataSet();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = "SP_DatosSolicitudesRecExp";
                    cmd.CommandType = CommandType.StoredProcedure;


                    //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", dtpFechaInicioG.Text));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", dtpFechaTerminoG.Text));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));


                    cmd.CommandText = str;

                    ad.SelectCommand = cmd;

                    con.ConnectionString = cadena_conexion;

                    cmd.Connection = con;
                    con.Open();


                    ad.Fill(ds);
                    objRpt.SetDataSource(ds.Tables[0]);

                    //if (tipoUsuarioReporte == 58)
                    //{
                    //    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    //    TextObject op = (TextObject)rptObject;
                    //    op.Text = "AREA: DELEGACION";
                    //}


                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = titulo;
                    ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                    FechaInicioArea.Text = dtpFechaInicioG.Text; ;

                    ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                    FechaTerminoArea.Text = dtpFechaTerminoG.Text; ;

                    ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = ds.Tables[0].Rows.Count.ToString();

                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    crystalReportViewer2.ReportSource = objRpt;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de solcitudes recibidas area juridica(exp)',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }

            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }
        void SP_ReporteEscriturasEnTramitesAreas()
        {
            try
            {
                this.Dispatcher.Invoke((ThreadStart)delegate
                {

                    //if (cboxAreaSol.SelectedIndex > 0)
                    //{
                    strEnvioSol = cboxAreaSol.Text;
                    //}




                    string titulo = "LISTADO DE SOLICITUDES DE ESCRITURAS QUE ESTAN EN TRAMITE  EN EL ÁREA " + strEnvioSol;

                    int iddelegacion = Convert.ToInt16(cboxDelegacionArea.SelectedValue);

                    Window2 window2 = new Window2();
                    WindowsFormsHost host = new WindowsFormsHost();
                    SqlCommand cmd = new SqlCommand();
                    SqlConnection con = new SqlConnection();
                    DataSet dsEscriturasEN = new DataSet();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    dsEscriturasEN.Clear();

                    cmd.CommandText = "SP_ReporteEscriturasEnTramitesAreas";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@ENVIO", "TRAMITE " + strEnvioSol));
                    cmd.Parameters.Add(new SqlParameter("@IDDELEGACION", iddelegacion));
                    cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicioArea.Text)));
                    cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTerminoArea.Text)));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;
                    con.ConnectionString = cadena_conexion;
                    cmd.Connection = con;
                    con.Open();

                    ad.Fill(dsEscriturasEN);
                    CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                    ReporteSolicitudes RSolicitudesEn = new ReporteSolicitudes();
                    RSolicitudesEn.SetDataSource(dsEscriturasEN.Tables[0]);

                    ReportObject rptObject = RSolicitudesEn.Section1.ReportObjects["texTitulo"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = titulo;


                    ReportObject rptFechaInicio = RSolicitudesEn.Section1.ReportObjects["txtFechaInicio"];
                    TextObject FechaInicio = (TextObject)rptFechaInicio;
                    FechaInicio.Text = dtpFechaInicioG.Text;

                    ReportObject rptFechaTermino = RSolicitudesEn.Section1.ReportObjects["txtFechaTermino"];
                    TextObject FechaTermino = (TextObject)rptFechaTermino;
                    FechaTermino.Text = dtpFechaTerminoG.Text;

                    ReportObject rpUsuario = RSolicitudesEn.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                    ReportObject rptTotal = RSolicitudesEn.Section1.ReportObjects["txtTotal"];
                    TextObject Total = (TextObject)rptTotal;
                    Total.Text = dsEscriturasEN.Tables[0].Rows.Count.ToString();
                    crystalReportViewer2.ReportSource = RSolicitudesEn;
                    host.Child = crystalReportViewer2;
                    window2.Master.Children.Add(host);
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','" + txtNumContrato.Text + "','Visualizó reporte de escrituras en trámite por diferentes áreas!','" + FechaInicio.Text + "-" + FechaTermino.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    window2.ShowDialog();
                    stpMensaje.Children.Remove(uc_image);
                });
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void rbFechaA_Checked(object sender, RoutedEventArgs e)
        {
            dtFechaInicioA.IsEnabled = true;
            dtFechaTerminoA.IsEnabled = true;
            dtFechaInicioA.Text = "14-05-2012";
        }

        private void rbFechaA_Unchecked(object sender, RoutedEventArgs e)
        {
            dtFechaInicioA.Text = "14-05-2012";
            dtFechaInicioA.IsEnabled = false;
            dtFechaTerminoA.IsEnabled = false;
        }

        private void chktodoslosenvios_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void chktodoslosenvios_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void rbDevueltosDelegacion_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Hidden;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Solcitudes de escritura canceladas";
        }

        private void rbRecExp_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;
            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;
            groupBoxRecibidasExp.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            //rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Solicitudes Recibidas (Expedientes)";
        }

        private void rbRecExp2_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;
            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            //rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Solicitudes Recibidas (Expedientes)";
        }

        private void rbEscritruasEntregadasDel_Checked(object sender, RoutedEventArgs e)
        {

            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Hidden;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte:Escrituras Entregadas";

        }

        private void rbVencidas_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            //rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Solicitudes Vencidas";

        }

        private void rbSolicitudesAprobadasSinFinalizar_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbSolicitudesCapturadas.IsChecked = false;
            rbSolicitudesCapturadas2.IsChecked = false;
            lblBarra.Content = "Reporte: Escrituras aprobadas sin Finalizar";
        }

        private void rbSolicitudesAprobadasSinFin_Checked(object sender, RoutedEventArgs e)
        {
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Visible;

            rbCronologia.IsChecked = false;
            //rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            lblBarra.Content = "Reporte: Escrituras aprobadas sin Finalizar";
        }

        private void rbSolicitudesCapturadas2_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            rbCronologiaTiempo.Visibility = Visibility.Hidden;
            rbCronologiaSimple.Visibility = Visibility.Hidden;
            rbDetallado.Visibility = Visibility.Visible;
            rbGeneral.Visibility = Visibility.Hidden;

            rbCronologia.IsChecked = false;
            rbTramiteJuridico.IsChecked = false;
            rbImpresas.IsChecked = false;
            rbEnviadas.IsChecked = false;
            rbRecibidas.IsChecked = false;
            rbConFinca.IsChecked = false;
            rbActualmenteEn.IsChecked = false;
            rbActividades.IsChecked = false;
            rbPorArea.IsChecked = false;
            rbSolicitudesAprobadas.IsChecked = false;

            lblBarra.Content = "Reporte: Escrituras capturadas";
        }



        private void rbSolicitudesEnDel_Checked(object sender, RoutedEventArgs e)
        {
            lblBarra.Content = "Reporte: Solicitudes de Escritura En:";
        }

        private void cboxAreaSol_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void rbResumenEscriturasAprobadasJur_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void rbGeneralxMes_Checked(object sender, RoutedEventArgs e)
        {

            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;
            rbGeneralR.IsChecked = false;

            lblBarra.Content = lblBarra.Content + " > General Por Mes:";


        }

        private void rbResumenEscriturasAprobadasJur_Checked_1(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
            lblBarra.Content = "Reporte: Resumen de Escrituras Aprobadas-Juridico:";
        }

        private void rbGeneral_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void rbGeneralxMes_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void rbGeneralR_Checked(object sender, RoutedEventArgs e)
        {
            rbGeneralxMes.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbGeneralporMesR.IsChecked = false;
            rbDetalladoR.IsChecked = false;

            try
            {
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }
            }
            catch { }

            lblBarra.Content = lblBarra.Content + " > General (Primera Vez)";

        }


        private void rbDetalladoR_Checked(object sender, RoutedEventArgs e)
        {
            rbGeneralxMes.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;

            rbGeneralporMesR.IsChecked = false;
            rbGeneralR.IsChecked = false;

            try
            {
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }
            }
            catch { }

            lblBarra.Content = lblBarra.Content + " > Detallado (Primera Vez)";
        }

        private void rbGeneralporMesR_Checked(object sender, RoutedEventArgs e)
        {
            rbGeneralxMes.IsChecked = false;
            rbDetallado.IsChecked = false;
            rbGeneral.IsChecked = false;


            rbDetallado.IsChecked = false;
            rbGeneralR.IsChecked = false;


            try
            {
                if (lblBarra.Content.ToString().IndexOf(">") > 0)
                {
                    lblBarra.Content = lblBarra.Content.ToString().Substring(0, lblBarra.Content.ToString().LastIndexOf(">"));
                }
            }
            catch { }
            lblBarra.Content = lblBarra.Content + " > General Por Mes:";
        }

        private void radioButton3_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
        }

        private void rbIndicadoresDetallado_Checked(object sender, RoutedEventArgs e)
        {
            groupBoxRecibidasExp.Visibility = Visibility.Hidden;
        }

        private void rbListado69_Checked(object sender, RoutedEventArgs e)
        {
            lblBarra.Content = "Reporte: Listado de Escrituras con más de 6 y 9 meses de antigüedad:";
        }




    }
}
