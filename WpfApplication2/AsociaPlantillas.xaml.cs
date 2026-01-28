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

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para AsociaPlantillas.xaml
    /// </summary>
    public partial class AsociaPlantillas : Window
    {

        private string clave_municipio;
        private string clave_colonia;
        public int claveUsuario = 0;

        public AsociaPlantillas()
        {
            InitializeComponent();
            clave_municipio = "0";
            clave_colonia = "0";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            opc_colonia.IsChecked = false;
            opc_manzana.IsChecked = false;
            txt_docmaestro.Text = "Examinar.......";

            //cargamos el combo de Municipios
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion);
            SqlCommand cmd = new SqlCommand("select idmunicipio, Municipio from municipios order by idmunicipio", con);           
            cmd.Connection = con;            
            SqlDataAdapter sqlDa = new SqlDataAdapter();           
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.DisplayMemberPath = "Municipio";
            cbox_municipio.SelectedValuePath = "idmunicipio";  
            opc_colonia_Checked(this, e);
            cbox_municipio.Focus();

            // Guardamos en logoperaciones que accesó a la ventana Asocia plantillas.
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
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wAsociaPlantilla','Varias','','Accesó a la ventana Asocia plantilla',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }

        private void cmd_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Cargamos el combo colonias de acuerdo al idmunicipio que escogio previamente.
            System.Data.DataRowView renglon;
            renglon = (System.Data.DataRowView)cbox_municipio.SelectedItem;
            clave_colonia = "";
           try
            {
                clave_municipio = cbox_municipio.SelectedValue.ToString();
            }
            catch { }
           
            if (clave_municipio != "0")
            {
                DataSet ds = new DataSet();
                SqlConnection con = new SqlConnection(((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion);
                SqlCommand cmd = new SqlCommand("select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , idcolonia  from Catcolonia where idmunicipio = " + clave_municipio + " order by Colonia", con);
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = cmd;
                sqlDa.Fill(ds);
                cbox_colonia.DataContext = ds.Tables[0].DefaultView;
                cbox_colonia.DisplayMemberPath = "Colonia";
                cbox_colonia.SelectedValuePath = "idcolonia"; 
            }

        }

        private void cmd_buscar_Click(object sender, RoutedEventArgs e)
        {
            //Abrimos un explordar para que el usuario pueda buscar el archivo .rtf que servirá de plantilla 
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.DefaultExt = ".rtf";
            dlg.Filter = "Plantillas maestras (.rtf)|*.rtf";
            Nullable<bool> result = dlg.ShowDialog();
            txt_docmaestro.Text = dlg.FileName.ToString();
        }

        private void cmd_salir_Click(object sender, RoutedEventArgs e)
        {// Boton que nos permite salir de la ventana "asocia plantilla" y que nos retorna a la pricipal (Impresion de Escrituras)
            ((Impresion)this.Owner).Cargar_Grid("0");
            this.Owner.Visibility = Visibility.Visible;
            this.Close();
        }

        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /*Evento que nos permite mostrar al usuario los lotes a los que se les puede asignar una plantilla
              de acuerdo al municipio y colonia que se haya seleccionado.*/
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            String str;
            System.Data.DataRowView renglon;
            renglon = (System.Data.DataRowView)cbox_colonia.SelectedItem;
            //clave_colonia  = renglon.Row.ItemArray[0].ToString();
            try
            {
                clave_colonia = cbox_colonia.SelectedValue.ToString();
            }
            catch { }

            if (clave_municipio == "")
            {
                cbox_municipio.Focus();
            }

            if (clave_colonia == "")
            {
                cbox_colonia.Focus();
            }

            //En esta seccion Identificamos si se especificó una manzana, al usuario se le mostrará un busquda de los lotes correspoendientes a ese municipio, colonia y manzana que especifico.
            if (txt_manzana.Text != "")
            {
                str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia + " and manzana ='" + txt_manzana.Text + "' ";
            }
            else
            {
                str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
            }
            
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
             cmd.Connection = con;
            DataSet ds = new DataSet();
            try
            {
             ad.Fill(ds);           
             listview1.DataContext = ds.Tables[0].DefaultView;
            }
            catch { }
            con.Close();
        }

        private void txt_manzana_KeyUp(object sender, KeyEventArgs e)
        {
            //Evento que se ejecuta al presionar la tecla"Enter" manda el Focus al Boton Buscar
            if (e.Key.ToString() == "Return")
            {
                cmd_buscar.Focus();
            }
        }

        private void txt_manzana_LostFocus(object sender, RoutedEventArgs e)
        {
            /*Evento que se ejecuta cuando el campo "manzana" pierde el focus  y muestra al usuario los lotes a los que se les 
              puede asignar una plantillade acuerdo al municipio y colonia  y manzana que se haya especificado.*/
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            if (clave_municipio == "")
            {
                cbox_municipio.Focus();
            }

            if (clave_colonia == "")
            {
              cbox_colonia.Focus();
            }

            if (txt_manzana.Text != "")
            {
                str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia + " and manzana ='" + txt_manzana.Text + "' ORDER BY MANZANA ASC, LOTE ASC ";
            }
            else
            {
                str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia + "' ORDER BY MANZANA ASC, LOTE ASC "; ;
            }

            cmd.CommandText = str;

            ad.SelectCommand = cmd;

            con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            DataSet ds = new DataSet();

            ad.Fill(ds);

            listview1.DataContext = ds.Tables[0].DefaultView;

            con.Close();
        }

        private void opc_colonia_Checked(object sender, RoutedEventArgs e)
        {
            //Oculta las opciones que no son necesarias que el usuario vea cuando la busqueda solo sera por colonia
            txt_manzana.Text = "";
            txt_manzana.Visibility = Visibility.Hidden;
            chk_todos.Visibility = Visibility.Hidden;
            listview1.Visibility = Visibility.Hidden;
            lblManzana.Visibility = Visibility.Hidden;
            listview1.Visibility = Visibility.Hidden;
            chk_todos.Visibility = Visibility.Hidden;
            opc_manzana.IsChecked = false;           

        }

        private void opc_manzana_Checked(object sender, RoutedEventArgs e)
        {
            //Muesta las opciones que el usuario pude utilizar si desea una busqueda más detallada por manzana.
            txt_manzana.Text = "";
            txt_manzana.Visibility = Visibility.Visible ;
            chk_todos.IsChecked = false;
            chk_todos.Visibility = Visibility.Visible ;
            listview1.Visibility = Visibility.Visible ;
            lblManzana.Visibility = Visibility.Visible;
            opc_colonia.IsChecked = false;
        }

        //private void cmd_asociar_Click(object sender, RoutedEventArgs e)
        //{
        //    string estaseleccionado = "";
        //    string stridlote = "";
        //    // si es toda la colonia, asignar a nivel de catcolonia 
        //    if (txt_manzana.IsVisible)
        //    {
        //        //es a nivel de lote individual, asignar el valor en la tabla lote

        //        // poner a cada idlote el valor del contratomaestro de escritura

        //        //se requiere un campo nuevo para ese dato
        //         System.Data.DataRowView renglon=null;
        //         for (int i = 0; i < listview1.Items.Count - 1; i++)
        //         {

        //             try
        //             {
        //                 renglon = (System.Data.DataRowView)listview1.Items[i];
        //             }
        //             catch
        //             { }
        //             estaseleccionado = renglon.Row.ItemArray[0].ToString();
                     
        //             if (estaseleccionado == "1")
        //             {
        //                 stridlote = renglon.Row.ItemArray[1].ToString();

        //                 SqlConnection con = new SqlConnection();
        //                 SqlCommand cmd = new SqlCommand();
        //                 String str;
        //                 con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
        //                 cmd.Connection = con;
        //                 str = "update Antecedentes set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idlote=" + stridlote;
        //                    cmd.CommandText = str;
        //                 con.Open();
        //                 if (cmd.ExecuteNonQuery() == 1)
        //                 {
        //                     try
        //                     {
        //                         ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        //                         ClsConfiguracion.Cargar_Datos();
        //                         con = new SqlConnection();
        //                         cmd = new SqlCommand();
        //                         con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //                         cmd.Connection = con;
        //                         con.Open();                                
        //                         str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'AsociaPlantillas','Antecedentes','" + stridlote + "','Asociación de plantilla', 'IdLote:" + stridlote + "')";
        //                         cmd.CommandText = str;
        //                         cmd.ExecuteNonQuery();
        //                         con.Close();
        //                     }
        //                     catch { }
        //                 }
        //                 con.Close();
        //             }

        //         }

        //        MessageBox.Show("Se asocio el documento maestro a la colonia", "Exito", MessageBoxButton.OK,MessageBoxImage.Information);
        //        //y borrar asignacion a nivel del lote???

        //        ((Impresion)this.Owner).Cargar_Grid("0");
        //        this.Owner.Visibility = Visibility.Visible;
        //        this.Close();
        //    }
        //    else
        //    {
        //        //es a nivel de colonia, asignar el valor en la tabla catcolonia


        //        SqlConnection con = new SqlConnection();
        //        SqlCommand cmd = new SqlCommand();
        //        String str;
        //        con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
        //        cmd.Connection = con;
        //        str = "update catcolonia set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
        //        cmd.CommandText = str;
        //        con.Open();
        //        if (cmd.ExecuteNonQuery() == 1)
        //        {
        //            try
        //            {
        //                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        //                ClsConfiguracion.Cargar_Datos();
        //                con = new SqlConnection();
        //                cmd = new SqlCommand();
        //                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //                cmd.Connection = con;
        //                con.Open();                        
        //                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'AsociaPlantillas','Antecedentes,CatColonia','" + stridlote + "','Asociación de plantilla', 'IdLote:" + stridlote + "')";
        //                cmd.CommandText = str;
        //                cmd.ExecuteNonQuery();
        //                con.Close();
        //            }
        //            catch { }
        //        }
        //        //cmd.ExecuteNonQuery().ToString();
        //        //con.Close();

        //        //str = "update PruebaCatColonia set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
        //        ////MessageBox.Show(str);
        //        //cmd.CommandText = str;
        //        //con.Open();
        //        //cmd.ExecuteNonQuery().ToString();
        //        //con.Close();

        //        MessageBox.Show("Se asocio el documento maestro a la colonia", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
        //        //y borrar asignacion a nivel del lote???

        //        ((Impresion)this.Owner).Cargar_Grid("0");
        //        this.Owner.Visibility = Visibility.Visible;
        //        this.Close();

        //    }

        //}

        private void cmd_asociar_Click(object sender, RoutedEventArgs e)
        {

            if (cbox_colonia.SelectedIndex == -1 || cbox_municipio.SelectedIndex == -1)
            {
                MessageBox.Show("No se ha seleccionado el municipio o la colonia. favor de verificar los datos");
                return;
            }
            
                if (txt_docmaestro.Text == "Examinar.......")
            {
                MessageBox.Show("No se ha seleccionado ninguna plantilla");
                    return;

            }
            Boolean entro = false;
            string estaseleccionado = "";
            string stridlote = "";
            // si es toda la colonia, asignar a nivel de catcolonia 
            if (txt_manzana.IsVisible)
            {
                //es a nivel de lote individual, asignar el valor en la tabla lote

                // poner a cada idlote el valor del contratomaestro de escritura

                //se requiere un campo nuevo para ese dato
                System.Data.DataRowView renglon = null;
                for (int i = 0; i < listview1.Items.Count - 1; i++)
                {


                    try
                    {
                        renglon = (System.Data.DataRowView)listview1.Items[i];
                    }
                    catch
                    { }
                    estaseleccionado = renglon.Row.ItemArray[0].ToString();

                    if (estaseleccionado == "1")
                    {

                        stridlote = renglon.Row.ItemArray[1].ToString();

                        SqlConnection con = new SqlConnection();
                        SqlCommand cmd = new SqlCommand();
                        String str;
                        con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        str = "update Antecedentes set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idlote=" + stridlote;
                        cmd.CommandText = str;
                        con.Open();
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            try
                            {
                                entro = true;
                                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                                ClsConfiguracion.Cargar_Datos();
                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                cmd.Connection = con;
                                con.Open();
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'AsociaPlantillas','Antecedentes','" + stridlote + "','Asociación de plantilla', 'IdLote:" + stridlote + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();

                                //y borrar asignacion a nivel del lote???
                            }
                            catch { }
                        }
                        con.Close();
                    }

                }
                if (entro == false)
                {
                    MessageBox.Show("No se ha seleccionado ningun registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    MessageBox.Show("Se asocio el documento maestro a la colonia", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                }




                ((Impresion)this.Owner).Cargar_Grid("0");
                this.Owner.Visibility = Visibility.Visible;
                this.Close();
            }
            else
            {
                //es a nivel de colonia, asignar el valor en la tabla catcolonia


                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                String str;
                con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                str = "update catcolonia set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
                cmd.CommandText = str;
                con.Open();
                if (cmd.ExecuteNonQuery() == 1)
                {
                    try
                    {
                        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();
                        con = new SqlConnection();
                        cmd = new SqlCommand();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'AsociaPlantillas','Antecedentes,CatColonia','" + stridlote + "','Asociación de plantilla', 'IdLote:" + stridlote + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                }
                //cmd.ExecuteNonQuery().ToString();
                //con.Close();

                //str = "update PruebaCatColonia set plantilladeescritura = '" + txt_docmaestro.Text + "' , FechaUltimaMod=GETDATE() where  idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
                ////MessageBox.Show(str);
                //cmd.CommandText = str;
                //con.Open();
                //cmd.ExecuteNonQuery().ToString();
                //con.Close();

                MessageBox.Show("Se asocio el documento maestro a la colonia", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                //y borrar asignacion a nivel del lote???

                ((Impresion)this.Owner).Cargar_Grid("0");
                this.Owner.Visibility = Visibility.Visible;
                this.Close();

            }

        }
        private void chk_todos_Checked(object sender, RoutedEventArgs e)
        {
            //Accion que permite seleccionar todos los lotes que aparecen en la tabla. 
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            String str;
                if (txt_manzana.Text != "")
                {
                    str = "SELECT    1 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia + " and manzana ='" + txt_manzana.Text + "' ";
                }
                else
                {
                    str = "SELECT    1 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
                }
    

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            listview1.DataContext = ds.Tables[0].DefaultView;
            con.Close();

        }
          
        private void chk_todos_Unchecked(object sender, RoutedEventArgs e)
        {
            //Accion que permite Deseleccionar todos los lotes que estaban seleccionados. 
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            String str;


               if (txt_manzana.Text != "")
                {
                    str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia + " and manzana ='" + txt_manzana.Text + "' ";
                }
                else
                {
                    str = "SELECT    0 as elegido, idlote, manzana, lote, contratomaestro from lotes where idmunicipio = " + clave_municipio + " and idcolonia = " + clave_colonia;
                }


            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = ((wMenu)this.Owner.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            listview1.DataContext = ds.Tables[0].DefaultView;
            con.Close();

        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Visibility = Visibility.Visible;
            this.Close();

        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            Window_Loaded(sender, e);
       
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
                opc_colonia.Focus();
            }
        }

  
    

       

       
    }




}
