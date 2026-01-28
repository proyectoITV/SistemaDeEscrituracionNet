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
using System.Data.SqlClient;



using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Diagnostics;
using Ionic.Zip;
using WpfApplication2.CLASES;
using System.Threading;
using System.Windows.Navigation;


namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wLogin.xaml
    /// </summary>
    public partial class wLogin : Window
    {
        private string strValor;
        private string strPath;
        public string i_usuario, i_recordar;
        private RegistryKey regKeyAppRoot;
        string rutaActual;
        string rutaDescarga = @"C:\\Vivienda/Escrituracion/";
        ClassFtp classftp = new ClassFtp();
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        cVariablesGlobales cVariables = new cVariablesGlobales();
         ClassFunciones clsFunciones = new ClassFunciones();
         Double versionEstatal = 0;
      int clave_empleado=0;
      public wLogin()
        {
            InitializeComponent();
        }


      public void cerrarVivienda()
      { 
          // Reemplaza "NombreDelPrograma.exe" con el nombre real del proceso
        string processName = "itavu.exe"; 

        try
        {
            // Obtiene el proceso por su nombre
            Process[] processes = Process.GetProcessesByName(processName.Replace(".exe", ""));

            if (processes.Length > 0)
            {
                foreach (Process process in processes)
                {
                    // Intenta cerrar el proceso amigablemente primero (opcional, pero recomendado)
                    // process.CloseMainWindow(); // Envía un mensaje de cierre a la ventana principal
                    // process.WaitForExit(1000); // Espera un segundo para ver si se cerró solo

                    // Si no se cierra, fuerza el cierre usando taskkill
                    Process.Start("cmd.exe", "/c taskkill /F /IM itavu.exe /T");
                    Console.WriteLine("Proceso itavu.exe forzado a cerrar.");
                    MessageBox.Show("Para salvaguardar la integridad de la información el Sistema de Vivienda (ITAVU) se cerrara de manera automática.", "Aviso!", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                Console.WriteLine("El proceso itavu.exe no se encontró en ejecución.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cerrar el proceso:"+ex);
        }
      }


      private void cmd_IniciarSesion_Click(object sender, RoutedEventArgs e)
      {
          try
          {
              int permiso;
              string str;
              string texto_buscar = "";
              SqlConnection con = new SqlConnection();

              SqlCommand cmd = new SqlCommand();
              if (passContraseña.Password == "")
                  texto_buscar = "vacio";
              else
                  texto_buscar = passContraseña.Password;

              str = "SELECT isnull(idempleado,0) from personal where  UPPER(password) = UPPER('" + texto_buscar + "') and UPPER(nomusuario) = UPPER('" + txtUsuario.Text + "') and nivel>0 ";
              cmd.CommandText = str;
              ClsConfiguracion.Cargar_Datos();
              con.ConnectionString = ClsConfiguracion.Cadena_conexion;
              cmd.Connection = con;
              cmd.CommandTimeout = 0;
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
                  //llamar a Window1
                  str = "SELECT top 1 idactividad from privilegios where idpersonal = " + clave_empleado + " and idactividad in (37,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,165) and IdEstatus=0 and (FechaVencimiento > getdate() or FechaVencimiento is null) order by idactividad ";
                  cmd.CommandText = str;
                  con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                  cmd.Connection = con;
                  cmd.CommandTimeout = 0;
                  con.Open();
                  if (cmd.ExecuteScalar() == null)
                  { permiso = 0; }
                  else
                  {
                      permiso = (Int16)cmd.ExecuteScalar();
                  }
                  con.Close();
                  if ((permiso < 58 || permiso > 85) && permiso != 37)
                  {
                      MessageBox.Show("No tiene permisos para el modulo de Escrituracion");
                      this.Close();
                      return;
                  }
                  try
                  {
                      if (ChRecordarUsuario.IsChecked == true)
                      {
                          GuardarUsuarioRegEdit(txtUsuario.Text, "1");
                      }
                      else { GuardarUsuarioRegEdit(txtUsuario.Text, "0"); }
                  }
                  catch (Exception error) { MessageBox.Show(error.Message); }

                  try
                  {
                      con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                      cmd.Connection = con;

                      // Registrar las escrituras como empaquetada paqenv = 1
                      str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wLogin','No Aplica','" + Environment.MachineName + "','Acceso al modulo de Escrituracion',NULL)";
                      cmd.CommandText = str;
                      con.Open();

                      if (cmd.ExecuteNonQuery() == 1)
                      {
                          wMenu VentanaTrabajo = new wMenu();
                          //VentanaTrabajo.tipo_usuario = permiso;
                          VentanaTrabajo.Owner = this;

                          VentanaTrabajo.clave_usuario = clave_empleado;
                          VentanaTrabajo.ClsConfiguracion.Cargar_Datos();

                          VentanaTrabajo.Show();
                          this.Hide();
                          //cerrarVivienda();
                      }
                      con.Close();
                  }
                  catch (Exception error) { MessageBox.Show(error.Message); }

              }
              else
              {
                  MessageBox.Show("Datos Invalidos");
              }
          }
          catch (Exception err)
          {

              MessageBox.Show(err.Message);
              Configuracion confi = new Configuracion();
              this.Close();
              confi.Show();

          }
      }
        //private void cmd_IniciarSesion_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        int permiso;
        //        string str;
        //        string texto_buscar = "";
        //        SqlConnection con = new SqlConnection();

        //        SqlCommand cmd = new SqlCommand();
        //        if (passContraseña.Password == "")
        //            texto_buscar = "vacio";
        //        else
        //            texto_buscar = passContraseña.Password;

        //        str = "SELECT top 1 idactividad from privilegios where idpersonal = " + clave_empleado + " and idactividad in (37,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,165) and IdEstatus=0 and (FechaVencimiento > getdate() or FechaVencimiento is null) order by idactividad ";
        //        cmd.CommandText = str;
        //        ClsConfiguracion.Cargar_Datos();
        //        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //        cmd.Connection = con;
        //        cmd.CommandTimeout = 0;
        //        con.Open();
        //        try
        //        {
        //            clave_empleado = (int)cmd.ExecuteScalar();
        //        }
        //        catch
        //        {
        //            clave_empleado = 0;
        //        }

        //        con.Close();

        //        if (clave_empleado > 0)
        //        {
        //            //llamar a Window1
        //            str = "SELECT top 1 idactividad from privilegios where idpersonal = " + clave_empleado + " and idactividad in (37,58,59,60,61,62,63,64,65,66,67,68,69,70,71,72,73,74,75,76,77,78,79,80,81,82,83,84,85,86,87,165) order by idactividad ";
        //            cmd.CommandText = str;
        //            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //            cmd.Connection = con;
        //            cmd.CommandTimeout = 0;
        //            con.Open();
        //            if (cmd.ExecuteScalar() == null)
        //            { permiso = 0; }
        //            else
        //            { 
        //                permiso = (Int16)cmd.ExecuteScalar(); }
        //                con.Close();
        //                if ((permiso < 58 || permiso > 85) && permiso != 37)
        //                {
        //                    MessageBox.Show("No tiene permisos para el modulo de Escrituracion");
        //                    this.Close();
        //                    return;
        //                }
        //                try
        //                {
        //                    if (ChRecordarUsuario.IsChecked == true)
        //                    {
        //                        GuardarUsuarioRegEdit(txtUsuario.Text, "1");
        //                    }
        //                    else { GuardarUsuarioRegEdit(txtUsuario.Text, "0"); }
        //                }
        //                catch (Exception error) { MessageBox.Show(error.Message); }

        //                try
        //                {
        //                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //                cmd.Connection = con;
                        
        //                // Registrar las escrituras como empaquetada paqenv = 1
        //                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wLogin','No Aplica','" + Environment.MachineName + "','Acceso al modulo de Escrituracion',NULL)";
        //                cmd.CommandText = str;
        //                con.Open();
                    
        //                    if (cmd.ExecuteNonQuery() == 1)
        //                    {
        //                        wMenu VentanaTrabajo = new wMenu();
        //                        //VentanaTrabajo.tipo_usuario = permiso;
        //                        VentanaTrabajo.Owner = this;

        //                        VentanaTrabajo.clave_usuario = clave_empleado;
        //                        VentanaTrabajo.ClsConfiguracion.Cargar_Datos();

        //                        VentanaTrabajo.Show();
        //                        this.Hide();
        //                        //cerrarVivienda();
        //                    }
        //                    con.Close();
        //                }                      
        //                catch (Exception error) { MessageBox.Show(error.Message); }

        //        }
        //        else
        //        {
        //            MessageBox.Show("Datos Invalidos");
        //        }
        //    }
        //    catch (Exception err)
        //    {
               
        //        MessageBox.Show(err.Message);
        //        Configuracion confi= new Configuracion();
        //        this.Close();
        //        confi.Show();
              
        //    }
        //}

        private void ChRecordarUsuario_Checked(object sender, RoutedEventArgs e)
        {
            GuardarUsuarioRegEdit(txtUsuario.Text, "1");
        }

        private void ChRecordarUsuario_Unchecked(object sender, RoutedEventArgs e)
        {
            GuardarUsuarioRegEdit(txtUsuario.Text, "0");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            Cargar_Datos();
            if (i_recordar == "1" && i_usuario != "")
            {
                ChRecordarUsuario.IsChecked = true;
                txtUsuario.Text = i_usuario;
                passContraseña.Focus();
            }
            else
            {
                ChRecordarUsuario.IsChecked = false;
                txtUsuario.Focus();
            }
            ClsConfiguracion.Cargar_Datos();
            rutaActual = this.GetType().Assembly.Location;


           GuardarUsuarioRegEdit(txtUsuario.Text, "0"); 
           this.txbServidor.Text = ClsConfiguracion.nomserverEsc.ToUpper();
          this.txbBaseDatos.Text = ClsConfiguracion.nombaseEsc.ToUpper();

         // ValidarVersion();
      //new System.Threading.Thread(DescargarVersion).Start();

        //this.Show();   
          
        }
        public void GuardarUsuarioRegEdit(string usuario, string recordar)
        {

            // Abrimos la clave del registro con la que queremos trabajar
            RegistryKey rk1 = Registry.CurrentUser;
            RegistryKey rk3 = Registry.CurrentUser;
            //Trabajando con claves:


            rk1 = rk1.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\Usuario", true);

            // Si devuelve null es que la clave no existe
            if (rk1 == null)
            {

                rk1 = Registry.CurrentUser.CreateSubKey("Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Usuario");
                RegistryKey rk2 = Registry.CurrentUser;
                rk2 = rk2.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\Usuario", true);
                rk2.SetValue("Usuario", usuario);
                rk2 = rk2.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\Recordar", true);
                rk2.SetValue("Recordar", recordar);
            }
            else {
                rk1.SetValue("Usuario", usuario);
                rk1.SetValue("Recordar", recordar);
            }

            rk3 = rk3.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\Conexion", true);
           
            if (rk3.ValueCount == 0)
            {
                string nombase = ClsConfiguracion.nombase.ToUpper();
                string nomserver = ClsConfiguracion.nomserver.ToUpper();

                rk3 = Registry.CurrentUser.CreateSubKey("Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Conexion");
               // rk3 = Registry.CurrentUser.CreateSubKey("Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\NomServer");

                RegistryKey rk4 = Registry.CurrentUser;
                rk4 = rk4.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\NomBase", true);
                RegistryKey rk5 = Registry.CurrentUser;
                rk5 = rk5.OpenSubKey(@"Software\VB and VBA Program Settings\ITAVU\Mod_Esc\NomServer", true);
                rk3.SetValue("NomBase", nombase);
                rk3.SetValue("NomServer", nomserver);
                ClsConfiguracion.nomserverEsc = nomserver;
                ClsConfiguracion.nombaseEsc = nombase;
            }
            else {
                string nombase = ClsConfiguracion.nombaseEsc.ToUpper();
                string nomserver = ClsConfiguracion.nomserverEsc.ToUpper();
                rk3.SetValue("NomBase", nombase);
                rk3.SetValue("NomServer", nomserver);
            }


           



        }

        public void Cargar_Datos()
        {

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Usuario";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("Usuario");
            i_usuario = strValor;

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Usuario";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("Recordar");
            i_recordar = strValor;

            if (i_recordar == "1" && i_usuario != "")
            {
                ChRecordarUsuario.IsChecked = true;
                txtUsuario.Text = i_usuario;
                passContraseña.Focus();
            }
            else
            {
                ChRecordarUsuario.IsChecked = false;
                txtUsuario.Focus();
            }
        }

        private void passContraseña_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                ChRecordarUsuario.Focus();
            }
        }

        private void ChRecordarUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_IniciarSesion.Focus();
            }

        }

        private void txtUsuario_GotFocus(object sender, RoutedEventArgs e)
        {
            txtUsuario.Background = Brushes.White; ;
        }




        
    

        //public void ValidarVersion()
        //{
        //    double versionBD = 0;
        //    string str;
        //    SqlConnection con = new SqlConnection();
        //    SqlCommand cmd = new SqlCommand();
        //    str = "SELECT VersionEsc from Version";
        //    cmd.CommandText = str;
        //    ClsConfiguracion.Cargar_Datos();
        //    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //    cmd.Connection = con;
        //    con.Open();
        //    try
        //    {
        //        if (cmd.ExecuteScalar() == null || cmd.ExecuteScalar().ToString() == "")
        //        { versionBD = 0; }
        //        else
        //        { versionBD = Convert.ToDouble(cmd.ExecuteScalar()); }

        //    }
        //    catch
        //    {
        //        string query = "IF EXISTS (select * FROM INFORMATION_SCHEMA.COLUMNS AS c1 ";
        //        query = query + " where c1.column_name LIKE '%VersionEsc%' and c1.table_name LIKE '%Version%')";
        //        query = query + " BEGIN PRINT 'El objeto existe'  END  ELSE BEGIN  alter table Version add VersionEsc varchar(50) END";
        //        ExecuteSQL(query, con);
        //    }

        //    con.Close();
        //    string[] versiones = new string[2];

        //    versiones = classftp.LeerArchivo(@"C:\Vivienda\Escrituracion\"+"VModulo.txt");
        //    if (Convert.ToDouble(versiones[0]) > Convert.ToDouble(txbVersion.Text))
        //    {
        //       // classftp.EliminarArchivo(rutaDescarga + "UpdateEsc.zip");
        //       // this.Hide();
        //        MessageBox.Show("Existe una nueva versión del Modulo de Escrituracion. \nVersion Actual:  " + txbVersion.Text + "\nVersion Disponible: " + versiones[0]+"\n\nFavor de realizar la  descarga del exe correspondiente. ", "Actualizacion", MessageBoxButton.OK, MessageBoxImage.Information);

        //        cmd_IniciarSesion.IsEnabled = false;
        //    //if (classftp.Download(rutaDescarga, "UpdateEsc.exe") == true)
        //    //{                  
        //    //        Process miProceso;
        //    //        miProceso = Process.Start(@"C:\\Vivienda/Escrituracion/UpdateEsc.exe");
        //    //        TerminarProceso();
        //    //        miProceso.WaitForExit();
        //    //        miProceso = Process.Start(rutaActual);
                    
        //    //}
        //    }
        //    if (Convert.ToDouble(versiones[1]) > Convert.ToDouble(versionBD))
        //    {
        //        if (classftp.Download(rutaDescarga, "ModificacionesBDEsc.sql") == true)
        //        {
        //            if (ActualizarBase() == true)
        //            {

        //                str = "update Version SET VersionEsc='" + versiones[1] + "'";
        //                cmd.CommandText = str;
        //                con.Open();
        //                cmd.ExecuteNonQuery();
        //                con.Close();

        //            }
        //        }

        //    }

          

        // }


        public void ValidarVersion()
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter ad = new SqlDataAdapter();
                DataSet ds = new DataSet();
                string str;
                string strServer = "";
               
                strServer = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(0));


                if (strServer != "")
                {

                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                   
                    str = "VersionEsc from";
                    str = str + strServer + ".dbo.Version";

                    cmd.CommandText = "select " + str;

                    con.Open();
                    try
                    {
                        if (cmd.ExecuteScalar() == null || cmd.ExecuteScalar().ToString() == "")
                        { versionEstatal = 0; }
                        else
                        { versionEstatal = Convert.ToDouble(cmd.ExecuteScalar()); }


                        if (Convert.ToDouble(versionEstatal) > Convert.ToDouble(txbVersion.Text))
                        {
                            // classftp.EliminarArchivo(rutaDescarga + "UpdateEsc.zip");
                            // this.Hide();
                            MessageBox.Show("Existe una nueva versión del Modulo de Escrituracion. \nVersion Actual:  " + txbVersion.Text + "\nVersion Disponible: " + versionEstatal + "\n\nFavor de realizar la  descarga del exe correspondiente. ", "Actualizacion", MessageBoxButton.OK, MessageBoxImage.Information);

                            cmd_IniciarSesion.IsEnabled = false;

                        }
                        if (Convert.ToDouble(versionEstatal) == Convert.ToDouble(txbVersion.Text))
                        {



                            str = "update Version SET VersionEsc='" + versionEstatal + "'";
                            cmd.CommandText = str;
                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();




                        }
                    }

                    catch
                    {
                        //string query = "IF EXISTS (select * FROM INFORMATION_SCHEMA.COLUMNS AS c1 ";
                        //query = query + " where c1.column_name LIKE '%VersionEsc%' and c1.table_name LIKE '%Version%')";
                        //query = query + " BEGIN PRINT 'El objeto existe'  END  ELSE BEGIN  alter table Version add VersionEsc varchar(50) END";
                        //ExecuteSQL(query, con);
                    }
                    con.Close();
                   
                }
            
           



        }

       
        public Boolean ActualizarBase()
        {
            Boolean actualizacion = false;
            SqlDataReader dataReader = null;
            SqlConnection conection = new SqlConnection(ClsConfiguracion.Cadena_conexion);

            FileInfo file = new FileInfo(@"C:\\Vivienda/Escrituracion/ModificacionesBDEsc.sql");


            string script = file.OpenText().ReadToEnd();
            Regex regex = new Regex(@"\bGO\b", RegexOptions.IgnoreCase);

            foreach (string sqlcommand in regex.Split(script))
            {


                try
                {

                    conection.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    conection.Open();
                    ExecuteSQL(sqlcommand, conection);

                    actualizacion = true;
                    conection.Close();
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message, "ScriptEjecutor-Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    actualizacion = false;

                }
                finally
                {
                    if (conection != null)
                    {
                        conection.Close();
                    }

                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                }
            }

            return actualizacion;
        }
        public static void ExecuteSQL(string query, SqlConnection conection)
        {
            SqlCommand comando;

            SqlDataReader dataReader = null;
            try
            {
                comando = conection.CreateCommand();
                comando.CommandType = CommandType.Text;
                comando.CommandText = query;

                if (dataReader != null)
                {
                    dataReader.Close();
                }

                dataReader = comando.ExecuteReader();

            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public void TerminarProceso()
        {
            foreach (Process proceso in Process.GetProcesses())
            {

                if (proceso.ProcessName == "WpfApplication2.vshost" || proceso.ProcessName == "WpfApplication2")
                {
    
                    proceso.Kill();

                }

            }
        }

    public Boolean DescromprimirZip(string ArchivoZip, string RutaGuardar)
        {
            try
            {
                using (ZipFile zip = ZipFile.Read(ArchivoZip))
                {
                    classftp.EliminarArchivo(rutaDescarga + "UpdateEsc.Exe");
                  
                    zip.ExtractAll(RutaGuardar);
                    zip.Dispose();

                }

                return true;
            }
            catch
            {
                return false;

            }

        }
    public void DescargarVersion()
    {
        this.Dispatcher.Invoke((ThreadStart)delegate
                 {
                      try
                      {
                          

                          classftp.EliminarArchivo(rutaDescarga + "VModulo.txt");
                         ///classftp.EliminarArchivo(rutaDescarga + "ModificacionesBDEsc.sql");
                          if (classftp.Download(rutaDescarga, "VModulo.txt") == true)
                          {

                              ValidarVersion();
                          }



                      }
                      catch (Exception ex) 
                      { MessageBox.Show(ex.Message, "Error"); 
                      }
                  });
    }

    private void cmdCancelar_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void hlinkConfiguracion_Click(object sender, RoutedEventArgs e)
    {
        Configuracion clsConfiguracion = new Configuracion();
       
        clsConfiguracion.Owner = this;
        //this.Hide();
        clsConfiguracion.Show();
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
     
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri));
        e.Handled = true;
    }

    
    }
}
