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
using System.Threading;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wEnvios.xaml
    /// </summary>
    public partial class wEnvios : Window
    {
        private string clave_escritura;
        private string estaseleccionado;
        public ClassSeguimiento ClsSeguimiento;

        public ClassConfiguracion ClsConfiguracion;
        public string cadenaConexion;
        public int claveUsuario = 0;
        public int tipoUsuario;
        public string TipoEnvio;
        int opcion = 0;
        int contador = 0;
        string strResguardo = "";
        string fechamodificacion;
        public string notificacion = "";
        public string dato_capturado = "";
        UMensaje2 uc_image = new UMensaje2();
        string strEnvio;
        string titulo2;
        public wEnvios()
        {
            InitializeComponent();
        }



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cmdRechazar.IsEnabled = false;
            cargarPermiso();
            if (TipoEnvio == "CERTIFICACION")
            {
                lblNotario.Content = "Notario:";
                cargarNotario();
                cboxFirmas.Visibility = Visibility.Hidden;
                cboxMunicipios.Visibility = Visibility.Hidden;
                cboxNotario.Visibility = Visibility.Visible;
                Cargar_Grid("0");
                label10.Content = "Envios a Certificacion";
                gboxOpciones.Visibility = Visibility.Visible;
                chk6Meses.Visibility = Visibility.Hidden;
                cmdRechazar.Visibility = Visibility.Visible;
            }
            else if (TipoEnvio == "FIRMAS")
            {
                lblNotario.Content = "Firmas:";
                label10.Content = "Envios a Firmas";
                cboxMunicipios.Visibility = Visibility.Hidden;
                cboxNotario.Visibility = Visibility.Hidden;
                cboxFirmas.Visibility = Visibility.Visible;
                gboxOpciones.Visibility = Visibility.Hidden;
                chk6Meses.Visibility = Visibility.Hidden;
                cmdRechazar.Visibility = Visibility.Hidden;
                cboxFirmas.SelectedIndex = 0;
                Cargar_Grid("0");
            }
            else if (TipoEnvio == "SELLO Y FIRMA")
            {
                lblNotario.Content = "Notario:";
                cargarNotario();
                cboxFirmas.Visibility = Visibility.Hidden;

                cboxMunicipios.Visibility = Visibility.Hidden;
                cboxNotario.Visibility = Visibility.Visible;
                gboxOpciones.Visibility = Visibility.Hidden;
                Cargar_Grid("0");
                label10.Content = "Envios a Sello y Firma";
                chk6Meses.Visibility = Visibility.Hidden;
                cmdRechazar.Visibility = Visibility.Hidden;
            }
            else if (TipoEnvio == "REGISTRO PUBLICO")
            {
                lblNotario.Content = "Municipio:";
                cboxFirmas.Visibility = Visibility.Hidden;
                cboxNotario.Visibility = Visibility.Hidden;
                cboxMunicipios.Visibility = Visibility.Visible;
                Cargar_Grid("0");
                gboxOpciones.Visibility = Visibility.Hidden;
                label10.Content = "Envios a Registro Publico";
                chk6Meses.Visibility = Visibility.Hidden;
                cmdRechazar.Visibility = Visibility.Hidden;

            }
            else if (TipoEnvio == "DELEGACION")
            {
                lblNotario.Content = "Envio a:";
                cargarDelegacion();


                cboxFirmas.Visibility = Visibility.Hidden;
                cboxMunicipios.Visibility = Visibility.Hidden;
                cboxNotario.Visibility = Visibility.Visible;
                gboxOpciones.Visibility = Visibility.Visible;
                Cargar_Grid("0");
                gboxOpciones.Visibility = Visibility.Hidden;
                label10.Content = "Envios a Delegacion";
                chk6Meses.Visibility = Visibility.Visible;
                cmdRechazar.Visibility = Visibility.Hidden;
                chkResguradoInterno.Visibility = Visibility.Visible;
            }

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
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wEnvios','Varias','','Accesó a la ventana de envio a " + TipoEnvio + "', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }


        public void cargarDelegacion()
        {
            //string str;
            //SqlConnection con = new SqlConnection();
            //SqlCommand cmd = new SqlCommand();

            //con.ConnectionString = cadenaConexion;
            //cmd.Connection = con;
            //str = "SP_AllDelegacionesResguardo";
            //SqlDataAdapter ad = new SqlDataAdapter();
            //cmd.CommandText = str;
            //cmd.CommandType = CommandType.StoredProcedure;

            //ad.SelectCommand = cmd;
            //cmd.CommandTimeout = 0;
            //con.Open();
            //cmd.Connection = con;
            //DataSet ds = new DataSet();
            //ad.Fill(ds);
            //dgNombres.ItemsSource = ds.Tables[0].DefaultView;


            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadenaConexion);

            SqlCommand cmd = new SqlCommand("SP_AllDelegacionesResguardo", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            cmd.CommandTimeout = 0;
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);

            cboxNotario.DataContext = ds.Tables[0].DefaultView;
            cboxNotario.DisplayMemberPath = "Delegacion";
            cboxNotario.SelectedValuePath = "IdDelegacion";


        }
        // cboxNotario.SelectedIndex = 0;

        public void cargarNotario()
        {
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadenaConexion);
            SqlCommand cmd = new SqlCommand("select RTRIM(lTRIM(Nombre))+' N°'+Convert(varchar,NumNotaria) as Nombre, idNotario from CatNotarios where Estatus=1 order by IdNotario", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            cmd.CommandTimeout = 0;
            sqlDa.Fill(ds);
            cboxNotario.DataContext = ds.Tables[0].DefaultView;
            cboxNotario.DisplayMemberPath = "Nombre";
            cboxNotario.SelectedValuePath = "idNotario";
            // cboxNotario.SelectedIndex = 0;
        }
        public void Cargar_Grid(string elegido)
        {

       
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;
            str = "SELECT      " + elegido + " as elegido, MovEscrituras.NumEscritura, DELEGACIONES.Delegacion,Municipios.Municipio, CatColonia.NOMBRE_OFICIAL as Colonia, REPLACE(Lotes.manzana,'@','''') AS Manzana, Lotes.Lote, ISNULL(solicitantes.Nombre,'') ";
            str = str + " + ' ' + ISNULL(solicitantes.Paterno,'') + ' ' + isnull(solicitantes.Materno,'') AS Persona, ISNULL(Lotes.seccion,'0')as seccion,ISNULL( Lotes.Fila,'0') as Fila , Municipios.Municipio  ";
            str = str + " , Contratos.NumContrato,CatColonia.Colonia, CatColonia.NOMBRE_OFICIAL,";
            str = str + "(select convert(varchar,Max(seguimiento.FechaOperacion),103) from Seguimiento where seguimiento.IdAccion = 70 and seguimiento.idelemento=MovEscrituras.NumEscritura) as FechaRegEscritura";
            str = str + " FROM SOLICITUDES INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion ";
            str = str + " AND solicitudes.IdPrograma = contratos.IdPrograma    AND solicitudes.Folio = contratos.Folio  ";
            str = str + " INNER JOIN   solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante";
            str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion";
            str = str + " AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion        INNER JOIN   Lotes ON  contratos.IdLote = Lotes.idLote ";
            str = str + " AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS INNER JOIN ";
            str = str + " MovEscrituras ON Lotes.idLote = MovEscrituras.idlote and Lotes.NumEscritura=MovEscrituras.NumEscritura  and contratos.idlote=MovEscrituras.idlote   ";
            str = str + " INNER JOIN  CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia";
            // str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio AND contratos.IdColoniaL = CatColonia.IdColonia ";
            str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio ";


            if (TipoEnvio == "CERTIFICACION")
            {
                str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and (MovEscrituras.escimp=1)";
                str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                str = str + " and (MovEscrituras.CerNot=0 or MovEscrituras.CerNot is null)";
                str = str + " and (MovEscrituras.FirmasInt=0 or MovEscrituras.FirmasInt is null) AND (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null) AND (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null) ";
            }
            else if (TipoEnvio == "FIRMAS INTERNAS" || TipoEnvio == "FIRMAS DIRECTOR JURIDICO" || TipoEnvio == "FIRMAS DIRECTOR GENERAL")
            {

                str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and (MovEscrituras.escimp=1)";
                str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                str = str + " and MovEscrituras.CerNot=1";
                if (cboxFirmas.SelectedIndex == 0)
                {

                    str = str + " and (MovEscrituras.FirmasInt=0 or MovEscrituras.FirmasInt is null) AND (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null) AND (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                    str = str + " and (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null) ";
                }
                else if (cboxFirmas.SelectedIndex == 1)
                {


                    str = str + " and (MovEscrituras.FirmasInt=1) AND (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null) AND (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                    str = str + " and (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null)";
                }
                else if (cboxFirmas.SelectedIndex == 2)
                {

                    str = str + "and (MovEscrituras.FirmasInt=1)  and (MovEscrituras.FirmasDirJur=1) and (ISNULL(MovEscrituras.FirmasDirGral,0)=0) and  (ISNULL(MovEscrituras.SelloNot,0)=0) and (ISNULL(MovEscrituras.IRPP,0)=0)";
                    str = str + "and  (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null)  ";
                }
            }
            else if (TipoEnvio == "SELLO Y FIRMA")
            {
                str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and (MovEscrituras.escimp=1)";
                str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                str = str + " and (MovEscrituras.CerNot=1) and (MovEscrituras.FirmasInt=1) and (MovEscrituras.FirmasDirGral=1) and (ISNULL(MovEscrituras.SelloNot,0)=0) and (ISNULL(MovEscrituras.IRPP,0)=0)";
                str = str + " and (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null)";
            }
            else if (TipoEnvio == "REGISTRO PUBLICO")
            {
                str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and (MovEscrituras.escimp=1)";
                str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                str = str + " and (MovEscrituras.CerNot=1) and (MovEscrituras.FirmasInt=1) and (MovEscrituras.FirmasDirGral=1) AND  (MovEscrituras.FirmasDirJur=1) and (MovEscrituras.SelloNot=1) and (ISNULL(MovEscrituras.IRPP,0)=0)";
                str = str + " and (MovEscrituras.paqenv=0 or MovEscrituras.paqenv is null) ";
            }
            else if (TipoEnvio == "RESGUARDO")
            {
                if (chkResguradoInterno.IsChecked == true)
                {
                    str = str + " INNER JOIN seguimiento on MovEscrituras.numescritura = seguimiento.idelemento ";
                    str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0";
                    str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                    str = str + " and MovEscrituras.IRPP = 1  and  (MovEscrituras.escimp=1) and MovEscrituras.EnResguardoInt = 1";
                    str = str + "   and Seguimiento.IdAccion in(64) and Seguimiento.Estatus='A' and seguimiento.Observaciones='ENVIADO A: JURIDICO INTERNO; '";
                      str = str + " AND seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion IN( 64) and seguimiento.idelemento=MovEscrituras.NumEscritura)";
                      if (cboxNotario.SelectedIndex > -1)
                      {
                          if (Convert.ToInt16(cboxNotario.SelectedValue.ToString()) > 0 && Convert.ToInt16(cboxNotario.SelectedValue.ToString()) != 100)
                          {
                              str = str + " and contratos.IdDelegacion=" + cboxNotario.SelectedValue.ToString();
                          }
                      }
                
                }
            }

            else if (TipoEnvio == "DELEGACION" || TipoEnvio == "")
            {



                if (chkResguradoInterno.IsChecked == true)
                {
                    str = str + " INNER JOIN seguimiento on MovEscrituras.numescritura = seguimiento.idelemento ";
                    str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0";
                    str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                    str = str + " and MovEscrituras.IRPP = 1  and  (MovEscrituras.escimp=1) and MovEscrituras.EnResguardoInt = 1";
                    str = str + "   and Seguimiento.IdAccion in(64) and Seguimiento.Estatus='A' and seguimiento.Observaciones='ENVIADO A: JURIDICO INTERNO; '";
                    str = str + " AND seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion IN( 64) and seguimiento.idelemento=MovEscrituras.NumEscritura)";
                    if (cboxNotario.SelectedIndex > -1)
                    {
                        if (Convert.ToInt16(cboxNotario.SelectedValue.ToString()) > 0 && Convert.ToInt16(cboxNotario.SelectedValue.ToString()) != 100)
                        {
                            str = str + " and contratos.IdDelegacion=" + cboxNotario.SelectedValue.ToString();
                        }
                    }

                }
                else{

                    str = str + " INNER JOIN seguimiento on MovEscrituras.numescritura = seguimiento.idelemento ";
                    str = str + " WHERE  MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0";
                    str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
                    str = str + " and MovEscrituras.IRPP = 1  and  (MovEscrituras.escimp=1) and (MovEscrituras.EscEnt=0 or MovEscrituras.EscEnt is null) and  (MovEscrituras.paqEnv=0 or  MovEscrituras.paqEnv is null)";


                    str = str + "   and ((Seguimiento.IdAccion in(92,70) and Seguimiento.Estatus='A' and ";
                    if (chk6Meses.IsChecked == true)
                    { str = str + " DATEDIFF(MONTH, MovEscrituras.FechaImpresion, GETDATE() )>=6)	) "; }
                    else { str = str + "  DATEDIFF(MONTH, MovEscrituras.FechaImpresion, GETDATE() )>=0)	)"; }

                    str = str + " AND seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion IN( 92,70) and seguimiento.idelemento=MovEscrituras.NumEscritura)";
                    if (cboxNotario.SelectedIndex > -1)
                    {
                        if (Convert.ToInt16(cboxNotario.SelectedValue.ToString()) > 0 && Convert.ToInt16(cboxNotario.SelectedValue.ToString()) != 100)
                        {
                            str = str + " and contratos.IdDelegacion=" + cboxNotario.SelectedValue.ToString();
                        }
                    }
                }
                    //str = str + " order by DELEGACIONES.Delegacion, Municipios.Municipio , CatColonia.NOMBRE_OFICIAL, Lotes.Manzana, Lotes.Lote"; ;

            }
           
            
             str = str + "    ORDER BY DELEGACIONES.Delegacion, Municipios.Municipio, CatColonia.NOMBRE_OFICIAL, ";
             str = str + " cASE WHEN IsNumeric(Lotes.Manzana) = 1 THEN RIGHT(Replicate('0', 21) + Lotes.Manzana, 20) WHEN IsNumeric(Lotes.Manzana) = 0 THEN LEFT(Lotes.Manzana + Replicate('', 21), 20) ELSE Lotes.Manzana end asc";
             str = str + " ,CASE WHEN IsNumeric(lotes.lote) = 1 THEN RIGHT(Replicate('0', 21) + lotes.lote, 20) WHEN IsNumeric(lotes.lote) = 0 THEN LEFT(lotes.lote + Replicate('', 21), 20) ELSE lotes.lote END asc ";
             strResguardo = str;
            


            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.CommandTimeout = 0;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            DataSet ds = new DataSet();

            ad.Fill(ds);
            dgEnvios.DataContext = ds.Tables[0].DefaultView;
            // ListViewEscrituras.DataContext = ds.Tables[0].DefaultView;
            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
            con.Close();


        }
        private void dgEnvios_LoadingRow(object sender, Microsoft.Windows.Controls.DataGridRowEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();

        }

        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {

            Window2 window2 = new Window2();
            string str;
            WindowsFormsHost host = new WindowsFormsHost();
            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
            if (TipoEnvio == "DELEGACION")
            {
                // TipoEnvio = "RESGUARDO";

                cmd.CommandText = strResguardo;
                //  cmd.CommandType = CommandType.StoredProcedure;
            }
            else
            {
                str = "SP_ReporteEscriturasParaEnviar";
                cmd.Parameters.Add("@ENVIO", SqlDbType.VarChar).Value = TipoEnvio;
                cmd.Parameters.Add("@MUNICIPIO", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@IDCOLONIA", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@OPERACION", SqlDbType.Int).Value = 0;
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
            }

            ReporteSolicitudesPorEnviar objRpt = new ReporteSolicitudesPorEnviar();
            ad.SelectCommand = cmd;
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);

            objRpt.SetDataSource(ds.Tables[0]);
            ReportObject rptObject = objRpt.Section1.ReportObjects["txtEnvio"];
            TextObject op = (TextObject)rptObject;
            op.Text = "LISTADO DE ESCRITURAS  PARA ENVIAR A  " + TipoEnvio;

            crystalReportViewer2.ReportSource = objRpt;
            ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
            TextObject Total = (TextObject)rptTotal;
            Total.Text = ds.Tables[0].Rows.Count.ToString();




            ReportObject rptDeEtiqueta = objRpt.Section1.ReportObjects["Text5"];
            TextObject DeEtiqueta = (TextObject)rptDeEtiqueta;
            DeEtiqueta.Text = "";

            ReportObject rptde = objRpt.Section1.ReportObjects["TxtFechaInicio"];
            TextObject de = (TextObject)rptde;
            de.Text = "";

            ReportObject rptHastaEtiqueta = objRpt.Section1.ReportObjects["Text10"];
            TextObject HastaEtiqueta = (TextObject)rptHastaEtiqueta;
            HastaEtiqueta.Text = "";

            ReportObject rptHasta = objRpt.Section1.ReportObjects["TxtFechaTermino"];
            TextObject Hasta = (TextObject)rptHasta;
            Hasta.Text = "";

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wEnvios','Varias','','Visualizó reporte de escrituras listas para enviar a " + TipoEnvio + "', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }



        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cmdGenerar_Click(object sender, RoutedEventArgs e)
        {
            if (cboxNotario.SelectedIndex == -1 && (TipoEnvio == "CERTIFICACION" || TipoEnvio == "SELLO Y FIRMA"))
            {
                MessageBox.Show("Por favor, Seleccione el Notario", "Atencion", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }
            else if (cboxNotario.SelectedIndex == -1 && (TipoEnvio == "DELEGACION"))
            {
                MessageBox.Show("Por favor, Seleccione la Delegacion", "Atencion", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

           
            if (txtOficio.Text == "")
            {
                MessageBox.Show("Por favor, Introduzca el Número de oficio", "Atencion", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            //recorrer todos los renglones verificar cuales estan seleccionados
            string numcontrato = "";
            for (int i = 0; i < dgEnvios.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar


                string estaseleccionado;
                System.Data.DataRowView renglon = (DataRowView)dgEnvios.Items[i];
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
                numcontrato = renglon.Row.ItemArray[11].ToString();
                if (estaseleccionado == "1")
                {

                    // Proceder a registrar como enviada la escritura

                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    String str;
                    con.ConnectionString = cadenaConexion;
                    cmd.Connection = con;
                    // Registrar las escrituras como empaquetada paqenv = 1
                     str = "SET DATEFORMAT dmy; update MovEscrituras  set FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', enviar=1,";
                     if (cboxNotario.Text=="JURIDICO INTERNO")
                     {
                         str = str + " EnResguardoInt = 1,";
                     }
                     
                     str = str + "paqenv = 1, IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   numescritura = '" + clave_escritura + "' ";
                    cmd.CommandText = str;
                    con.Open();
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            con.Close();


                            //registrar en seguimiento la operacion de empaque y envio de la escritura

                            ClsSeguimiento.idelemento = clave_escritura;
                            if (TipoEnvio == "CERTIFICACION")
                            {
                                ClsSeguimiento.idaccion = Tipo_Accion.Envio_Certificacion;
                                ClsSeguimiento.observaciones = "NOTARIO: " + cboxNotario.Text + "\n " + txtObservaciones.Text;
                            }
                            else if (TipoEnvio == "FIRMAS INTERNAS" || TipoEnvio == "FIRMAS DIRECTOR JURIDICO" || TipoEnvio == "FIRMAS DIRECTOR GENERAL")
                            {
                                switch (cboxFirmas.SelectedIndex)
                                {
                                    case 0:
                                        ClsSeguimiento.idaccion = Tipo_Accion.Envio_FirmasInternas;
                                        break;
                                    case 1:
                                        ClsSeguimiento.idaccion = Tipo_Accion.Envio_FirmasDirecrorJur;
                                        break;
                                    case 2:
                                        ClsSeguimiento.idaccion = Tipo_Accion.Envio_FirmasDirectorGral;
                                        break;
                                    default:
                                        MessageBox.Show("Seleccione el tipo de envio", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                                        return;

                                }
                                ClsSeguimiento.observaciones = txtObservaciones.Text;

                            }
                            else if (TipoEnvio == "SELLO Y FIRMA")
                            {
                                ClsSeguimiento.idaccion = Tipo_Accion.Envio_SelloFirma;
                                ClsSeguimiento.observaciones = "NOTARIO: " + cboxNotario.Text + "; " + txtObservaciones.Text;
                            }
                            else if (TipoEnvio == "REGISTRO PUBLICO" || TipoEnvio == "RPP")
                            {
                                ClsSeguimiento.idaccion = Tipo_Accion.Envio_RPP;
                                ClsSeguimiento.observaciones = "MUNICIPIO:" + (string)((ComboBoxItem)cboxMunicipios.SelectedValue).Content + "; " + txtObservaciones.Text;
                            }
                            else if (TipoEnvio == "DELEGACION" || TipoEnvio == "RESGUARDO")
                            {
                                TipoEnvio = "RESGUARDO";
                                ClsSeguimiento.idaccion = Tipo_Accion.Envio_ResguardoDelegacion;
                                
                                if (cboxNotario.Text != "COORDINACIÓN DE DELEGACIONES" && cboxNotario.Text != "JURIDICO INTERNO")
                                {
                                    ClsSeguimiento.idaccion = Tipo_Accion.Envio_Resguardo;
                                    ClsSeguimiento.observaciones = "DELEGACION: " + cboxNotario.Text + "; " + txtObservaciones.Text;
                                }
                                else if (cboxNotario.Text == "JURIDICO INTERNO")
                                {
                                    ClsSeguimiento.idaccion = Tipo_Accion.Envio_Resguardo;
                                    TipoEnvio = "RESGUARDO";
                                    ClsSeguimiento.observaciones = "ENVIADO A: " + cboxNotario.Text + "; " + txtObservaciones.Text;
                                    //ClsSeguimiento.observaciones = "" + cboxNotario.Text + "; " + txtObservaciones.Text;
                                }
                                else
                                {
                                    TipoEnvio = "RESGUARDO";
                                    ClsSeguimiento.observaciones = "ENVIADO A: " + cboxNotario.Text + "; " + txtObservaciones.Text;
                                }
                                titulo2 = ClsSeguimiento.observaciones;
                            }

                            strEnvio = TipoEnvio;
                            ClsSeguimiento.idoperador = claveUsuario;
                            ClsSeguimiento.fechaoperacion = DateTime.Now; // envio
                            ClsSeguimiento.fecharegistro = DateTime.Now;//retorno
                            ClsSeguimiento.cantidadoperacion = 0;
                            ClsSeguimiento.soporte_sustento = txtOficio.Text;
                            ClsSeguimiento.estatus = "A";

                            if (ClsSeguimiento.Guarda_Seguimiento() == true)
                            {
                                ClsSeguimiento.InsertarRegistro(clave_escritura);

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
                                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wEnvios','Varias','" + numcontrato + "','Generó paquete para enviar a " + TipoEnvio + "', 'Oficio: " + txtOficio.Text + "," + cboxNotario.Text + ",NumEscritura:" + clave_escritura + "')";
                                    cmd.CommandText = str;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                                catch { }
                            }
                        }
                        else
                        {
                            MessageBox.Show("No se pudo registrar el envio de la solicitud: " + numcontrato, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }
                    catch { MessageBox.Show("No se pudo registrar el envio de la solicitud: " + numcontrato, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error); }

                }
            }
            MessageBox.Show("Se registro el paquete de documentos a enviar", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
            if (label10.Content as string == "Envios a Delegacion")
            {
                TipoEnvio = "DELEGACION";
            }
            txtObservaciones.Text = "";
            txtOficio.Text = "";
            cboxNotario.SelectedIndex = -1;
            chkResguradoInterno.IsChecked = false;
            chk6Meses.IsChecked = false;
            chk_todos.IsChecked = false;
            Cargar_Grid("0");

        }





        private void cmdReimpresion_Click(object sender, RoutedEventArgs e)
        {
            //actualizar valor de escimp
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;


            int i;
            System.Data.DataRowView renglon;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEnvios.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar

                renglon = (System.Data.DataRowView)dgEnvios.Items[i];
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();

                if (estaseleccionado == "1")
                {


                    con.ConnectionString = cadenaConexion;

                    cmd.Connection = con;

                    // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???
                    str = " SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', enviar=1, escimp = 0 , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                    cmd.CommandText = str;
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();


                    //registrar en seguimiento la operacion de impresion de la escritura

                    ClsSeguimiento.idelemento = clave_escritura;
                    ClsSeguimiento.idaccion = Tipo_Accion.Reimpresion_Escritura;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "";
                    ClsSeguimiento.estatus = "A";
                    ClsSeguimiento.observaciones = "SE REACTIVÓ PARA REIMPRESION";
                    ClsSeguimiento.Guarda_Seguimiento();
                    ClsSeguimiento.InsertarRegistro(clave_escritura);

                }


            }
            Cargar_Grid("0");

        }

        private void cmdNotario_Click(object sender, RoutedEventArgs e)
        {
            gboxNotario.Visibility = Visibility.Visible;
            gboxEnvio.Visibility = Visibility.Hidden;



        }

        private void cboxFirmas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboxFirmas.SelectedIndex >= 0)
            {
                //    string cmbvalue="";

                System.Windows.Controls.ComboBoxItem curItem = ((System.Windows.Controls.ComboBoxItem)cboxFirmas.SelectedItem);

                TipoEnvio = curItem.Content.ToString();


                // TipoEnvio = cboxFirmas.Text ;




                Cargar_Grid("0");
            }
        }

        private void cmdAgregarNotario_Click(object sender, RoutedEventArgs e)
        {

            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;
            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???
            str = "Insert into CatNotarios (Nombre,NumNotaria,Estatus) values( '" + txtNomNotario.Text + "'," + txtNumNotaria.Text + "," + 1 + ")";
            cmd.CommandText = str;
            con.Open();
            try
            {
                if (cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Notario Agregado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                    txtNomNotario.Text = "";
                    txtNumNotaria.Text = "";
                    gboxNotario.Visibility = Visibility.Hidden;
                    gboxEnvio.Visibility = Visibility.Visible;
                    cargarNotario();
                }
                else { MessageBox.Show("No se puedo agregar el Notario", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
            catch { MessageBox.Show("No se puedo agregar el Notario", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            con.Close();
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            gboxEnvio.Visibility = Visibility.Visible;
            gboxNotario.Visibility = Visibility.Hidden;
        }

        private void chk_todos_Checked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("1");
        }

        private void chk_todos_Unchecked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("0");
        }


        public void cargarPermiso()
        {
            int clave_permiso;

            //para determinar el grupo de privilegios que tiene el usuario

            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            SqlDataReader lectura;

            String str;
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + " and IdEstatus=0";

            cmd.CommandText = str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            con.Open();

            lectura = cmd.ExecuteReader();


            cmdReimpresion.IsEnabled = false;



            bool continuar;


            continuar = lectura.HasRows;

            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);




                    switch (clave_permiso)
                    {
                        case 73:
                            cmdRechazar.IsEnabled = true;
                            break;
                        case 78:
                            cmdReimpresion.IsEnabled = true;
                            break;

                        default:
                            //  cmdReimpresion.IsEnabled = false;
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


        private void cmdDeshacer_Click(object sender, RoutedEventArgs e)
        {
            int resul = 0;
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();
            String str;
            con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            SqlDataAdapter ad = new SqlDataAdapter();
            str = "SP_DeshacerEnvio";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@oficio", txtOficioDeshacer.Text));
            cmd.Parameters.Add(new SqlParameter("@ENVIO", TipoEnvio));
            cmd.Parameters.Add(new SqlParameter("@IdEmpMod", claveUsuario));
            cmd.Parameters.Add("@RESUL", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.Open();
            cmd.CommandTimeout = 0;

            cmd.ExecuteNonQuery();
            resul = (int)cmd.Parameters["@RESUL"].Value;
            if (resul == 3)
            {
                MessageBox.Show("Operacion Exitosa", "Deshacer envio", MessageBoxButton.OK, MessageBoxImage.Information);
                Cargar_Grid("0");
                expDeshacer.IsExpanded = false;

            }
            else if (resul == 0)
            {
                MessageBox.Show("Favor de verificar los datos, No se obtuvo ningun resultado", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                Cargar_Grid("0");


            }
            else if (resul == 1)
            {
                MessageBox.Show("No se puede deshacer el envio,algunos tramites presentan acciones posteriores al envio. Realice la cancelacion individualmente", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Ocurrio un error no se puedo deshacer el envio", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cboxNotario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboxNotario.SelectedIndex >= 0 && label10.Content.ToString() == "Envios a Delegacion")
            {
                //TipoEnvio=cboxNotario.Text;
                Cargar_Grid("0");
            }
        }

        private void chk6Meses_Checked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("0");
        }

        private void chk6Meses_Unchecked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("0");
        }

        public int contarSeleccionados()
        {
            int i;
            System.Data.DataRowView renglon = null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEnvios.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEnvios.Items[i];
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();



                if (estaseleccionado == "1")
                {

                    contador++;
                }
            }
            return contador;

        }

        private void cmdRechazar_Click(object sender, RoutedEventArgs e)
        {
            Boolean entro = false;
            contarSeleccionados();
            if (contador > 1)
            {
                MessageBox.Show("Por favor seleccione solo un registro. La Detencion de un trámite es individual.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                contador = 0;
                return;
            }

            int i;
            System.Data.DataRowView renglon = null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEnvios.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEnvios.Items[i];
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();



                if (estaseleccionado == "1")
                {

                    entro = true;





                    if (MessageBox.Show("¿Esta seguro de detener la Escritura?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {

                        CapturaDato ventanaauxiliar;
                        ventanaauxiliar = new CapturaDato();
                        ventanaauxiliar.Owner = this;
                        ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.letrero = "Observaciones:";
                        ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
                        ventanaauxiliar.operacion = "rechazo_certificacion";
                        this.IsEnabled = false;
                        ventanaauxiliar.tipo_usuario = tipoUsuario;
                        ventanaauxiliar.Show();




                    }


                    i = dgEnvios.Items.Count + 2;

                }

            }
            if (entro == false)
            {
                MessageBox.Show("No se ha seleccionado ningun registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }





        }

        string ModificacionFecha()
        {
            string fecha = DateTime.Today.Year.ToString();
            if (DateTime.Today.Month < 10)
            {
                fecha = fecha + "0" + DateTime.Today.Month.ToString();
            }
            else
            {
                fecha = fecha + DateTime.Today.Month.ToString();
            }

            if (DateTime.Today.Day < 10)
            {
                fecha = fecha + "0" + DateTime.Today.Day.ToString();
            }
            else
            {
                fecha = fecha + DateTime.Today.Day.ToString();
            }
            return fecha;

        }
        public void Registrar_Rechazo()
        {
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            fechamodificacion = ModificacionFecha();

            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str = "";


            if (notificacion == "DELEGACION")
            { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; }
            else if (notificacion == "TECNICA")
            { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; }
            else if (notificacion == "FINANZAS")
            { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; }
            else if (notificacion == "JURIDICO")
            { str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; }





            cmd.CommandText = str;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            ClsSeguimiento.idelemento = clave_escritura;
            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;
            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
            ClsSeguimiento.observaciones = dato_capturado;
            ClsSeguimiento.Guarda_Seguimiento();
            ClsSeguimiento.InsertarRegistro(clave_escritura);
            System.Windows.RoutedEventArgs argumento;
            object vacio = null;
            argumento = (System.Windows.RoutedEventArgs)vacio;

            MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            Cargar_Grid("0");


        }
        void EscriturasEnvidas()
        {
            try
            {
            //this.Dispatcher.Invoke((ThreadStart)delegate
            //{
               //string strNotario = "";
               // if (cboxNotario.SelectedIndex >= 0)
               // {
               //     strNotario = cboxNotario.Text;
               // }
                int  intTipoReporte = 5;
                string titulo = "";
                if (intTipoReporte == 5)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A " + strEnvio;

                }
                //else
                //{
                //    titulo = "LISTADO DE ESCRITURAS RECIBIDAS DE " + strEnvio;

                //}
                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();
                DataSet dsEscriturasEN = new DataSet();
                SqlDataAdapter ad = new SqlDataAdapter();
                dsEscriturasEN.Clear();
                //if (chktodoslosenvios.IsChecked == true)
                //{
                //    str = "SP_ReporteEscriturasEnviadasRecibidas2";
                //}
                //else
                //{
                    str = "SP_ReporteEscriturasEnviadasRecibidaUltimoEnvio";
                //}
                
                 DateTime thisDay = DateTime.Today;
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@ENVIO", strEnvio));
                cmd.Parameters.Add(new SqlParameter("@TIPOREPORTE", intTipoReporte));
                cmd.Parameters.Add(new SqlParameter("@MUNICIPIO", "0"));
                cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", "0"));
                cmd.Parameters.Add(new SqlParameter("@NOTARIO", ""));
                cmd.Parameters.Add(new SqlParameter("@OFICIO", txtOficio.Text));
                cmd.Parameters.Add(new SqlParameter("@OPERACION", "0"));
                cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(thisDay)));
                cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(thisDay)));
                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = cadenaConexion;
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
                      if (cboxNotario.Text == "JURIDICO INTERNO")
                                {
                                    op.Text = titulo +"  -  JURIDICO INTERNO";
                                    //ClsSeguimiento.observaciones = "" + cboxNotario.Text + "; " + txtObservaciones.Text;
                                }

                    if (strEnvio == "SELLO Y FIRMA" && intTipoReporte == 6)
                    {
                        rptObject = RSolicitudesEn.Section1.ReportObjects["txtEnvio"];
                        TextObject op1 = (TextObject)rptObject;
                        op1.Text = titulo + " Y REEMITIDAS AL DEPTO. DE  VINCULACÒN";
                    }

                    //if (chkNotario.IsChecked == true)
                    //{
                    ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                    TextObject Filtro = (TextObject)rptFiltro;
                    //   Filtro.Text = "NOTARIO: " + "";
                    Filtro.Text = titulo2;
                    //}
                   
                   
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
                    opTxtFechaTermino.Text = Convert.ToDateTime(thisDay).ToString();

                    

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

                    //if (chkNotario.IsChecked == true)
                    //{
                    //    ReportObject rptFiltro = RSolicitudesEn.Section1.ReportObjects["txtFiltro"];
                    //    TextObject Filtro = (TextObject)rptFiltro;
                    //    //   Filtro.Text = "NOTARIO: " + "";
                    //    Filtro.Text = "";
                    //}
                    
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
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsistenteReportes','Varias','','Visualizó reporte de escrituras enviadas a " + strEnvio  + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();
             //   stpMensaje.Children.Remove(uc_image);
           // });
             }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error, Ocurrio un error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

       

        private void chkResguradoInterno_Checked(object sender, RoutedEventArgs e)
        {
           // TipoEnvio = "RESGUARDO";
            Cargar_Grid("0");
        }

        private void chkResguradoInterno_Unchecked(object sender, RoutedEventArgs e)
        {
         
            Cargar_Grid("0");
        }

    }
}


 