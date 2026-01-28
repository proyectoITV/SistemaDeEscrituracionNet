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
using System.Threading;
using System.Data;
using System.Windows.Forms.Integration;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using Microsoft.Windows.Controls;
using WpfApplication2.CLASES;
using System.Threading;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wIndicadores.xaml
    /// </summary>
    public partial class wIndicadores : Window
    {

        public string cadenaConexion;     
        public int claveUsuario = 0;
        int intIdDelegacion=0;
        DateTime strFechaInicio = DateTime.Now;
        DateTime strFechaTermino = DateTime.Now;
        UMensaje2 uc_image = new UMensaje2();
        string tipoReporte = "";
         

        string titulo = "";
        public wIndicadores()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            cargarDelegacion();
            cboxDelegacion.SelectedValue = 2;
            dtpFechaInicio.Text = "01/10/2016";
            lblTituloInidicadores.Content = lblTituloInidicadores.Content + "  " + dtpFechaInicio.Text + "  AL  " + dtpFechaTermino.Text;
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'WIndicadores','Varias','','Accesó a la ventana de indicadores', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }
        void cargarDelegacion()
        {
            
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = cadenaConexion;
            cmd = new SqlCommand("SELECT IDDELEGACION, DELEGACION FROM DELEGACIONES WHERE TIPO=0 ORDER BY DELEGACION", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxDelegacion.DataContext = ds.Tables[0].DefaultView;
            cboxDelegacion.DisplayMemberPath = "DELEGACION";
            cboxDelegacion.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
        }

        private void cboxDelegacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdDelegacion=Convert.ToInt16(cboxDelegacion.SelectedValue);
        }

        private void cmdMostrar_Click(object sender, RoutedEventArgs e)
        {
            strFechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
            strFechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
            lblTituloInidicadores.Content = "";
            lblTituloInidicadores.Content = "SOLICITUDES CAPTURADAS DE" + "  " + dtpFechaInicio.Text + "  AL  " + dtpFechaTermino.Text;
            this.stpMensaje.Children.Add(uc_image);
            
           new System.Threading.Thread(cargarInformacion).Start();
          


        }
        void cargarInformacion()
        {
           
                SqlConnection con = new SqlConnection();
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = cadenaConexion;
                cmd.Connection = con;
                string str;
                str = "SP_ValoresRadiografia";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio.ToString("yyyyMMdd")));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino.ToString("yyyyMMdd")));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));


                cmd.Parameters.Add("@return_Capturadas", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_PendientesDel", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_PendientesTec", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_PendientesFin", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_PorAprobarJur", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_AprobadasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_AprobadasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_AprobadasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_AprobadasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_DetenidasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DetenidasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DetenidasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DetenidasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_DevueltasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DevueltasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DevueltasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_DevueltasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_Impresas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Certificacion", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_FirmasInternas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_FirmasJuridico", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_FirmasGeneral", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Sello", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Registro", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_Reimpresion", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_PorImprimir", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaCertificacion", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaFirmasInternas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaFirmasJuridico", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaFirmasGeneral", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaSello", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ParaRegistro", SqlDbType.Int).Direction = ParameterDirection.Output;

                cmd.Parameters.Add("@return_EntradaJur", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Resguardo", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_ResguardoDel", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Entregadas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Tramite", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                //valor devuelto             
                con.Open();
                cmd.CommandTimeout = 0;
                
                    cmd.ExecuteNonQuery();
                    this.Dispatcher.Invoke((ThreadStart)delegate
                    {

                    //Totales();
                    lblEntradaSol.Content = (int)cmd.Parameters["@return_Capturadas"].Value;
                    lblPendientesDel.Content = (int)cmd.Parameters["@return_PendientesDel"].Value;
                    lblPendientesTec.Content = (int)cmd.Parameters["@return_PendientesTec"].Value;
                    lblPendientesFin.Content = (int)cmd.Parameters["@return_PendientesFin"].Value;

                    lblAprobadasDel.Content = (int)cmd.Parameters["@return_AprobadasDel"].Value;
                    lblAprobadasTec.Content = (int)cmd.Parameters["@return_AprobadasTec"].Value;
                    lblAprobadasFin.Content = (int)cmd.Parameters["@return_AprobadasFin"].Value;

                    lblDetenidasDel.Content = (int)cmd.Parameters["@return_DetenidasDel"].Value;
                    lblDetenidasTec.Content = (int)cmd.Parameters["@return_DetenidasTec"].Value;
                    lblDetenidasFin.Content = (int)cmd.Parameters["@return_DetenidasFin"].Value;

                    lblDevueltasDel.Content = (int)cmd.Parameters["@return_DevueltasDel"].Value;
                    lblDevueltasTec.Content = (int)cmd.Parameters["@return_DevueltasTec"].Value;
                    lblDevueltasFin.Content = (int)cmd.Parameters["@return_DevueltasFin"].Value;
                    lblSalidaSol.Content = (int)cmd.Parameters["@return_EntradaJur"].Value;

                    lblEntradaJur.Content = lblSalidaSol.Content;
                    lblPorAprobarJur.Content = (int)cmd.Parameters["@return_PorAprobarJur"].Value;
                    lblTotalJur.Content = (int)cmd.Parameters["@return_PorAprobarJur"].Value;
                    lblSalidaJur.Content = (int)cmd.Parameters["@return_AprobadasJur"].Value;

                    lblEntradaImp.Content = lblSalidaJur.Content;
                    lblParaImp.Content = (int)cmd.Parameters["@return_PorImprimir"].Value;
                    lblReimpresion.Content = (int)cmd.Parameters["@return_Reimpresion"].Value;
                    lblTotalImp.Content = Convert.ToInt16(lblParaImp.Content) + Convert.ToInt16(lblReimpresion.Content);
                    lblSalidaImp.Content = (int)cmd.Parameters["@return_Impresas"].Value;


                    lblEntradaCer.Content = lblSalidaImp.Content;
                    lblParaCer.Content = (int)cmd.Parameters["@return_ParaCertificacion"].Value;
                    lblCertificacion.Content = (int)cmd.Parameters["@return_Certificacion"].Value;
                    lblTotalCer.Content = Convert.ToInt16(lblParaCer.Content) + Convert.ToInt16(lblCertificacion.Content);
                    lblSalidaCer.Content = Convert.ToInt16(lblEntradaCer.Content) - Convert.ToInt16(lblTotalCer.Content);

                    lblEntradaFirmaInt.Content = lblSalidaCer.Content;
                    lblParaFirmaInt.Content = (int)cmd.Parameters["@return_ParaFirmasInternas"].Value;
                    lblFirmaInt.Content = (int)cmd.Parameters["@return_FirmasInternas"].Value;
                    lblTotalFirmaInt.Content = Convert.ToInt16(lblParaFirmaInt.Content) + Convert.ToInt16(lblFirmaInt.Content);
                    lblSalidaFirmaInt.Content = Convert.ToInt16(lblEntradaFirmaInt.Content) - Convert.ToInt16(lblTotalFirmaInt.Content);

                    lblEntradaFirmaDirJur.Content = lblSalidaFirmaInt.Content;
                    lblParaFirmaDirJur.Content = (int)cmd.Parameters["@return_ParaFirmasJuridico"].Value;
                    lblFirmaDirJur.Content = (int)cmd.Parameters["@return_FirmasJuridico"].Value;
                    lblTotalFirmaDirJur.Content = Convert.ToInt16(lblParaFirmaDirJur.Content) + Convert.ToInt16(lblFirmaDirJur.Content);
                    lblSalidaFirmaDirJur.Content = Convert.ToInt16(lblEntradaFirmaDirJur.Content) - Convert.ToInt16(lblTotalFirmaDirJur.Content);

                    lblEntradaFirmaDirGral.Content = lblSalidaFirmaDirJur.Content;
                    lblParaFirmaDirGral.Content = (int)cmd.Parameters["@return_ParaFirmasGeneral"].Value;
                    lblFirmaDirGral.Content = (int)cmd.Parameters["@return_FirmasGeneral"].Value;
                    lblTotalFirmaDirGral.Content = Convert.ToInt16(lblParaFirmaDirGral.Content) + Convert.ToInt16(lblFirmaDirGral.Content);
                    lblSalidaFirmaDirGral.Content = Convert.ToInt16(lblEntradaFirmaDirGral.Content) - Convert.ToInt16(lblTotalFirmaDirGral.Content);

                    lblEntradaSello.Content = lblSalidaFirmaDirGral.Content;
                    lblParaSello.Content = (int)cmd.Parameters["@return_ParaSello"].Value;
                    lblSello.Content = (int)cmd.Parameters["@return_Sello"].Value;
                    lblTotalSello.Content = Convert.ToInt16(lblParaSello.Content) + Convert.ToInt16(lblSello.Content);
                    lblSalidaSello.Content = Convert.ToInt16(lblEntradaSello.Content) - Convert.ToInt16(lblTotalSello.Content);

                    lblEntradaRegistro.Content = lblSalidaSello.Content;
                    lblParaRegistro.Content = (int)cmd.Parameters["@return_ParaRegistro"].Value;
                    lblRegistro.Content = (int)cmd.Parameters["@return_Registro"].Value;
                    lblTotalRegistro.Content = Convert.ToInt16(lblParaRegistro.Content) + Convert.ToInt16(lblRegistro.Content);
                    lblSalidaRegistro.Content = Convert.ToInt16(lblEntradaRegistro.Content) - Convert.ToInt16(lblTotalRegistro.Content);




                    lblResguardo.Content = (int)cmd.Parameters["@return_Resguardo"].Value;
                    lblResguardoDel.Content = (int)cmd.Parameters["@return_ResguardoDel"].Value;
                    lblEntregadas.Content = (int)cmd.Parameters["@return_Entregadas"].Value;
                 

                    lblIniciadas.Content = (int)cmd.Parameters["@return_Capturadas"].Value;
                    lblFinalizadas.Content = Convert.ToInt16(lblResguardo.Content) + Convert.ToInt16(lblResguardoDel.Content) + Convert.ToInt16(lblEntregadas.Content);
                    lblEfectividad.Content = ((Convert.ToDouble(lblFinalizadas.Content) / Convert.ToDouble(lblIniciadas.Content)) * 100).ToString("0.000");
                    lblEnTramite.Content = (int)cmd.Parameters["@return_Tramite"].Value;
                   
                    con.Close();
                    lblTituloInidicadores.Visibility = Visibility.Visible;
                    cmdImprimir.Visibility = Visibility.Visible;
                    stpMensaje.Children.Remove(uc_image);
                    try
                    {
                        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();
                        con = new SqlConnection();
                        cmd = new SqlCommand();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        // Registrar las escrituras como empaquetada paqenv = 1
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wIndicadores','Varias','','Generó informacion el ventana indicadores de escrituración', '"+dtpFechaInicio.Text+"-"+dtpFechaTermino.Text+"')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                });
                   

            //}
            //catch (System.Exception ex)
            //{
            //    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            //}
        }

        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {
            strFechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
            strFechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            ReporteIndicadores objRpt = new ReporteIndicadores();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_ValoresRadiografia";
            cmd.CommandType = CommandType.StoredProcedure;
           

            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio.ToString("yyyyMMdd")));
            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino.ToString("yyyyMMdd")));
            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
            cmd.Parameters.Add("@return_Capturadas", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_PendientesDel", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_PendientesTec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_PendientesFin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_PorAprobarJur", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_AprobadasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_AprobadasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_AprobadasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_AprobadasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_DetenidasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DetenidasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DetenidasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DetenidasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_DevueltasDel", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DevueltasTec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DevueltasFin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_DevueltasJur", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_Impresas", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Certificacion", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_FirmasInternas", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_FirmasJuridico", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_FirmasGeneral", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Sello", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Registro", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_Reimpresion", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_PorImprimir", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaCertificacion", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaFirmasInternas", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaFirmasJuridico", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaFirmasGeneral", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaSello", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ParaRegistro", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.Parameters.Add("@return_EntradaJur", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Resguardo", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_ResguardoDel", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Entregadas", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Tramite", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            ReportObject rptObject = objRpt.Section1.ReportObjects["Text18"];
            TextObject op = (TextObject)rptObject;

            if (cboxDelegacion.SelectedIndex >= 0)
            {                op.Text = cboxDelegacion.Text;

            }
            else 
            {
                op.Text = "DIRECCIÓN GENERAL";
            }
            ReportObject rptObjectTxtFechaInicio = objRpt.Section2.ReportObjects["TxtFechaInicio"];
            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
            opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();


            ReportObject rptObjectTxtFechaTermino = objRpt.Section2.ReportObjects["TxtFechaTermino"];
            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
            opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

            ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
            TextObject opUsuario = (TextObject)rpUsuario;
            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            window2.ShowDialog();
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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wIndicadores','Varias','" + "-" + "','Visualizó reporte de indicadores de escrituración', 'NULL')";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }

        
        public void reporteDetallado()
        {
           
            this.Dispatcher.Invoke((ThreadStart)delegate
               {
                   strFechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
                   strFechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
                   SqlConnection con = new SqlConnection();
                   SqlCommand cmd = new SqlCommand();
                   String str;
                   ReporteSolicitudes objRpt = new ReporteSolicitudes();
                   CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

                   Window2 window2 = new Window2();



                   WindowsFormsHost host = new WindowsFormsHost();

                   DataSet ds = new DataSet();

                   ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                   ClsConfiguracion.Cargar_Datos();
                   con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                   SqlDataAdapter ad = new SqlDataAdapter();

                   str = "SP_ValoresRadiografiaDetallado";
                   cmd.CommandType = CommandType.StoredProcedure;


                   cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio.ToString("yyyyMMdd")));
                   cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino.ToString("yyyyMMdd")));
                   cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                   cmd.Parameters.Add(new SqlParameter("TipoReporte", tipoReporte));

                   cmd.CommandText = str;
                   cmd.CommandTimeout = 0;
                   ad.SelectCommand = cmd;
                   cmd.Connection = con;
                   con.Open();
                   ad.Fill(ds);
                   objRpt.SetDataSource(ds.Tables[0]);

                   ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                   TextObject opTitulo = (TextObject)rptObjectTitulo;
                   opTitulo.Text = titulo;

                   ReportObject rptObjectTitulo2 = objRpt.Section2.ReportObjects["Text12"];
                   TextObject opTxtTitulo2 = (TextObject)rptObjectTitulo2;
                   opTxtTitulo2.Text = "SOLICITUDES CAPTURADAS ";


                   ReportObject rptObjectTxtFechaInicio = objRpt.Section2.ReportObjects["TxtFechaInicio"];
                   TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
                   opTxtFechaInicio.Text = dtpFechaInicio.Text.ToString();

                   ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                   TextObject Total = (TextObject)rptTotal;
                   Total.Text = ds.Tables[0].Rows.Count.ToString();

                   ReportObject rptObjectTxtFechaTermino = objRpt.Section2.ReportObjects["TxtFechaTermino"];
                   TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
                   opTxtFechaTermino.Text = dtpFechaTermino.Text.ToString();

                   ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                   TextObject opUsuario = (TextObject)rpUsuario;
                   opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                   crystalReportViewer2.ReportSource = objRpt;

                   host.Child = crystalReportViewer2;
                   window2.Master.Children.Add(host);
                   window2.ShowDialog();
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wIndicadores','Varias','','visualizó reporte de escrituras '" + titulo + ", NULL)";
                       cmd.CommandText = str;
                       cmd.ExecuteNonQuery();
                       con.Close();
                   }
                   catch { }
                   lblCargando.Content = "";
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
                   //    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wIndicadores','Varias','" + "-" + "','Imprimio reporte de indicadores de escrituración', 'NULL')";
                   //    cmd.CommandText = str;
                   //    cmd.ExecuteNonQuery();
                   //    con.Close();
                   //}
                   //catch { }
               });
        }
             
      

        private void lblEntradaSol_MouseDown(object sender, MouseButtonEventArgs e)
        {
            titulo = "LISTADO DE SOLICITUDES DE ESCRITURA";
            tipoReporte="CAPTURADAS";
            if (lblEntradaSol.Content.ToString() != "0")
            {
               // reporteDetallado("CAPTURADAS");
               /// reporteDetallado();
                tipoReporte = "CAPTURADAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaSol_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaSol.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA - SUBDIRECCIÓN  DE ESCRITURACIÓN";
               // reporteDetallado("ENTRADA_JUR");
             //   reporteDetallado();
                tipoReporte = "ENTRADA_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
            

        }

        private void lblEntradaJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA - SUBDIRECCIÓN  DE ESCRITURACIÓN";
               // reporteDetallado("ENTRADA_JUR");
                //reporteDetallado();
                tipoReporte = "ENTRADA_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblPorAprobarJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblPorAprobarJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA POR APROBAR (SUBDIRECCIÓN DE ESCRITURACIÓN)";
                reporteDetallado();
                //reporteDetallado("POR_APROBAR");
                tipoReporte = "POR_APROBAR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA APROBADAS (SUBDIRECCIÓN DE ESCRITURACIÓN)";
               // reporteDetallado("APROBADAS_JUR");
                //reporteDetallado();
                tipoReporte = "APROBADAS_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntradaImp_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaImp.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA APROBADAS (SUBDIRECCIÓN DE ESCRITURACIÓN)";
               // reporteDetallado("APROBADAS_JUR");
                //reporteDetallado();
                tipoReporte = "APROBADAS_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblParaImp_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaImp.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA PARA IMPRESIÓN";
               // reporteDetallado("POR_IMPRIMIR");
              //  reporteDetallado();
                tipoReporte = "POR_IMPRIMIR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblReimpresion_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblReimpresion.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA PARA REIMPRESIÓN";
               // reporteDetallado("REIMPRESION");
               // reporteDetallado();
                tipoReporte = "REIMPRESION";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaImp_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaImp.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA IMPRESAS";
               // reporteDetallado("IMPRESAS");
                tipoReporte = "IMPRESAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntradaCer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaCer.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA IMPRESAS";
                //reporteDetallado(); //reporteDetallado("IMPRESAS");
                tipoReporte = "IMPRESAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
                
            }
        }

        private void lblParaCer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaCer.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A  CERTIFICACIÓN DE NOTARIO";
               // reporteDetallado(); // reporteDetallado("PARA_CERTIFICACION");
                tipoReporte = "PARA_CERTIFICACION";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblCertificacion_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblCertificacion.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN CERTIFICACIÓN DE NOTARIO";
                //reporteDetallado(); // reporteDetallado("EN_CERTIFICACION");
                tipoReporte = "EN_CERTIFICACION";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaCer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaCer.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - CERTIFICACIÓN DE NOTARIO";
                //reporteDetallado(); //reporteDetallado("SALIDA_CERTIFICACION");
                tipoReporte = "SALIDA_CERTIFICACION";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

      
        private void lblEntradaFirmaInt_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaFirmaInt.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - CERTIFICACIÓN DE NOTARIO";
               // reporteDetallado(); //reporteDetallado("SALIDA_CERTIFICACION");
                tipoReporte = "SALIDA_CERTIFICACION";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }
        private void lblParaFirmaInt_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaFirmaInt.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A FIRMA DE SUBDIRECCIÓN DE ESCRITURACIÓN";
               // reporteDetallado(); //reporteDetallado("PARA_FIRMAS_INT");
                tipoReporte = "PARA_FIRMAS_INT";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }

        private void lblFirmaInt_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblFirmaInt.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN FIRMA DE SUBDIRECCIÓN DE ESCRITURACIÓN";
               // reporteDetallado(); //reporteDetallado("EN_FIRMAS_INTERNAS");
                tipoReporte = "EN_FIRMAS_INTERNAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }
            

       
        private void lblSalidaFirmaInt_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaFirmaInt.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DE SUBDIRECCIÓN DE ESCRITURACIÓN";
                //reporteDetallado(); // reporteDetallado("SALIDA_FIRMAS_INT");
                tipoReporte = "SALIDA_FIRMAS_INT";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntradaFirmaDirJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaFirmaDirJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DE SUBDIRECCIÓN DE ESCRITURACIÓN";
                //reporteDetallado(); //reporteDetallado("SALIDA_FIRMAS_INT");
                tipoReporte = "SALIDA_FIRMAS_INT";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblParaFirmaDirJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaFirmaDirJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A FIRMA DEL DIRECTOR JÚRIDICO";
                //reporteDetallado(); // reporteDetallado("PARA_FIRMAS_JUR");
                tipoReporte = "EN_FIRMAS_JURIDICO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();

            }

        }

        private void lblFirmaDirJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblFirmaDirJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN FIRMA DEL DIRECTOR JÚRIDICO";
                //reporteDetallado(); //reporteDetallado("EN_FIRMAS_JURIDICO");
                tipoReporte = "EN_FIRMAS_JURIDICO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }

        private void lblSalidaFirmaDirJur_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaFirmaDirJur.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DEL DIRECTOR JÚRIDICO";
               // reporteDetallado(); // reporteDetallado("SALIDA_FIRMAS_JUR");
                tipoReporte = "SALIDA_FIRMAS_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntradaFirmaDirGral_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaFirmaDirGral.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DEL DIRECTOR JÚRIDICO";
               // reporteDetallado(); // reporteDetallado("SALIDA_FIRMAS_JUR");
                tipoReporte = "SALIDA_FIRMAS_JUR";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblParaFirmaDirGral_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaFirmaDirGral.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A FIRMA DEL GENERAL";
              //  reporteDetallado(); // reporteDetallado("PARA_FIRMAS_DG");
                tipoReporte = "PARA_FIRMAS_DG";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblFirmaDirGral_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblFirmaDirGral.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN FIRMA DEL DIRECTOR GENERAL";
