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
using WpfApplication2.CLASES;
using System.Threading;
using System.Data;
using System.Diagnostics;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wMenu.xaml
    /// </summary>
    public partial class wMenu : Window
    {
        public int tipo_usuario;
       public int clave_usuario;
       cVariablesGlobales cVariables;
        public ClassConfiguracion ClsConfiguracion;
        public ClassLetra Convertidor;
        public Boolean permiso_registrar_finca;
        public Boolean permiso_reimprimir = false;
        public Boolean permiso_imprimir = false;
        ClassFtp classftp = new ClassFtp();
        UMensaje uc_imageMenu = new UMensaje();
        Boolean usuarioConsulta = false;
        string nombreUsuario = "";
        string areaUsuario = "Delegacion";
        Boolean usuarioCertificados = false;
        string LinkFecha = "www.google.com";
        string rutaDescarga = @"C:\\Vivienda/Escrituracion/IMAGENES/";
        public wMenu()
        {
            InitializeComponent();
            tipo_usuario = 0; ;
           // clave_usuario = 0;
           cVariables = new cVariablesGlobales();
            ClsConfiguracion = new ClassConfiguracion();
            Convertidor = new ClassLetra();

        }



        public void cargarDatosFechasConmemorativas()
        {

            string str;
            // txtNUmEscritura.Text = num_escritura;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            string dia = Convert.ToString((int)DateTime.Now.Day);
            string mes = Convert.ToString((int)DateTime.Now.Month);
            str = " select top(1)* from CatalogoDeFechasConmemorativas where IdEstatus=0 and dia=" + dia + " and mes=" + mes + "";
       
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            listViewDetalles.ItemsSource = ds.Tables[0].DefaultView;
            con.Close();
            System.Data.DataRowView renglon;
            try
            {
                renglon = (System.Data.DataRowView)listViewDetalles.Items[0];

               lblNombreFecha.Content = renglon.Row.ItemArray[1].ToString();
               lblComentarioFecha.Content= renglon.Row.ItemArray[2].ToString();
             
              
           
              if (renglon.Row.ItemArray[9].ToString() == "1")
              {
                  imgFecha.Visibility = Visibility.Visible;
              }


               if(  renglon.Row.ItemArray[3].ToString()!="")
               {
                  texblokNombreFecha.Text = renglon.Row.ItemArray[1].ToString();
                   texblokNombreFecha.Visibility = Visibility.Visible;
                  lblNombreFecha.Visibility = Visibility.Hidden;
                   LinkFecha = renglon.Row.ItemArray[3].ToString();

                   
                 
               }
               
            }
            catch { }



        
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

           
          
             //new System.Threading.Thread(descargarImagenes).Start();
             //this.stpMensajeMenu.Children.Add(uc_imageMenu);
            this.txbServidor.Text = ClsConfiguracion.nomserverEsc.ToUpper();
            this.txbBaseDatos.Text = ClsConfiguracion.nombaseEsc.ToUpper();
            txbFecha.Text = DateTime.Today.ToLongDateString().ToUpper();
            txbHora.Text = DateTime.Now.ToShortTimeString();

            toolBarGeneral.IsEnabled = false;
            toolBarJuridico.IsEnabled = false;
            toolBarTecnica.IsEnabled = false;


            //new System.Threading.Thread(DescargandoImagenes).Start();
            permiso_registrar_finca = false;
            int clave_permiso;
           // toolBarGeneral.Visibility = Visibility.Visible;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            String str;
            ClsConfiguracion.Cargar_Datos();           
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            str = "SELECT isnull(NOMBRE,'') +' '+ isnull(PATERNO,'')+' '+ isnull(MATERNO,'') FROM PERSONAL WHERE  idempleado = " + clave_usuario.ToString();
            cmd.CommandText = str;
             nombreUsuario = cmd.ExecuteScalar().ToString();

            //lblUsuario.Content = nombreUsuario;
            con = new SqlConnection();
            cmd = new SqlCommand();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            con.Close();
            cmd.Connection = con;
            con.Open();
            str = "SELECT  idactividad from privilegios where idpersonal = " + clave_usuario.ToString() + " and IdEstatus=0 and (FechaVencimiento > getdate() or FechaVencimiento is null) order by idactividad desc";

            cmd.CommandText = str;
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

                        case 87:
                            //tipo_usuario = 0;
                            cmdImpresion.IsEnabled = false;
                            usuarioConsulta = true;
                            cmdSeguimientoJ.IsEnabled = true;
                            break;
                            //VoBo de la Delegacion
                        case 58:                                       
                            tipo_usuario = 58;
                            break;

                        //VoBo de Tecnica
                        case 59:                           
                            tipo_usuario = 59;
                            cmdEdicionColoniaT.IsEnabled = true;
                            break;

                        //VoBo de Finanzas
                        case 60:     
                            tipo_usuario = 60;
                            break;
                        
                        //VoBo de Juridico
                        case 61:                        
                            tipo_usuario = 61;
                            cmdSeguimientoJ.IsEnabled = true;
                            break;

                        //Envio a Certificación
                        case 62:
                            cmdEnvioCertificacion.IsEnabled = true;
                             tipo_usuario = 61;
                            break;

                            //Envio a Frimas
                        case 63:                           
                            cmdEnvioFirmas.IsEnabled = true;
                            tipo_usuario = 61;
                            break;

                        //Envio a Delegacion
                        case 64:
                            cmdEnvioDelegacion.IsEnabled=true;
                            tipo_usuario = 61;
                            break;

                        //Envio a Registro Publico
                        case 65:
                            //img_RegistroPublico.IsEnabled = true;
                            cmdEnvioRpp.IsEnabled = true;
                            tipo_usuario = 61;
                            break;

                            //Impresion de Escritura
                        case 66:                           
                            cmdImpresion.IsEnabled = true;
                            tipo_usuario = 61;
                            permiso_imprimir = true;
                            break;

                            //Recibir de Delegacion
                        case 67:                     
                            cmdEnvioRecibir.IsEnabled= true;
                            tipo_usuario = 61;
                            break;

                        //Recibir de Certificacion
                        case 68:
                            cmdEnvioRecibir.IsEnabled = true;
                            tipo_usuario = 61;
                            break;

                        //Recibir de Firmas internas
                        case 69:
                            cmdEnvioRecibir.IsEnabled = true;
                            tipo_usuario = 61;
                            break;

                        //Recibir de Registro Publico
                        case 70:
                            cmdEnvioRecibir.IsEnabled = true;                  
                            tipo_usuario = 61;
                            break;

                        //case 71:
                        //   // img_seguimiento.IsEnabled = true;                            
                        //    break;
                        //case 72:
                        //  //  img_seguimiento.IsEnabled = true;
                        //    break;
                        case 73:
                            cmdSeguimientoJ.IsEnabled = true;
                            tipo_usuario = 61;
                            break;
                        //case 74:
                            //img_solicitud.IsEnabled = true;
                          //  break;

                            //Entrega de Escritura
                        case 75:
                            cmdEntrega.IsEnabled = true;
                            cmdEntregaDeleg.IsEnabled = true;
                            break;

                            //Definicion de plantillas
                        case 76:
                              cmdImpresion.IsEnabled = true;
                              cmdDocumentosMaestros.IsEnabled = true;
                              tipo_usuario = 61;
                         break;

                            //Asignacion de plantillas
                        case 77:
                            cmdImpresion.IsEnabled = true;                          
                            tipo_usuario = 61;                           
                            break;

                            //Reimpresion de Escrituras
                        case 78:
                            cmdImpresion.IsEnabled = true;
                            tipo_usuario = 61;
                            permiso_reimprimir = true;                          
                            break;
                            //Envio a Sello
                        case 79:
                            cmdEnvioSello.IsEnabled = true;
                            tipo_usuario = 61;
                           
                            break;
                        //Edicion de Colonias y /o Lotes
                        case 84:                      
                            cmdEdicionColoniaT.IsEnabled = true;
                            tipo_usuario = 59;
                            break;
                        
                        //Captura de Finca
                        case 85:
                            cmdCapturaFinca.IsEnabled = true;
                            tipo_usuario = 61;
                            break;

                        case 86:
                            tipo_usuario = 58;
                            break;
                        

                            //Correcion Juridico
                        case 89:
                            cmdImpresion.IsEnabled = true;     
                            tipo_usuario = 61;  
                            break;

                            //Aprobacion de Impresion
                        case 92:                         
                            cmdAutorizacion.IsEnabled = true;     
                            tipo_usuario = 61;
                            break;
                        case 137:
                            cmdCancelarTramite.IsEnabled = true;
                            cmdCancelarTramiteDel.IsEnabled = true;
                            cmdCancelarTramiteTec.IsEnabled = true;
                         
                            break;
                        case 169:
                            usuarioCertificados=true;                           
                              break;

                        default:                           
                  
                            break;
                    }


                }
                else
                {
                    continuar = false;
                    break;
                }
            }

            con.Close();

            switch (tipo_usuario)
            {
               
                //case 0:
                //    this.Title = "Módulo para el Seguimiento de Escrituracion---> Usuario: " + nombreUsuario;
                //    if (usuarioConsulta == true && tipo_usuario == 59)
                //    {
                //        toolBarTecnica.Visibility = Visibility.Visible;
                //        toolBarTecnica.IsEnabled = true;
                //        cmdReportesT.IsEnabled = true;
                //        tipo_usuario = 59;
                //    }
                //    else if (usuarioConsulta == true && tipo_usuario == 60)
                //    {
                //        toolBarGeneral.Visibility = Visibility.Visible;
                //        toolBarGeneral.IsEnabled = true;
                //        cmdReportesJ.IsEnabled = false;
                //        cmdReportesG.IsEnabled = true;
                //        tipo_usuario = 60;
                //    }
                //    else if (usuarioConsulta == true && tipo_usuario == 61)
                //    {
                //        toolBarJuridico.Visibility = Visibility.Visible;
                //        toolBarJuridico.IsEnabled = true;
                //        tipo_usuario = 61;
                //    }
                //    else
                //    {
                //        this.Title = "Módulo para el Seguimiento de Escrituracion---> Usuario: " + nombreUsuario;
                //        // lblArea.Content = "DELEGACIÓN";
                //        toolBarGeneral.Visibility = Visibility.Visible;
                //        toolBarGeneral.IsEnabled = true;
                //        cmdReportesG.IsEnabled = true;
                //        cmdImpresion.IsEnabled = false;
                //    }
                //   break;
                case 58:
                   this.Title = "Módulo para el personal de la Delegación---> Usuario: " + nombreUsuario;
                   toolBarGeneral.Visibility = Visibility.Visible;
                   toolBarGeneral.IsEnabled = true;
                   cmdReportesG.IsEnabled = true;
                   areaUsuario = "Delegacion";
                   //lblArea.Content = "DELEGACIÓN";
                   break;
                case 59:
                   this.Title = "Módulo para el personal del Area Tecnica---> Usuario: " + nombreUsuario;
                   // lblArea.Content = "ÁREA TÉCNICA";
                   toolBarTecnica.Visibility = Visibility.Visible;
                   toolBarTecnica.IsEnabled = true;
                   cmdReportesT.IsEnabled = true;
                   areaUsuario = "Téncica";
                   break;
                case 60:
                   this.Title = "Módulo para el personal del Area de Finanzas--->Usuario: " + nombreUsuario;
                   //lblArea.Content = "ÁREA DE FINANZAS";
                   toolBarGeneral.Visibility = Visibility.Visible;
                   toolBarGeneral.IsEnabled = true;
                   cmdReportesJ.IsEnabled = false;
                   cmdReportesG.IsEnabled = true;
                   areaUsuario = "Finanzas";
                   break;
                case 61:
                   this.Title = "Módulo para el personal del Area Juridica---> Usuario: " + nombreUsuario; ;
                   //lblArea.Content = "ÁREA JURIDICA";
                   toolBarJuridico.Visibility = Visibility.Visible;
                   toolBarJuridico.IsEnabled = true;
                   areaUsuario = "Juridica";

                    if (usuarioCertificados==true)
                    {  
                   //this.Title = "Módulo para el seguimiento de certificados--> Usuario: " + nombreUsuario; ;
                   //lblArea.Content = "ÁREA JURIDICA";
                   toolBarCerificados.Visibility = Visibility.Visible;
                   //toolBarJuridico.Visibility = Visibility.Hidden;
                   toolBarCerificados.IsEnabled = true;
                
                    }
                   break;
                
                 
                default:
            
                   this.Title = "Módulo para el Seguimiento de Escrituracion---> Usuario: " + nombreUsuario;
                   // lblArea.Content = "DELEGACIÓN";
                   toolBarGeneral.Visibility = Visibility.Visible;
                   toolBarGeneral.IsEnabled = true;
                   cmdReportesG.IsEnabled = true;
                   cmdImpresion.IsEnabled = false;
                   areaUsuario = "Delegacion";
                   if (usuarioCertificados == true)
                   {
                       this.Title = "Módulo para el seguimiento de certificados--> Usuario: " + nombreUsuario; ;
                       // lblArea.Content = "ÁREA JURIDICA";
                       toolBarCerificados.Visibility = Visibility.Visible;
                       toolBarJuridico.Visibility = Visibility.Hidden;
                       toolBarTecnica.Visibility = Visibility.Hidden;
                       toolBarGeneral.Visibility = Visibility.Hidden;
                       toolBarCerificados.IsEnabled = true;

                   }
                   break;

            }
            if (usuarioConsulta == true)
            {
                this.Title = "Módulo para el Seguimiento de Escrituracion---> Usuario: " + nombreUsuario;
            }


            string resultado = ClsConfiguracion.nombaseEsc.ToUpper();
            bool re;

            re = resultado.Contains("DCESTATAL");
            if (tipo_usuario != 0)
            {
                if (re == true && (tipo_usuario == 58))
                {
                    MessageBox.Show("Favor de revisar si la configuración  la Base de Datos es correcta, Usted pertenece al área " + areaUsuario + " y debería consultar la información en la Base de datos de la Delegación. Si esta correcto haga caso omiso a este mensaje.", "Aviso");
                    // toolBarGeneral.IsEnabled = false;
                    //toolBarJuridico.IsEnabled = false;
                    //toolBarTecnica.IsEnabled = false;
                    //Configuracion configuracion = new Configuracion();
                    //configuracion.Owner = this;
                    //configuracion.Show();
                }
                if (re == false && tipo_usuario != 58)
                {
                    MessageBox.Show("Favor de configurar la Base de Datos Correcta, Usted pertenece al área " + areaUsuario + " y debe consultar la información en la Base de datos ESTATAL.", "Aviso");
                    toolBarGeneral.IsEnabled = false;
                    toolBarJuridico.IsEnabled = false;
                    toolBarTecnica.IsEnabled = false;
                    Configuracion configuracion = new Configuracion();
                    //configuracion.cargarDelegacion();
                    //configuracion.cboxDelegacion.SelectedIndex = 1;
                    configuracion.Owner = this;
                    configuracion.Show();
                }


                if(usuarioCertificados==false)
                {
                    toolBarCerificados.Visibility = Visibility.Hidden;
                }

            }
           cargarDatosFechasConmemorativas();
                                
        }

        private void cmdSolicitudJ_Click(object sender, RoutedEventArgs e)
        {
            Solicitud ventanatramite;
            ventanatramite = new Solicitud();
            ventanatramite.Owner = this;
            //ventanatramite.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanatramite.claveUsuario = clave_usuario;
           // ventanatramite.claveUsuario = cVariables.intIdClaveUsuario;
            //ventanatramite.ClsSeguimiento.cadena_conexion = ClsConfiguracion.Cadena_conexion;
            ventanatramite.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanatramite.tipoUsuario = tipo_usuario;
            ventanatramite.nombreUsuario = nombreUsuario;
            ventanatramite.ShowDialog();
            
        }

        private void cmdSeguimientoJ_Click(object sender, RoutedEventArgs e)
        {
            wSeguimiento ventanaseguimiento = new wSeguimiento();
            ventanaseguimiento.Owner = this;
            ventanaseguimiento.claveUsuario = clave_usuario;
            //  ventanaseguimiento.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaseguimiento.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaseguimiento.tipoUsuario = tipo_usuario;
            ventanaseguimiento.nomUsuario = nombreUsuario;
            if (usuarioConsulta == true)
            {
                ventanaseguimiento.SeguimientoConsulta = true;
            }
            try
            {
                ventanaseguimiento.ShowDialog();
            }
            catch { }
        }

        private void cmdEnvioCertificacion_Click(object sender, RoutedEventArgs e)
        {


            wEnvios ventanaenvios = new wEnvios();
            ventanaenvios.Owner = this;
            //  ventanaenvios.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaenvios.TipoEnvio = "CERTIFICACION";
            ventanaenvios.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaenvios.tipoUsuario = tipo_usuario;
            ventanaenvios.claveUsuario = clave_usuario;
            ventanaenvios.ShowDialog();
        }

        private void cmdEnvioFirmas_Click(object sender, RoutedEventArgs e)
        {
     

            wEnvios ventanaenvios = new wEnvios();
            ventanaenvios.Owner = this;
            ventanaenvios.claveUsuario = clave_usuario;
            ventanaenvios.TipoEnvio = "FIRMAS";
            //  ventanaseguimiento.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaenvios.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaenvios.tipoUsuario = tipo_usuario;
            ventanaenvios.ShowDialog();
        }

        private void cmdEnvioSello_Click(object sender, RoutedEventArgs e)
        {

            
            wEnvios ventanaenvios = new wEnvios();
            ventanaenvios.Owner = this;
            ventanaenvios.claveUsuario = clave_usuario;
            ventanaenvios.TipoEnvio = "SELLO Y FIRMA";
            //  ventanaseguimiento.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaenvios.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaenvios.tipoUsuario = tipo_usuario;
            ventanaenvios.ShowDialog();

        }

         private void cmdEnvioRpp_Click(object sender, RoutedEventArgs e)
       {
            wEnvios ventanaenvios = new wEnvios();
            ventanaenvios.Owner = this;
            ventanaenvios.claveUsuario = clave_usuario;
            ventanaenvios.TipoEnvio = "REGISTRO PUBLICO";
            //  ventanaseguimiento.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaenvios.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaenvios.tipoUsuario = tipo_usuario;
            ventanaenvios.ShowDialog();
        }
         private void cmdEnvioDelegacion_Click(object sender, RoutedEventArgs e)
         {
             wEnvios ventanaenvios = new wEnvios();
             ventanaenvios.Owner = this;
             ventanaenvios.claveUsuario = clave_usuario;
             ventanaenvios.TipoEnvio = "DELEGACION";
             //  ventanaseguimiento.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
             ventanaenvios.cadenaConexion = ClsConfiguracion.Cadena_conexion;
             ventanaenvios.tipoUsuario = tipo_usuario;
             ventanaenvios.ShowDialog();
         }

        private void cmdEnvioRecibir_Click(object sender, RoutedEventArgs e)
        {
            RecibePaquetes ventanarecepcion;
            ventanarecepcion = new RecibePaquetes();
            ventanarecepcion.Owner = this;
            ventanarecepcion.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanarecepcion.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanarecepcion.strClaveUsuario = clave_usuario;
            ventanarecepcion.tipoUsuario = tipo_usuario;
            ventanarecepcion.ShowDialog();
        }

        private void cmdEntrega_Click(object sender, RoutedEventArgs e)
        {
            Entrega ventanaentrega;
            ventanaentrega = new Entrega();
            ventanaentrega.Owner = this;
            ventanaentrega.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaentrega.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaentrega.claveUsuario = clave_usuario;
            ventanaentrega.tipoUsuario = tipo_usuario;
            ventanaentrega.ShowDialog();
        }
        private void cmdEntregaDeleg_Click(object sender, RoutedEventArgs e)
        {
            Entrega ventanaentrega;
            ventanaentrega = new Entrega();
            ventanaentrega.Owner = this;
            ventanaentrega.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaentrega.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaentrega.claveUsuario = clave_usuario;
            ventanaentrega.tipoUsuario = tipo_usuario;
            ventanaentrega.ShowDialog();
        }
        private void cmdAutorizacion_Click(object sender, RoutedEventArgs e)
        {

            wAutorizacionEspecial autorizacion = new wAutorizacionEspecial();
            autorizacion.Owner = this;
            autorizacion.clave_empleado = clave_usuario;
            autorizacion.tipoUsuario = tipo_usuario;
            autorizacion.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            autorizacion.Show();
        }

        private void cmdCapturaFinca_Click(object sender, RoutedEventArgs e)
        {
            VentanaCaptura ventanacapturas;
            ventanacapturas = new VentanaCaptura();
            ventanacapturas.Owner = this;
            ventanacapturas.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanacapturas.clave_empleado = clave_usuario;
            ventanacapturas.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanacapturas.tipoUsuario = tipo_usuario;
            ventanacapturas.ShowDialog();
        }

        private void cmdDocumentosMaestros_Click(object sender, RoutedEventArgs e)
        {
            //EditorPlantillas ventanadocumentos;
            //ventanadocumentos = new EditorPlantillas();
            //ventanadocumentos.Owner = this;
            //ventanadocumentos.clave_usuario = clave_usuario;
            //ventanadocumentos.tipoUsuario = tipo_usuario;
            //ventanadocumentos.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            //ventanadocumentos.ShowDialog();

            DatosEscrituras ventanaDatosEscrituras = new DatosEscrituras();

            ventanaDatosEscrituras.clave_usuario = clave_usuario;
            ventanaDatosEscrituras.Owner = this;
            ventanaDatosEscrituras.clave_usuario = clave_usuario;
            //ventanaDatosEscrituras.tipoUsuario = tipo_usuario;
            //ventanaDatosEscrituras.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaDatosEscrituras.ShowDialog();
          //  this.Hide();
        }

        private void cmdReportesJ_Click(object sender, RoutedEventArgs e)
        {
           
           
                wAsistenteReportes reportes = new wAsistenteReportes();
                //wReportes reportes = new wReportes();

                reportes.claveUsuario = clave_usuario;
                //reportes.cadenaConexion = ClsConfiguracion.Cadena_conexion;
                reportes.tipoUsuario = tipo_usuario;
                reportes.Owner = this;
                    reportes.ShowDialog();
           
           
        }

        private void cmdImpresion_Click(object sender, RoutedEventArgs e)
        {
            Impresion ventanaimpresion;
            ventanaimpresion = new Impresion();
            ventanaimpresion.Owner = this;
            ventanaimpresion.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaimpresion.claveUsuario = clave_usuario;
            ventanaimpresion.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaimpresion.tipoUsuario = tipo_usuario;

            if (permiso_imprimir == true && permiso_reimprimir == true)
            {
                ventanaimpresion.cboxOpcion.SelectedIndex = 0;
                ventanaimpresion.cboxOpcion.IsEnabled = true;
            }
            else if (permiso_reimprimir == true)
            {
                ventanaimpresion.cboxOpcion.SelectedIndex = 1;
                ventanaimpresion.cboxOpcion.IsEnabled = false;
            }
            else
            {
                ventanaimpresion.cboxOpcion.SelectedIndex = 0;
                ventanaimpresion.cboxOpcion.IsEnabled = true;
            }
            ventanaimpresion.ShowDialog();
        }

        private void cmdConfiguracionJ_Click(object sender, RoutedEventArgs e)
        {
            Configuracion ventanaauxiliar;
            ventanaauxiliar = new Configuracion();
            ventanaauxiliar.Owner = this;
            ventanaauxiliar.clave_empleado = clave_usuario; 
            ventanaauxiliar.ShowDialog();
        }

        private void cmdEdicionColonia_Click(object sender, RoutedEventArgs e)
        {
            EditaCartografia ventanaedicion;
            ventanaedicion = new EditaCartografia();
            ventanaedicion.Owner = this;          
            ventanaedicion.ClsSeguimiento.iddelegacion = ClsConfiguracion.iddelegacion;
            ventanaedicion.clave_empleado = clave_usuario;
            ventanaedicion.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            ventanaedicion.tipoUsuario = tipo_usuario;
            ventanaedicion.ShowDialog();

           
            

        }

        private void Window_Closed(object sender, EventArgs e)
        {
            try
            {
                this.Owner.Close();
            }
            catch { }
            this.Close();
        }

        

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Owner.Close();
            }
            catch { }
            this.Close();

        }
        public void descargarImagenes()
        {
            this.Dispatcher.Invoke((ThreadStart)delegate
                  {
                      try
                      {
                          
                          
                          classftp.Download(rutaDescarga, "0.png");
                          classftp.Download(rutaDescarga, "1.png");
                          classftp.Download(rutaDescarga, "2.png");
                          classftp.Download(rutaDescarga, "3.png");
                          classftp.Download(rutaDescarga, "4.png");
                          classftp.Download(rutaDescarga, "loading.gif");

                          stpMensajeMenu.Children.Remove(uc_imageMenu);
                      }
                      catch
                      {
                          MessageBox.Show("Error al descargar el ambiente gráfico del sistema", "Error");

                      }
                  });
        }

        private void cmdIndicadoresJ_Click(object sender, RoutedEventArgs e)
        {
            wIndicadores w_indicadores = new wIndicadores();
          
           
          

            w_indicadores.claveUsuario = clave_usuario;
            w_indicadores.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            //w_indicadores.tipoUsuario = tipo_usuario;
            w_indicadores.Owner = this;
            w_indicadores.ShowDialog();

        }

        private void cmdCancelarTramite_Click(object sender, RoutedEventArgs e)
        {
            wCancelarTramiteEscrituracion cancelartramite = new wCancelarTramiteEscrituracion();
            //wReportes reportes = new wReportes();

            cancelartramite.claveUsuario = clave_usuario;
            //reportes.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            cancelartramite.tipoUsuario = tipo_usuario;
            cancelartramite.Owner = this;
            cancelartramite.ShowDialog();
        }

        private void image1_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {

        }

       

        private void cmdCapturaMandato_Click(object sender, RoutedEventArgs e)
        {
            CapturaDatosMandante capturaMand;
            capturaMand = new CapturaDatosMandante();
            capturaMand.Owner = this;
            capturaMand.clave_empleado = clave_usuario;
            //reportes.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            capturaMand.tipoUsuario=tipo_usuario;
            capturaMand.ShowDialog();
        }

        private void cmdRegistrarCer_Click(object sender, RoutedEventArgs e)
        {
            wRegistrarCer registrarCert;
            registrarCert = new wRegistrarCer();
            registrarCert.Owner = this;
            registrarCert.clave_empleado = clave_usuario;
            //reportes.cadenaConexion = ClsConfiguracion.Cadena_conexion;
            //registrarCert.tipoUsuario = tipo_usuario;
            registrarCert.ShowDialog();
        }

        private void cmdSalir_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Owner.Close();
            }
            catch { }
            this.Close();
        }

        private void cmdConfiguracion_Click(object sender, RoutedEventArgs e)
        {
            Configuracion ventanaauxiliar;
            ventanaauxiliar = new Configuracion();
            ventanaauxiliar.Owner = this;
            ventanaauxiliar.clave_empleado = clave_usuario;
            ventanaauxiliar.ShowDialog();
        }

        private void cmdReportesS_Click(object sender, RoutedEventArgs e)
        {
            wReporteCert reportescert = new wReporteCert();
            reportescert.Owner = this;
            reportescert.clave_empleado = clave_usuario;
            reportescert.ShowDialog();
        }

        private void hiperlinkFecha_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(LinkFecha);
        }

        private void cmdIndicadoresS_Click(object sender, RoutedEventArgs e)
        {
            wIndicadoresSeguimiento idseg = new wIndicadoresSeguimiento();
            idseg.Owner = this;
            idseg.clave_empleado = clave_usuario;
            idseg.ShowDialog();

        }
    }
}
