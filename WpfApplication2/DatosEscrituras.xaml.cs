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
using System.Threading;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para DatosEscrituras.xaml
    /// </summary>
    public partial class DatosEscrituras : Window
    {
        private string clave_municipio="";
        private string clave_colonia="";
        private string clave_lote;
        string fila;
        string seccion;
        string manzana;
        string lote;
        public int clave_usuario;
        UMensaje2 uc_image = new UMensaje2();
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public string operacion;
        public DatosEscrituras()
        {
            InitializeComponent();
        
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DataSet ds = new DataSet();          
            ClsConfiguracion.Cargar_Datos();
            //Cargas el combo con los municipios.
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;     
            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.Focus();

            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Resgistras en log Operaciones que el usuario acceso a la ventana Datos Escrituras.
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_usuario + ",'DatosEscrituras','Varias','','Acceso a la ventana DatosEscrituras',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }

        }
        public void cargarRutaPlantilla()
            {
                DataSet ds = new DataSet();
                ClsConfiguracion.Cargar_Datos();
                SqlCommand cmd = new SqlCommand();
                ClsConfiguracion.Cargar_Datos();
                String str = "";              
                SqlConnection con = new SqlConnection();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                str=str+"select CASE WHEN (Antecedentes.PlantilladeEscritura IS not NULL OR Antecedentes.PlantilladeEscritura!='')  ";
                str = str + "THEN  Antecedentes.PlantilladeEscritura ELSE catcolonia.plantilladeescritura END AS plantilladeescritura ";
                str = str + "from Lotes inner join Antecedentes on Antecedentes.idlote=Lotes.idLote ";
                str = str + "inner join CatColonia on lotes.IdMunicipio=CatColonia.IdMunicipio and Lotes.IdColonia=CatColonia.IdColonia  where";

                if (clave_municipio != "" && clave_municipio != "0")
                {
                    str = str + "  Lotes.IdMunicipio = " + clave_municipio;
                    if (clave_colonia != "" && clave_colonia != "0")
                        str = str + " and Lotes.idColonia = " + clave_colonia;

                    if (txtSeccion.Text != "")
                        str = str + " and Lotes.Seccion = '" + txtSeccion.Text + "'";

                    if (txtFila.Text != "")
                        str = str + "  Lotes.Fila='" + txtFila.Text + "'";

                    if (txtManzana.Text != "")
                        str = str + " and Lotes.manzana = '" + txtManzana.Text + "'";

                    if (txtLote.Text != "")
                        str = str + " and Lotes.lote='" + txtLote.Text + "'";
                }
            cmd.CommandText = str;
            con.Open();
            try
            {
                lblRuta.Content = System.Convert.ToString(cmd.ExecuteScalar());
                if (lblRuta.Content == "")
                { 
                    lblRuta.Content = "No se ha especificado"; }

                }
            catch { }


        }
        private void cbox_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            txtFila.Text = "";
            txtLote.Text = "";
            txtManzana.Text = "";
            txtSeccion.Text = "";
           
            System.Data.DataRowView renglon;
            renglon = (System.Data.DataRowView)cbox_municipio.SelectedItem;
            clave_colonia = "";
            try
            {
                clave_municipio = renglon.Row.ItemArray[1].ToString();
            }
            catch { }
            
            if (clave_municipio != "0")
            {
                DataSet ds = new DataSet();
                ClsConfiguracion.Cargar_Datos();                
                SqlConnection con = new SqlConnection();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlCommand cmd = new SqlCommand("select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , idcolonia  from Catcolonia where idmunicipio = " + clave_municipio + " order by Colonia", con);
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = cmd;
                sqlDa.Fill(ds);
                cbox_colonia.DataContext = ds.Tables[0].DefaultView;
            }

        }

        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Data.DataRowView renglon;
            renglon = (System.Data.DataRowView)cbox_colonia.SelectedItem;
            if (renglon == null)
            {
                clave_colonia = "";
            }
            else
            {
                clave_colonia = renglon.Row.ItemArray[1].ToString();
                ClsConfiguracion.Cargar_Datos();
            }

       }

        private void cmd_guardar_Click(object sender, RoutedEventArgs e)
        {

            string fechamodificacion;
            fechamodificacion = DateTime.Today.Year.ToString();
            if (DateTime.Today.Month < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Month.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Month.ToString();
            }

            if (DateTime.Today.Day < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Day.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Day.ToString();
            }

            if (MessageBox.Show("Esta seguro de que desea guardar los datos", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes)
            {

                if (cbox_municipio.SelectedIndex != -1 && cbox_colonia.SelectedIndex != -1)
                {
                    SqlCommand cmd = new SqlCommand();

                    string str;

                    ClsConfiguracion.Cargar_Datos();
                    SqlConnection con = new SqlConnection();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;

                    str = "update  Antecedentes set enviar = 1,IdEmpModifica=" + clave_usuario + ", fechaultimamod = '" + fechamodificacion + "', Decreto1='" + textBox1.Text + "', Decreto2='" + textBox2.Text + "', precio='" + textBox3.Text + "', Plano='" + textBox4.Text + "',Evidiccion='" + textBox5.Text + "',ActaConstitutiva='" + textBox6.Text + "' ";
                    str = str + " from Antecedentes  inner join Lotes on Antecedentes.idLote=Lotes.idLote   where ";
                    //  str = str + " from Antecedentes  inner join Lotes on Antecedentes.idLote=Lotes.idLote  INNER JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote INNER JOIN contratos on";
                    //  str = str + " contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS INNER JOIN ";
                    //str = str + " solicitudes ON solicitudes.IdDelegacion = contratos.IdDelegacion AND solicitudes.IdPrograma = contratos.IdPrograma ";
                    //str = str + " AND solicitudes.Folio = contratos.Folio INNER JOIN CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
                    //  str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio AND contratos.IdColoniaL = CatColonia.IdColonia";
                    // str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion ";
                    // str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio where ";
                    // str = str + " where    (MovEscrituras.escimp = 0 or  MovEscrituras.escimp is null)"; 

                    if (clave_municipio != "" && clave_municipio != "0")
                    {
                        str = str + "  Lotes.IdMunicipio = " + clave_municipio;
                        if (clave_colonia != "" && clave_colonia != "0")
                            str = str + " and Lotes.idColonia = " + clave_colonia;

                        if (txtSeccion.Text != "")
                            str = str + " and Lotes.Seccion = '" + txtSeccion.Text + "'";

                        if (txtFila.Text != "")
                            str = str + "  Lotes.Fila='" + txtFila.Text + "'";

                        if (txtManzana.Text != "")
                            str = str + " and Lotes.manzana = '" + txtManzana.Text + "'";

                        if (txtLote.Text != "")
                            str = str + " and Lotes.lote='" + txtLote.Text + "'";
                    }
                    
                    cmd.CommandText = str;
                    cmd.CommandTimeout = 0;
                    con.Open();
                    try
                    {
                        if (cmd.ExecuteNonQuery() >= 1)
                        {
                            MessageBox.Show("Datos Guardados!! \nFilas afectadas:" + cmd.ExecuteNonQuery().ToString(), "Exito",MessageBoxButton.OK,MessageBoxImage.Information);
                           
                            try
                            {
                               ClsConfiguracion = new ClassConfiguracion();
                                ClsConfiguracion.Cargar_Datos();
                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                cmd.Connection = con;
                                con.Open();
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_usuario + ",'DatosEscrituras','Antecedentes','" + clave_municipio + clave_colonia+"','Actualización de Antecedentes', 'IdLote:" + clave_lote + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                            catch { }
                            textBox1.Text = "";
                            textBox2.Text = "";
                            textBox3.Text = "";
                            textBox4.Text = "";
                            textBox5.Text = "";
                            textBox6.Text = "";
                            txtFila.Text = "";
                            txtLote.Text = "";
                            txtManzana.Text = "";
                            txtSeccion.Text = "";
                            cbox_municipio.SelectedIndex = 0;
                            cbox_colonia.SelectedIndex = -1;
                        }
                        else
                        {
                            MessageBox.Show("No fue posible guardar los datos", "Error",MessageBoxButton.OK,MessageBoxImage.Error);
                        }
                    }
                    catch(Exception error) { MessageBox.Show(error.Message, "Error",MessageBoxButton.OK,MessageBoxImage.Error); }

                    con.Close();
                }
                else { MessageBox.Show("Por favor seleccione el municipio y la colonia", "Atencion",MessageBoxButton.OK,MessageBoxImage.Warning); }
            }

        }

        private void cmd_cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Visibility = Visibility.Visible;
            this.Close();

        }

       public void buscarAntecedentes()
       {
          
            // new System.Threading.Thread(Totales).Start();          
           try
          {

           
           SqlConnection con = new SqlConnection();
           con.ConnectionString = ClsConfiguracion.Cadena_conexion;
           SqlDataAdapter ad = new SqlDataAdapter();
           SqlCommand cmd = new SqlCommand();

           
                //string str = "select TOP(1) Lotes.idlote, Antecedentes.Decreto1,Antecedentes.Decreto2,Antecedentes.precio,Antecedentes.Plano, Antecedentes.Evidiccion ";
                //str = str + " from Antecedentes  inner join Lotes on Antecedentes.idLote=Lotes.idLote  INNER JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote INNER JOIN contratos on";
                //str = str + " contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS INNER JOIN ";
                //str = str + " solicitudes ON solicitudes.IdDelegacion = contratos.IdDelegacion AND solicitudes.IdPrograma = contratos.IdPrograma ";
                //str = str + " AND solicitudes.Folio = contratos.Folio INNER JOIN CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
                //str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio AND contratos.IdColoniaL = CatColonia.IdColonia";
                //str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion ";
                //str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio where ";

                string str = "select DISTINCT top(1)  Lotes.idlote, Antecedentes.Decreto1,Antecedentes.Decreto2, ";
                str = str + " Antecedentes.precio,Antecedentes.Plano, Antecedentes.Evidiccion, Antecedentes.ActaConstitutiva ";
                str = str + " FROM  Antecedentes INNER JOIN  Lotes ON Antecedentes.idlote=lotes.IdLote where";
             
              //  str = str + " inner join contratos on Lotes.IdMunicipio=contratos.IdMunicipioL and lotes.idcolonia=contratos.idColoniaL where ";
                //str = str + "FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion ";
                //str = str + " AND solicitudes.IdPrograma = contratos.IdPrograma AND solicitudes.Folio = contratos.Folio ";
                //str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN";
                //str = str + " Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato ";
                //str = str + " COLLATE Latin1_General_CI_AS INNER JOIN CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio ";
                //str = str + " AND Lotes.IdColonia = CatColonia.IdColonia and contratos.IdMunicipioL = CatColonia.IdMunicipio";
                //str = str + " AND contratos.IdColoniaL = CatColonia.IdColonia   INNER JOIN MovEscrituras ON Lotes.idLote = MovEscrituras.idlote ";
                //str = str + " and contratos.idlote=MovEscrituras.idlote INNER JOIN Antecedentes  on Antecedentes.idLote=Lotes.idLote  where ";
                if (clave_municipio != "" && clave_municipio != "0")
                {
                    str = str + "    Lotes.IdMunicipio = " + clave_municipio;
                }
                else
                {
                    MessageBox.Show("Especifique el Municipio", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (clave_colonia != "" && clave_colonia != "0")
                {
                    str = str + " and Lotes.idColonia = " + clave_colonia;
                    
                }
                else
                {
                    MessageBox.Show("Especifique La Colonia", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                  
                if (seccion != "")                    
                str = str + " and Lotes.Seccion = '" + seccion + "'";
                    
                if( fila != "")
                str = str + "  Lotes.Fila='" + fila + "'";

                if (manzana != "")
                str = str + " and Lotes.manzana = '" + manzana + "'";

                if (lote != "")
                    str = str + " and Lotes.lote='" + lote + "' ";
             //   }
              //  str = str + " AND DECRETO1!='NULL'";
                str = str + "  and Decreto1 is not null  order by Decreto1 ";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            con.Close();

           
            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                System.Data.DataRowView renglon;
                stpMensaje.Children.Remove(uc_image);
                ad.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    listviewEscrituras.ItemsSource = ds.Tables[0].DefaultView;
                    con.Close();
                    renglon = (System.Data.DataRowView)listviewEscrituras.Items[0];
                    clave_lote = renglon.Row.ItemArray[0].ToString();
                    textBox1.Text = renglon.Row.ItemArray[1].ToString();
                    textBox2.Text = renglon.Row.ItemArray[2].ToString();
                    textBox3.Text = renglon.Row.ItemArray[3].ToString();
                    textBox4.Text = renglon.Row.ItemArray[4].ToString();
                    textBox5.Text = renglon.Row.ItemArray[5].ToString();
                    textBox6.Text = renglon.Row.ItemArray[6].ToString();
                }
                else {
                    textBox1.Text="";
                    textBox2.Text="";
                    textBox3.Text="";
                    textBox4.Text="";
                    textBox5.Text="";
                    textBox6.Text = "";
                    MessageBox.Show("No se encontraron resultados");
                }

            });
            }
            catch (System.Exception ex)
            {              
                MessageBox.Show(ex.ToString());               
            }
        }



        private void cmdBuscar_Click(object sender, RoutedEventArgs e)
        {
           System.Data.DataRowView renglon;      
           renglon = (System.Data.DataRowView)cbox_colonia.SelectedItem;
           seccion = txtSeccion.Text;
           fila = txtFila.Text;
           manzana = txtManzana.Text;
           lote = txtLote.Text;
           try
           {
               clave_colonia = renglon.Row.ItemArray[1].ToString();
           }
           catch { }
           if (clave_municipio == "" || clave_municipio == "0")
           {
               cbox_municipio.Focus();
               MessageBox.Show("Seleccione el Municipio, porfavor", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
               return;
           }

           if (clave_colonia == "")
           {
               cbox_colonia.Focus();
               MessageBox.Show("Seleccione la Colonia, porfavor", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
               return;
           }
    
            this.stpMensaje.Children.Add(uc_image);            
            new System.Threading.Thread(buscarAntecedentes).Start();
            cargarRutaPlantilla();
          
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
                txtSeccion.Focus();
            }
        }

        private void txtSeccion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtFila.Focus();
            }
        }
        private void txtFila_KeyDown(object sender, KeyEventArgs e)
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
                cmdBuscar.Focus();
            }
        }

       
  

       


       

        
    }
}
