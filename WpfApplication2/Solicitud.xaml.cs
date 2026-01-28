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
using System.Windows.Xps;
using System.IO;
using Microsoft.Win32;
using System.Windows.Xps.Packaging;
using Microsoft.Windows.Controls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
using WpfApplication2.CLASES;
namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para DatosTramite.xaml
    /// </summary>
    public partial class Solicitud : Window
    {
        cVariablesGlobales cVariables = new cVariablesGlobales();
        ClassFunciones clsFunciones = new ClassFunciones();
        ClassSeguimiento ClsSeguimiento;
        ClassConfiguracion ClsConfiguracion;
        public string dato_capturado;      
        string lsIdSolicitante;
        public string idTipoSolicitante;

        public int lintIdDelegacion;
        public int lintIdPrograma;
        public int lintFolio;
        public string lsNumContrato;
        public string lsNumEscritura;
        string strIdDelegacion;
        public string idlote;
        int vDelegacion, vTecnica, vFinanzas, VJuridico;
        public string nombreUsuario="";

        System.Data.DataRowView renglon;
        DataSet dsDependientes = new DataSet();
        public string cadenaConexion;
        public int claveUsuario = 0;
        public int tipoUsuario;
        public Boolean Modificacion = false;
        uSolicitudNormal u_solicitudNormal = new uSolicitudNormal();
        uSolicitudPersonaMoral u_solicitudMoral = new uSolicitudPersonaMoral();
        uSolicitudMenor u_solicitudMenor = new uSolicitudMenor();
        uSolicitudCopropietarios u_solicitudCopropietarios = new uSolicitudCopropietarios();
        uSolicitudCopropietarioMenor u_solicitudCopropietarioMenor = new uSolicitudCopropietarioMenor();
        public void ValidarFechaCaptura()
         
        {
            DateTime inicioModulo = DateTime.Today;
            strIdDelegacion = txtNumescritura.Text.Substring(0, 2);
            if (strIdDelegacion == "06")
                inicioModulo = Convert.ToDateTime("14/05/2012");
            else if (strIdDelegacion == "01")
                inicioModulo = Convert.ToDateTime("03/12/2012");
            else if (strIdDelegacion == "03" || strIdDelegacion == "05" || strIdDelegacion == "20")
                inicioModulo = Convert.ToDateTime("01/02/2013");
            else if (strIdDelegacion == "10" || strIdDelegacion == "09" || strIdDelegacion == "15")
                inicioModulo = Convert.ToDateTime("17/09/2013");
            else if (strIdDelegacion == "11" || strIdDelegacion == "13")
                inicioModulo = Convert.ToDateTime("07/10/2013");
            else if (strIdDelegacion == "12" || strIdDelegacion == "07" || strIdDelegacion == "08" || strIdDelegacion == "02" || strIdDelegacion == "65"
                 || strIdDelegacion == "19" || strIdDelegacion == "17" || strIdDelegacion == "18" || strIdDelegacion == "15"
                  || strIdDelegacion == "66" || strIdDelegacion == "14" || strIdDelegacion == "67" || strIdDelegacion == "68" || strIdDelegacion == "04" || strIdDelegacion == "69")
                inicioModulo = Convert.ToDateTime("02/12/2013");

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            str = "SELECT   (MOVESCRITURAS.FECHACAPTURA) FROM movescrituras left join lotes  on  Lotes.idlote= Movescrituras.idlote and Lotes.NumEscritura= Movescrituras.NumEscritura";
            str =str+"  where MovEscrituras.Cancelado=0 and  MovEscrituras.NumEscritura= '" + txtNumescritura.Text + "' ";
            string fechaLeida = "";

            cmd.CommandText = str;

            con.Open();
            try
            {
                fechaLeida = cmd.ExecuteScalar().ToString();


                con.Close();

                if (Convert.ToDateTime(fechaLeida) < inicioModulo)
                {
                    MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + Convert.ToDateTime(fechaLeida).ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmd_Aprobar.IsEnabled = false;
                    cmd_imprimir.IsEnabled = false;
                    cmd_Rechazar.IsEnabled = false;
                    cmdAgregar.IsEnabled = false;
                   
                }
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }

        public Solicitud()
        {
            dato_capturado = "";
            InitializeComponent();
            ClsSeguimiento = new ClassSeguimiento();
            ClsConfiguracion = new ClassConfiguracion();
           
            stackPanel1.Children.Add(u_solicitudNormal);
        }

        private void cmd_Volver_Click(object sender, RoutedEventArgs e)
        {
           this.Close();
        }

        public void cmd_Buscar_Click(object sender, RoutedEventArgs e)
        {

            cmd_Aprobar.IsEnabled = false;
            cmd_imprimir.IsEnabled = false;
            cmd_Rechazar.IsEnabled = false;
            cmdAgregar.IsEnabled = false;

            cboxTipoSolicitud.SelectedIndex = 0;
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una cadenacadenaConexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cadenaConexion = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.CommandText = "SP_BuscaDatosSolicitud";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", txtNumcontrato.Text));
            cmd.Parameters.Add(new SqlParameter("@NumeroTramite", txtNumescritura.Text));
            ad.SelectCommand = cmd;
            DataSet ds = new DataSet();

            try
            {

                ad.Fill(ds);
                listViewPuente.ItemsSource = ds.Tables[0].DefaultView;
                con.Close();


                renglon = (System.Data.DataRowView)listViewPuente.Items[0];
                idlote = renglon.Row.ItemArray[50].ToString().Trim();
                lsNumContrato = renglon.Row.ItemArray[1].ToString().Trim() ;
                lsNumEscritura = renglon.Row.ItemArray[0].ToString().Trim();
                txtNumescritura.Text = renglon.Row.ItemArray[0].ToString().Trim();
                txtNumcontrato.Text = renglon.Row.ItemArray[1].ToString().Trim();
                lintIdDelegacion = Convert.ToInt16(renglon.Row.ItemArray[2].ToString());
                lintIdPrograma = Convert.ToInt16(renglon.Row.ItemArray[3].ToString());
                lintFolio = Convert.ToInt32(renglon.Row.ItemArray[4].ToString());

                txtFolio.Text = renglon.Row.ItemArray[4].ToString();
                txtFecha.Text = renglon.Row.ItemArray[5].ToString();       
                
                txtMunicipioLote.Text = renglon.Row.ItemArray[27].ToString();
                txtColoniaLote.Text = renglon.Row.ItemArray[28].ToString();             
                txtSeccion.Text = renglon.Row.ItemArray[29].ToString();
                txtFila.Text = renglon.Row.ItemArray[30].ToString();
                txtManzana.Text = renglon.Row.ItemArray[31].ToString();
                txtLote.Text = renglon.Row.ItemArray[32].ToString();
                txtSuperficie.Text = renglon.Row.ItemArray[33].ToString();


                lblCol1.Content = renglon.Row.ItemArray[34].ToString();
                lblCol2.Content = renglon.Row.ItemArray[35].ToString();
                lblCol3.Content = renglon.Row.ItemArray[36].ToString();
                lblCol4.Content = renglon.Row.ItemArray[37].ToString();
                lblObservacionesSol.Content= renglon.Row.ItemArray[7].ToString();
                
                lsIdSolicitante = renglon.Row.ItemArray[40].ToString();
                txtClaveCatastral.Text=renglon.Row.ItemArray[43].ToString();
                txtFinca.Text = renglon.Row.ItemArray[44].ToString();


                lblOri1.Content = renglon.Row.ItemArray[45].ToString();
                lblOri2.Content = renglon.Row.ItemArray[46].ToString();
                lblOri3.Content = renglon.Row.ItemArray[47].ToString();
                lblOri4.Content = renglon.Row.ItemArray[48].ToString();

                switch (renglon.Row.ItemArray[6].ToString())
                {
                                         
                    case "1":
                        lblestatus.Content = "APROBADO";
                        //cmd_Aprobar.IsEnabled = false;
                        //cmd_Rechazar.IsEnabled = true;
                        cmd = new SqlCommand();
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();

                        //se intenta una cadenacadenaConexion
                        con = new SqlConnection();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        string str;
                        str = "Select Observaciones from Seguimiento where Seguimiento.idAccion=58 and Seguimiento.idelemento = '" + txtNumescritura.Text + "' and seguimiento.IdConsecutivo=";
                        str = str + "(Select max(seguimiento.IdConsecutivo) from Seguimiento where Seguimiento.idAccion=58 and Seguimiento.idelemento = '" + txtNumescritura.Text + "')";
                        cmd.CommandText = str;
                        con.Open();
                        lblObservacionesAprobado.Visibility = Visibility.Visible;
                        lblObservacionesAprobado.Content = cmd.ExecuteScalar();
                        con.Close();
                        break;
                    case "2":
                        lblestatus.Content = "DETENIDO";
                        //cmd_Rechazar.IsEnabled = false;
                        //cmd_Aprobar.IsEnabled = true;

                         cmd = new SqlCommand();
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();

                        //se intenta una cadenacadenaConexion
                        con = new SqlConnection();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;

                        str = "Select Observaciones from Seguimiento where Seguimiento.idAccion in(71,72,73,74) and Seguimiento.idelemento = '" + txtNumescritura.Text + "' and seguimiento.IdConsecutivo=";
                        str = str + "(Select max(seguimiento.IdConsecutivo) from Seguimiento where Seguimiento.idAccion in(71,72,73,74) and Seguimiento.idelemento = '" + txtNumescritura.Text + "')";
                        cmd.CommandText = str;
                        con.Open();
                        lblObservacionesAprobado.Visibility = Visibility.Visible;
                        lblObservacionesAprobado.Content = cmd.ExecuteScalar();
                        con.Close();
                        break;
                    case "3":
                        lblestatus.Content = "PARA REVISIÓN";
                        //cmd_Rechazar.IsEnabled = true;
                        //cmd_Aprobar.IsEnabled = true;

                           cmd = new SqlCommand();
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();

                        //se intenta una cadenacadenaConexion
                        con = new SqlConnection();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;

                        str = "Select Observaciones from Seguimiento where Seguimiento.idAccion in(71,72,73,74) and Seguimiento.idelemento = '" + txtNumescritura.Text + "' and seguimiento.IdConsecutivo=";
                        str = str + "(Select max(seguimiento.IdConsecutivo) from Seguimiento where Seguimiento.idAccion in(71,72,73,74) and Seguimiento.idelemento = '" + txtNumescritura.Text + "')";
                        cmd.CommandText = str;
                        con.Open();
                        lblObservacionesAprobado.Visibility = Visibility.Visible;
                        lblObservacionesAprobado.Content = cmd.ExecuteScalar();
                        con.Close();
                        //cmd_Rechazar.IsEnabled = true;
                        //cmd_Aprobar.IsEnabled = true;
                        //
                        break;
                    case "4":
                        lblestatus.Content = "RECHAZADO";
                          cmd = new SqlCommand();
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();

                        //se intenta una cadenacadenaConexion
                        con = new SqlConnection();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        
                        str = "Select Observaciones from Seguimiento where Seguimiento.idAccion=99 and Seguimiento.idelemento = '" + txtNumescritura.Text + "' and seguimiento.IdConsecutivo=";
                        str = str + "(Select max(seguimiento.IdConsecutivo) from Seguimiento where Seguimiento.idAccion=99 and Seguimiento.idelemento = '" + txtNumescritura.Text + "')";
                        cmd.CommandText = str;
                        con.Open();
                        lblObservacionesAprobado.Visibility = Visibility.Visible;
                        lblObservacionesAprobado.Content = cmd.ExecuteScalar();
                        con.Close();
                        //cmd_Rechazar.IsEnabled = true;
                        //cmd_Aprobar.IsEnabled = true;
                        break;
                    default:
                        lblestatus.Content = "PENDIENTE";
                        //cmd_Aprobar.IsEnabled = true;
                     //   cmd_Rechazar.IsEnabled = true;
                        break;

                }

                if (renglon.Row.ItemArray[41].ToString() != "")
                {
                    if (renglon.Row.ItemArray[41].ToString() == "5")
                    {
                        cboxTipoSolicitud.SelectedIndex = 5;
                    }
                    else
                    {
                        
                        cboxTipoSolicitud.SelectedIndex = Convert.ToInt16(renglon.Row.ItemArray[41].ToString());
                    }
                }
               
                else { cboxTipoSolicitud.SelectedIndex = 1; }

                if (renglon.Row.ItemArray[49].ToString() == "1" || renglon.Row.ItemArray[49].ToString() == "True" || renglon.Row.ItemArray[49].ToString() == "-1")
                {
                    string texto = clsFunciones.ValidarTramiteCancelado(txtNumcontrato.Text);
                    if (texto != "")
                    {
                        cmd_Aprobar.IsEnabled = false;
                        cmd_Rechazar.IsEnabled = false;
                        cmd_imprimir.IsEnabled = false;
                        cmdAgregar.IsEnabled = false;
                        lblestatus.Content = "CANCELADO";
                        MessageBox.Show("Este contrato no tiene un trámite de escritura activo.\nA continuación se muestran los datos del ultimo trámite de escrituración cancelado.\n\n" + texto, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Este contrato no tiene un trámite de escritura activo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    }

                }

                else 
                {
                    try
                    {
                        validarPermisos();
                        ValidarFechaCaptura();

                    }
                    catch { }
                
                }
                //if (renglon.Row.ItemArray[28].ToString() == "SIN_NOMBRE_OFICIAL")
                //{
                //    cmd_imprimir.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = false;
                //    cmd_Rechazar.IsEnabled = false;
                //    cmdAgregar.IsEnabled = false;
                //    MessageBox.Show("Este trámite de escritura no pude avanzar, debido a que no cuenta con nombre oficial la colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                //}
              
                

                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                     con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','Varias','" + txtNumcontrato.Text + "','Consultó un tramite de escritura',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }

               

            }
            catch (Exception error)
            {
                cmd_imprimir.IsEnabled = false;
                cmd_Aprobar.IsEnabled = false;
                cmd_Rechazar.IsEnabled = false;
                cmdAgregar.IsEnabled = false;
                txtNumescritura.Text = "";
                txtNumcontrato.Text = "";
               // MessageBox.Show("No es posible presentar los datos, Favor de comunicarse con el administrador del sistema\n" + error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                MessageBox.Show("Datos no encontrados","Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }


        private void cmd_imprimir_Click(object sender, RoutedEventArgs e)
        {
            if (validarSolicitud() == false)
                return;
            try
            {
                string str;
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                DataSet ds = new DataSet();
                DataSet dss = new DataSet();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;

                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();

                SqlDataAdapter ad = new SqlDataAdapter();
                str = "SP_ImprimirSolicitud";   
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@NumeroContrato", lsNumContrato));
                cmd.Parameters.Add(new SqlParameter("@NumeroTramite", lsNumEscritura));
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                cmd.Connection = con;
                string sqlfUNCION = "";
                if (cboxTipoSolicitud.SelectedIndex == 3)
                {
                    sqlfUNCION = "select * from dbo.SF_COPROPIETARIOS_PRUEBA(" + lintIdDelegacion + "," + lintIdPrograma + "," + lintFolio + ",'" + txtNumescritura.Text + "')";
                }
                else if (cboxTipoSolicitud.SelectedIndex == 2)
                {
                    sqlfUNCION = "select * from dbo.SF_DEPENDIENTES2_PRUEBA(" + lintIdDelegacion + "," + lintIdPrograma + "," + lintFolio + ",'" + txtNumescritura.Text + "')";
                }
                else if (cboxTipoSolicitud.SelectedIndex == 4)
                {
                    sqlfUNCION = "select * from dbo.SF_COP_DEP(" + lintIdDelegacion + "," + lintIdPrograma + "," + lintFolio + ",'" + txtNumescritura.Text + "')";
                }
                else
                {
                    sqlfUNCION = "select * from dbo.SF_COPROPIETARIOS_PRUEBA(" + lintIdDelegacion + "," + lintIdPrograma + "," + lintFolio + ",'" + txtNumescritura.Text + "')";
                }

                ad.Fill(ds);
                if (cboxTipoSolicitud.SelectedIndex == 1)
                {
                    HojaSolicitud objRpt = new HojaSolicitud();
                    objRpt.SetDataSource(ds.Tables[0]);
                    crystalReportViewer2.ReportSource = objRpt;
                   
                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                    ReportObject rpNomUsuario = objRpt.Section2.ReportObjects["textnombreusuario"];
                    TextObject opNomUsuario = (TextObject)rpNomUsuario;
                    opNomUsuario.Text = clsFunciones.NombreUsuario(claveUsuario.ToString());

                    ReportObject rpNomDelegado = objRpt.Section2.ReportObjects["textNomDelegado"];
                    TextObject opNomDelegado = (TextObject)rpNomDelegado;
                    opNomDelegado.Text = clsFunciones.NombreDelegado(lintIdDelegacion);

                }
                else if (cboxTipoSolicitud.SelectedIndex == 6)
                {
                    HojaSolicitudMoral objRpt = new HojaSolicitudMoral();
                    objRpt.SetDataSource(ds.Tables[0]);
                    crystalReportViewer2.ReportSource = objRpt;
                    
                    ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                    TextObject opUsuario = (TextObject)rpUsuario;
                    opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                
                    ReportObject rpNomUsuario = objRpt.Section2.ReportObjects["textnombreusuario"];
                    TextObject opNomUsuario = (TextObject)rpNomUsuario;
                    opNomUsuario.Text = clsFunciones.NombreUsuario(claveUsuario.ToString()) ;


                    ReportObject rpNomDelegado = objRpt.Section2.ReportObjects["textNomDelegado"];
                    TextObject opNomDelegado = (TextObject)rpNomDelegado;
                    opNomDelegado.Text = clsFunciones.NombreDelegado(lintIdDelegacion);


                
                
                }
                else
                {


                    using (SqlConnection Conexion = new SqlConnection(ClsConfiguracion.Cadena_conexion))
                    {
                        dss = new DataSet();
                        SqlCommand cmmd = new SqlCommand(sqlfUNCION, Conexion);
                        SqlDataAdapter da = new SqlDataAdapter(cmmd);
                        da.Fill(dss, "Copropietarios");
                        if (dss.Tables[0].Rows.Count > 4)
                        {
                            CrystalReportHojaOficio objRpt = new CrystalReportHojaOficio();
                            objRpt.SetDataSource(ds.Tables[0]);
                            objRpt.Subreports[0].SetDataSource(dss.Tables[0]);
                            ReportObject rptObject = objRpt.Section2.ReportObjects["Text6"];
                            TextObject op = (TextObject)rptObject;
                            op.Text = "COPROPIETARIOS";
                            ReportObject rptObjectSol = objRpt.Section2.ReportObjects["Text23"];
                            TextObject opsol = (TextObject)rptObjectSol;
                            opsol.Text = "SOLICITANTES";

                            crystalReportViewer2.ReportSource = objRpt;
                            ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                            TextObject opUsuario = (TextObject)rpUsuario;
                            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                            ReportObject rpNomUsuario = objRpt.Section2.ReportObjects["textnombreusuario"];
                            TextObject opNomUsuario = (TextObject)rpNomUsuario;
                            opNomUsuario.Text = clsFunciones.NombreUsuario(claveUsuario.ToString());

                            ReportObject rpNomDelegado = objRpt.Section2.ReportObjects["textNomDelegado"];
                            TextObject opNomDelegado = (TextObject)rpNomDelegado;
                            opNomDelegado.Text = clsFunciones.NombreDelegado(lintIdDelegacion);


                            ReportObject rpNomCop = objRpt.Section2.ReportObjects["textCopropietarios"];
                            TextObject opNomCop = (TextObject)rpNomCop;
                            opNomCop.Text = clsFunciones.NombresCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio, txtNumescritura.Text);
                            //-- int programa, int folio, string NumEscritura)
                        }
                        else
                        {
                            CrystalReportHoja objRpt = new CrystalReportHoja();
                            objRpt.SetDataSource(ds.Tables[0]);
                            objRpt.Subreports[0].SetDataSource(dss.Tables[0]);
                            if (cboxTipoSolicitud.SelectedIndex == 2 || cboxTipoSolicitud.SelectedIndex == 6)
                            {
                                ReportObject rptObject = objRpt.Section2.ReportObjects["Text6"];
                                TextObject op = (TextObject)rptObject;
                                op.Text = "REPRESENTANTE LEGAL";
                                ReportObject rptObjectSol = objRpt.Section2.ReportObjects["Text23"];
                                TextObject opsol = (TextObject)rptObjectSol;
                                opsol.Text = "REPRESENTANTE LEGAL";
                                crystalReportViewer2.ReportSource = objRpt;

                                ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                                TextObject opUsuario = (TextObject)rpUsuario;
                                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                                ReportObject rpNomUsuario = objRpt.Section2.ReportObjects["textnombreusuario"];
                                TextObject opNomUsuario = (TextObject)rpNomUsuario;
                                opNomUsuario.Text = clsFunciones.NombreUsuario(claveUsuario.ToString());

                                ReportObject rpNomDelegado = objRpt.Section2.ReportObjects["textNomDelegado"];
                                TextObject opNomDelegado = (TextObject)rpNomDelegado;
                                opNomDelegado.Text = clsFunciones.NombreDelegado(lintIdDelegacion);

                                ReportObject rpNomCop = objRpt.Section2.ReportObjects["textCopropietarios"];
                                TextObject opNomCop = (TextObject)rpNomCop;
                                opNomCop.Text = clsFunciones.NombresRepresentante(lintIdDelegacion, lintIdPrograma, lintFolio, txtNumescritura.Text);
                                //-- int programa, int folio, string NumEscritura)

                            }
                            else
                            {
                                ReportObject rptObject = objRpt.Section2.ReportObjects["Text6"];
                                TextObject op = (TextObject)rptObject;
                                op.Text = "COPROPIETARIOS";
                                crystalReportViewer2.ReportSource = objRpt;
                                ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                                TextObject opUsuario = (TextObject)rpUsuario;
                                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;


                                ReportObject rpNomUsuario = objRpt.Section2.ReportObjects["textnombreusuario"];
                                TextObject opNomUsuario = (TextObject)rpNomUsuario;
                                opNomUsuario.Text = clsFunciones.NombreUsuario(claveUsuario.ToString());

                                ReportObject rpNomDelegado = objRpt.Section2.ReportObjects["textNomDelegado"];
                                TextObject opNomDelegado = (TextObject)rpNomDelegado;
                                opNomDelegado.Text = clsFunciones.NombreDelegado(lintIdDelegacion);

                                ReportObject rpNomCop = objRpt.Section2.ReportObjects["textCopropietarios"];
                                TextObject opNomCop = (TextObject)rpNomCop;
                                opNomCop.Text = clsFunciones.NombresCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio, txtNumescritura.Text);

                            }
                            crystalReportViewer2.ReportSource = objRpt;
                        }
                    }
                }


              

                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
                window2.Title = "Hoja de Verificaición de Tramite de Escrituracion";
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
                    string cadena = "Insert into LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','MovEscrituras','" + txtNumcontrato.Text + "','Visualizacion e impresión de la hoja de verificación de escritura',NULL)";
                    cmd.CommandText = cadena;
                    cmd.ExecuteNonQuery();
                }
                catch { }
                       
            }
            catch (Exception error) { MessageBox.Show(error.Message); }
         }


        
        private void cmd_Aprobar_Click(object sender, RoutedEventArgs e)
        {

            CapturaDato ventanaauxiliar;
            ventanaauxiliar = new CapturaDato();
            ventanaauxiliar.Owner = this;
            ventanaauxiliar.letrero = "Número de Oficio";
            ventanaauxiliar.titulo = "Número de Oficio de envio a Oficinas Centrales";
            ventanaauxiliar.operacion = "aut_delegacion_sol";
            ventanaauxiliar.tipo_usuario = tipoUsuario;
            this.IsEnabled = false;
            ventanaauxiliar.Show();

        }
        void ObtenerValores(string Escritura, string Contrato)
        {
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
           
            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;
            string str;
            str = "SP_ObtenerEstatusContrato";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@numEscritura", Escritura));
            cmd.Parameters.Add(new SqlParameter("@numContrato", Contrato));
            cmd.Parameters.Add("@return_Del", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Tec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Fin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Jur", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            //valor devuelto             
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();

            //Totales();

            vDelegacion = (int)cmd.Parameters["@return_Del"].Value;
            vFinanzas = (int)cmd.Parameters["@return_Fin"].Value;
            vTecnica = (int)cmd.Parameters["@return_Tec"].Value;
            VJuridico = (int)cmd.Parameters["@return_Jur"].Value;
        }

        public void Registrar_Aprobacion()
        {


            ObtenerValores(txtNumescritura.Text,txtNumcontrato.Text);

            MessageBox.Show(idlote);
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            str = "";
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            //str = "update MovEscrituras set aprobdel = 1 ,enviar = 1, fechaultimamod = '" + fechamodificacion + "' where  NumEscritura= '" + txtNumescritura.Text + "' ";
            //cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            con.Open();
            //cmd.ExecuteNonQuery();

            try
            {
                // se ejecuta el update de otro modo no se ejecuta
                if (vDelegacion == 3)
                {
                    if (vTecnica == 2)
                    {
                        str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1,aprobtec = 4,aprobdel = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + txtNumescritura.Text + "' and idlote='"+idlote+"'";
                    }
                    else if (vFinanzas == 2)
                    {
                        str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1, aprobdel = 1,aprobfin = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + txtNumescritura.Text + "' and idlote='" + idlote + "'";
                    }
                    else if (VJuridico == 2)
                    {
                        str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1,aprobdel=1,aprobjur = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + txtNumescritura.Text + "' and idlote='" + idlote + "'";
                    }
                    else { str = "update MovEscrituras set aprobdel = 1 ,enviar = 1, FechaUltimaMod=GETDATE() , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + txtNumescritura.Text + "' and idlote='" + idlote + "'"; }
                }

                else
                {

                    str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1, aprobdel = 1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + txtNumescritura.Text + "' and idlote='" + idlote + "'"; ;
                }
               
                cmd.CommandText = str;

                if (cmd.ExecuteNonQuery() == 1)
                {
                    ClsSeguimiento.idelemento = txtNumescritura.Text;
                    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "";
                    ClsSeguimiento.observaciones = dato_capturado;
                    ClsSeguimiento.estatus = "A";
                    if (ClsSeguimiento.Guarda_Seguimiento() == true)
                    {
                        ClsSeguimiento.InsertarRegistro(txtNumescritura.Text);
                        MessageBox.Show("El tramite se ha registrado como aprobado en la delegacion", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        cmd_Aprobar.IsEnabled = false;
                        cmd_Rechazar.IsEnabled = true;
                        lblestatus.Content = "APROBADO";
                        lblObservacionesAprobado.Visibility = Visibility.Visible;
                        lblObservacionesAprobado.Content = dato_capturado;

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
                            string cadena = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','MovEscrituras','" + txtNumcontrato.Text + "','La delegación dio VoBo a un tramite de escritura',NULL)";
                            cmd.CommandText = cadena;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }
                    }
                    else { MessageBox.Show("El tramite no se ha registrado como aprobado ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning); }
                }
                con.Close();
            }
            catch (Exception error) { MessageBox.Show(error.Message,"Error"); }
        }

        private void cmd_Rechazar_Click(object sender, RoutedEventArgs e)
        {

            CapturaDato ventanaauxiliar;
            ventanaauxiliar = new CapturaDato();
            ventanaauxiliar.Owner = this;
            ventanaauxiliar.letrero = "Observaciones:";
            ventanaauxiliar.titulo = "Motivo de la detencion del tramite";
            ventanaauxiliar.operacion = "detencion_del_sol";
            ventanaauxiliar.tipo_usuario = tipoUsuario;
            //ventanaauxiliar.lblCaracteres.Visibility = Visibility.Hidden;
            this.IsEnabled = false;
            ventanaauxiliar.Show();

        }

        public void Registrar_Rechazo()
        {
           
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            str = "update MovEscrituras set aprobdel = 2,enviar = 1, FechaUltimaMod=GETDATE() , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + txtNumescritura.Text + "' ";
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            ClsSeguimiento.idelemento = txtNumescritura.Text;
            ClsSeguimiento.idaccion = Tipo_Accion.Detenido_Delegacion;
            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.soporte_sustento = "";
            ClsSeguimiento.observaciones = dato_capturado;
            ClsSeguimiento.estatus = "A";
            if (ClsSeguimiento.Guarda_Seguimiento() == true)
            {
                ClsSeguimiento.InsertarRegistro(txtNumescritura.Text);
                MessageBox.Show("El tramite se ha registrado como detenido por la delegacion", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                cmd_Aprobar.IsEnabled = true;
                cmd_Rechazar.IsEnabled = false;
                lblestatus.Content = "DETENIDO";
                //lblObservacionesAprobado.Visibility = Visibility.Visible;
                //lblObservacionesAprobado.Content = dato_capturado;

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
                    string cadena = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','MovEscrituras','" + txtNumcontrato.Text + "','La delegación detuvó a un tramite de escritura',NULL)";
                    cmd.CommandText = cadena;
                    cmd.ExecuteNonQuery();
                }
                catch { }
                            
            }
            else
            {
                MessageBox.Show("El tramite no se ha registrado como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

            }

        }
        

        public void Registrar_Liberacion()
        {


            ObtenerValores(txtNumescritura.Text,txtNumcontrato.Text);
           

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            str = "";
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;
            con.Open();




            str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1, aprobdel = 1,TipoSolicitud=5 , IdEmpModifica= '" + claveUsuario + "'  where Cancelado=0 and NumEscritura= '" + txtNumescritura.Text + "' ";
           
                cmd.CommandText = str;

                if (cmd.ExecuteNonQuery() == 1)
                {
                    ClsSeguimiento.idelemento = txtNumescritura.Text;
                    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;                  
                    ClsSeguimiento.soporte_sustento = dato_capturado;
                    ClsSeguimiento.observaciones = "LIBERACIÓN DE ESRITURA-" + dato_capturado;
                    ClsSeguimiento.estatus = "A";
                    if (ClsSeguimiento.Guarda_Seguimiento() == true)
                    {
                        ClsSeguimiento.InsertarRegistro(txtNumescritura.Text);
                        MessageBox.Show("El tramite se ha registrado como una liberación de Escritura","Aviso",MessageBoxButton.OK, MessageBoxImage.Warning);
                        object senderr=null;
                        RoutedEventArgs ee=null;
                        cmd_Buscar_Click(senderr, ee);
                        //cmd_Aprobar.IsEnabled = false;
                        //cmd_Rechazar.IsEnabled = true;
                        //lblestatus.Content = "APROBADO";
                        //lblObservacionesAprobado.Visibility = Visibility.Visible;
                        //lblObservacionesAprobado.Content = "TRÁMITE DE LIBERACIÓN DE ESRITURA";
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
                            string cadena = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','MovEscrituras','" + txtNumcontrato.Text + "','Se marcó  como trámite de liberación',NULL)";
                            cmd.CommandText = cadena;
                            cmd.ExecuteNonQuery();
                        }
                        catch { }
                       
                    }
                    else { MessageBox.Show("El tramite no se ha registrado como liberación ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning); }
                }
                con.Close();
           
           
        }
        public void Registrar_tramiteHistorico()
        {


            ObtenerValores(txtNumescritura.Text,txtNumcontrato.Text);


            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            str = "";
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;
            con.Open();




            str = "update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1, aprobdel = 1,TipoSolicitud=7 , IdEmpModifica= '" + claveUsuario + "'  where Cancelado=0 and NumEscritura= '" + txtNumescritura.Text + "' ";

            cmd.CommandText = str;

            if (cmd.ExecuteNonQuery() == 1)
            {
                ClsSeguimiento.idelemento = txtNumescritura.Text;
                ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
                ClsSeguimiento.idoperador = claveUsuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = dato_capturado;
                ClsSeguimiento.observaciones = "TRAMITE HISTORICO-" + dato_capturado;
                ClsSeguimiento.estatus = "A";
                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                {
                    ClsSeguimiento.InsertarRegistro(txtNumescritura.Text);
                    MessageBox.Show("El tramite se ha registrado como un tramite historico", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    object senderr = null;
                    RoutedEventArgs ee = null;
                    cmd_Buscar_Click(senderr, ee);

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
                        string cadena = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','MovEscrituras','" + txtNumcontrato.Text + "','Se marcó como trámite historico de escritura',NULL)";
                        cmd.CommandText = cadena;
                        cmd.ExecuteNonQuery();
                    }
                    catch { }
                       
                    //cmd_Aprobar.IsEnabled = false;
                    //cmd_Rechazar.IsEnabled = true;
                    //lblestatus.Content = "APROBADO";
                    //lblObservacionesAprobado.Visibility = Visibility.Visible;
                    //lblObservacionesAprobado.Content = "TRÁMITE DE LIBERACIÓN DE ESRITURA";

                }
                else { MessageBox.Show("El tramite no se ha registrado como un trámite historico ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning); }
            }
            con.Close();


        }
        
        public void validarPermisos()
        {
            cmd_Aprobar.IsEnabled = true;
            cmd_Rechazar.IsEnabled = true;
            cmdAgregar.IsEnabled = true;
            cmd_imprimir.IsEnabled = true;
            

            Boolean PermisoAprobar = false;
            Boolean EsDelegacion = false;
            int clave_permiso;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            string str;
            ClsConfiguracion.Cargar_Datos();
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario.ToString() + "and IdEstatus=0 order by idactividad asc";
            cmd.CommandText = str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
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
                    cboxTipoSolicitud.IsEnabled = true; 
                    if (clave_permiso == 58)
                    {
                        PermisoAprobar = true;
                        EsDelegacion = true;
                        cmd_Aprobar.IsEnabled = true;
                        cmd_Rechazar.IsEnabled = true;
                        cmd_imprimir.IsEnabled = true;
                        cmdAgregar.IsEnabled = true;
                        if (cboxTipoSolicitud.SelectedIndex == 5)
                        {
                            cmd_Aprobar.IsEnabled = false;
                            cmd_Rechazar.IsEnabled = false;
                            cmdAgregar.IsEnabled = false;
                            cmd_imprimir.IsEnabled = false;
                            cmdLiberacion.IsEnabled = false;
                        }
                        else
                        {
                            switch (lblestatus.Content.ToString())
                            {

                                case "APROBADO":

                                    cmd_Aprobar.IsEnabled = false;
                                    cmd_Rechazar.IsEnabled = true;

                                    break;
                                case "DETENIDO":
                                    cmd_Rechazar.IsEnabled = false;
                                    cmd_Aprobar.IsEnabled = true;

                                    break;
                                case "DEVUELTO":
                                   // lblestatus.Content = "DEVUELTO";
                                    cmd_Rechazar.IsEnabled = true;
                                    cmd_Aprobar.IsEnabled = true;

                                    break;
                                case "RECHAZADO":
                                    //lblestatus.Content = "RECHAZADO";
                                    cmd_Rechazar.IsEnabled = false;
                                    cmd_Aprobar.IsEnabled = false;
                                    cmd_imprimir.IsEnabled = false;
                                    cmdAgregar.IsEnabled = false;

                                    break;
                                default:
                                    //lblestatus.Content = "PENDIENTE";
                                    cmd_Aprobar.IsEnabled = true;
                                    cmd_Rechazar.IsEnabled = true;
                                    break;
                            } 

                           
                        }
                      
                       
                    }
                    else if (clave_permiso == 86 && PermisoAprobar==false)
                    {
                        //cmd_Aprobar.IsEnabled = false;
                        //cmd_Rechazar.IsEnabled =false;
                        cmd_imprimir.IsEnabled = true;
                        cmdAgregar.IsEnabled = true;
                        EsDelegacion = true;                                     
                    }
                    

                }
                else
                {
                    continuar = false;
                    break;
                }

            }
         if(EsDelegacion==false)
                    {
                        cmd_Aprobar.IsEnabled = false;
                        cmd_Rechazar.IsEnabled = false;
                        cmdAgregar.IsEnabled = false;
                        cmd_imprimir.IsEnabled = false;
                        cboxTipoSolicitud.IsEnabled = false;
                        
                      
                    }
         

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            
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
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Solicitud','Varias','','Accesó a la ventana de solicitud',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            


        }


        private void lblherramientaBusqueda_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {


            wBusquedas ventanaBusqueda = new wBusquedas();
            ventanaBusqueda.frm_padre = "Solicitud";
            ventanaBusqueda.Owner = this;
            ventanaBusqueda.Show();
        }

        private void txtNumescritura_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Buscar_Click(sender, e);
            }


        }

        private void txtNumcontrato_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Return)
            {
                cmd_Buscar_Click(sender, e);
            }



        }

        private void txtNumcontrato_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNumescritura.Text = "";
            txtNumcontrato.Text = "";

        }

        private void txtNumescritura_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNumescritura.Text = "";
            txtNumcontrato.Text = "";

        }
             
        private void cmdAgregar_Click(object sender, RoutedEventArgs e)
        {
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            auxiliar.Owner = this;
            auxiliar.lblTipoPersona.Visibility = Visibility.Visible;
            auxiliar.cboxTipoPersona.SelectedIndex = 0;
            auxiliar.cboxTipoPersona.Visibility = Visibility.Visible;
            auxiliar.lintClaveUsuario = claveUsuario;
            auxiliar.lintIdDelagacion = lintIdDelegacion;
            auxiliar.lintIdPrograma = lintIdPrograma;
            auxiliar.lintFolio = lintFolio;
            auxiliar.lsNumContrato = txtNumcontrato.Text;
            auxiliar.lsNumEscritura = txtNumescritura.Text;
            auxiliar.lblEtiqueta.Content = "Agregar persona";           
            auxiliar.lblEtiquetaInformacion.Content = "Agregar persona";
            auxiliar.lstIdsolicitante = lsIdSolicitante;
   
            auxiliar.cboxTipoPersona.Items.Add("SELECCIONAR");
            auxiliar.cboxTipoPersona.Items.Add("CONYUGE");
            auxiliar.cboxTipoPersona.Items.Add("COPROPIETARIO");
            auxiliar.cboxTipoPersona.Items.Add("MENOR DE EDAD");
            auxiliar.Show();
            this.Hide();


        }
               
        public int RecorrGrid(int tipo, Boolean casado, DataGrid DataGrid)
        {
            int resp = 1;
            int i;

            // int con = 0;

            int conp = 0, cop = 0, dep = 0;

            System.Data.DataRowView renglon;




            for (i = 0; i < DataGrid.Items.Count; i++)
            {

                renglon = (System.Data.DataRowView)DataGrid.Items[i];



                string persona = renglon.Row.ItemArray[5].ToString();


                if (persona == "COPROPIETARIO" || persona == "SOLICITANTE")
                {
                    cop = cop + 1;
                }
                else if (persona != "ESPOSO(A)" || persona != "COPROPIETARIO" )
                {
                    dep = dep + 1;
                    if (Convert.ToBoolean(renglon.Row.ItemArray[6].ToString()) == true)
                    {
                        conp = conp + 1;

                    }
                }


            }
            if ((tipo == 1 || tipo == 2 || tipo == 3) && casado == true)
            {
                ////if (txtNombreCon.Text == "")
                ////{
                ////    MessageBox.Show("Se ha indicado que el solicitante es es casado, pero no se ha introducido el nombre del conyuge. Porfavor introdozca el nombre del conyuge", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                ////    resp = 0;
                ////}
            }
            if (tipo == 2)
            {
                if (dep == 0)
                {
                    MessageBox.Show("Se ha establecido que el tipo de solicitud es para ''Menor de Edad'', pero no se ha establecido el ningun dependiente ","Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    resp = 0;
                }
                else
                {
                    if (conp == 0)
                    {
                        MessageBox.Show("Se ha establecido que el tipo de solicitud es para ''Menor de Edad'', pero no se ha especificado el dependiente a nombre de quien se va escriturar ","Aviso" ,MessageBoxButton.OK, MessageBoxImage.Warning);
                        resp = 0;
                    }
                }
            }
            if (tipo == 3)
            {
                if (cop == 0)
                {
                    MessageBox.Show("Se ha establecido que el tipo de solicitud es de ''Copropietarios'' , pero no se ha establecido el ningun copropietario ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    resp = 0;
                }

            }


            return resp;
        }


        public Boolean validarSolicitud()
        {

            Boolean respuesta = true;
            //SE VALIDA SI SE HA SELECCIONADO ALGUN TIPO DE SOLICITUD, DE LO CONTRARIO MARCARÁ ERROR
            if (cboxTipoSolicitud.SelectedIndex == -1 || cboxTipoSolicitud.SelectedIndex == 0)
            {
                respuesta = false;
                MessageBox.Show("Especifique el tipo de solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

            }
            if (cboxTipoSolicitud.SelectedIndex == 1)
            {
                
             //u_solicitudNormal.cargar(txtNumcontrato.Text);
            ////SE VALIDA SI EL SOLICITANTE ES CASADO, SI ES ASI SE VERIFICA QUE SI TENGA DEFINIDO EL NOMBRE DEL CONYUGE
            if (u_solicitudNormal.txtEdoCivil.Text == "CASADO(A)")
            {

                if (u_solicitudNormal.txtNombreCon.Text.Length < 3)
                {
                    MessageBox.Show("Se menciona que el solicitante es casado, pero no se ha especificado los datos del conyuge", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    respuesta = false;
                }
                if (u_solicitudNormal.txtRegimenMat.Text == "NINGUNO")
                {
                    respuesta = false;
                    MessageBox.Show("Se menciona que el solicitante es casado, pero no se ha especificado el regimen de matrimonio", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudNormal.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
            }
            else
            {
                App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudNormal.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario); 
                respuesta = true; }



            }
            else if (cboxTipoSolicitud.SelectedIndex == 2)
            {
               
                u_solicitudMenor.cargarDependientes(lintIdDelegacion, lintIdPrograma, lintFolio);
                if (RecorrGrid(2, true, u_solicitudMenor.dgDependientes) == 0)
                {
                    respuesta = false;
                }
                else
                {
                    App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudMenor.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                }
            }
            else if (cboxTipoSolicitud.SelectedIndex == 3)
            {
               
                u_solicitudCopropietarios.cargarCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio);
                if (RecorrGrid(3, true, u_solicitudCopropietarios.dgCopropietarios) == 0)
                {
                    respuesta = false;
                }
                else
                {
                    App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudCopropietarios.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                }
                
            }
            else if (cboxTipoSolicitud.SelectedIndex == 4)
            {
                u_solicitudCopropietarios.cargarCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio);
                if (RecorrGrid(3, true, u_solicitudCopropietarios.dgCopropietarios) == 0)
                {
                    respuesta = false;
                }
                else
                {
                    u_solicitudMenor.cargarDependientes(lintIdDelegacion, lintIdPrograma, lintFolio);
                    if (RecorrGrid(2, true, u_solicitudMenor.dgDependientes) == 0)
                    {
                        respuesta = false;
                    }
                    else 
                    {
                        respuesta = true;
                        App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudCopropietarioMenor.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    }
                  
                  
                }
                   
                
            }
            else if (cboxTipoSolicitud.SelectedIndex == 5)
            {
               
                
            }
            else if (cboxTipoSolicitud.SelectedIndex == 6)
            {
                
                if (u_solicitudMoral.txtEdoCivil.Text == "CASADO(A)")
                {

                    if ( u_solicitudMoral.txtConyuge.Text.Length < 3)
                    {
                        MessageBox.Show("Se menciona que el solicitante es casado, pero no se ha especificado los datos del conyuge", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        respuesta = false;
                    }
                    if (u_solicitudMoral.txtRegimenMat.Text == "NINGUNO")
                    {
                        respuesta = false;
                        MessageBox.Show("Se menciona que el solicitante es casado, pero no se ha especificado el regimen de matrimonio", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    if (u_solicitudMoral.txtRazonSocial.Text== "")
                    {
                        respuesta = false;
                        MessageBox.Show("Se menciona que es un trámite de escritura para una persona moral, pero no se ha especificado la empresa o asociación", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudMoral.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario); 
                }
                else
                {
                    App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudMoral.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario); 
                    respuesta = true; }
            }
           
            return respuesta;
        }
      

       

        private void cboxTipoSolicitud_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                if (cboxTipoSolicitud.SelectedIndex == 1)
                {
                    stackPanel1.Children.Clear();                     
                    stackPanel1.Children.Add(u_solicitudNormal);
                    u_solicitudNormal.cargar(lsNumContrato);
                    u_solicitudNormal.lintClaveUsuario = claveUsuario;
                    u_solicitudNormal.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudNormal.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    u_solicitudNormal.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudNormal.lsIdSolicitante = lsIdSolicitante;
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudNormal.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    cmdLiberacion.Visibility = Visibility.Hidden;
                    validarPermisos();
                }
                else if (cboxTipoSolicitud.SelectedIndex == 2)
                {
                    stackPanel1.Children.Clear(); 
                    stackPanel1.Children.Add(u_solicitudMenor);
                    u_solicitudMenor.cargarDependientes(lintIdDelegacion,lintIdPrograma, lintFolio);
                    u_solicitudMenor.lintClaveUsuario = claveUsuario;
                    u_solicitudMenor.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudMenor.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudMenor.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    u_solicitudMenor.lsIdSolicitante = lsIdSolicitante;
                    cmdLiberacion.Visibility = Visibility.Hidden;
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudMenor.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex,claveUsuario);
                    validarPermisos();
                }
                else if (cboxTipoSolicitud.SelectedIndex == 3)
                {
                    stackPanel1.Children.Clear(); 
                    stackPanel1.Children.Add(u_solicitudCopropietarios);
                    u_solicitudCopropietarios.cargarCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio);
                    u_solicitudCopropietarios.lintClaveUsuario = claveUsuario;
                    u_solicitudCopropietarios.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudCopropietarios.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudCopropietarios.lsIdSolicitante = lsIdSolicitante;
                    u_solicitudCopropietarios.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    cmdLiberacion.Visibility = Visibility.Hidden;
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudCopropietarios.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    validarPermisos();
                }
                else if (cboxTipoSolicitud.SelectedIndex == 4)
                {
                    stackPanel1.Children.Clear();
                    stackPanel1.Children.Add(u_solicitudCopropietarioMenor);
                    u_solicitudCopropietarioMenor.cargarCopropietarios(lintIdDelegacion, lintIdPrograma, lintFolio);
                    u_solicitudCopropietarioMenor.cargarDependientes(lintIdDelegacion, lintIdPrograma, lintFolio);
                    u_solicitudCopropietarioMenor.lintClaveUsuario = claveUsuario;
                    u_solicitudCopropietarioMenor.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudCopropietarioMenor.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudCopropietarioMenor.lsIdSolicitante = lsIdSolicitante;
                    u_solicitudCopropietarioMenor.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    cmdLiberacion.Visibility = Visibility.Hidden;
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudCopropietarioMenor.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    validarPermisos();
                }
                else if (cboxTipoSolicitud.SelectedIndex == 5)
                {
                    stackPanel1.Children.Clear();
                    stackPanel1.Children.Add(u_solicitudNormal);
                    u_solicitudNormal.cargar(lsNumContrato);
                    u_solicitudNormal.lintClaveUsuario = claveUsuario;
                    u_solicitudNormal.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudNormal.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudNormal.lsIdSolicitante = lsIdSolicitante;
                    u_solicitudNormal.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    cmdLiberacion.Visibility = Visibility.Visible;
                    txtEtiqueta.Text = "Liberacion";
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudNormal.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    cmd_Aprobar.IsEnabled = false;
                    cmd_Rechazar.IsEnabled = false;
                    cmdAgregar.IsEnabled = false;
                    cmd_imprimir.IsEnabled = false;

                }
                else if (cboxTipoSolicitud.SelectedIndex == 6)
                {
                    stackPanel1.Children.Clear();


                    stackPanel1.Children.Clear();
                    stackPanel1.Children.Add(u_solicitudMoral);
                    u_solicitudMoral.cargar(lsNumContrato);
                    u_solicitudMoral.lintClaveUsuario = claveUsuario;                    
                    u_solicitudMoral.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudMoral.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudMoral.lsIdSolicitante = lsIdSolicitante;
                    u_solicitudMoral.txtObservaciones.Text = lblObservacionesSol.Content.ToString(); 
                    cmdLiberacion.Visibility = Visibility.Hidden;
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudMoral.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    validarPermisos();

                  
                }
                else if (cboxTipoSolicitud.SelectedIndex == 7)
                {
                    stackPanel1.Children.Clear();
                    stackPanel1.Children.Add(u_solicitudNormal);
                    u_solicitudNormal.cargar(lsNumContrato);
                    u_solicitudNormal.lintClaveUsuario = claveUsuario;
                    u_solicitudNormal.lsNumcontrato = txtNumcontrato.Text;
                    u_solicitudNormal.lsNumEscritura = txtNumescritura.Text;
                    u_solicitudNormal.lsIdSolicitante = lsIdSolicitante;
                    u_solicitudNormal.txtObservaciones.Text = lblObservacionesSol.Content.ToString();
                    cmdLiberacion.Visibility = Visibility.Visible;
                    txtEtiqueta.Text = "Historico";
                    //App.BDSolicitud.updateEscritura(txtNumcontrato.Text, u_solicitudNormal.txtObservaciones.Text, cboxTipoSolicitud.SelectedIndex, claveUsuario);
                    cmd_Aprobar.IsEnabled = false;
                    cmd_Rechazar.IsEnabled = false;
                    cmdAgregar.IsEnabled = false;
                    cmd_imprimir.IsEnabled = false;

                 }
                         
                        
           
           
            
        }

        private void txtNumcontrato_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtNumcontrato.Text == "")
            {
                txtNumescritura.Text = "";
            }
        }

        private void txtNumescritura_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtNumescritura.Text == "")
            {
                txtNumcontrato.Text = "";
            }
        }



        private void HandleKeyDownEvent(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.B && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                wBusquedas ventanaBusqueda = new wBusquedas();
                ventanaBusqueda.frm_padre = "Solicitud";
                ventanaBusqueda.Owner = this;
                ventanaBusqueda.Show();

            }
        }

        private void cmdLiberacion_Click(object sender, RoutedEventArgs e)
        {
            CapturaDato ventanaauxiliar;
            ventanaauxiliar = new CapturaDato();
            ventanaauxiliar.Owner = this;
            if (txtEtiqueta.Text == "Liberacion")
            {
                ventanaauxiliar.letrero = "Número de Oficio";
                ventanaauxiliar.titulo = "Numero De Oficio";
                ventanaauxiliar.operacion = "Liberacion";
            }
            else {
                ventanaauxiliar.letrero = "Observaciones";
                ventanaauxiliar.titulo = "Observaciones";
                ventanaauxiliar.operacion = "Historico";
            }
            ventanaauxiliar.tipo_usuario = tipoUsuario;
            this.IsEnabled = false;
            ventanaauxiliar.Show();
          
        }




   

    }
 
    
}
















       


       
        

        
        

        
       
       
       
        
        

       

        


        
       

        

  

        

        

       

        

        
           
        

       
          

        

