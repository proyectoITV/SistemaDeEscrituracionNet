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
    public partial class uSolicitudCopropietarios : UserControl
    {
        public ClassConfiguracion ClsConfiguracion;
        public int intIdDelegacion;
        public int intIdPrograma;
        public int intFolio;
        public string lsNumcontrato;
        public string lsNumEscritura;
        public int lintClaveUsuario;
        public string lsIdSolicitante;
        public uSolicitudCopropietarios()
        {
            InitializeComponent();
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
                    auxiliar.tipoSolicitud = 3;
                }
                else
               {
                   auxiliar.lblEtiqueta.Content = "Modificar solicitante";
                    numCopropietario = renglon.Row.ItemArray[0].ToString();
                    auxiliar.lstIdCompropietario = numCopropietario;
                    auxiliar.tipoSolicitud = 3;
                }
              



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
            cmd.CommandText = "SP_AllCopropietarios2";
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
    }
}
