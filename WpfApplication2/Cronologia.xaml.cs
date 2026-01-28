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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para Cronologia.xaml
    /// </summary>
    public partial class Cronologia : Window
    {
        public Cronologia()
        {
            InitializeComponent();
        }
        public string numEscritura;
        public int claveUsuario;
        public string numContrato;
        ClassConfiguracion ClsConfiguracion;
        Boolean cancelar = false;
        public int intTipoUsuario = 0;
        ClassFunciones clsFunciones = new ClassFunciones();
        ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
        public Boolean consultaseg = false;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           
            CargarGrid();
            cargarDetalle();
            validarSiElContratoTieneAclaraciones();
            /*Identificó que usuario es el que acces, si es Usuario 61(Juridico) 
            Se les muestra un campo donde puden escribir un comentario sobre ese  trámite en especifico.*/


           // 27/02/2023 se habilito la opcion de comentario para todos
            exComentario.Visibility = Visibility.Visible;

            //if (intTipoUsuario == 61)
            //{
            //    exComentario.Visibility = Visibility.Visible;
            //}
            //else
            //{
            //    exComentario.Visibility = Visibility.Hidden;
            //}


        //    if (intTipoUsuario ==58)
        //    {
        //        cmdMarcarEnviar1.Visibility = Visibility.Visible;
        //       // exComentario.Visibility = Visibility.Visible;
        //    }
        //    else
        //    {
        //        cmdMarcarEnviar1.Visibility = Visibility.Hidden;
        //       // exComentario.Visibility = Visibility.Hidden;
        //    }
          
            ValidarPermisos();
        }




        void ValidarPermisos()
        {

          
            int clave_permiso;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            string str;
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + "and IdEstatus=0  order by idactividad asc";
            cmd.CommandText = str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            // cadenaConexion = ((Menu)this.Owner).ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            lectura = cmd.ExecuteReader();
            bool continuar;
            continuar = lectura.HasRows;
            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);
                    switch (clave_permiso)
                    {

                     
                        //case 61:
                        //    intTipoUsuario = 61;
                        //    cmd_Regresar.IsEnabled = true;
                        //    break;
                       
                        //case 87:
                        //    if (intTipoUsuario == 61)
                        //    { cmd_Regresar.IsEnabled = false; }
                         
                        //    break;
                      
                        case 179:
                            cmd_Imprimir.IsEnabled = true;
                            break;

                    }
                }

                else
                {
                   
                    continuar = false;
                    break;
                }
            }

            if (consultaseg == true)
            {
                cmd_Regresar.Visibility = Visibility.Hidden;
            }
            else
            {
                cmd_Regresar.Visibility = Visibility.Visible;
            }
           
        }
        public void CargarGrid()
        {
            //Muestra la todo el proceso por el cual ha pasado ese tramite
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            SqlDataAdapter ad = new SqlDataAdapter();
            str = "SP_ConsultaCronologia";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NUMCONTRATO", numContrato));
            cmd.Parameters.Add(new SqlParameter("@tipo_usuario", intTipoUsuario));
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            dg_cronologia.ItemsSource = ds.Tables[0].DefaultView;
            con.Close();

            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();               
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Cronologia','Varias','" + numContrato + "','Consultó la cronologia de un tramite de escritura ','NumContrato:"+numContrato+"')";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
                    
                    
        }

        private void cmdGuardarComentario_Click(object sender, RoutedEventArgs e)
        {
            //Almacena el Comenentario realizado al tramite de escritura.
            ClsSeguimiento.idelemento = numEscritura;
            ClsSeguimiento.idaccion = 0;
            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.soporte_sustento = "";
            ClsSeguimiento.observaciones = txtComentario.Text;
            if (ClsSeguimiento.Guarda_Seguimiento() == true)
            {
                CargarGrid();
                txtComentario.Text = "";
                exComentario.IsExpanded = false;
            }
        }

        Boolean validar()
        {
            /*Metodo que se utiliza cuando se desea cancelar la ultima acción en ese tramite de escritura;
             En este método se valida cual fue la ultima accion, si el usuario actual tiene permiso
             y si la acción no es impresion de escritura, entonces es posible cancela la acción*/

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            con.ConnectionString = (((wSeguimiento)this.Owner).cadenaConexion);
            cmd.Connection = con;
            //Identificamos ultima acción
            str = "select idaccion from Seguimiento where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + numEscritura + "' and idaccion!=0 and Estatus='A') and IdElemento='" + numEscritura + "'";
            con.Open();
            cmd.CommandText = str;
            int accion = Convert.ToInt32(cmd.ExecuteScalar());
            int clave_permiso;
            con = new SqlConnection();
            cmd = new SqlCommand();
            SqlDataReader lectura;
            //Obtenemos los permisos del usuario actual.
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario.ToString()+" and IdEstatus=0";
            cmd.CommandText = str;
            con.ConnectionString = (((wSeguimiento)this.Owner).cadenaConexion);
            cmd.Connection = con;
            con.Open();
            lectura = cmd.ExecuteReader();
            bool continuar;
            continuar = lectura.HasRows;
            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);

                    if (accion != clave_permiso)
                    {
                        cancelar=false;
                    }
                    else 
                    { 
                        cancelar = true; 
                        continuar = false;
                    }

                }
                else
                {
                    continuar = false;
                    break;
                }
            }
            if (accion == 66)
            {
                cancelar = false;
            }
            return cancelar;
        }

        public void DeshacerUltimaAccion()
        {
            //Metodo en la que se Deshace la ultima acción.
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                string str;
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd = new SqlCommand();                   
                str = "SP_UpdateMovEscrituras";                 
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@numEscritura", numEscritura));
                con.ConnectionString = (((wSeguimiento)this.Owner).cadenaConexion);
                cmd.Connection = con;
                con.Open();
                cmd.CommandText = str;
                if (cmd.ExecuteNonQuery() == 2)
                {
                    con.Close();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = (((wSeguimiento)this.Owner).cadenaConexion);
                    cmd.Connection = con;
                    SqlDataAdapter ad = new SqlDataAdapter();
                    str = " SET   DATEFORMAT dmy; UPDATE Seguimiento set Estatus='C',Enviar=1,FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', IdEmpModifica=" + claveUsuario + " where Seguimiento.IdElemento='" + numEscritura + "' and ";
                    str = str + " Seguimiento.Consecutivo=(select (MAX(Seguimiento.Consecutivo))from seguimiento where Seguimiento.IdElemento='" + numEscritura + "' and IdAccion<>0)";
                    con.Open();
                    cmd.CommandText = str;
                    ad.SelectCommand = cmd;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("¡Ultima accion deshecha!", "Exito",MessageBoxButton.OK, MessageBoxImage.Information);
                    CargarGrid();
                    con.Close();
                }
        }

        public void cargarDetalle()
        {
            //Metodo que muestra la informacion detallada del tramite de escritura
            string str;      
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString =ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SELECT     contratos.NumContrato as NumContrato,ISNULL(solicitantes.Nombre, '') + ' ' + ISNULL(solicitantes.Paterno, '') + ' ' + ISNULL(solicitantes.Materno, ''),";
            str = str + " Municipios.Municipio,CatColonia.Nombre_Oficial, Lotes.seccion, Lotes.fila, Lotes.manzana, Lotes.Lote"; 
            str = str + " FROM  PROGRAMA INNER JOIN  contratos ";
            str = str + " INNER JOIN  Lotes ON contratos.IdLote = Lotes.idLote ";
            str = str + " INNER JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote";
            str = str + " INNER JOIN solicitudes ON  contratos.IdDelegacion = solicitudes.IdDelegacion ";
            str = str + " AND contratos.IdPrograma = solicitudes.IdPrograma ";
            str = str + " AND contratos.Folio = solicitudes.Folio ON  PROGRAMA.IdPrograma = solicitudes.IdPrograma";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante= solicitantes.IdSolicitante ";
            str = str + " INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
            str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            //str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio ";
            //str = str + " AND contratos.IdColoniaL = CatColonia.IdColonia";
            str = str + " where contratos.cancelado =0   and contratos.numcontrato='" + numContrato+ "'";

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            listViewDetalles.ItemsSource = ds.Tables[0].DefaultView;
            con.Close();
            System.Data.DataRowView renglon;
            try
            {
                renglon = (System.Data.DataRowView)listViewDetalles.Items[0];             
                lblContrato.Content= renglon.Row.ItemArray[0].ToString();
                lblSolicitante.Content = renglon.Row.ItemArray[1].ToString();
                lblMunicipio.Content = renglon.Row.ItemArray[2].ToString();
                lblColonia.Content = renglon.Row.ItemArray[3].ToString();
                lblSector.Content =  renglon.Row.ItemArray[4].ToString();
                lblFila.Content =  renglon.Row.ItemArray[5].ToString();
                lblManzana.Content =renglon.Row.ItemArray[6].ToString();
                lblLote.Content = renglon.Row.ItemArray[7].ToString();
              
            
            }
            catch { }
        }

        private void cmd_Regresar_Click(object sender, RoutedEventArgs e)
        {

            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            str = "select Estatus from Seguimiento where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + numEscritura + "') and IdElemento='" + numEscritura + "'";
            con.Open();
            cmd.CommandText = str;
            string status = cmd.ExecuteScalar().ToString();
            if (status != "C")
            {

                if (MessageBox.Show("¿Esta seguro de deshacer la ultima acción?", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                     validar();
                    if (cancelar == true)
                    {
                        DeshacerUltimaAccion();
                        CargarGrid();
                    }
                    else
                    {
                        MessageBox.Show("No tiene permisos para deshacer esta accion","Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
                    }
                   
                    

                }
                else
                {
                    MessageBox.Show("Operación Cancelada!!","Aviso",MessageBoxButton.OK,MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("¡Accion ya ejecutada, no se puede ejecutar nuevamente!", "Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
            }



        }

        private void cmd_Cancela_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.IsEnabled = true;
            this.Close();
        }

        private void dg_cronologia_LoadingRow(object sender, Microsoft.Windows.Controls.DataGridRowEventArgs e)
        {
            //Evento que permite cambiar de color el renglon en el cual la accion fue cancelada
            DataRowView item = e.Row.Item as DataRowView;
            if (item != null)
            {//Obtienes la fila
                DataRow row = item.Row;
                //Inspeccionas el row por el campo para validar el valor
                if (row["estatus"].ToString() == "C")
                {//Cambias el color
                    e.Row.Background = new SolidColorBrush(Colors.AliceBlue);
                }

                if (row["comentarios"].ToString().Contains("RETRAZO"))
                {//Cambias el color
                    e.Row.Background = new SolidColorBrush(Colors.LavenderBlush);
                }
                if (row["comentarios"].ToString().Contains("PROXIMO"))
                {//Cambias el color
                    e.Row.Background = new SolidColorBrush(Colors.LightGray);
                }

            }

        }

        private void Window_Closed(object sender, EventArgs e)
        {
          
        }

        public void validarSiElContratoTieneAclaraciones()
        {
            try{
         ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            str = "Select count(*) from AclaracionesFinancieras where NumContrato='"+numContrato+"'and Cancelado=0";
            
            cmd.CommandText = str;
            //string status = cmd.ExecuteScalar().ToString();
            //    //Verifica si existe el cargo de escritura en Historico Pagos (TipoMov 10)
            //    string strServer = "Select count(*) from ";
            //    strServer = strServer + " " + clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
            //    cmd.Connection = con;
            //    str = ".dbo.HistoricoPagos  where numcontrato = '" + txtContrato.Text + "' and cancelado=0 and tipomov=10 ";
            //    cmd.CommandText = strServer + " " + str;
                cmd.CommandTimeout = 0;
                con.Open();
                if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) > 0)
                {

                    lblMensajeAclaraciones.Visibility = Visibility.Visible;
                }
                else
                {
                    lblMensajeAclaraciones.Visibility = Visibility.Hidden;
                    
                }
            }
            catch (Exception error)
            {

                lblMensajeAclaraciones.Visibility = Visibility.Hidden;
                
            }


        }


        private void cmd_Imprimir_Click(object sender, RoutedEventArgs e)
        {
            //Boton que permite al usuario imprimir la cronologia de ese tramite.
            string str = "";
            Window2 window2 = new Window2();
            WindowsFormsHost host = new WindowsFormsHost();
            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet dsCronologia = new DataSet();
            dsCronologia.Clear();
            str = "SP_ConsultaCronologia";
            cmd.CommandText = str;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumContrato", lblContrato.Content));
            cmd.Parameters.Add(new SqlParameter("@tipo_usuario", intTipoUsuario));
            ad.SelectCommand = cmd;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = (((wSeguimiento)this.Owner).cadenaConexion);
            cmd.Connection = con;
            con.Open();
            ad.Fill(dsCronologia);
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
            ReporteHistorial RHistorial = new ReporteHistorial();
            RHistorial.SetDataSource(dsCronologia.Tables[0]);
            ReportObject rptObject = RHistorial.Section2.ReportObjects["TextNumContrato"];
            TextObject op = (TextObject)rptObject;
            ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
            TextObject opUsuario = (TextObject)rpUsuario;
            opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
            op.Text = numContrato; 
            crystalReportViewer2.ReportSource = RHistorial;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();   
                //Guarda en logOperaciones que se imprimio la cronologia de ese tramite.
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Cronologia','Varias','','Visualizó el reporte de cronología de un trámite de escrituración.',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            window2.ShowDialog();
        }

        private void dg_cronologia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void dg_cronologia_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            //Muestra a los usuarios Las acalaraciones Financieras que se han hecho de ese tramite.
            string idaccion = "";
            try
            {
                if (dg_cronologia.SelectedItem == null)
                    return;
                DataRowView dr = dg_cronologia.SelectedItem as DataRowView;
                DataRow dr1 = dr.Row;
                idaccion = Convert.ToString(dr1.ItemArray[5]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            if(idaccion=="60")
            {

                string str = "";
                Window2 window2 = new Window2();
                WindowsFormsHost host = new WindowsFormsHost();
                SqlCommand cmd = new SqlCommand();
                SqlConnection con = new SqlConnection();
                SqlDataAdapter ad = new SqlDataAdapter();
                DataSet dsCronologia = new DataSet();
                dsCronologia.Clear();
                str = "SP_ConsultaAclaraciones";
                cmd.CommandText = str;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@NumContrato", lblContrato.Content));               
                ad.SelectCommand = cmd;
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                ad.Fill(dsCronologia);
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                AclaracionesFinancieras RHistorial = new AclaracionesFinancieras();
                RHistorial.SetDataSource(dsCronologia.Tables[0]);
                ReportObject rptObject = RHistorial.Section2.ReportObjects["TextNumContrato"];
                TextObject op = (TextObject)rptObject;
                ReportObject rpUsuario = RHistorial.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario = (TextObject)rpUsuario;
                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                op.Text = numContrato;
                crystalReportViewer2.ReportSource = RHistorial;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    //Guarda en logOperaciones que se imprimio la las aclaraciones finacieras de ese tramite.
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Cronologia','Varias','','Visualizó el reporte de aclaraciones financieras de un trámite de escrituración.',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                window2.ShowDialog();

            }
        


        }

        private void cmdMarcarEnviar1_Click(object sender, RoutedEventArgs e)
        {
              // VALIDAR SI REGRESO DE REGISTRO PUBLICO NO PROCEDE LA DEVOLCUION
        
             try
             {
            
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    DataSet ds = new DataSet();
                    string str;
                    string strServer = "";

                    strServer = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(0));
                   // string servidor = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
                    if (strServer == "" || strServer == "Error")
                    {
                        
                        MessageBox.Show("Ocurrio un error, no es posible marcar para envio el trámite. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                       
                    }

                    if (strServer != "")
                    {
                        try
                        {
                            ClsConfiguracion.Cargar_Datos();
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();

                              str = ".dbo.MovEscrituras set  FechaUltimaMod=getdate(), enviar=1, IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + numEscritura + "' ";
                              cmd.CommandTimeout = 0;
                              cmd.CommandText = "Update " + strServer + " " + str;
                  
                       
                            
                            int filasDel = cmd.ExecuteNonQuery();
                            if (filasDel > 0)
                            {
                                
                                MessageBox.Show("Trámite marcado para descargar información","Exito", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                                else
                                {

                                        MessageBox.Show("No es posible marcar para envio el trámite.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                                   return ;
                                }
                            }
                        catch { MessageBox.Show("No es posible marcar para envio el trámite. No hay conexion hacia oficinas centrales.!!", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                                return ;}

                    }
                    else 
                    {
                        return ;
                    }

             }
             catch (Exception error)
             {


                 MessageBox.Show("Ocurrio un error, No es posible marcar para envio el trámite en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                return ;
            }
           



        

        }
    }
   
}
