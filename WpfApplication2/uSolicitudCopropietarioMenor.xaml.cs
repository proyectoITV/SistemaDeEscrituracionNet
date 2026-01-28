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
    /// Lógica de interacción para uSolicitudNormal.xaml
    /// </summary>
    public partial class uSolicitudCopropietarioMenor : UserControl
    {
        public ClassConfiguracion ClsConfiguracion;
        public int intIdDelegacion;
        public int intIdPrograma;
        public int intFolio;
        public string lsNumcontrato;
        public string lsNumEscritura;
        public int lintClaveUsuario;
        public string lsIdSolicitante;
        public uSolicitudCopropietarioMenor()
        {
            InitializeComponent();
        }

        private void cmd_ModificarMenor_Click(object sender, RoutedEventArgs e)
        {
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            System.Data.DataRowView renglon = null;

            //recorrer todos los renglones verificar cuales estan seleccionados
            int numDependiente;

            try
            {
                if ((System.Data.DataRowView)dgDependientes.SelectedItem != null)
                {
                    renglon = (System.Data.DataRowView)dgDependientes.SelectedItem;

                }

                numDependiente = Convert.ToInt16(renglon.Row.ItemArray[1].ToString());
                auxiliar.cboxTipoPersona.SelectedIndex = 3;
                auxiliar.lintNumDependiente = Convert.ToInt16(renglon.Row.ItemArray[1].ToString());
                auxiliar.lblEtiqueta.Content = "Modificar dependiente";
                auxiliar.lstIdsolicitante = lsIdSolicitante;
                auxiliar.tipoSolicitud = 4;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }

            auxiliar.lintIdDelagacion = intIdDelegacion;
            auxiliar.lintIdPrograma = intIdPrograma;
            auxiliar.lintFolio = intFolio;
            auxiliar.lsNumContrato = lsNumcontrato;
            auxiliar.lsNumEscritura = lsNumEscritura;
            auxiliar.lintClaveUsuario = lintClaveUsuario;

            auxiliar.Show();
            var padre = Window.GetWindow(this);
            if (padre != null)
            {
                padre.Hide();
            }

        }
        private void cmd_Modificar_Click(object sender, RoutedEventArgs e)
        {
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();         
            System.Data.DataRowView renglon = null;    
                    
            string tipoPersona="", numCopropietario = "";
            try
            {
                if ((System.Data.DataRowView)dgCopropietarios.SelectedItem != null)
                {
                    renglon = (System.Data.DataRowView)dgCopropietarios.SelectedItem;
                    tipoPersona = renglon.Row.ItemArray[5].ToString();
                }
               
               if (tipoPersona == "COPROPIETARIO")
               {
                    auxiliar.lblEtiqueta.Content = "Modificar copropietario";
                    numCopropietario = renglon.Row.ItemArray[0].ToString();
                    auxiliar.lstIdCompropietario = numCopropietario;
                    auxiliar.tipoSolicitud = 4;
                }
                else
               {
                   auxiliar.lblEtiqueta.Content = "Modificar solicitante";
                    numCopropietario = renglon.Row.ItemArray[0].ToString();
                    auxiliar.lstIdCompropietario = numCopropietario;
                    auxiliar.tipoSolicitud = 4;
                   
                }
              



            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error); }

            auxiliar.lintIdDelagacion = intIdDelegacion;
            auxiliar.lintIdPrograma = intIdPrograma;
            auxiliar.lintFolio = intFolio;
            auxiliar.lsNumContrato = lsNumcontrato;
            auxiliar.lsNumEscritura = lsNumEscritura;
            auxiliar.lintClaveUsuario = lintClaveUsuario;
            auxiliar.tipoSolicitud = 4;
            auxiliar.Show();
            var padre = Window.GetWindow(this);
            if (padre != null)
            {
                padre.Hide();
            }
        }
        public void cargarCopropietarios(int lintIdDelegacion,int lintIdPrograma,int lintFolio)
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.CommandText = "SP_AllCopropietarios2Menor";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VVP_IDDELEGACION", lintIdDelegacion));
            cmd.Parameters.Add(new SqlParameter("@VVP_IDPROGRAMA", lintIdPrograma));
            cmd.Parameters.Add(new SqlParameter("@VVP_FOLIO", lintFolio));
            ad.SelectCommand = cmd;

            try
            {
                ad.Fill(ds);               
                dgCopropietarios.ItemsSource = ds.Tables[0].DefaultView;
            }
            catch { }

        }

        public void cargarDependientes(int lintIdDelegacion, int lintIdPrograma, int lintFolio)
        {
            intIdDelegacion = lintIdDelegacion;
            intIdPrograma = lintIdPrograma;
            intFolio = lintFolio;
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.CommandText = "SP_AllDependientes";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VVP_IDDELEGACION", lintIdDelegacion));
            cmd.Parameters.Add(new SqlParameter("@VVP_IDPROGRAMA", lintIdPrograma));
            cmd.Parameters.Add(new SqlParameter("@VVP_FOLIO", lintFolio));
            ad.SelectCommand = cmd;

            try
            {
                ad.Fill(ds);
                dgDependientes.ItemsSource = ds.Tables[0].DefaultView;
            }
            catch { }

        }
    }
}
