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
using System.Data.SqlClient;
using System.Data;
using WpfApplication2.CLASES;


namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para uSolicitudNormal.xaml
    /// </summary>
    public partial class uSolicitudPersonaMoral : UserControl
    {
        public ClassConfiguracion ClsConfiguracion;
        public int intIdDelegacion;
        public int intIdPrograma;
        public int intFolio;
        public string lsNumcontrato;
        public string lsNumEscritura;
        public int lintClaveUsuario;
        public string lsIdSolicitante;
        public uSolicitudPersonaMoral()
        {
            InitializeComponent();
        }

     
      
        
        public void cargar(string lsContrato)
        {

            System.Data.DataRowView renglon;
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            string cadenaConexion = "";

            //se intenta una cadenacadenaConexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cadenaConexion = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.CommandText = "SP_BuscaDatosSolicitud";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", lsContrato));
            cmd.Parameters.Add(new SqlParameter("@NumeroTramite", ""));
            ad.SelectCommand = cmd;
            DataSet ds = new DataSet();

            try
            {

                ad.Fill(ds);
                listViewPuente.ItemsSource = ds.Tables[0].DefaultView;
                con.Close();


                renglon = (System.Data.DataRowView)listViewPuente.Items[0];
                intIdDelegacion =Convert.ToInt32( renglon.Row.ItemArray[2].ToString());
                intIdPrograma =Convert.ToInt32(renglon.Row.ItemArray[3].ToString());
                intFolio = Convert.ToInt32(renglon.Row.ItemArray[4].ToString());

                txtNombre.Text = renglon.Row.ItemArray[8].ToString();
                txtLugarNac.Text = renglon.Row.ItemArray[9].ToString();
                txtEstadoNac.Text = renglon.Row.ItemArray[10].ToString();
                txtFechaNac.Text = renglon.Row.ItemArray[11].ToString();
                txtSexo.Text = renglon.Row.ItemArray[12].ToString();
                txtEdoCivil.Text = renglon.Row.ItemArray[13].ToString();
                txtRegimenMat.Text = renglon.Row.ItemArray[14].ToString();
                txtOcupacion.Text = renglon.Row.ItemArray[15].ToString();
                txtNacionalidad.Text = renglon.Row.ItemArray[16].ToString();
                txtNumeroActa.Text = renglon.Row.ItemArray[17].ToString();
                txtIdentificacion.Text = renglon.Row.ItemArray[18].ToString();
                txtCurp.Text = renglon.Row.ItemArray[19].ToString();


                txtTelefono.Text = renglon.Row.ItemArray[20].ToString();
                txtConyuge.Text=renglon.Row.ItemArray[38].ToString();
                txtRazonSocial.Text = renglon.Row.ItemArray[42].ToString();
                ////txtNumeroExt.Text = renglon.Row.ItemArray[21].ToString();
                ////txtNumeroInt.Text = renglon.Row.ItemArray[22].ToString();
                ////txtCodigoPostal.Text = renglon.Row.ItemArray[23].ToString();

                ////txtMunicipio.Text = renglon.Row.ItemArray[24].ToString();
                ////txtColonia.Text = renglon.Row.ItemArray[25].ToString();
                ////txtCalle.Text = renglon.Row.ItemArray[26].ToString();
                ////CargarConyuge(lsContrato);
            }
            catch { }


        }
        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            //// auxiliar.Owner = this;
            auxiliar.lintIdDelagacion = intIdDelegacion;
            auxiliar.lintIdPrograma = intIdPrograma;
            auxiliar.lintFolio = intFolio;
            auxiliar.lsNumContrato = lsNumcontrato;
            auxiliar.lsNumEscritura = lsNumEscritura;
            auxiliar.lintClaveUsuario = lintClaveUsuario;
            auxiliar.tipoSolicitud = 6;
            
            //auxiliar.CargarSolicitante(txtNumcontrato.Text);
            auxiliar.lblEtiqueta.Content = "Modificar solicitante";

            auxiliar.Show();
            Window.GetWindow(this).Close();
        }



        private void hModificarCon_Click(object sender, RoutedEventArgs e)
        {
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            auxiliar.cboxTipoPersona.Items.Add("SELECCIONAR");
            auxiliar.cboxTipoPersona.Items.Add("CONYGUE");
            auxiliar.cboxTipoPersona.Items.Add("COPROPIETARIO");
            auxiliar.cboxTipoPersona.Items.Add("DEPENDIENTE");
            auxiliar.lintIdDelagacion = intIdDelegacion;
            auxiliar.lintIdPrograma = intIdPrograma;
            auxiliar.lintFolio = intFolio;
            auxiliar.lsNumContrato = lsNumcontrato;            
            auxiliar.lintClaveUsuario = lintClaveUsuario;

            auxiliar.lblEtiqueta.Content = "Modificar conyuge";

            //// auxiliar.Owner = this;

            //////auxiliar.lintIdDelagacion = intIdDelegacion;
            //////auxiliar.lintIdPrograma = lintIdPrograma;
            //////auxiliar.lintFolio = lintFolio;
            //////auxiliar.lsNumContrato = txtNumcontrato.Text;
            //////auxiliar.lsNumEscritura = txtNumescritura.Text;
            //////auxiliar.lintClaveUsuario = claveUsuario;          
            auxiliar.Show();
            Window.GetWindow(this).Close();
            // this.Hide();
        }

      
    }
}
