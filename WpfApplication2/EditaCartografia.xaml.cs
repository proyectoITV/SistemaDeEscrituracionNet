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
using System.Data;
using Microsoft.Windows.Controls;
using System.Globalization;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para EditaCartografia.xaml
    /// </summary>
    public partial class EditaCartografia : Window
    {

        public ClassSeguimiento ClsSeguimiento;
        private string clave_municipio;
        private string clave_colonia;
        public int clave_empleado;
        public string cadenaConexion;
        public int tipoUsuario;
        public string Observaciones;
        //string nombreoficialAntes;       
        //string orientacion1Antes;
        //string colindante1Antes;
        //string orientacion2Antes;
        //string colindante2Antes;
        //string orientacion3Antes;
        //string colindante3Antes;
        //string orientacion4Antes;
        //string colindante4Antes;
        //decimal metros1Antes;
        //decimal metros2Antes;
        //decimal metros3Antes;
        //decimal metros4Antes;
        //double superficieAntes;
        //string seccionAntes;
        //string modificaciones;


        public EditaCartografia()
        {
            InitializeComponent();
            ClsSeguimiento = new ClassSeguimiento();
            clave_municipio = "";
            clave_colonia = "";


        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadenaConexion);
            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by Municipio", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.DisplayMemberPath = "Municipio";
            cbox_municipio.SelectedValuePath = "idmunicipio";
           // cmd_Refrescar_Click(sender, e);
            cbox_municipio.Focus();

            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'EditarCartografia','Varias','','Acceso a la ventana EditarCartografia',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }

        }

        private void MyGridData()
        {
            if (clave_municipio == "") {clave_municipio = "0";}

            if (clave_colonia == "") { clave_colonia = "0";}


            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            String str;


            str = "";
            str = str + " SELECT   Lotes.idlote, DELEGACIONES.Delegacion, CatColonia.IdMunicipio, CatColonia.IdColonia,CatColonia.Colonia, catcolonia.NOMBRE_OFICIAL,Lotes.seccion, Lotes.fila, REPLACE(Lotes.manzana,'@','''') AS manzana, Lotes.lote,Lotes.Version_Plano,MovEscrituras.NumEscritura, ";
            str = str + " CASE WHEN (LEN(SUBSTRING(CONVERT(VARCHAR,Lotes.superficie,128),(CASE WHEN (CHARINDEX('.', Lotes.superficie)>0)THEN CHARINDEX('.', Lotes.superficie)+1 END ),LEN(Lotes.superficie)))=3) ";
            str = str + " THEN convert(varchar,convert(decimal(10,3),Lotes.superficie))ELSE convert(varchar,convert(decimal(10,2),Lotes.superficie))END AS superficie";
            //str = str + " ,Lotes.colin1, lotes.metros1, lotes.con_quien1, Lotes.colin2, lotes.metros2, lotes.con_quien2, Lotes.colin3, lotes.metros3, lotes.con_quien3, Lotes.colin4, lotes.metros4, lotes.con_quien4 ";
            str = str + " FROM         CatColonia INNER JOIN Lotes ON CatColonia.IdMunicipio = Lotes.IdMunicipio AND CatColonia.IdColonia = Lotes.IdColonia INNER JOIN ";
            str = str + " MovEscrituras ON Lotes.idLote = MovEscrituras.idlote and Lotes.NumEscritura = MovEscrituras.NumEscritura INNER JOIN DELEGACIONES ON MovEscrituras.IdDelegacion = DELEGACIONES.IdDelegacion ";


            if (clave_municipio != "" && clave_municipio != "0")
            {
                str = str + " where Lotes.IdMunicipio = " + clave_municipio;
                if (clave_colonia != "" && clave_colonia != "0")
                {
                    str = str + " and CatColonia.idColonia = " + clave_colonia;
                }
                if (txtManzana.Text != "" )
                {
                    str = str + " and Lotes.manzana = '" + txtManzana.Text +"'";
                }
                if (txtLote.Text != "")
                {
                    str = str + " and Lotes.lote='" + txtLote.Text + "'";
                }
            }
            str = str + " ORDER BY  DELEGACIONES.Delegacion, CatColonia.Colonia, lotes.Manzana, lotes.Lote DESC ";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            con.Close();
            GridPuente.DataContext = ds.Tables[0].DefaultView;


        }

        private void DataGrid_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void cmd_Regresar_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Visibility = Visibility.Visible;
            this.Close();
        }

        private void GridPuente_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            // al cambiar de renglon despues de una edicion

          //  DataRowView renglonmemoria;
          //  long clavelote;
          //  string numEscritura;
          //  string seccion;
          //  string nombreoficial;
          //  string orientacion1;
          //  string colindante1;
          //  string orientacion2;
          //  string colindante2;
          //  string orientacion3;
          //  string colindante3;
          //  string orientacion4;
          //  string colindante4;
          //  decimal metros1;
          //  decimal metros2;
          //  decimal metros3;
          //  decimal metros4;
          //  double superficie;
          //  string fechamodificacion;
          ////  double superficie2;
          //  SqlConnection con = new SqlConnection();
          //  SqlCommand cmd = new SqlCommand();
          //  String str;

          //  con.ConnectionString = cadenaConexion;

          //  fechamodificacion = DateTime.Today.Year.ToString();
          //  if (DateTime.Today.Month < 10)
          //  {
          //      fechamodificacion = fechamodificacion + "0" + DateTime.Today.Month.ToString();
          //  }
          //  else
          //  {
          //      fechamodificacion = fechamodificacion + DateTime.Today.Month.ToString();
          //  }

          //  if (DateTime.Today.Day < 10)
          //  {
          //      fechamodificacion = fechamodificacion + "0" + DateTime.Today.Day.ToString();
          //  }
          //  else
          //  {
          //      fechamodificacion = fechamodificacion + DateTime.Today.Day.ToString();
          //  }

          //  renglonmemoria = (DataRowView)e.Row.Item;

          //  //update para actualizar la informacion de la cve_catastral y numero de finca en la tabla lotes
          //  clavelote = System.Convert.ToInt32(renglonmemoria.Row.ItemArray[0]);
          //  int idmunicipio = System.Convert.ToInt32(renglonmemoria.Row.ItemArray[2]);
          //  int idcolonia = System.Convert.ToInt32(renglonmemoria.Row.ItemArray[3]);


          //  nombreoficial = renglonmemoria.Row.ItemArray[5].ToString();
          //  seccion = renglonmemoria.Row.ItemArray[6].ToString();
          //  numEscritura = renglonmemoria.Row.ItemArray[11].ToString();
          //  superficie = Convert.ToDouble(renglonmemoria.Row.ItemArray[12].ToString());

          //  orientacion1 = renglonmemoria.Row.ItemArray[13].ToString();
          //  try
          //  {
          //      metros1 = Convert.ToDecimal(renglonmemoria.Row.ItemArray[14].ToString());

          //  }
          //  catch
          //  {
          //      // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
          //      //return; 
          //      metros1 = 0;
          //  }
          //  colindante1 = renglonmemoria.Row.ItemArray[15].ToString();


          //  orientacion2 = renglonmemoria.Row.ItemArray[16].ToString(); try
          //  {
          //      metros2 = Convert.ToDecimal(renglonmemoria.Row.ItemArray[17].ToString());
          //  }
          //  catch
          //  {
          //      // MessageBox.Show("Mestros 2 tiene valor 0, favor de verificar si esta informacion es correcta");
          //      //  return;
          //      metros2 = 0;
          //  }
          //  colindante2 = renglonmemoria.Row.ItemArray[18].ToString();

          //  orientacion3 = renglonmemoria.Row.ItemArray[19].ToString();
          //  try
          //  {
          //      metros3 = Convert.ToDecimal(renglonmemoria.Row.ItemArray[20].ToString());
          //  }
          //  catch
          //  {

          //      metros3 = 0;
          //  }
          //  colindante3 = renglonmemoria.Row.ItemArray[21].ToString();

          //  orientacion4 = renglonmemoria.Row.ItemArray[22].ToString();
          //  try
          //  {
          //      metros4 = Convert.ToDecimal(renglonmemoria.Row.ItemArray[23].ToString());
          //  }
          //  catch
          //  {
          //      metros4 = 0;

          //  }
          //  colindante4 = renglonmemoria.Row.ItemArray[24].ToString();

          //  cmd.Connection = con;
          //  // update catcolonia para actualizar el nombre oficial del asentamiento 
          //  str = "update catcolonia  set ";
          //  str = str + " enviar = 1, fechaultimamod = '" + fechamodificacion + "',IdEmpModifica= '" + clave_empleado + "', ";
          //  str = str + " NOMBRE_OFICIAL = '" + nombreoficial + "' where idcolonia = " + idcolonia + " and idmunicipio = " + idmunicipio;
          //  cmd.CommandText = str;
          //  if (nombreoficial != "SIN_NOMBRE_OFICIAL")
          //  {
          //      try
          //      {

          //          con.Open();
          //          cmd.ExecuteNonQuery();
          //          con.Close();
          //      }
          //      catch
          //      {
          //          MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia en la base de datos...", "Advertencia - Accion no completada");
          //      }
          //  }

          //  cmd.Connection = con;
          //  string indice="" ;
          // int punto = superficie.ToString().IndexOf('.');
          // if (superficie.ToString().Substring(punto+1,superficie.ToString().Length - (punto + 1)).Length<=2)         
          //  {   
          //      indice = superficie.ToString("0.00", CultureInfo.InvariantCulture);
          //  }
          // else          
          //  { 
            
          //      indice = superficie.ToString("0.000", CultureInfo.InvariantCulture);
          //  }
           
          //  // update lotes para actualizar la informacion de medidas y colindancias del lote 
          //  str = "update lotes set ";
          //  str = str + " enviar = 1, fechaultimamod = '" + fechamodificacion + "', ";
          //  str = str + " IdEmpModifica= '" + clave_empleado + "', ";
          //  //  str = str + " superficie= '" + superficie.ToString("0.00", CultureInfo.InvariantCulture) +"', ";
          //  str = str + " seccion= '" + seccion + "', ";
          //  str = str + " superficie= '" + indice + "', ";
          //  str = str + " colin1= '" + orientacion1 + "', ";
          //  str = str + " metros1= '" + metros1 + "', ";
          //  str = str + " con_quien1= '" + colindante1.Trim() + "', ";
          //  str = str + " colin2= '" + orientacion2 + "', ";
          //  str = str + " metros2= '" + metros2 + "', ";
          //  str = str + " con_quien2= '" + colindante2.Trim() + "', ";
          //  str = str + " colin3= '" + orientacion3 + "', ";
          //  str = str + " metros3= '" + metros3 + "', ";
          //  str = str + " con_quien3= '" + colindante3.Trim() + "', ";
          //  str = str + " colin4= '" + orientacion4 + "', ";
          //  str = str + " metros4= '" + metros4 + "', ";
          //  str = str + " con_quien4= '" + colindante4.Trim() + "' ";
          //  str = str + " where idlote = " + clavelote;
          //  cmd.CommandText = str;

          //  try
          //  {
          //      con.Open();
          //      cmd.ExecuteNonQuery();
          //      con.Close();

          //      //if (cmd.ExecuteNonQuery() == 1)
          //      //{
          //      //    con.Close();
          //      //    ClsSeguimiento.idelemento = "";
          //      //    ClsSeguimiento.idaccion = Tipo_Accion.Editar_Cartografia;
          //      //    ClsSeguimiento.idoperador = clave_empleado;
          //      //    ClsSeguimiento.fechaoperacion = DateTime.Now;
          //      //    ClsSeguimiento.fecharegistro = DateTime.Now;
          //      //    ClsSeguimiento.cantidadoperacion = 0;
          //      //    ClsSeguimiento.soporte_sustento = "";
          //      //    ClsSeguimiento.observaciones = "";
          //      //    ClsSeguimiento.estatus = "A";
          //      //    if (ClsSeguimiento.Guarda_Seguimiento() == true)
          //      //    {
          //      //        ClsSeguimiento.InsertarRegistro("");
          //      //        System.Windows.RoutedEventArgs argumento;
          //      //        object vacio = null;
          //      //        argumento = (System.Windows.RoutedEventArgs)vacio;
          //      //        MessageBox.Show("Moficación Registrada", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                        
          //      //    }
          //      //}
          //  }
          //  catch
          //  {
          //      MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la base de datos...", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
          //  }

        }

        private void cmd_Refrescar_Click(object sender, RoutedEventArgs e)
        {
            try
            {  MyGridData();  }
            catch
            {
                MessageBox.Show("La base de datos esta tardando en devolver informacion, para cargar los datos use el boton de 'Mostrar Info.'", "Advertencia - Accion no completada",MessageBoxButton.OK,MessageBoxImage.Warning);
            }

        }

        private void cbox_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            txtLote.Text = "";
            txtManzana.Text = "";
            System.Data.DataRowView renglon;

            renglon = (System.Data.DataRowView)cbox_municipio.SelectedItem;

            clave_colonia = "";
            try
            {clave_municipio = renglon.Row.ItemArray[1].ToString();}
            catch { }

            if (clave_municipio != "0")
            {
                DataSet ds = new DataSet();
                SqlConnection con = new SqlConnection(cadenaConexion);
                SqlCommand cmd = new SqlCommand("select Colonia, idcolonia from Catcolonia where idmunicipio = " + clave_municipio + " order by Colonia", con);
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = cmd;
                sqlDa.Fill(ds);
                cbox_colonia.DataContext = ds.Tables[0].DefaultView;
                cbox_colonia.DisplayMemberPath = "Colonia";
                cbox_colonia.SelectedValuePath = "idcolonia";
            }

        }

        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            txtLote.Text = "";
            txtManzana.Text = "";
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            //  String str;

            System.Data.DataRowView renglon;

            renglon = (System.Data.DataRowView)cbox_colonia.SelectedItem;

            if (renglon == null)
            { clave_colonia = ""; 
            }
            else  {
                clave_colonia = cbox_colonia.SelectedValue.ToString();
            }

            if (clave_municipio == "")
            {

                cbox_municipio.Focus();
            }

            if (clave_colonia == "")
            {
                cbox_colonia.Focus();
            }

        }

        private void cbox_municipio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cbox_colonia.Focus();
            }
        }

        private void cbox_colonia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtManzana.Focus();
            }
        }

        private void txtManzana_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtLote.Focus();
            }
        }

        private void txtLote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Refrescar.Focus();
            }
        }

        private void GridPuente_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {           
         
            string num_Escritura="";
            try
            {
                if (GridPuente.SelectedItem == null)
                    return;
                DataRowView dr = GridPuente.SelectedItem as DataRowView;
                DataRow dr1 = dr.Row;
                num_Escritura= Convert.ToString(dr1.ItemArray[11]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            wEditarCartografia editarCartografiaIndividual = new wEditarCartografia();
            editarCartografiaIndividual.Owner = this;
            editarCartografiaIndividual.numEscritura = num_Escritura;
            editarCartografiaIndividual.clave_empleado = clave_empleado;
            editarCartografiaIndividual.cadenaConexion = cadenaConexion;
            editarCartografiaIndividual.Show();

        }

    }
}
