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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;

using System.Windows.Forms.Integration;



namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wCapturaDato.xaml
    /// </summary>
    public partial class wCapturaDato : Window
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        public string strNumContrato = "";
        public string strNumEscritura = "";
        public int clave_usuario = 0;
        int numMov = 0;
        int idtipoMov = 0;
         public string NombrePersonal = "";
         byte[] imageData = null;
        


        public wCapturaDato()
        {
            InitializeComponent();
        }
      
        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        void cargarDatosMovimiento()
        {

            
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                
            cmd.Connection = con;
            string str;
            str = "SP_EdoCuentaContrato";
            cmd.CommandType = CommandType.StoredProcedure;
            

            cmd.Parameters.Add(new SqlParameter("numcontrato", strNumContrato));
            cmd.Parameters.Add(new SqlParameter("numMov", Convert.ToInt32(txtIdMov.Text)));


            SqlParameter OutputParam = new SqlParameter("@secuencia", SqlDbType.Int);
            OutputParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(OutputParam);

            SqlParameter OutputParam1 = new SqlParameter("@descripcion", SqlDbType.VarChar, 50);
            OutputParam1.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(OutputParam1);

            SqlParameter OutputParam2 = new SqlParameter("@desc_movimiento", SqlDbType.VarChar, 50);
            OutputParam2.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(OutputParam2);

            SqlParameter OutputParam3 = new SqlParameter("@idtipoMov", SqlDbType.Int);
            OutputParam3.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(OutputParam3);
          
         
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
                        
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            try
            {

                txtMovimiento.Text = cmd.Parameters["@descripcion"].Value.ToString();
                numMov = (int)cmd.Parameters["@secuencia"].Value;
                idtipoMov = (int)cmd.Parameters["@idtipoMov"].Value;
                txtObservaciones.Text = "";
            }
            catch 
            {
                MessageBox.Show("Favor de verificar el número de movimiento, no se han encontrado resultados", "Aviso",MessageBoxButton.OKCancel,MessageBoxImage.Warning);
                txtIdMov.Text = "";
                txtObservaciones.Text = "";
                txtMovimiento.Text = "";
                txtIdMov.Focus();
            }

            con.Close();

            
        }


        void CancelarRegistroDetalles(int id, string numescritura)
        {

            //se intenta una conexion




            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
            string str;

            str = " Update  AclaracionesFinancieras set Cancelado=1 where NumEscritura='" + numescritura + "' and Id=" + id;

            cmd.CommandText = str;
            //if (nombreoficial != "SIN_NOMBRE_OFICIAL")


            con.Open();
            if (cmd.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Registro Cancelado", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                txtIdMov.Text = "";
                txtObservaciones.Text = "";
                txtMovimiento.Text = "";
              
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_usuario + ",'wCapturaDato','AclaracionesFinancieras','" + strNumContrato + "','Cancelo aclaraacion financiera',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }

                cargarDetalles();
            }
            con.Close();



        }
        void InsertDetalles()
        {
          
            //se intenta una conexion



            if (txtObservaciones.Text == "" || (txtObservaciones.Text.Length<5))
            {
                MessageBox.Show("No se han especificado las observaciones", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);               
                return;
            }
            if (txtMovimiento.Text == "" || (txtMovimiento.Text.Length < 4))
            {
                MessageBox.Show("Favor de verificar el número de movimiento, la descripción no pude estar vacía", "Aviso", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                txtIdMov.Text = "";
                txtObservaciones.Text = "";
                txtMovimiento.Text = "";
                return;
            }
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
            string str;

            str = " Insert Into AclaracionesFinancieras(Origen,IdDelegacion,NumEscritura,Consecutivo,NumMov,IdTipoMov,Observaciones,IdEmpCrea,FechaCaptura,NumContrato) values('E'," + Convert.ToByte(strNumEscritura.Substring(0, 2)) + ", '" + strNumEscritura + "',0," + numMov + "," + idtipoMov + "," + "'" + txtObservaciones.Text + "'," + clave_usuario + ",getdate(),'"+strNumContrato+"') ";

            cmd.CommandText = str;
    


            con.Open();
            if (cmd.ExecuteNonQuery() == 1) 
            {
                MessageBox.Show("Observacion Agregada", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                txtIdMov.Text = "";
                txtObservaciones.Text = "";
                txtMovimiento.Text = "";
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_usuario + ",'wCapturaDato','AclaracionesFinancieras','" + strNumContrato + "','Agregó aclaraacion financiera',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
            }
            con.Close();



        }

        void cargarDetalles()
        {
             SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

          cmd.Connection = con;
          string str;
          str = " SELECT AclaracionesFinancieras.Id,AclaracionesFinancieras.NumEscritura, AclaracionesFinancieras.NumMov, UPPER(DescripcionMovimiento.DescripcionMovimiento) AS Movimiento,";
          str=str+" UPPER(ISNULL(PERSONAL.Nombre,'') + ' ' + ISNULL(PERSONAL.Paterno,'') + ' ' + ISNULL(PERSONAL.Materno,'')) AS Nombre";
          str = str + ",AclaracionesFinancieras.FechaCaptura, AclaracionesFinancieras.Observaciones FROM AclaracionesFinancieras INNER JOIN DescripcionMovimiento ON AclaracionesFinancieras.IdTipoMov=DescripcionMovimiento.idTipoMov ";
          str = str + " INNER JOIN PERSONAL ON PERSONAL.IdEmpleado=AclaracionesFinancieras.IdEmpCrea  WHERE NumEscritura='" + strNumEscritura + "'and Cancelado=0 ORDER BY AclaracionesFinancieras.NumMov ASC";
          cmd.CommandText = str;
          ad.SelectCommand = cmd;
          DataSet ds = new DataSet();
          ad.Fill(ds);
          dgDetalle.DataContext = ds.Tables[0].DefaultView;        
          con.Close();




        }

         void localizar(string numeroMov)
        {
            Boolean encontrado;
            System.Data.DataRowView renglon;
            int indice;
            string numMov = "";
            if (numeroMov != "")
            //recorrer la lista hasta localizar la clave del tramite de escritura
            {

                indice = 0;
                encontrado = false;

                while (indice < dgDetalle.Items.Count-1)
                {
                    try
                    {
                        renglon = (System.Data.DataRowView)dgDetalle.Items[indice];


                        numMov = renglon.Row.ItemArray[1].ToString();

                        if (numMov.Trim() == numeroMov.Trim())
                        {
                            dgDetalle.SelectedIndex = indice;
                            indice = dgDetalle.Items.Count + 1;
                            encontrado = true;
                        }
                        else
                        {
                            indice = indice + 1;
                        }
                    }
                     catch{}



                }

                if (encontrado)
                {
                 
                    MessageBox.Show("Movimiento ya agregado!!!...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;

                }
                else
                {
                    cargarDatosMovimiento();
                }


            }
            else { }
        }
       
         
        
        private void txtIdMov_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                localizar(txtIdMov.Text);
                txtObservaciones.Focus();
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtIdMov.Focus();
            cargarDetalles();
            txbCondiciones.Text = "Se hace de su conocimiento que es usted patrimonialmente responsable, y responderá civilmente por los daños y perjuicios ocasionados en caso de que exista un uso indebido de las facultades otorgadas por el ITAVU.";
        }

        private void cmdAgregar_Click(object sender, RoutedEventArgs e)
        {
            InsertDetalles();
            cargarDetalles();
        }

       

        private void txtMovimiento_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtObservaciones.Focus();
            }
        }

        private void txtObservaciones_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmdAgregar.Focus();
            }
        }

        private void cmdAgregar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                InsertDetalles();
                cargarDetalles();
            }
        }

        private void cmd_Ingresa_Click(object sender, RoutedEventArgs e)
        {
            ((wSeguimiento)this.Owner).ObservacionesFinanzas = txt_Observaciones.Text;
            
            ((wSeguimiento)this.Owner).Autorizacion_Finanzas();
            this.Close();
        }

        private void dgDetalle_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            int id = 0;
            try
            {
                if (dgDetalle.SelectedItem == null)
                    return;
                DataRowView dr = dgDetalle.SelectedItem as DataRowView;
                DataRow dr1 = dr.Row;
                id = Convert.ToInt16(dr1.ItemArray[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            if (MessageBox.Show("¿Esta seguro de Cancelar el registro?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                CancelarRegistroDetalles(id, strNumEscritura);
            }
            else { return; }
        }

        private void cmdArchivo_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();

 System.IO.Stream stream;
            // dialogo para cargar la imagen
            Microsoft.Win32.OpenFileDialog openDialog = new Microsoft.Win32.OpenFileDialog();

            // Abrir el cuadro de dialogo para cargar una imagen de un archivo
            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    if ((stream = openDialog.OpenFile()) != null)
                    {
                        using (stream)
                        {                            
                             imageData = new byte[stream.Length];
                            //Leer la imagen en un array de bytes
                            stream.Read(imageData, 0, (int)stream.Length);
                           
                        }
                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error: No se puede subir la imagen " + ex.Message);
                }
            }
        
        }
    }
}
