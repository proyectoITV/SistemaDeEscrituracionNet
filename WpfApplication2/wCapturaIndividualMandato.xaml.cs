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
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using Microsoft.Windows.Controls;
using WpfApplication2.CLASES;
using System.Data.SqlClient;
using System.Data;

namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for wCapturaIndividualMandato.xaml
    /// </summary>
    /// 
       
    public partial class wCapturaIndividualMandato : Window
    {
        public string numEscritura = "";


        public int clave_empleado;
        public string cadenaConexion;
        public int tipoUsuario;
        public int intIdMandanteSel;
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public wCapturaIndividualMandato()
        {
            InitializeComponent();
        }

        public void cargarDatos()
        {
            ClsConfiguracion.Cargar_Datos();
         
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            string str = " select catmand.IdMandante,MUNICIPIOS.Municipio,CatColonia.Colonia , PROGRAMA.Programa ,rtrim(ltrim(catmand.Mandante)) as Mandante ,";
            str = str + " rtrim(ltrim(catmand.ReresentanteLegal)) as ReresentanteLegal,rtrim(ltrim(catmand.Propietarios)) as Propietarios,";
            str = str + " catmand.Seccion,catmand.Numero, catmand.Legajo,catmand.Finca, catmand.DatosMandato, CONVERT(varchar,catmand.FechaMandato,103) as FechaMandato ";
            str = str + " from PROGRAMA  inner join CatalogoDeMandantes as catmand on catmand.IdPrograma=PROGRAMA.IdPrograma ";
            str = str + " INNER JOIN MUNICIPIOS ON MUNICIPIOS.IdMunicipio=catmand.IdMunicipio ";
            str = str + " INNER JOIN CatColonia on CatColonia.IdMunicipio= catmand.IdMunicipio AND CatColonia.IdColonia=catmand.IdColonia";
            str = str + "  and catmand.IdMandante= " + intIdMandanteSel;
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);         
            
            listViewDetalles.ItemsSource = ds.Tables[0].DefaultView;
            con.Close();
            System.Data.DataRowView renglon;
            try
            {
                renglon = (System.Data.DataRowView)listViewDetalles.Items[0];

                txtMunicipio.Text = renglon.Row.ItemArray[1].ToString();
                txtColonia.Text = renglon.Row.ItemArray[2].ToString();
                txtPrograma.Text = renglon.Row.ItemArray[3].ToString();
                txtMandante.Text = renglon.Row.ItemArray[4].ToString();
                txtRepresentanteMand.Text = renglon.Row.ItemArray[5].ToString();
                txtPropietarioMand.Text = renglon.Row.ItemArray[6].ToString();
                txtSeccionMand.Text = renglon.Row.ItemArray[7].ToString();
                txtNumeroMand.Text = renglon.Row.ItemArray[8].ToString();
                txtLegajoMand.Text = renglon.Row.ItemArray[9].ToString();
                txtFincaMand.Text = renglon.Row.ItemArray[10].ToString();
                txtDatosMandato.Text = renglon.Row.ItemArray[11].ToString();
                txtFechaMand.Text = renglon.Row.ItemArray[12].ToString();
            }
            catch { }

           
            

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cargarDatos();
        }

        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {
            ClsConfiguracion.Cargar_Datos();

            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???

            string str = "Update CatalogoDeMandantes set IdEmpModifica='" + clave_empleado + "', FechaUltimaMod='"+ DateTime.Now.ToString("yyyyMMdd HH:mm:ss") +"', FechaMandato='" + txtFechaMand.Text + "', Seccion='" + txtSeccionMand.Text + "',Numero='" + txtNumeroMand.Text + "',Legajo='" + txtLegajoMand.Text + "',Finca='" + txtFincaMand.Text + "',DatosMandato='" + txtDatosMandato.Text + "'";
            str = str + " where IdMandante='" + intIdMandanteSel+"'";
            SqlCommand cmd = new SqlCommand(str, con);
            cmd.CommandText = str;
            con.Open();
            try
            {
                if (cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Información agregada con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);

                    try
                    {

                        con = new SqlConnection();
                        cmd = new SqlCommand();
                        con.ConnectionString = cadenaConexion;
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wEditaMandatoIndividual','CatalogoDeMandantes','" + intIdMandanteSel + "','Editó información referente al mandante', 'IdMandante:" + intIdMandanteSel + "')";
                        cmd.CommandText = str;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    
                }
                else { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
            catch { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            con.Close();
        }

        private void cmd_Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
