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
    /// Interaction logic for wSolicitarCertificado.xaml
    /// </summary>
    public partial class wSolicitarCertificado : Window
    {
        public wSolicitarCertificado()
        {
            InitializeComponent();
        }
          
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public string oficioCertificado = "";
        public int idcoloniasol = 0;
         public int idmunicipiosol=0;
         public int clave_empleado;

        private void cmdGuardar_Click(object sender, RoutedEventArgs e)
         {
             if (txtOficioSol.Text.Trim() == "")
             {
                 MessageBox.Show("Faltan algunos datos favor de revisarlos antes de guardar");
                 return;
             }

               ((wRegistrarCer)this.Owner).OficioSol=txtOficioSol.Text;
               ((wRegistrarCer)this.Owner).FechaOficioSol=dtpFechaOficioSol.Text;
               ((wRegistrarCer)this.Owner).FincaAnt = txtFincaAnt.Text;
               ((wRegistrarCer)this.Owner).PlanoAnt = txtPlanoAnt.Text;
               ((wRegistrarCer)this.Owner).Decreto1Ant = txtDecreto1.Text;
               ((wRegistrarCer)this.Owner).OficioIRC = txtOficioIRC.Text;
               ((wRegistrarCer)this.Owner).FolioEntradaIRC = txtFolioEntradaIRC.Text;
               ((wRegistrarCer)this.Owner).FechaEntradaIRC = dtpFechaEntradaIRC.Text;
               ((wRegistrarCer)this.Owner).OficioEntrega = txtOficioEntrega.Text;
               ((wRegistrarCer)this.Owner).FechaEntrega = dtpFechaEntrega.Text;
               ((wRegistrarCer)this.Owner).GuardarInofrmacion();
               this.Close();
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {
            if (txtOficioSol.Text.Trim() == "" || txtOficioIRC.Text.Trim() == "")
            {
                MessageBox.Show("Faltan algunos datos favor de revisarlos antes de imprimir");
                return;
            }
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            OficioSolicitud objRpt = new OficioSolicitud();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_ImprimirOficioCertificado";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SolicitudDeCertificado", oficioCertificado));
         

            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            //ReportObject rpUsuario = objRpt.Section5.ReportObjects["TextUsuario"];
            //TextObject opUsuario = (TextObject)rpUsuario;
            //opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            window2.ShowDialog();
            con.Close();
            cmdImprimirLotes_Click(sender,e);
          
        }


        private void cmdImprimirLotes_Click(object sender, RoutedEventArgs e)
        {
            
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            ListadoLotes objRpt = new ListadoLotes();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window1 window1 = new Window1();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_ImprimirOficioCertificado";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@SolicitudDeCertificado", oficioCertificado));


            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            
            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window1.Master.Children.Add(host);
            window1.ShowDialog();
   
          

        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //dtpFechaEntradaIRC.Text = DateTime.Today.Date.ToString();
            //dtpFechaEntrega.Text = DateTime.Today.Date.ToString();
            //dtpFechaOficioSol.Text = DateTime.Today.Date.ToString();
            if (oficioCertificado != "")
            { cargarDatosCertificado(); }

            else
            {
                cargarDatoslote();
                
            }
        }

        public void cargarDatoslote()
        {
            string str;
            // txtNUmEscritura.Text = num_escritura;

            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SElect " ;
            str = str + "  SUBSTRING(Antecedentes.Decreto1,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto1)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto1)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Decreto1)+1),";
            str = str + "  SUBSTRING(Antecedentes.Decreto2,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto2)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto2)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Decreto2)+1),";
            str = str + " SUBSTRING(Antecedentes.Plano,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Plano)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Plano)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Plano)+1)";
            str = str + " FROM    Lotes INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
            str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            str = str + "INNER JOIN Antecedentes on Antecedentes.IdLote=Lotes.IdLote WHERE Lotes.IdColonia= " + idcoloniasol + " and Lotes.IdMunicipio= " + idmunicipiosol + " group by Lotes.IdColonia,Lotes.IdMunicipio,Antecedentes.Decreto1,Antecedentes.Decreto2,Antecedentes.Plano";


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
                txtDecreto1.Text = renglon.Row.ItemArray[0].ToString();
                txtFincaAnt.Text = renglon.Row.ItemArray[1].ToString();
                txtPlanoAnt.Text = renglon.Row.ItemArray[2].ToString();
            }
            catch { }
        }
        public void cargarDatosCertificado()
        {
            string str;
            // txtNUmEscritura.Text = num_escritura;
            
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SElect SolicitudDeCertificado,FechaSolicitud,OficioEnvioIRC,FolioEntradaIRC,FechaEntradaIRC,SolventacionOficio,SolventacionFecha,EstatusRegreso,";
            str = str + " Observaciones,Titular ,Finca,TipoEntrega,EntregaDocOficio ,EntregaDocFecha,IdEmpModifica,FechaUltimaMod,AntecedenteFinca,AntecedentePlano,AntecedenteDecreto1 ";
            str = str + " FROM   SeguimientoCertificados ";
            str = str + "WHERE SeguimientoCertificados.SolicitudDeCertificado= '" + oficioCertificado+"'";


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

                txtOficioSol.Text = renglon.Row.ItemArray[0].ToString();
                dtpFechaOficioSol.Text = renglon.Row.ItemArray[1].ToString();
                txtOficioIRC.Text = renglon.Row.ItemArray[2].ToString();
                txtFolioEntradaIRC.Text = renglon.Row.ItemArray[3].ToString();
                dtpFechaEntradaIRC.Text = renglon.Row.ItemArray[4].ToString();
                txtOficioEntrega.Text=renglon.Row.ItemArray[12].ToString();
                dtpFechaEntrega.Text = renglon.Row.ItemArray[13].ToString();
                txtFincaAnt.Text = renglon.Row.ItemArray[16].ToString();
                txtPlanoAnt.Text = renglon.Row.ItemArray[17].ToString();
                txtDecreto1.Text = renglon.Row.ItemArray[18].ToString();
            }
            catch { }
        }

        private void cmdCancelarEnvio_Click(object sender, RoutedEventArgs e)
        {

            if (txtOficioSol.Text.Trim() == "" || txtOficioIRC.Text.Trim() == "")
            {
                MessageBox.Show("Faltan algunos datos, es imposible cancelar los registros");
                return;
            }
            if (MessageBox.Show("¿Esta seguro de realizar cancelar el regisitro?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SqlConnection con = new SqlConnection();

                ((wRegistrarCer)this.Owner).OficioSol = txtOficioSol.Text;
                
                ((wRegistrarCer)this.Owner).cancelarRegistro();
                this.Close();
            }
        }

       
        

    }
}
