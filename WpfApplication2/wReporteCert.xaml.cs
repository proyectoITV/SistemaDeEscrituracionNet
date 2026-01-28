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
    /// Interaction logic for wReporteCert.xaml
    /// </summary>
    public partial class wReporteCert : Window
    {
       public int clave_empleado;
       int intIdmunicipio;
       int intIdColonia;
       int intIdEstatus;
       int intOperacion=0;
       ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
      
        public wReporteCert()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
            dtpFechaInicio.SelectedDate = DateTime.Now;
            dtpFechaTermino.SelectedDate = DateTime.Now;
        }


        void EstablecerFiltro()
        {
            //Evaluar Filtros
            //por oficio
            if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && rbFecha.IsChecked == false && rbOficio.IsChecked == true && chkEstatus.IsChecked == false)
            {
                intOperacion = 0;

            }   //por fecha
            else if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == false)
            {
                intOperacion = 1;

                // por fecha y Municipio
            }
            else if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == false)
            {
                intOperacion = 2;

            }
            // por fecha , municipio y colonia
            else if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == false)
            {
                intOperacion = 3;

            }
            // por fecha  y  estatus
            else if (chkMunicipio.IsChecked == false && chkColonia.IsChecked == false && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == true)
            {
                intOperacion = 4;

            }
                 // por fecha , municipio  y  estatus
            else if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == false && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == true)
            {
                intOperacion = 5;
            }
            // por fecha , municipio ,colonia y  estatus
            else if (chkMunicipio.IsChecked == true && chkColonia.IsChecked == true && rbFecha.IsChecked == true && rbOficio.IsChecked == false && chkEstatus.IsChecked == true)
            {
                intOperacion = 6;

            }

         


        }
        void cargarMunicipio()
        {
            ClsConfiguracion.Cargar_Datos();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            string str = "select Municipios.Municipio, Municipios.idmunicipio from municipios inner join CatalogoDeMandantes as catMand on catMand.IdMunicipio=Municipios.IdMunicipio";
            str = str + " group by Municipios.Municipio, Municipios.idmunicipio order by  Municipios.Municipio asc";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.DisplayMemberPath = "Municipio";
            cbox_municipio.SelectedValuePath = "idmunicipio";
            cbox_municipio.SelectedIndex = -1;
        }
       

        void cargarColonia()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            string str = "select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_colonia.DataContext = ds.Tables[0].DefaultView;
            cbox_colonia.DisplayMemberPath = "Colonia";
            cbox_colonia.SelectedValuePath = "IdColonia";
            //cboxColonia.SelectedIndex = 0;
        }

        private void cbox_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            intIdmunicipio = Convert.ToInt32(cbox_municipio.SelectedValue);
            cargarColonia();
        
        }
        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                intIdColonia = Convert.ToInt32(cbox_colonia.SelectedValue.ToString());
            }
            catch { }

        }

        private void cbox_estatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
              intIdEstatus = Convert.ToInt32(cbox_estatus.SelectedIndex.ToString());
            
        }

        private void cmdGenerar_Click(object sender, RoutedEventArgs e)
        {
            if (rbOficio.IsChecked == false && rbFecha.IsChecked == false)
            {
                MessageBox.Show("Por favor especifique si la busqueda se realizará por oficio o por fecha.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                if (rbOficio.IsChecked == true && (txtoficio.Text == "" || txtoficio.Text.Length < 2))
                {
                    MessageBox.Show("Se menciona que la busqueda se hará por oficio, pero no se ha especificado un número de oficio valido.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            EstablecerFiltro();





         
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            ReporteCertificados objRpt = new ReporteCertificados();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "Sp_ReporteCertificados";
            cmd.CommandType = CommandType.StoredProcedure;
                     
            cmd.Parameters.Add(new SqlParameter("@OFICIO", txtoficio.Text));
            cmd.Parameters.Add(new SqlParameter("@OPERACION", intOperacion));
            cmd.Parameters.Add(new SqlParameter("@IDMUNICIPIO", intIdmunicipio));
            cmd.Parameters.Add(new SqlParameter("@IDCOLONIA", intIdColonia));
            cmd.Parameters.Add(new SqlParameter("@ESTATUS", intIdEstatus));
            cmd.Parameters.Add(new SqlParameter("@FECHAINICIO", Convert.ToDateTime(dtpFechaInicio.Text)));
            cmd.Parameters.Add(new SqlParameter("@FECHATERMINO", Convert.ToDateTime(dtpFechaTermino.Text)));

            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);

            ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
            TextObject Total = (TextObject)rptTotal;
            Total.Text = ds.Tables[0].Rows.Count.ToString();

            ReportObject rptObjectTxtFechaInicio = objRpt.Section2.ReportObjects["TxtFechaInicio"];
            TextObject opTxtFechaInicio = (TextObject)rptObjectTxtFechaInicio;
            opTxtFechaInicio.Text = dtpFechaInicio.Text;
            
            ReportObject rptObjectTxtFechaTermino = objRpt.Section2.ReportObjects["TxtFechaTermino"];
            TextObject opTxtFechaTermino = (TextObject)rptObjectTxtFechaTermino;
            opTxtFechaTermino.Text = dtpFechaTermino.Text;

            if (intOperacion == 0)
            {
                ReportObject rptText10 = objRpt.Section1.ReportObjects["Text10"];
                TextObject Text10 = (TextObject)rptText10;
                Text10.Text = "";

                ReportObject rptText12 = objRpt.Section1.ReportObjects["Text12"];
                TextObject Text12 = (TextObject)rptText12;
                Text12.Text = "";

                ReportObject rptText6 = objRpt.Section1.ReportObjects["Text6"];
                TextObject Text6 = (TextObject)rptText6;
                Text6.Text = "";

                ReportObject rptFechaInicioArea = objRpt.Section1.ReportObjects["txtFechaInicio"];
                TextObject FechaInicioArea = (TextObject)rptFechaInicioArea;
                FechaInicioArea.Text = "";

                ReportObject rptFechaTerminoArea = objRpt.Section1.ReportObjects["txtFechaTermino"];
                TextObject FechaTerminoArea = (TextObject)rptFechaTerminoArea;
                FechaTerminoArea.Text = "";
            }

            ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
            TextObject opUsuario = (TextObject)rpUsuario;
            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, (ClsConfiguracion.nomserverEsc.Length - 4)) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + clave_empleado;

            
            
            
            
            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            window2.ShowDialog();



           
        }

        private void rbOficio_Checked(object sender, RoutedEventArgs e)
        {
            txtoficio.IsEnabled = true;
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;
        }

        private void rbOficio_Unchecked(object sender, RoutedEventArgs e)
        {
            txtoficio.IsEnabled = false;
         
           dtpFechaInicio.IsEnabled = false;
           dtpFechaTermino.IsEnabled = false;
        }

        private void rbFecha_Unchecked(object sender, RoutedEventArgs e)
        {
            dtpFechaInicio.IsEnabled = false;
            dtpFechaTermino.IsEnabled = false;
        }

        private void rbFecha_Checked(object sender, RoutedEventArgs e)
        {
            dtpFechaInicio.IsEnabled = true;
            dtpFechaTermino.IsEnabled = true;
            txtoficio.IsEnabled = false;
        }
        private void chkMunicipio_Checked(object sender, RoutedEventArgs e)
        {
            cbox_municipio.IsEnabled = true;
        }

        private void chkColonia_Checked(object sender, RoutedEventArgs e)
        {
            cbox_colonia.IsEnabled = true;
            if (chkMunicipio.IsChecked == true && Convert.ToInt16(cbox_municipio.SelectedValue) > 0)
            {
                cbox_colonia.IsEnabled = true;
                cargarColonia();
            }
            else if ((chkMunicipio.IsChecked == true && Convert.ToInt16(cbox_municipio.SelectedValue) <= 0) || chkMunicipio.IsChecked == false)
            {
                MessageBox.Show("Seleccione por favor el Municipio al cual peretenece la Colonia. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                chkColonia.IsChecked = false;
            }
        }

        private void chkEstatus_Checked(object sender, RoutedEventArgs e)
        {
            cbox_estatus.IsEnabled=true;
        }

        private void chkMunicipio_Unchecked(object sender, RoutedEventArgs e)
        {
            cbox_municipio.IsEnabled = false;
            cbox_municipio.SelectedIndex = -1;
            intIdmunicipio = 0;
        }

        private void chkColonia_Unchecked(object sender, RoutedEventArgs e)
        {
            cbox_colonia.IsEnabled = false;
            cbox_colonia.SelectedIndex = -1;
            intIdColonia = 0;
        }

        private void chkEstatus_Unchecked(object sender, RoutedEventArgs e)
        {
            cbox_estatus.IsEnabled = false;
            cbox_estatus.SelectedIndex = -1;
            intIdColonia = -1;
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

       


        
    }
}
