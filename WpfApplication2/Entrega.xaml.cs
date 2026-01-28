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
using System.Windows.Xps;
using System.IO;
using Microsoft.Win32;
using System.Windows.Xps.Packaging;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para Entrega.xaml
    /// </summary>
    public partial class Entrega : Window
    {

        public ClassSeguimiento ClsSeguimiento;
        public string dato_capturado;
        ClassConfiguracion ClsConfiguracion;       
        double idlote;
        string  accion;
        public int claveUsuario;
        public string cadenaConexion;
        public int tipoUsuario;

        public Entrega()
        {
            dato_capturado = "";
            InitializeComponent();
            ClsSeguimiento = new ClassSeguimiento();
            cmd_imprimir.IsEnabled = false;
            cmd_RegistrarEntrega.IsEnabled = false;
            cmd_CancelarEntregaEsc.IsEnabled = false;
        }

  

        public void limpiarDatos()
     {
         txtNumcontrato.Text = "";
         txt_nombre.Text = "";
         txtMunicipio.Text = "";
         txt_colonia.Text = "";
         txt_finca.Text = "";
         txt_manzana.Text = "";
         txt_lote.Text = "";
         txt_superficie.Text = "";
         txtNombreRecibe.Text = "";
         txtNumCredencial.Text = "";
         txtNumEscritura.Text = "";
         lblMensaje.Content = "";
         txtImprimir.Text = "Imprimir";
         txtFormato.Text = "Formato";
     }

        public Boolean validarEntrega()
        {
            int res;
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();


            str = "SP_ValidarEntregaEscritura";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@NumeroEscritura", txtNumEscritura.Text));
            cmd.Parameters.Add("@resultado", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@accion", SqlDbType.VarChar, 80).Direction = ParameterDirection.Output;
            cmd.CommandText = str;







            ad.SelectCommand = cmd;
            //valor devuelto             
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            res = (int)cmd.Parameters["@resultado"].Value;
            accion = (string)cmd.Parameters["@accion"].Value;
            con.Close();
            if (res == 0)
            {
                return false;
            }
            else
            {
                return true;
            }




        }

        private void cmd_Volver_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Visibility = Visibility.Visible;
            this.Close();

        }

        private void cmd_Buscar_Click(object sender, RoutedEventArgs e)
        {
            txtImprimir.Text = "Imprimir";
            txtFormato.Text = "Formato";
            lblMensaje.Content = "";
            lblMensaje.Visibility = Visibility.Hidden;

            // limpiarDatos();
            string clave_contrato;

            System.Data.DataRowView renglon;
            if (txtNumcontrato.Text == "") { txtNumcontrato.Text = ""; }
            clave_contrato = txtNumcontrato.Text;


            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            SqlDataAdapter ad = new SqlDataAdapter();


            str = "SP_EntregaEscritura";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", txtNumcontrato.Text));
            cmd.Parameters.Add(new SqlParameter("@NumeroEscritura", txtNumEscritura.Text));
            cmd.CommandTimeout = 0;
            cmd.CommandText = str;



            ad.SelectCommand = cmd;


            DataSet ds = new DataSet();

            ad.Fill(ds);

            listViewPuente.DataContext = ds.Tables[0].DefaultView;


            con.Close();

            try
            {
                renglon = (System.Data.DataRowView)listViewPuente.Items[0];

                txt_nombre.Text = renglon.Row.ItemArray[0].ToString();


                txtMunicipio.Text = renglon.Row.ItemArray[2].ToString();
                txt_colonia.Text = renglon.Row.ItemArray[3].ToString();
                txt_manzana.Text = renglon.Row.ItemArray[4].ToString();
                txt_lote.Text = renglon.Row.ItemArray[5].ToString();
                txt_superficie.Text = renglon.Row.ItemArray[6].ToString();

                txtNumcontrato.Text = renglon.Row.ItemArray[7].ToString().Trim();
                txt_finca.Text = renglon.Row.ItemArray[8].ToString().Trim();
                txtNumEscritura.Text = renglon.Row.ItemArray[9].ToString().Trim();
                idlote = Convert.ToDouble(renglon.Row.ItemArray[12].ToString());



                if (renglon.Row.ItemArray[14].ToString() != "")
                {
                    txtNombreRecibe.Text = renglon.Row.ItemArray[14].ToString();
                }
                else
                {
                    txtNombreRecibe.Text = renglon.Row.ItemArray[0].ToString();
                }


                if (renglon.Row.ItemArray[13].ToString() != "")
                {
                    txtNumCredencial.Text = renglon.Row.ItemArray[13].ToString();
                }
                else
                {
                    txtNumCredencial.Text = "";
                }



                if (validarEntrega() == false)
                {
                    MessageBox.Show("No se puede registrar la entrega de escritura, favor de verificar el seguimiento: " + accion, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    lblMensaje.Content= accion.ToUpper();
                    lblMensaje.ToString().ToUpper();
                    lblMensaje.Visibility = Visibility.Visible;
                    cmd_RegistrarEntrega.IsEnabled = false;
                    cmd_imprimir.IsEnabled = false;
                    if (accion == "La Escritura ya fue entregada")
                    {
                        cmd_imprimir.IsEnabled = true;
                        txtImprimir.Text = "Volver a";
                        txtFormato.Text = "Imprimir";
                        cmd_CancelarEntregaEsc.IsEnabled = true;
                    }
                    return;
                }
                else
                {
                    cmd_RegistrarEntrega.IsEnabled = true;
                    // cmd_imprimir.IsEnabled = true; // se habilita para evento

                }



                if (renglon.Row.ItemArray[10].ToString() == "1")
                {
                    cmd_RegistrarEntrega.IsEnabled = false;
                    cmd_CancelarEntregaEsc.IsEnabled = false;

                }
                else
                {
                    cmd_RegistrarEntrega.IsEnabled = true;

                }
                //textBox8.Text = renglon.Row.ItemArray[7].ToString();
                //textBox9.Text = renglon.Row.ItemArray[8].ToString();
                //textBox10.Text = renglon.Row.ItemArray[9].ToString();

            }
            catch
            {
                //MessageBox.Show("No se obtuvieron resultados..Favor de verificar los datos!!", "Error");
            }

        }
        //private void cmd_Buscar_Click(object sender, RoutedEventArgs e)
        //{
        //    txtImprimir.Text = "Imprimir";
        //    txtFormato.Text = "Formato";
        //    lblMensaje.Content ="";
        //    lblMensaje.Visibility = Visibility.Hidden;

        //   // limpiarDatos();
        //    string clave_contrato;

        //    System.Data.DataRowView renglon;
        //    if (txtNumcontrato.Text == "") { txtNumcontrato.Text = ""; }
        //    clave_contrato = txtNumcontrato.Text;
           
            
        //    SqlConnection con = new SqlConnection();

        //    SqlCommand cmd = new SqlCommand();

        //    String str;

        //    con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;

        //    cmd.Connection = con;

        //    SqlDataAdapter ad = new SqlDataAdapter();

            
        //    str = "SP_EntregaEscritura";
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add(new SqlParameter("@NumeroContrato", txtNumcontrato.Text));
        //    cmd.Parameters.Add(new SqlParameter("@NumeroEscritura", txtNumEscritura.Text));
        //    cmd.CommandTimeout = 0;
        //    cmd.CommandText = str;

            

        //    ad.SelectCommand = cmd;


        //    DataSet ds = new DataSet();

        //    ad.Fill(ds);

        //    listViewPuente.DataContext = ds.Tables[0].DefaultView;


        //    con.Close();

        //    try
        //    {
        //        renglon = (System.Data.DataRowView)listViewPuente.Items[0];

        //        txt_nombre.Text = renglon.Row.ItemArray[0].ToString();              
              

        //        txtMunicipio.Text = renglon.Row.ItemArray[2].ToString();
        //        txt_colonia.Text = renglon.Row.ItemArray[3].ToString();
        //        txt_manzana.Text = renglon.Row.ItemArray[4].ToString();
        //        txt_lote.Text = renglon.Row.ItemArray[5].ToString();
        //        txt_superficie.Text = renglon.Row.ItemArray[6].ToString();
               
        //        txtNumcontrato.Text = renglon.Row.ItemArray[7].ToString().Trim();
        //        txt_finca.Text = renglon.Row.ItemArray[8].ToString().Trim();
        //        txtNumEscritura.Text = renglon.Row.ItemArray[9].ToString().Trim();
        //        idlote = Convert.ToDouble(renglon.Row.ItemArray[12].ToString());



        //        if (renglon.Row.ItemArray[14].ToString() != "")
        //        {
        //            txtNombreRecibe.Text = renglon.Row.ItemArray[14].ToString();
        //        }
        //        else
        //        { 
        //            txtNombreRecibe.Text = renglon.Row.ItemArray[0].ToString();
        //        }


        //        if (renglon.Row.ItemArray[13].ToString() != "")
        //        {
        //            txtNumCredencial.Text = renglon.Row.ItemArray[13].ToString();
        //        }
        //        else
        //        {
        //            txtNumCredencial.Text = "";
        //        }



        //        if (validarEntrega() == false)
        //        {
        //            MessageBox.Show("No se puede registrar la entrega de escritura, favor de verificar el seguimiento","Aviso",MessageBoxButton.OK,MessageBoxImage.Error);
        //            lblMensaje.Content = accion;
        //            lblMensaje.Visibility = Visibility.Visible;
        //            cmd_RegistrarEntrega.IsEnabled = false;
        //            cmd_imprimir.IsEnabled = false;
        //            if (accion == "La Escritura ya fue entregada")
        //            {
        //                cmd_imprimir.IsEnabled = true;
        //                txtImprimir.Text = "Volver a";
        //                txtFormato.Text = "Imprimir";
        //            }
        //            return;
        //        }
        //        else
        //        {
        //            cmd_RegistrarEntrega.IsEnabled = true;
        //            cmd_imprimir.IsEnabled = true; // se habilita para evento
                   
        //        }



        //        if (renglon.Row.ItemArray[10].ToString() == "1")
        //        {
        //            cmd_RegistrarEntrega.IsEnabled = false;

        //        }
        //        else
        //        {
        //            cmd_RegistrarEntrega.IsEnabled = true;
        //        }
        //        //textBox8.Text = renglon.Row.ItemArray[7].ToString();
        //        //textBox9.Text = renglon.Row.ItemArray[8].ToString();
        //        //textBox10.Text = renglon.Row.ItemArray[9].ToString();

        //    }
        //    catch
        //    {
        //        //MessageBox.Show("No se obtuvieron resultados..Favor de verificar los datos!!", "Error");
        //    }

        //}

        private void cmd_imprimir_Click(object sender, RoutedEventArgs e)
        {

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            HojaEntrega2  objRpt = new HojaEntrega2();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_EntregaEscritura";           
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", txtNumcontrato.Text));
            cmd.Parameters.Add(new SqlParameter("@NumeroEscritura", txtNumEscritura.Text));  

            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            ReportObject rpUsuario = objRpt.Section5.ReportObjects["TextUsuario"];
            TextObject opUsuario = (TextObject)rpUsuario;
            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            window2.ShowDialog();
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
                             
                 str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Entrega','MovEscrituras','" + txtNumcontrato.Text + "','Visualizó y/o imprimió la hoja de entrega de la escritura',NULL)";

                
                 cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }

        }

        private void txtNumEscritura_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Buscar_Click(sender, e);
            }


        }
        private void cmd_RegistrarEntrega_Click(object sender, RoutedEventArgs e)
        {


            if (txtNombreRecibe.Text == "")
            {

                MessageBox.Show("Por favor introduzca el nombre de la persona que recibe la escritura", "Error");
                return;
            }

            if (txtNumCredencial.Text == "")
            {

                MessageBox.Show("Por favor introduzca el número de la identificacion oficial", "Error");
                return;
            }

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            str = "update MovEscrituras  set Enviar=1, FechaEntrega=GETDATE(),FechaUltimaMod=GETDATE() ,  EscEnt = 1,PersonaRecibe='" + txtNombreRecibe.Text + "' , NumElectorRecibe='" + txtNumCredencial.Text + "' , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and   NumEscritura= '" + txtNumEscritura.Text + "' ";
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            con.Open();
            if (cmd.ExecuteNonQuery() == 1)
            {
                con.Close();

                //string strFinca = " SET DATEFORMAT dmy; update lotes set IdEmpModifica= '" + ((wMenu)this.Owner).clave_usuario + "', fechaultimamod = '" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "',finca = " + txt_finca.Text + " where idlote = " + idlote;

                //cmd.CommandText = strFinca;
                //con.Open();
                //cmd.ExecuteNonQuery();
                //con.Close();


                dato_capturado = "PERSONA QUE RECIBE: " + txtNombreRecibe.Text + " , IDENTIFICACIÓN:" + txtNumCredencial.Text;
                ClsSeguimiento.idelemento = txtNumEscritura.Text;
                ClsSeguimiento.idaccion = Tipo_Accion.Escritura_Entregada;
                ClsSeguimiento.idoperador = ((wMenu)this.Owner).clave_usuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = "";
                ClsSeguimiento.observaciones = dato_capturado;
                ClsSeguimiento.estatus = "A";
                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                {
                    ClsSeguimiento.InsertarRegistro(txtNumEscritura.Text);
                    MessageBox.Show("La escritura se ha registrado como entregada al propietario", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                    cmd_imprimir.IsEnabled = true;
                    cmd_RegistrarEntrega.IsEnabled = false;
                    cmd_CancelarEntregaEsc.IsEnabled = true;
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + ((wMenu)this.Owner).clave_usuario + ",'Entrega','MovEscrituras','" + txtNumcontrato.Text + "','Registró la entrega de escritura', 'NumEsc:" + txtNumEscritura.Text + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }

                }
                else
                {
                    MessageBox.Show("No se registro la entrega de la escritura", "Aviso,", MessageBoxButton.OK, MessageBoxImage.Error);
                    cmd_imprimir.IsEnabled = false;
                    cmd_CancelarEntregaEsc.IsEnabled = false;
                }
            }




        }
        //private void cmd_RegistrarEntrega_Click(object sender, RoutedEventArgs e)
        //{


        //    if (txtNombreRecibe.Text == "")
        //    {

        //        MessageBox.Show("Por favor introduzca el nombre de la persona que recibe la escritura", "Error");
        //        return;
        //    }

        //    if (txtNumCredencial.Text== "")
        //    {

        //        MessageBox.Show("Por favor introduzca el número de la identificacion oficial", "Error");
        //        return;
        //    }

        //    SqlConnection con = new SqlConnection();

        //    SqlCommand cmd = new SqlCommand();

        //    String str;

        //    con.ConnectionString = ((wMenu)this.Owner).ClsConfiguracion.Cadena_conexion;

        //    cmd.Connection = con;


        //    str = "update MovEscrituras  set Enviar=1, FechaEntrega=GETDATE(),FechaUltimaMod=GETDATE() ,  EscEnt = 1,PersonaRecibe='" + txtNombreRecibe.Text + "' , NumElectorRecibe='" + txtNumCredencial.Text + "' , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and   NumEscritura= '" + txtNumEscritura.Text + "' ";
        //    cmd.CommandText = str;
        //    cmd.CommandTimeout = 0;
        //    con.Open();
        //    if (cmd.ExecuteNonQuery() == 1)
        //    {
        //        con.Close();

        //        //string strFinca = " SET DATEFORMAT dmy; update lotes set IdEmpModifica= '" + ((wMenu)this.Owner).clave_usuario + "', fechaultimamod = '" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "',finca = " + txt_finca.Text + " where idlote = " + idlote;

        //        //cmd.CommandText = strFinca;
        //        //con.Open();
        //        //cmd.ExecuteNonQuery();
        //        //con.Close();



        //        ClsSeguimiento.idelemento = txtNumEscritura.Text;
        //        ClsSeguimiento.idaccion = Tipo_Accion.Escritura_Entregada;
        //        ClsSeguimiento.idoperador = ((wMenu)this.Owner).clave_usuario;
        //        ClsSeguimiento.fechaoperacion = DateTime.Now;
        //        ClsSeguimiento.fecharegistro = DateTime.Now;
        //        ClsSeguimiento.cantidadoperacion = 0;
        //        ClsSeguimiento.soporte_sustento = "";
        //        ClsSeguimiento.observaciones = dato_capturado;
        //        ClsSeguimiento.estatus = "A";
        //        if (ClsSeguimiento.Guarda_Seguimiento() == true)
        //        {
        //            ClsSeguimiento.InsertarRegistro(txtNumEscritura.Text);
        //            MessageBox.Show("La escritura se ha registrado como entregada al propietario","Exito",MessageBoxButton.OK,MessageBoxImage.Information);
        //            cmd_imprimir.IsEnabled = true;
        //            cmd_RegistrarEntrega.IsEnabled = false;
        //            try
        //            {
        //                ClsConfiguracion = new ClassConfiguracion();
        //                ClsConfiguracion.Cargar_Datos();
        //                con = new SqlConnection();
        //                cmd = new SqlCommand();
        //                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
        //                cmd.Connection = con;
        //                con.Open();
        //                // Registrar las escrituras como empaquetada paqenv = 1
        //                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + ((wMenu)this.Owner).clave_usuario +",'Entrega','MovEscrituras','" + txtNumcontrato.Text + "','Registró la entrega de escritura', 'NumEsc:" + txtNumEscritura.Text + "')";
        //                cmd.CommandText = str;
        //                cmd.ExecuteNonQuery();
        //                con.Close();
        //            }
        //            catch { }

        //        }
        //        else
        //        {
        //            MessageBox.Show("No se registro la entrega de la escritura","Aviso,",MessageBoxButton.OK,MessageBoxImage.Error);
        //            cmd_imprimir.IsEnabled = false;
        //        }
        //    }


            

        //}

        private void txtNumcontrato_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Buscar_Click(sender, e);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           // cmd_RegistrarEntrega.IsEnabled = true; ;
            txtImprimir.Text = "Imprimir";
            txtFormato.Text = "Formato";
            txtNumcontrato.Focus();
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Entrega','Varias','','Acceso a la ventana entrega de escritura',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }

        }

 
        private void txtNumcontrato_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNumEscritura.Text = "";
        }

        private void txtNumEscritura_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNumcontrato.Text = "";
        }

        private void txtNumcontrato_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtNumcontrato.Text.Trim() == "")
            {
                txtNumEscritura.Text = "";
                limpiarDatos();
            }
        }

        private void txtNumEscritura_TextChanged(object sender, TextChangedEventArgs e)
        {
            
            if (txtNumEscritura.Text.Trim() == "")
            {
               
                limpiarDatos();
                txtNumcontrato.Text = "";
            }
        }


        private void cmd_CancelarEntregaEsc_Click(object sender, RoutedEventArgs e)
        {
       
            // Creamos la instancia de nuestra ventana personalizada
            wMensajeRespuesta dialogo = new wMensajeRespuesta("Introduzca el motivo de la cancelación");

            // Establecemos la ventana principal como "dueña" para que el diálogo aparezca centrado sobre ella
            dialogo.Owner = this;

            // .ShowDialog() detiene la ejecución hasta que la ventana se cierra
            if (dialogo.ShowDialog() == true)
            {
                string resultado = dialogo.Respuesta;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;

                string str;


                str = "update MovEscrituras  set Enviar=1, FechaUltimaMod=GETDATE() ,  EscEnt = 0, PersonaRecibe=NULL,FechaImp_ReciboEsc=NULL, NumElectorRecibe=NULL , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and   NumEscritura= '" + txtNumEscritura.Text + "' ";
                cmd.CommandText = str;
                cmd.CommandTimeout = 0;
                con.Open();


                cmd.CommandText = str;
                if (cmd.ExecuteNonQuery() == 1)
                {
                    con.Close();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = " SET   DATEFORMAT dmy; UPDATE Seguimiento set Estatus='C',Soporte_Sustento='ENTREGA DE ESCRITURA CANCELADO;IMDEMP=" + claveUsuario + ";" + resultado.ToUpper() + "', Enviar=1,FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', IdEmpModifica=" + claveUsuario + " where Seguimiento.IdElemento='" + txtNumEscritura.Text + "' and ";
                    str = str + " Seguimiento.Consecutivo=(select (MAX(Seguimiento.Consecutivo))from seguimiento where Seguimiento.IdElemento='" + txtNumEscritura.Text + "' and IdAccion=75 and Estatus='A')";
                    con.Open();
                    cmd.CommandText = str;
                    ad.SelectCommand = cmd;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("¡Registro de entrega de Escritura Cancelado!", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                    cmd_CancelarEntregaEsc.IsEnabled = false;
                    cmd_RegistrarEntrega.IsEnabled = true; ;
                    cmd_imprimir.IsEnabled = false;



                    con.Close();
                }
                
            }
            else
            {
                // Entra aquí si el usuario cerró la ventana o dio clic en Cancelar
                MessageBox.Show("Operación cancelada.");
            }
        }

       

       
    }
}
