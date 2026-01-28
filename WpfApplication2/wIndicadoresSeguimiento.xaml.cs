using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using WpfApplication2.CLASES;
using System.Windows;
using System.Data;
using System.Windows.Forms.Integration;
using CrystalDecisions.CrystalReports.Engine;
using System.Threading;
namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wIndicadoresSeguimiento.xaml
    /// </summary>
    public partial class wIndicadoresSeguimiento : Window
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        public int clave_empleado;
        public int claveUsuario = 0;
        UMensaje uc_image = new UMensaje();
        int columnIndex = 0;
        int rowIndex = 0;

        string titulo = "";
        string municipio = "";
        DateTime FechaInicio;
        DateTime FechaTermino;
        public wIndicadoresSeguimiento()
        {
            InitializeComponent();
        }
        public void cargarDatos()
        {

            // Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            string str;

            cmd.Connection = con;

            ad.SelectCommand = cmd;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            //Identificamos ultima acción

            str = "select * from  SF_@SeguimientoXMunicipio(" + FechaInicio.ToString("yyyyMMdd") + "," + FechaTermino.ToString("yyyyMMdd") + ")";
            cmd.Connection = con;
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            con.Close();
            this.Dispatcher.Invoke((ThreadStart)delegate
                    {
                        stpMensaje.Children.Remove(uc_image);
                        dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                    });

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            dtpFechaInicio.Text = "01/01/2026";
            dtpFechaTermino.Text = DateTime.Today.ToString();
        }

        public void reporteDetallado()
        {

            this.Dispatcher.Invoke((ThreadStart)delegate
            {

                FechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
                FechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                String str;
                ReporteSolicitudesRecibidasExp objRpt = new ReporteSolicitudesRecibidasExp();
                CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer2 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();

                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                DataSet ds = new DataSet();

                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlDataAdapter ad = new SqlDataAdapter();
                str = "SP_ValoresDetalladoSeguimiento";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", FechaInicio.ToString("yyyyMMdd")));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", FechaTermino.ToString("yyyyMMdd")));
                cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO1", rowIndex + 1));
                cmd.Parameters.Add(new SqlParameter("columna", columnIndex));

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
                
                this.stpMensaje.Children.Remove(uc_image);
            });

        }


        private void dgSeguimiento_SelectedCellsChanged(object sender, Microsoft.Windows.Controls.SelectedCellsChangedEventArgs e)
        {


            if (dgSeguimiento.CurrentCell != null)
            {
                // 1. Obtener el índice de la Columna
                columnIndex = dgSeguimiento.CurrentCell.Column.DisplayIndex;

                // 2. Obtener el índice de la fila (Municipio)
                rowIndex = dgSeguimiento.Items.IndexOf(dgSeguimiento.CurrentItem);


                if (columnIndex == 0)
                {
                    MessageBox.Show("Por favor seleccione otra columna", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (rowIndex == 0)
                {
                    MessageBox.Show("Por favor seleccione otra fila", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                if (columnIndex == 1)
                {
                    titulo = "SOLICITUDES DE ESCRITURA CAPTURADAS";
                }
                else if (columnIndex == 2)
                {
                    titulo = "SOLICITUDES DE ESCRITURA RECIBIDAS POR LA DIRECCION JURIDICA";
                }
                else if (columnIndex == 3)
                {
                    titulo = "SOLICITUDES DE ESCRITURA APROBADAS POR LA DELEGACIÓN";
                }
                else if (columnIndex == 4)
                {
                    titulo = "SOLICITUDES DE ESCRITURA APROBADAS POR EL ÁREA TÉCNICA";
                }
                else if (columnIndex == 5)
                {
                    titulo = "SOLICITUDES DE ESCRITURA APROBADAS POR EL ÁREA FINANZAS";
                }
                else if (columnIndex == 6)
                {
                    titulo = "SOLICITUDES DE ESCRITURA APROBADAS POR EL ÁREA JURIDICA";
                }
                else if (columnIndex == 7)
                {
                    titulo = "LISTADO DE ESCRITURAS IMPRESAS";
                }
                else if (columnIndex == 8)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A CERTIFICACION";
                }
                else if (columnIndex == 9)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A FIRMAS INTERNAS";
                }
                else if (columnIndex == 10)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A FIRMAS DIRECTOR JURIDICO";
                }
                else if (columnIndex == 11)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A FIRMAS DIRECTOR GENERAL";
                }
                else if (columnIndex == 12)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS A SELLO Y FIRMA";
                }
                else if (columnIndex == 13)
                {
                    titulo = "LISTADO DE ESCRITURAS ENVIADAS REGISTRO PUBLICO";
                }
                this.stpMensaje.Children.Add(uc_image);
              
                new System.Threading.Thread(reporteDetallado).Start();
            }
        }

   

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {


            FechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
            FechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            SeguimientoXmes objRpt = new SeguimientoXmes();
            CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer2 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();

            Window2 window2 = new Window2();
            WindowsFormsHost host = new WindowsFormsHost();
            DataSet ds = new DataSet();

            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "select * from  SF_@SeguimientoXMunicipio(" + FechaInicio.ToString("yyyyMMdd") + "," + FechaTermino.ToString("yyyyMMdd") + ")";
            cmd.Connection = con;
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wIndicadoresSeguimiento','Varias','','Visualizó la tabla de indicadores de seguimiento en general'  , NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }




        }

        private void dtpFechaInicio_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }

        private void cmdMostrar_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            this.stpMensaje.Children.Add(uc_image);
            FechaInicio = Convert.ToDateTime(dtpFechaInicio.Text);
            FechaTermino = Convert.ToDateTime(dtpFechaTermino.Text);
            new System.Threading.Thread(cargarDatos).Start();
        }

        

    }
}
