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
using Microsoft.Win32;
using System.Data;
using System.Data.SqlClient;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para Configuracion.xaml
    /// </summary>
    public partial class Configuracion : Window
    {
        cVariablesGlobales cVariables = new cVariablesGlobales();
        ClassConfiguracion ClsConfiguracion;
        string operacion = "conexion";
        public int clave_empleado=0;

        public Configuracion()
        {
            InitializeComponent();
        }

        private void cmd_buscafolder_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.FolderBrowserDialog dlg = new System.Windows.Forms.FolderBrowserDialog();
            dlg.ShowNewFolderButton = false;
            dlg.ShowDialog();

 }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txt_server.Focus();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            txt_server.Text = ClsConfiguracion.nomserverEsc;
            txt_base.Text = ClsConfiguracion.nombaseEsc;

            //Guardamos en logOpraciones que el usuario acceso a la venatana De Configuración
            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'Configuración','Varias','','Accesó a la ventana configuración',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
                cargarDelegacion();
            }
            catch {

               
                txt_server.Focus();
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                txt_server.Text ="";
                txt_base.Text = "";
                //wLogin login = new wLogin();
                //login.Close();
            }

           
             

        }

     public   void cargarDelegacion()
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd = new SqlCommand("SELECT IDDELEGACION ,CASE WHEN IDDELEGACION=0 THEN 'ESTATAL'ELSE DELEGACION END DELEGACION  FROM DELEGACIONES WHERE TIPO=0 ORDER BY Delegacion", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);            
            cboxDelegacion.DataContext = ds.Tables[0].DefaultView;
            cboxDelegacion.DisplayMemberPath = "DELEGACION";
            cboxDelegacion.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
        }

        void llenarCampos()
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            string str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
 
           str = "select IdDelegacion,IpPrivada,CAST(NomInstancia as varchar)+ISNULL( CASE when NumPuerto>0 then  ','+CAST(NumPuerto as varchar) end,'') as NomInstancia ,CAST(NombreBD as varchar)as NombreBD from CatalogoDeVPN where IdDelegacion= '" + cboxDelegacion.SelectedValue + "' ";
            ///str = "select IdDelegacion,IpPrivada,NomInstancia,NombreBD from CatalogoDeVPN where IdDelegacion=" + cboxDelegacion.SelectedValue;
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            ad.Fill(ds);
            dgOpciones.ItemsSource = ds.Tables[0].DefaultView;
            System.Data.DataRowView renglon = (DataRowView)dgOpciones.Items[0];
            txt_server.Text = renglon.Row.ItemArray[1].ToString() + @"\" + renglon.Row.ItemArray[2].ToString().ToUpper();
            txt_base.Text = renglon.Row.ItemArray[3].ToString().ToUpper();
        }

        private void cmd_Grabar_Click(object sender, RoutedEventArgs e)
        {
            if (operacion == "conexion")
            {
                ClsConfiguracion.nomserverEsc = txt_server.Text;
                ClsConfiguracion.nombaseEsc = txt_base.Text;
                //ClsConfiguracion.rutaplantillas = txt_rutaplantillas.Text;
                //ClsConfiguracion.iddelegacion = (byte)((System.Data.DataRowView)cmb_Delegacion.SelectedItem).Row.ItemArray[0];
                ClsConfiguracion.Guardar_Datos();
                //Registry.SetValue(@"HKEY_CURRENT_USER\Software\Yahoo\Common", "NameKey", "NEW");
                MessageBox.Show("Los valores se guardaron en el registro de windows, el sistema se cerrara.", "Exito!", MessageBoxButton.OK, MessageBoxImage.Information);
                try
                {
                    this.Owner.Close();
                }
                catch { }
                this.Close();
            }
            else
            {
                
                string str;
                string texto_buscar = "";
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                if (txt_confirmacion.Password == "")
                {
                    MessageBox.Show("La nueva contraseña no puede ser tan corta", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {

                    if (txt_nueva.Password != txt_confirmacion.Password)
                    {
                        MessageBox.Show("La nueva contraseña y la confirmación no coinciden. Favor de verificar");
                        return;
                    }
                    
                    texto_buscar = txt_confirmacion.Password;
                    str = "update personal set password = '" + texto_buscar + "' where idempleado = " + clave_empleado + " "; //+ ((wMenu)this.Owner).clave_usuario + " ";
                    cmd.CommandText = str;
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    try
                    {
                        if ((int)cmd.ExecuteNonQuery() == 1)
                        {

                            try
                            {
                                ClsConfiguracion = new ClassConfiguracion();
                                ClsConfiguracion.Cargar_Datos();
                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                cmd.Connection = con;
                                con.Open();
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'Configuracion','Personal','" + clave_empleado + "','Cambio de contraseña', '" + texto_buscar + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                            catch { }
                            MessageBox.Show("Se cambio la contraseña para el usuario", "Exito!", MessageBoxButton.OK, MessageBoxImage.Information);
                            try
                            {
                                this.Owner.Close();
                            }
                            catch { }
                        }

                    }
                    catch
                    {
                        clave_empleado = 0;
                        MessageBox.Show("Ocurrio al tratar de cambiar la contraseña", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    con.Close();

                }
            }
        }

        private void cmd_Conectar_Click(object sender, RoutedEventArgs e)
        {
            
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=" + txt_server.Text + "; Initial Catalog=" + txt_base.Text + "; User ID=sa;Password=818t3m41t4vu;Trusted_Connection=False;Integrated Security=false";
            try
            {
                con.Open();
                con.Close();
                MessageBox.Show("Prueba de conexion realizada con exito", "Conexion Aceptada!",MessageBoxButton.OK, MessageBoxImage.Information);
                cmd_Grabar.IsEnabled = true;
                cmd_Grabar.Focus();
                
            }
           catch (Exception exc)
           {
                MessageBox.Show("Fallo la prueba de conexion; no existe la base de datos o el servidor rechazo la conexion." + String.Concat(exc.Message, exc.StackTrace), "Error de Conexion", MessageBoxButton.OK, MessageBoxImage.Error);
                txt_server.Text = ClsConfiguracion.nomserverEsc;
                txt_base.Text = ClsConfiguracion.nombaseEsc;
                cmd_Grabar.IsEnabled = false;
                
         }


        }

        private void txt_antigua_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // si es enter verificar si es correcta la contraseña
            if (e.Key.ToString() == "Return")
            {
                // si es correcta la contraseña habilitar los otros textbox
                e.Handled = true;
                int clave_empleado;
                string str;
                string texto_buscar = "";
                SqlConnection con = new SqlConnection();

                SqlCommand cmd = new SqlCommand();
                if (txt_antigua.Password == "")
                {
                    texto_buscar = "vacio";
                }
                else
                {
                    texto_buscar = txt_antigua.Password;
                }

                str = "SELECT isnull(idempleado,0) from personal where  password = '" + texto_buscar + "' and idempleado = " +cVariables.intIdClaveUsuario+ " ";//+ ((wMenu)this.Owner).clave_usuario + " ";
                cmd.CommandText = str;
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                try
                {
                    clave_empleado = (int)cmd.ExecuteScalar();
                }
                catch
                {
                    clave_empleado = 0;
                }

                con.Close();

                if (clave_empleado > 0)
                {
                    txt_nueva.IsEnabled = true;
                    txt_confirmacion.IsEnabled = true;
                    txt_nueva.Focus();
                }
                else
                {
                    txt_nueva.IsEnabled = false;
                    txt_confirmacion.IsEnabled = false;
                }
            }

        }

        private void txt_confirmacion_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // si es enter verificar que las contraseñas nuevas y de confirmacion coincidan
            if (e.Key.ToString() == "Return")
            {
                // si coinciden habilitar el boton de cambiar

                if (txt_confirmacion.Password ==txt_nueva.Password)
                    cmd_cambia_password.IsEnabled = true;
            }
        }

        private void cmd_cambia_password_Click(object sender, RoutedEventArgs e)
        {
            // proceder a cambiar la contraseña
 
        }

        private void txt_nueva_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key.ToString() == "Return")
            {
                // si coinciden habilitar el boton de cambiar

                txt_confirmacion.Focus ();
            }
        }

        private void cmdConexion_Click(object sender, RoutedEventArgs e)
        {
            operacion = "conexion";
            gboxConexion.Visibility = Visibility.Visible;
            gboxContraseña.Visibility = Visibility.Hidden;
            cmdConexion.IsEnabled = false;
            cmdContraseña.IsEnabled = true;
            
        }

        private void cmdContraseña_Click(object sender, RoutedEventArgs e)
        {
            operacion = "contraseña";
            gboxConexion.Visibility = Visibility.Hidden;
            gboxContraseña.Visibility = Visibility.Visible;
            txt_antigua.Focus();
            cmdConexion.IsEnabled =true;
            cmdContraseña.IsEnabled = false;
            cmd_cambia_password.Visibility = Visibility.Hidden;
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txt_server_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_base.Focus();
            }
        }

        private void txt_base_KeyDown(object sender, KeyEventArgs e)
        {
             if (e.Key == Key.Return)
            {
                cmdProbar.Focus();
            }
        }

        private void image1_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {

        }

        private void cboxDelegacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            llenarCampos();
        }
        

  

        
    }
}
