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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
using System.Data.SqlClient;

namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for wDetalles_Solicitud.xaml
    /// </summary>
    public partial class wDetalles_Solicitud : Window
    {
        ClassConfiguracion ClsConfiguracion;
        public string num_contrato = "";
        public int claveUsuario = 0;
        public wDetalles_Solicitud()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            string str;
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SELECT     MovEscrituras.numescritura,contratos.NumContrato as NumContrato,SOLICITANTES.Nombre+' '+ solicitantes.Paterno+' '+solicitantes.Materno,datosdomicilio.Telefono, contratos.MontoCredito,  contratos.MontoPagoInicial, ";
            str = str + " Municipios.Municipio,	CatColonia.Colonia, REPLACE(Lotes.manzana,'@','''') AS manzana, Lotes.Lote,";


            str = str + "CASE WHEN (LEN(SUBSTRING(CONVERT(VARCHAR,Lotes.superficie,128),(CASE WHEN (CHARINDEX('.', Lotes.superficie)>0)THEN CHARINDEX('.', Lotes.superficie)+1 END ),LEN(Lotes.superficie)))=3) ";
            str = str + " THEN convert(varchar,convert(decimal(10,3),Lotes.superficie))ELSE convert(varchar,convert(decimal(10,2),Lotes.superficie))END AS superficie,";
            //  str = str + "  case when (Lotes.superfici2=0  OR ISNULL(lotes.superfici2,'')='' ) THEN convert(varchar,Lotes.superficie)ELSE convert(varchar,Lotes.superfici2)	END AS superficie,";


            //str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,''))))='') or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros1)) + ' MTS.' end) + ' ' +  ISNULL(Lotes.con_quien1,'') as col1,";
            //str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,'')))) = '0')  then '' else convert(varchar,convert(decimal(10,2),Lotes.metros2))+ ' MTS.' end) + ' ' +  ISNULL(Lotes.con_quien2,'') as col2,";
            //str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros3)) + ' MTS.' end) + ' ' +  ISNULL(Lotes.con_quien3,'') as col3, ";
            //str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros4)) + ' MTS.' end) + ' ' +  ISNULL(Lotes.con_quien4,'') as col4, ";
            str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,''))))='') or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,'')))) = '0') then '' else ''  end) + ' ' +  ISNULL(Lotes.con_quien1,'') as col1,";
            str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,'')))) = '0')  then '' else '' end) + ' ' +  ISNULL(Lotes.con_quien2,'') as col2,";
            str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,'')))) = '0') then '' else '' end) + ' ' +  ISNULL(Lotes.con_quien3,'') as col3, ";
            str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,'')))) = '0') then '' else '' end) + ' ' +  ISNULL(Lotes.con_quien4,'') as col4, ";
            str = str + " CatColonia.Nombre_Oficial, Lotes.seccion, Lotes.fila, Lotes.colin1,Lotes.colin2,lotes.colin3,Lotes.colin4, Lotes.ManifiestoProp, ";
            str = str + " CatalogoDeMandantes.Mandante,CatalogoDeMandantes.ReresentanteLegal,CatalogoDeMandantes.Propietarios,CONVERT(varchar,CatalogoDeMandantes.FechaMandato,103) as FechaMandato,";
            str = str + " CatalogoDeMandantes.Seccion,CatalogoDeMandantes.Numero,CatalogoDeMandantes.Legajo,CatalogoDeMandantes.Finca ";
            
            str = str + " FROM  PROGRAMA INNER JOIN  contratos ";
            str = str + " INNER JOIN  Lotes ON contratos.IdLote = Lotes.idLote ";
            str = str + " INNER JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote";
            str = str + " INNER JOIN solicitudes ON  contratos.IdDelegacion = solicitudes.IdDelegacion ";
            str = str + " AND contratos.IdPrograma = solicitudes.IdPrograma ";
            str = str + " AND contratos.Folio = solicitudes.Folio ON  PROGRAMA.IdPrograma = solicitudes.IdPrograma";
            str = str + " INNER JOIN datosdomicilio ON ";
            str = str + " solicitudes.IdDelegacion = datosdomicilio.IdDelegacion AND solicitudes.IdPrograma = datosdomicilio.IdPrograma ";
            str = str + " AND solicitudes.Folio = datosdomicilio.Folio ";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante= solicitantes.IdSolicitante ";
            str = str + " INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
            str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            //  str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio ";
            //str = str + " AND contratos.IdColoniaL = CatColonia.IdColonia";
            str = str + "  LEFT JOIN CatalogoDeMandantes ON LOTES.IdMandante=CatalogoDeMandantes.IdMandante";
            str = str + " where contratos.cancelado=0 and contratos.numcontrato='" + num_contrato + "'";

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
                txtNUmEscritura.Text = renglon.Row.ItemArray[0].ToString();
                txtcontrato.Text = renglon.Row.ItemArray[1].ToString();
                txtSolicitante.Text = renglon.Row.ItemArray[2].ToString();
                txtTelefono.Text = renglon.Row.ItemArray[3].ToString();
                txtmonto.Text = renglon.Row.ItemArray[4].ToString();
                txtenganche.Text = renglon.Row.ItemArray[5].ToString();
                txtMunicipio.Text = renglon.Row.ItemArray[6].ToString();
                txtColonia.Text = renglon.Row.ItemArray[7].ToString();
                txtManzana.Text = renglon.Row.ItemArray[8].ToString();
                txtLote.Text = renglon.Row.ItemArray[9].ToString();
                txtSuperficie.Text = renglon.Row.ItemArray[10].ToString();
                txtColindancia1.Text = renglon.Row.ItemArray[11].ToString();
                txtColindancia2.Text = renglon.Row.ItemArray[12].ToString();
                txtColindancia3.Text = renglon.Row.ItemArray[13].ToString();
                txtColindancia4.Text = renglon.Row.ItemArray[14].ToString();
                txtNombreOficial.Text = renglon.Row.ItemArray[15].ToString();
                txtSeccion.Text = renglon.Row.ItemArray[16].ToString();
                txtfila.Text = renglon.Row.ItemArray[17].ToString();
                lblColindancia1.Content = renglon.Row.ItemArray[18].ToString();
                lblColindancia2.Content = renglon.Row.ItemArray[19].ToString();
                lblColindancia3.Content = renglon.Row.ItemArray[20].ToString();
                lblColindancia4.Content = renglon.Row.ItemArray[21].ToString();
                //txtManifiesto.Text = renglon.Row.ItemArray[22].ToString();
                txtMandante.Text=renglon.Row.ItemArray[23].ToString();
                txtRepresentanteMand.Text=renglon.Row.ItemArray[24].ToString();
                txtPropietarioMand.Text = renglon.Row.ItemArray[25].ToString();
                txtFechaMand.Text = renglon.Row.ItemArray[26].ToString();
                txtSeccionMand.Text = renglon.Row.ItemArray[27].ToString();
                txtNumeroMand.Text = renglon.Row.ItemArray[28].ToString();
                txtLegajoMand.Text = renglon.Row.ItemArray[29].ToString();
                txtFincaMand.Text = renglon.Row.ItemArray[30].ToString();
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'DetalleSolicitud','Varias','" + num_contrato + "','Consultó  el detalle de un tramite de escritura',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }


            }
            catch { }

        }

        private void Window_Closed(object sender, EventArgs e)
        {
        }

        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {
            string str = "";
            Window2 window2 = new Window2();
            WindowsFormsHost host = new WindowsFormsHost();
            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet dsCronologia = new DataSet();
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            dsCronologia.Clear();
            str = "SP_BuscaDatosTramite";
            cmd.CommandText = str;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", num_contrato));
            cmd.Parameters.Add(new SqlParameter("@NumeroTramite", ""));
            ad.SelectCommand = cmd;
            con.ConnectionString = (ClsConfiguracion.Cadena_conexion);
            cmd.Connection = con;
            con.Open();
            ad.Fill(dsCronologia);
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
            ReporteDetalles RCronologia = new ReporteDetalles();
            RCronologia.SetDataSource(dsCronologia.Tables[0]);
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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'DetalleSolicitud','Varias','','Visualizó el reporte de detalles de un trámite de escrituración.',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            window2.ShowDialog();
        }

        private void Imprimir_Click(object sender, RoutedEventArgs e)
        {
            string str = "";
            Window2 window2 = new Window2();
            WindowsFormsHost host = new WindowsFormsHost();
            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet dsCronologia = new DataSet();
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            dsCronologia.Clear();
            str = "SP_BuscaDatosTramite";
            cmd.CommandText = str;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", num_contrato));
            cmd.Parameters.Add(new SqlParameter("@NumeroTramite", ""));
            ad.SelectCommand = cmd;
            con.ConnectionString = (ClsConfiguracion.Cadena_conexion);
            cmd.Connection = con;
            con.Open();
            ad.Fill(dsCronologia);
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
            ReporteDetalles RCronologia = new ReporteDetalles();
            RCronologia.SetDataSource(dsCronologia.Tables[0]);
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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'DetalleSolicitud','Varias','','Visualizó el reporte de detalles de un trámite de escrituración.',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            window2.ShowDialog();
        }
    }
}