//                reporteDetallado(); // reporteDetallado("EN_FIRMAS_GENERAL");
                tipoReporte = "EN_FIRMAS_GENERAL";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }

        private void lblSalidaFirmaDirGral_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaFirmaDirGral.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DEL DIRECTOR GENERAL";
                //reporteDetallado(); // reporteDetallado("SALIDA_FIRMAS_DG");
                tipoReporte = "SALIDA_FIRMAS_DG";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }

        private void lblEntradaSello_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaSello.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - FIRMA DEL DIRECTOR GENERAL";
                //reporteDetallado(); //reporteDetallado("SALIDA_FIRMAS_DG");
                tipoReporte = "SALIDA_FIRMAS_DG";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblParaSello_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaSello.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A SELLO Y FIRMA DE NOTARIO";
                //reporteDetallado(); // reporteDetallado("PARA_SELLO");
                tipoReporte = "PARA_SELLO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }

        private void lblSello_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSello.Content.ToString() != "0")
            {

                titulo = "LISTADO DE ESCRITURAS EN SELLO Y FIRMA DE NOTARIO";
               // reporteDetallado(); // reporteDetallado("EN_SELLO");
                tipoReporte = "EN_SELLO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaSello_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaSello.Content.ToString() != "0")
            {

                titulo = "LISTADO DE ESCRITURAS - SELLO Y FIRMA DE NOTARIO";
              //  reporteDetallado(); // reporteDetallado("SALIDA_SELLO");
                tipoReporte = "SALIDA_SELLO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntradaRegistro_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEntradaRegistro.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - SELLO Y FIRMA DE NOTARIO";
               // reporteDetallado(); //  reporteDetallado("SALIDA_SELLO");
                tipoReporte = "SALIDA_SELLO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblParaRegistro_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblParaRegistro.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS PARA ENVIAR A REGISTRO PÚBLICO";
                //reporteDetallado(); // reporteDetallado("PARA_REGISTRO");
                tipoReporte = "PARA_REGISTRO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();

            }
        }

        private void lblRegistro_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblRegistro.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN REGISTRO PÚBLICO";
               // reporteDetallado(); // reporteDetallado("EN_REGISTRO");
                tipoReporte = "EN_REGISTRO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblSalidaRegistro_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblSalidaRegistro.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS - REGISTRO PÚBLICO";
                tipoReporte = "SALIDA_REGISTRO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }

        }
        private void lblResguardo_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblResguardo.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN RESGUARDO";                
                tipoReporte = "EN_RESGUARDO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblResguardoDel_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblResguardoDel.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN RESGUARDO DE LA DELEGACION";                
                tipoReporte = "EN_RESGUARDO_DEL";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblIniciadas_MouseDown(object sender, MouseButtonEventArgs e)
        {

            if (lblIniciadas.Content.ToString() != "0")
            {
                titulo = "LISTADO DE SOLICITUDES DE ESCRITURA CAPTURADAS";               
                tipoReporte = "CAPTURADAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblFinalizadas_MouseDown(object sender, MouseButtonEventArgs e)
        {
           
            if (lblFinalizadas.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS FINALIZADAS";
               
                tipoReporte = "SALIDA_REGISTRO";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

        private void lblEntregadas_MouseDown(object sender, MouseButtonEventArgs e)
        {

            if (lblEntregadas.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS ENTREGADAS";
                tipoReporte = "ENTREGADAS";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
                //reporteDetallado("ENTREGADAS");
            }
        }

        private void lblEnTramite_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (lblEnTramite.Content.ToString() != "0")
            {
                titulo = "LISTADO DE ESCRITURAS EN TRAMITE";
                tipoReporte = "EN_TRAMITE";
                lblCargando.Content = "Un momento porfavor, esperando resultados!!....";
                new System.Threading.Thread(reporteDetallado).Start();
                //reporteDetallado("ENTREGADAS");
            }

        }

        

       
      
       

      

       

        

        

        
    }
}
