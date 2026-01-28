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
using System.Windows.Forms.Integration;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using Microsoft.Windows.Controls;
using WpfApplication2.CLASES;
using System.Data.SqlClient;
using System.Data;

namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for CapturaDatosMandante.xaml
    /// </summary>
    public partial class CapturaDatosMandante : Window
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        public int clave_empleado;
        public int tipoUsuario;
        public CapturaDatosMandante()
        {
            InitializeComponent();
        }

        int intIdmunicipio;
        int intIdColonia;
        int intIdPrograma;
        int intIdMandante;
        public string cadenaConexion;
      

        void cargarMunicipio()
        {
            ClsConfiguracion.Cargar_Datos();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
     
            string str="select Municipios.Municipio, Municipios.idmunicipio from municipios inner join CatalogoDeMandantes as catMand on catMand.IdMunicipio=Municipios.IdMunicipio";
            str=str+" group by Municipios.Municipio, Municipios.idmunicipio order by  Municipios.Municipio asc";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxMunicipio.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipio.DisplayMemberPath = "Municipio";
            cboxMunicipio.SelectedValuePath = "idmunicipio";
            cboxMunicipio.SelectedIndex = 0;
        }
        
        private void cmdMostrar_Click(object sender, RoutedEventArgs e)
        {
            mostrarInformacion();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
        }

        private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
            cargarColonia();
        }

        void cargarColonia()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            string str="select CatColonia.Colonia +'  ('+CatColonia.NOMBRE_OFICIAL+')' as Colonia , CatColonia.IdColonia ";
                   str=str+" from CatColonia inner join CatalogoDeMandantes as catmand on catmand.IdMunicipio=CatColonia.IdMunicipio";
                   str = str + " and catmand.IdColonia=CatColonia.IdColonia  Where catmand.IdMunicipio=" + intIdmunicipio + " order by Colonia";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxColonia.DataContext = ds.Tables[0].DefaultView;
            cboxColonia.DisplayMemberPath = "Colonia";
            cboxColonia.SelectedValuePath = "IdColonia";
            //cboxColonia.SelectedIndex = 0;
        }

        void cargarPrograma()
        {
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            string str = "select  PROGRAMA.IdPrograma,PROGRAMA.Programa from PROGRAMA inner join CatalogoDeMandantes as catmand on catmand.IdPrograma=PROGRAMA.IdPrograma ";
            str = str + " where catmand.IdMunicipio=" + intIdmunicipio + " and catmand.IdColonia=" + intIdColonia + " group by PROGRAMA.IdPrograma,PROGRAMA.Programa order by PROGRAMA.Programa asc";

            // string str = "select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxPrograma.DataContext = ds.Tables[0].DefaultView;
            cboxPrograma.DisplayMemberPath = "Programa";
            cboxPrograma.SelectedValuePath = "IdPrograma";
        }


        void cargarMandante()
        {
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            string str = "select  catmand.IdMandante,RTRIM(LTRIM (catmand.Mandante)) as Mandante  from PROGRAMA  inner join CatalogoDeMandantes as catmand on catmand.IdPrograma=PROGRAMA.IdPrograma ";
             str = str + " where  catmand.IdMunicipio=" + intIdmunicipio + " and catmand.IdColonia=" + intIdColonia + " and catmand.IdPrograma=" + intIdPrograma + " order by catmand.Mandante asc";
            // string str = "select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxMandante.DataContext = ds.Tables[0].DefaultView;
            cboxMandante.DisplayMemberPath = "Mandante";
            cboxMandante.SelectedValuePath = "IdMandante"; 
        }
        private void cboxColonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
            cargarPrograma();
           
        }

        private void cboxPrograma_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdPrograma = Convert.ToInt32(cboxPrograma.SelectedValue);
            cargarMandante();
        } 

        private void cboxMandante_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdMandante = Convert.ToInt32(cboxMandante.SelectedValue);
        }

       void mostrarInformacion()
        {
            //if (intIdmunicipio == "") { intIdmunicipio = "0"; }

            //if (intIdColonia == "") { intIdColonia = "0"; }


            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            //string str = "select   catmand.IdMandante,rtrim(ltrim(catmand.Mandante)) as Mandante ,rtrim(ltrim(catmand.Propietarios)) as Propietarios ,";
            //str = str + " catmand.Seccion,catmand.Numero, catmand.Legajo,catmand.Finca, catmand.DatosMandato,PROGRAMA.Programa, ";
            //       str = str + " from PROGRAMA  inner join CatalogoDeMandantes as catmand on catmand.IdPrograma=PROGRAMA.IdPrograma 
            //     str = str + "INNER JOIN CatColonia on CatColonia.IdColonia";
           
                    string str = " select catmand.IdMandante,MUNICIPIOS.Municipio,CatColonia.Colonia , PROGRAMA.Programa ,rtrim(ltrim(catmand.Mandante)) as Mandante ,";
                    str = str + " rtrim(ltrim(catmand.Propietarios)) as Propietarios,";
                    str = str + " catmand.Seccion,catmand.Numero, catmand.Legajo,catmand.Finca, catmand.DatosMandato ";
                    str = str + " from PROGRAMA  inner join CatalogoDeMandantes as catmand on catmand.IdPrograma=PROGRAMA.IdPrograma ";
                    str = str + " INNER JOIN MUNICIPIOS ON MUNICIPIOS.IdMunicipio=catmand.IdMunicipio ";
                    str = str + " INNER JOIN CatColonia on CatColonia.IdMunicipio= catmand.IdMunicipio AND CatColonia.IdColonia=catmand.IdColonia";

          
            if (intIdmunicipio != 0)
            {
                str = str + " where  catmand.IdMunicipio = " + intIdmunicipio;

                if ( intIdColonia != 0)
                {
                    str = str + " and catmand.IdColonia = " + intIdColonia;
                }
                if ( intIdPrograma != 0)
                {
                    str = str + "  and catmand.IdPrograma= " + intIdPrograma;
                }
                if ( intIdMandante != 0)
                {
                    str = str + "  and catmand.IdMandante= " + intIdMandante;
                }
            }
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            //str = str + " where  catmand.IdMunicipio=" + intIdmunicipio + " and catmand.IdColonia=" + intIdColonia + " and catmand.IdPrograma=" + intIdPrograma + " order by catmand.Mandante asc";
            str = str + " order by catmand.Mandante asc ";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;           
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            con.Close();
            GridPuente.DataContext = ds.Tables[0].DefaultView;
        }

       private void cboxMunicipio_KeyDown(object sender, KeyEventArgs e)
       {
             if (e.Key == Key.Return)
           {
               intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
               cargarColonia();
               mostrarInformacion();
           }
       }

       private void cboxColonia_KeyDown(object sender, KeyEventArgs e)
       {
           if (e.Key == Key.Return)
           {
               intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
               cargarPrograma();
               mostrarInformacion();
           }
       }

       private void cboxPrograma_KeyDown(object sender, KeyEventArgs e)
       {
           if (e.Key == Key.Return)
           {
               intIdPrograma = Convert.ToInt32(cboxPrograma.SelectedValue);
               cargarMandante();
               mostrarInformacion();
           }
       }

       private void cboxMandante_KeyDown(object sender, KeyEventArgs e)
       {
           if (e.Key == Key.Return)
           {
               intIdMandante = Convert.ToInt32(cboxMandante.SelectedValue);               
               mostrarInformacion();
           }

       }

       private void GridPuente_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
       {
           int intIdMandanteSel=0;
           try
           {
               if (GridPuente.SelectedItem == null)
                   return;
               DataRowView dr = GridPuente.SelectedItem as DataRowView;
               DataRow dr1 = dr.Row;
               intIdMandanteSel = Convert.ToInt32(dr1.ItemArray[0]);
           }
           catch (Exception ex)
           {
               MessageBox.Show(ex.Message);
           }

           wCapturaIndividualMandato editarMandatoIndividual = new wCapturaIndividualMandato();
           editarMandatoIndividual.Owner = this;
           //editarMandatoIndividual.numEscritura = intIdMandanteSel;
           editarMandatoIndividual.clave_empleado = clave_empleado;
           editarMandatoIndividual.cadenaConexion = cadenaConexion;
           editarMandatoIndividual.intIdMandanteSel = intIdMandanteSel;
           editarMandatoIndividual.Show();

       }
          

    

       
    }
}
