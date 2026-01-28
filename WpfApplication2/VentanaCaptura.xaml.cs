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


namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para VentanaCaptura.xaml
    /// </summary>
    /// 
    public partial class VentanaCaptura : Window
    {

        public ClassSeguimiento ClsSeguimiento;
        private string clave_municipio;
        private string clave_colonia;
        public int clave_empleado;
        public string cadenaConexion;      
        public int tipoUsuario;
        Boolean editoClave= false;
        Boolean editoFinca = false;
        Boolean editofecha = false;
        public VentanaCaptura()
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
            cmd.CommandTimeout = 0;
            sqlDa.Fill(ds);
            comboBox1.DataContext = ds.Tables[0].DefaultView;
            comboBox1.DisplayMemberPath = "Municipio";
            comboBox1.SelectedValuePath = "idmunicipio";
            comboBox1.Focus();
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'VentanaCaptura','Lotes','','Accesó a la ventana de Captura de clave catastral y/o finca', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
          //  cmd_Refrescar_Click(sender, e);

        }

        private void MyGridData()
        {

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;


            cmd.CommandType = CommandType.Text;

            str = "";
             //convert(varchar,Lotes.FechaRegEscritura,103)as FechaRegEscritura
            str = str + " SELECT  top 500   Lotes.idlote, MUNICIPIOS.Municipio, CatColonia.Colonia, catcolonia.NOMBRE_OFICIAL, Lotes.manzana, Lotes.lote,Lotes.seccion,lotes.fila, MovEscrituras.NumEscritura, Lotes.CVE_CATASTRAL, Lotes.FINCA, ";
          str = str + "  ISNULL(solicitantes.Nombre, '')+ ' ' + ISNULL(solicitantes.Paterno, '') + ' ' + ISNULL(solicitantes.Materno, '')  AS nombre,Lotes.FechaRegEscritura ,contratos.NumContrato  ";
          str = str + "  FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion ";
          str = str + " AND solicitudes.IdPrograma = contratos.IdPrograma  AND solicitudes.Folio = contratos.Folio INNER JOIN ";
          str = str + " solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN";
          str = str + " Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS INNER JOIN ";
          str = str + " CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
         // str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio AND contratos.IdColoniaL = CatColonia.IdColonia  INNER JOIN ";
          str = str + " INNER JOIN MovEscrituras ON Lotes.idLote = MovEscrituras.idlote and Lotes.NumEscritura = MovEscrituras.NumEscritura and contratos.idlote=MovEscrituras.idlote INNER JOIN";
          str = str + " DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio ";




            //  str = str + " where  (MovEscrituras.escimp = 0 or  MovEscrituras.escimp is null) ";
            if (clave_municipio != "" && clave_municipio != "0")
            {
                str = str + " where MovEscrituras.Cancelado=0 and  lotes.idmunicipio = " + clave_municipio;
                if (clave_colonia != "")
                {
                    str = str + " and lotes.idcolonia = " + clave_colonia;
                }
                if (txtManzana.Text != "" && txtLote.Text != "")
                {
                    str = str + " and Lotes.manzana = '" + txtManzana.Text + "' and Lotes.lote='" + txtLote.Text + "'";
                }
            }
            str = str + " ORDER BY  DELEGACIONES.Delegacion, CatColonia.Colonia, lotes.Manzana, lotes.Lote, MovEscrituras.NumEscritura DESC, MovEscrituras.FechaCaptura desc ";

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

        private void GridPuente_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //editoFinca = false;
            //editoClave = false;
        }




        private void GridPuente_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {

           // if (e.EditAction == DataGridEditAction.Commit)
           // {


                // al cambiar de renglon despues de una edicion

                DataRowView renglonmemoria;
                long clavelote = 0;
                string clavecatastral;
                long numerofinca;
                string fechamodificacion;
                string numEscritura = "";
                string mensaje = "";
                DateTime fechainscprpp = DateTime.Today;

                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                String str;

                con.ConnectionString = cadenaConexion;


                renglonmemoria = (DataRowView)e.Row.Item;

                //update para actualizar la informacion de la cve_catastral y numero de finca en la tabla lotes


                fechamodificacion = DateTime.Today.Year.ToString();
                try
                {
                    clavelote = System.Convert.ToInt32(renglonmemoria.Row.ItemArray[0]);

                    numEscritura = renglonmemoria.Row.ItemArray[8].ToString();
                }
                catch { }


                if (renglonmemoria.Row.ItemArray[9] == System.DBNull.Value)
                    clavecatastral = "0";
                else
                    clavecatastral = renglonmemoria.Row.ItemArray[9].ToString();


                if (renglonmemoria.Row.ItemArray[10] == System.DBNull.Value)
                    numerofinca = 0;
                else
                    numerofinca = System.Convert.ToInt64(renglonmemoria.Row.ItemArray[10]);


                if (renglonmemoria.Row.ItemArray[12] == System.DBNull.Value)
                {
                    //fechainscprpp = DateTime.Today;
                }
                else
                {

                   fechainscprpp = Convert.ToDateTime(renglonmemoria.Row.ItemArray[12].ToString());                 
                    //fechainscprpp = renglonmemoria.Row.ItemArray[12].ToString();

                }
                //  fechainscprpp = String.Format("{yyyyMMdd}", renglonmemoria.Row.ItemArray[12].ToString("ddMMYYYY"));





                cmd.Connection = con;


                if (editoClave == true || editoFinca == true || editofecha == true)
                {


                    txtLote.Text = "";
                    txtManzana.Text = "";
                    mensaje = "Se guardo la información con exito";
                    ClsSeguimiento.observaciones = "CLAVE CATASTRAL: " + clavecatastral + " FECHA IRPP:" + String.Format("{0:dd/MM/yyyy}", fechainscprpp);
                    ClsSeguimiento.soporte_sustento = "FINCA: " + numerofinca;

                    str = " update lotes set IdEmpModifica= '" + clave_empleado + "',fechaultimamod = getdate(),enviar = 1, cve_catastral = '" + clavecatastral + "', finca = " + numerofinca + ", FechaRegEscritura='" + String.Format("{0:yyyyMMdd}", fechainscprpp) + "' where idlote = " + clavelote;
                    cmd.CommandText = str;

                    try
                    {
                        con.Open();
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            con.Close();
                            ClsSeguimiento.idelemento = numEscritura;
                            ClsSeguimiento.idaccion = Tipo_Accion.Captura_de_Finca;
                            ClsSeguimiento.idoperador = clave_empleado;
                            ClsSeguimiento.fechaoperacion = DateTime.Now;
                            ClsSeguimiento.fecharegistro = DateTime.Now;
                            ClsSeguimiento.cantidadoperacion = 0;
                            ClsSeguimiento.estatus = "A";
                            if (ClsSeguimiento.Guarda_Seguimiento() == true)
                            {
                                //ClsSeguimiento.InsertarRegistro(clave_escritura);
                                //System.Windows.RoutedEventArgs argumento;
                                //object vacio = null;
                                //argumento = (System.Windows.RoutedEventArgs)vacio;
                                MessageBox.Show(mensaje, "Exito", MessageBoxButton.OK, MessageBoxImage.Information);

                                try
                                {
                                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                                    ClsConfiguracion.Cargar_Datos();
                                    con = new SqlConnection();
                                    cmd = new SqlCommand();
                                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                    cmd.Connection = con;
                                    con.Open();
                                    // Registrar las escrituras como empaquetada paqenv = 1
                                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'VentanaCaptura','Lotes','" + clavelote + "','Captura de Clave catastral y/o Numeró de finca', '" + clavecatastral + "-" + numerofinca + "')";
                                    cmd.CommandText = str;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                                catch { }
                                comboBox1.SelectedIndex = -1;
                                comboBox2.SelectedIndex = -1;
                                editoClave = false;
                                editoFinca = false;
                                clavecatastral = "";
                                numerofinca = 0;


                            }
                        }
                    }

                    catch
                    {
                        MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion en la base de datos...", "Advertencia - Accion no completada");
                    }

                }
           // }

            
        }

        private void cmd_Refrescar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MyGridData();
            }
            catch
            {
                MessageBox.Show("La base de datos esta tardando en devolver informacion, para cargar los datos use el boton de 'Volver a Leer'", "Advertencia - Accion no completada");
            }

        }

        private void comboBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            editoFinca = false;
            editoClave = false;
            editofecha = false;
            txtLote.Text = "";
            txtManzana.Text = "";
            System.Data.DataRowView renglon;

            renglon = (System.Data.DataRowView)comboBox1.SelectedItem;

            clave_colonia = "";           
            try
            { clave_municipio = comboBox1.SelectedValue.ToString(); }
            catch { }

            if (clave_municipio != "0")
            {
                DataSet ds = new DataSet();
                SqlConnection con = new SqlConnection(cadenaConexion);
                SqlCommand cmd = new SqlCommand("select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , idcolonia  from Catcolonia where idmunicipio = " + clave_municipio + " order by Colonia", con);
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = cmd;
                sqlDa.Fill(ds);
                comboBox2.DataContext = ds.Tables[0].DefaultView;
                comboBox2.DisplayMemberPath = "Colonia";
                comboBox2.SelectedValuePath = "idcolonia";  
            }

        }

        private void comboBox2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            editoFinca = false;
            editoClave = false;
            editofecha = false;
            txtLote.Text = "";
            txtManzana.Text = "";
            SqlConnection con = new SqlConnection();
             SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
          //  String str;
            System.Data.DataRowView renglon;
            renglon = (System.Data.DataRowView)comboBox2.SelectedItem;

            if (renglon == null)
            {
                clave_colonia = "";
            }
            else
            {
                //clave_colonia = renglon.Row.ItemArray[1].ToString();
                try
                {
                    clave_colonia = comboBox2.SelectedValue.ToString();
                }
                catch { }
            }

            if (clave_municipio == "")
            {
                comboBox1.Focus();
            }

            if (clave_colonia == "")
            {
                comboBox2.Focus();
            }

        }

        private void GridPuente_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
           
            e.Row.Background = Brushes.WhiteSmoke;
          
           if (e.Column.Header.ToString() == "CVE-CATASTRAL")
           {              
               editoClave = true; 
           }
           else if (e.Column.Header.ToString() == "FINCA")
           {
               editoFinca = true;

           }
           else if (e.Column.Header.ToString() == "FECHA IRP")
           {
               editofecha = true;

           }
           else { 
               editoFinca = false ;
                editoClave = false;
                editofecha = false;
           }
        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                comboBox2.Focus();
            }
        }

        private void comboBox2_KeyDown(object sender, KeyEventArgs e)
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


    }
}
