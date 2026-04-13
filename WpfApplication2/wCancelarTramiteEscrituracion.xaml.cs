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
using System.Windows.Forms.Integration;
using WpfApplication2.REPORTES;
using WpfApplication2.CLASES;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wCancelarTramiteEscrituracion.xaml
    /// </summary>
    public partial class wCancelarTramiteEscrituracion : Window
    {
        public int claveUsuario;
        ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
        ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
        ClassFunciones clsFunciones = new ClassFunciones();
         string numEscritura = "";
        int intidMunicipio=0;
        long idlote=0;
        int tipoCancelacion = 0;
        int filasDebeAfectar = 0;
        string strTitulo = "";
        string strFecha= "";
        string strTexto = "";
        public int tipoUsuario = 0;
        public wCancelarTramiteEscrituracion()
        {
            InitializeComponent();
        }

        //Metodo para limpiar los txt
        public void limpiarDatos()
        {
            txtNombrePersona.Text = "";
            txtMunicipio.Text = "";
            txtColonia.Text = "";
            txtFila.Text = "";
            txtSeccion.Text = "";
            txtManzana.Text = "";
            txtLote.Text = "";
            numEscritura= "";
            txtContrato.Text = "";
            txtObservaciones.Text = "";
            gboxConexion.Header = "";
            lblOpcion.Content = "";
            txtOficio.Text = "";
        }

        //Metodo para validar si hay un trámite de escritura activo para ese contrato.
        public Boolean validarNumContrato()
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
          
            str = "select Movescrituras.NumEscritura from movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote ";
            str = str + "and Lotes.NumEscritura= Movescrituras.NumEscritura  inner join contratos on lotes.idlote = Contratos.idlote  ";
            str = str +" where contratos.cancelado=0 and MovEscrituras.Cancelado=0 and contratos.numcontrato = '" + txtContrato.Text + "' ";
            con.Open();
            cmd.CommandText = str;
            try
            {
                lblOpcion.Content = "OPCION 1 (MOVESCRITURAS)";
                numEscritura = cmd.ExecuteScalar().ToString();
                cmd_Aceptar.IsEnabled = true;
                return true;
            }
            catch
            {    
                if (validarMovimiento10()==true && validarExistaRegistroEnMovEscrituras()==2)
                {
                    lblOpcion.Content = "OPCION 2 (HISTORICOPAGOS)";
                    txtObservaciones.Text = "Reinicio de cargo de escritura historico. IdEmp: "+claveUsuario+"";
                    txtObservaciones.IsEnabled = false;
                    cmd_Aceptar.IsEnabled = true;
                    return true;    
                }


                return false;
                
            }
            con.Close();

        }


        public int validarExistaRegistroEnMovEscrituras()
        {

            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            string str;
            string servidor = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
            if (servidor == "" || servidor == "Error")
            {
                lblOpcion.Content = "";
                MessageBox.Show("Ocurrio un error, no es posible cancelar el trámite. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
            }
            try
            {
                //Se verifica si existe un registro en movescrituras 
                string strServer = "Select count(*) from ";
                strServer = strServer + " " + clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
                cmd.Connection = con;
                str = ".dbo.MovEscrituras as MovEscrituras inner join lotes  on  Lotes.idlote= MovEscrituras.idlote ";
                str = str + "inner join contratos on lotes.idlote = Contratos.idlote  ";
                str = str + " where contratos.cancelado=0 and MovEscrituras.Cancelado=0 and contratos.numcontrato = '" + txtContrato.Text + "' ";
                cmd.CommandText = strServer + " " + str;
                cmd.CommandTimeout = 0;
                con.Open();
                if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) > 0)
                {

                    //Existe un registro en Movescrituras
                    return 1;
                }
                else
                {
                    //No existe registro en Movescrituras
                    return 2;
                }
            }
            catch (Exception error)
            {


                MessageBox.Show("Ocurrio un error, No es posible cancelar el tramite de escritura en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                return 0;
            }


        }


        public Boolean validarMovimiento10()
        {
           
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            string str;
            string servidor = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
            if (servidor == "" || servidor == "Error")
            {
                lblOpcion.Content = "";
                MessageBox.Show("Ocurrio un error, no es posible cancelar el trámite. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            try
            {
                //Verifica si existe el cargo de escritura en Historico Pagos (TipoMov 10)
                string strServer = "Select count(*) from ";
                strServer = strServer + " " + clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
                cmd.Connection = con;
                str = ".dbo.HistoricoPagos  where numcontrato = '" + txtContrato.Text + "' and cancelado=0 and tipomov=10 ";
                cmd.CommandText = strServer + " " + str;
                cmd.CommandTimeout = 0;
                con.Open();
                if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) >0)
                {

                    return true;
                }
                else
                {
                    lblOpcion.Content = "";
                    MessageBox.Show("No es posible cancelar el trámite. \nSe detectó una posible inconsistencia en el estado de cuenta. Favor de notificar al Dpto. de Sistemas. (Cargo de Escritura)", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false; 
                }
            }
            catch (Exception error)
            {

               
                MessageBox.Show("Ocurrio un error, No es posible cancelar el tramite de escritura en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
           

        }


        //Metodo que servirá para validar si la delegación puede hacer una devolucion.
        //verifica en la estatal si no esta aprobado or el área juridica.
        public int validarSiProcedeDevolucionPorDeleg(string numEscritura1)
        {
            int aprobTec = 0;
            int aprobFin = 0;
            int aprobJur = 0;
            int aprobDel = 0;
            int escImp= 0;
            int escEnt = 0;
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter ad = new SqlDataAdapter();
                DataSet ds = new DataSet();
                string str;
                string strServer = "";

                strServer =clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(0));


                if (strServer != "")
                {

                    ClsConfiguracion.Cargar_Datos();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    str = "isnull(aprobDel,0), isnull(aprobFin,0),isnull(aprobTec,0),isnull(aprobJur,0),isnull(EscImp,0) ,isnull(EscEnt,0) FROM ";
                    str = str+ strServer + ".dbo.MovEscrituras";
                    str = str + "  where Cancelado=0 and numescritura = '" + numEscritura1 + "'";
                    cmd.CommandText = "select " + str;
                    ad.SelectCommand = cmd;
                    ad.Fill(ds);
                    dgOpciones.ItemsSource = ds.Tables[0].DefaultView;

                    for (int i = 0; i < dgOpciones.Items.Count - 1; i++)
                    {
                        System.Data.DataRowView renglon = (DataRowView)dgOpciones.Items[i];
                        aprobDel = Convert.ToInt16(renglon.Row.ItemArray[0].ToString());
                        aprobTec = Convert.ToInt16(renglon.Row.ItemArray[1].ToString());
                        aprobFin = Convert.ToInt16(renglon.Row.ItemArray[2].ToString());
                        aprobJur = Convert.ToInt16(renglon.Row.ItemArray[3].ToString());
                        escImp = Convert.ToInt16(renglon.Row.ItemArray[4].ToString());
                        escEnt = Convert.ToInt16(renglon.Row.ItemArray[4].ToString());

                    }

                    con.Close();


                    if ((escImp == 1 && tipoUsuario == 60) || ((aprobJur == 1 && tipoUsuario == 59) || (aprobJur == 1 && tipoUsuario == 58)) || escEnt == 1)
                    {
                        return 2; //se No se puede cancelar tiene vobo juridico
                    }
                    else
                    {
                        return 1; //se puede cancelar
                    }


                    //if (aprobJur != 1)                        
                    //{
                    //    return 1; //se puede cancelar
                    //}
                    //else 
                    //{
                    //    return 2; //se No se puede cancelar tiene vobo juridico
                    //}
                    
                }
                else
                {
                   //No se puede conectar el servidor
                    return 3; 
                }
            }
            catch (Exception error)
            {
                return 2;
                
            }
        


        }

        // VALIDAR SI REGRESO DE REGISTRO PUBLICO NO PROCEDE LA DEVOLCUION
        public Boolean validarSiProcedeDevolucionRegistro(string numEscritura1)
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
                        try
                        {
                            ClsConfiguracion.Cargar_Datos();
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            str = "isnull(irpp,0) FROM ";
                            str = str + strServer + ".dbo.MovEscrituras";
                            str = str + "  where Cancelado=0 and  numescritura = '" + numEscritura1 + "'";
                            cmd.CommandText = "select " + str;
                            ad.SelectCommand = cmd;

                            if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) == 0 || tipoUsuario==61)
                            {
                                return true;
                            }
                            else
                            {
                                lblOpcion.Content = "";
                                MessageBox.Show("No es posible cancelar el trámite.Se detectó que este trámite ya fue enviado a Registro Publico.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                            }
                        }
                        catch (Exception error)
                        {
                            MessageBox.Show("Ocurrio un error, No es posible cancelar el tramite de escritura en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                                return false;
                        }

                    }
                    else
                    {
                        MessageBox.Show("Ocurrio un error, No es posible cancelar el tramite de escritura en este momento.\n\nError:  " , "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;
                    }

             



        }

        // VALIDAR SI LA ESCRITURA FUE ENTREGADA NO PROCEDE LA DEVOLCUION
        public Boolean validarEscrituraEntregada(string numEscritura1)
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
                    try
                    {
                        ClsConfiguracion.Cargar_Datos();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        str = "isnull(EscEnt,0) FROM ";
                        str = str + strServer + ".dbo.MovEscrituras";
                        str = str + "  where Cancelado=0 and  numescritura = '" + numEscritura1 + "'";
                        cmd.CommandText = "select " + str;
                        ad.SelectCommand = cmd;

                        if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) == 0 && tipoUsuario!=61)
                        {
                            return true;
                        }
                        else if (Convert.ToInt16(cmd.ExecuteScalar().ToString()) == 1 && tipoUsuario != 61)
                        {
                            MessageBox.Show("No es posible cancelar el trámite.Se detectó que esta escritura ya fue entregada", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                        else if ( tipoUsuario == 61)
                        {
                            return true;
                        }
                        else
                        {
                            lblOpcion.Content = "";
                            MessageBox.Show("No es posible cancelar el trámite.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                            return false;
                        }
                    }
                    catch
                    {
                        MessageBox.Show("No es posible cancelar el tramite de escritura en este momento, No existe el tramite en Oficinas Centrales!", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                        return false;

                    }

                }
                else
                {
                    MessageBox.Show("No es posible cancelar el tramite de escritura en este momento, No se puede conectar con el servidor!", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

            
           




        }
       


        //Metodo que permite mostrar la información del trámite..
        public void cargarDatosTramite()
        {
            if (validarNumContrato() == true)            {
                cmd_Aceptar.IsEnabled = true;
               
                string str;               
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();

                //se intenta una conexion
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                SqlDataAdapter ad = new SqlDataAdapter();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;

                str = " SELECT     contratos.NumContrato as NumContrato,ISNULL(solicitantes.Nombre, '') + ' ' + ISNULL(solicitantes.Paterno, '') + ' ' + ISNULL(solicitantes.Materno,''),";
                str = str + " Municipios.Municipio,CatColonia.Nombre_Oficial, Lotes.seccion, Lotes.fila, Lotes.manzana, Lotes.Lote, MovEscrituras.NumEscritura, isnull(Lotes.IdMunicipio,0), isnull(Lotes.IdLote,0)";
                str = str + "  FROM  PROGRAMA INNER JOIN  contratos ";
                str = str + " INNER JOIN  Lotes ON contratos.IdLote = Lotes.idLote ";
                str = str + " LEFT JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote  ";//and Lotes.NumEscritura=MovEscrituras.NumEscritura
                str = str + " INNER JOIN solicitudes ON  contratos.IdDelegacion = solicitudes.IdDelegacion ";
                str = str + " AND contratos.IdPrograma = solicitudes.IdPrograma ";
                str = str + " AND contratos.Folio = solicitudes.Folio ON  PROGRAMA.IdPrograma = solicitudes.IdPrograma";
                str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante= solicitantes.IdSolicitante ";
                str = str + " INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
                str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
                str = str + " where contratos.cancelado =0 and    Lotes.numcontrato='" + txtContrato.Text + "'"; // and MovEscrituras.Cancelado=0
                cmd.CommandText = str;
                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;
                DataSet ds = new DataSet();
                ad.Fill(ds);
                listViewDetalles.ItemsSource = ds.Tables[0].DefaultView;
                con.Close();
                System.Data.DataRowView renglon = null;

                try
                {
                    renglon = (System.Data.DataRowView)listViewDetalles.Items[0];
                    txtNombrePersona.Text = renglon.Row.ItemArray[1].ToString();
                    txtMunicipio.Text = renglon.Row.ItemArray[2].ToString();
                    txtColonia.Text = renglon.Row.ItemArray[3].ToString();
                    txtFila.Text = renglon.Row.ItemArray[4].ToString();
                    txtSeccion.Text = renglon.Row.ItemArray[5].ToString();
                    txtManzana.Text = renglon.Row.ItemArray[6].ToString();
                    txtLote.Text = renglon.Row.ItemArray[7].ToString();
                    numEscritura = renglon.Row.ItemArray[8].ToString().Trim();
                    intidMunicipio = Convert.ToInt32(renglon.Row.ItemArray[9].ToString());
                    idlote = Convert.ToInt32(renglon.Row.ItemArray[9].ToString());
                    rbDevolucion.IsChecked = true;
                }
                catch
                {
                    MessageBox.Show("No se encontró un trámite de escritura activo para este contrato. Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmd_Aceptar.IsEnabled = false;
                    numEscritura = "";
                }


                //verificamos si se puede actualizar la información
                if (numEscritura.Trim() != "")
                {


                    //Validamos si esta lleno el catalogo de VPN
                    if (validarSiProcedeDevolucionPorDeleg(numEscritura) == 3)
                    {
                        MessageBox.Show("NO esta actualizado el catalogo de VPN, Favor de comunicarse al Dpto. de Sistemas");
                        cmd_Aceptar.IsEnabled = false;
                        gboxConexion.Visibility = Visibility.Hidden;
                        return;
                    }

                    //Validamos que exista un movimiento 10
                    if (validarMovimiento10() == false)
                    {
                        cmd_Aceptar.IsEnabled = false;
                        return;
                    }

                   


                    if (validarExistaRegistroEnMovEscrituras() == 1)
                    {

                        if (tipoUsuario != 61)
                        {
                           //validamos si el tramite ya fue entregada
                             if (validarEscrituraEntregada(numEscritura) == false)
                                {

                                    cmd_Aceptar.IsEnabled = false;
                                    return;
                                }
                             //validamos si el tramite ya fue enviado a registro publico
                            else if (validarSiProcedeDevolucionRegistro(numEscritura) == false)
                            {

                                cmd_Aceptar.IsEnabled = false;
                                return;
                            }
                            }
                      }
                       
                    


                    //// valida que la delegacion pueda cancelar el tramite 
                    if ((validarSiProcedeDevolucionPorDeleg(numEscritura) == 2 && tipoUsuario != 61))
                    {


                        MessageBox.Show("No es posible cancelar el tramite, favor de solicitar la cancelación al área Juridica ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        cmd_Aceptar.IsEnabled = false;
                        gboxConexion.Visibility = Visibility.Hidden;
                        return;

                    }

                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    string strVersion;
                    string servidor = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
                    if (servidor == "" || servidor == "Error")
                    {
                        lblOpcion.Content = "";
                        MessageBox.Show("Ocurrio un error, no es posible cancelar el trámite. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    try
                    {
                        string strServer = "Select Version from ";
                        strServer = strServer + " " + clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
                        cmd.Connection = con;
                        strVersion = ".dbo.Version ";
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = strServer + " " + strVersion;
                        con.Open();
                        if (cmd.ExecuteScalar().ToString() != null)
                        {

                            tbblockConexion.Content = servidor;
                            gboxConexion.Header = "Conexion Exitosa";
                            //cmd_Aceptar.IsEnabled = true;
                            gboxConexion.Visibility = Visibility.Visible;
                            tbblockConexion.Visibility = Visibility.Visible;
                        }
                        else
                        {

                        }
                    }
                    catch (Exception error)
                    {
                        lblOpcion.Content = "";
                        gboxConexion.Header = "Conexion Fallida";
                        tbblockConexion.Content = servidor;
                        MessageBox.Show("Ocurrio un error, No es posible cancelar el tramite de escritura en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                        cmd_Aceptar.IsEnabled = false;
                        gboxConexion.Visibility = Visibility.Visible;
                    }


                }
            }
            else
            {
                lblOpcion.Content = "";
                MessageBox.Show("No se encontró un trámite de escritura activo para este contrato. Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmd_Aceptar.IsEnabled = false;

            }
            

            }
        
        private void txtContrato_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cargarDatosTramite();               
            }
        }

        private void cmdBuscar_Click(object sender, RoutedEventArgs e)
        {
            wBusquedas ventanaBusqueda = new wBusquedas();
            ventanaBusqueda.frm_padre = "CancelarTramite";
            ventanaBusqueda.Owner = this;
            ventanaBusqueda.Show();
        }

        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {

          

            if (txtContrato.Text == "")
            {
                MessageBox.Show("Especifique el número de contrato.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

            if (txtObservaciones.Text == "")
            {
                MessageBox.Show("Especifique el motivo por el cual se cancela el trámite.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }
            if (rbCancelacion.IsChecked==false&& rbDevolucion.IsChecked==false)
            {
                MessageBox.Show("Seleccione que tipo de cancenlación va a realizar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

            if ((validarEscrituraEntregada(numEscritura) == true && tipoUsuario == 61) && txtOficio.Text=="")
            {
                MessageBox.Show("Especifique el número de oficio por el cual se cancela la escritura.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string servidor = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));
            if (servidor=="" || servidor=="Error")
            {
                MessageBox.Show("Ocurrio un error, no es posible cancelar el trámite. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("¿Esta seguro de realizar la cancelación?. Al hacerlo se cancelará el cargo de escritura  y se verá reflejado en el edo de cuenta. ¿Desea continuar?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }
            else
            {

                //Obtengo datos del servidor segun el municipio.
                string strServer = "";
                strServer = clsFunciones.servidorvinculado(clsFunciones.convertirMpioADel(intidMunicipio));

                int filasDel = 0;
                int filasEst = 0;
                string query = "";
                try
                {

                    /***************************************************************************************** 
                     Metodo 1 de Cancelación:
                     Existe información en todas las tablas (MovEscrituras, HistoricoPagos,Lotes)
                    *****************************************************************************************
                    */
                    if (validarExistaRegistroEnMovEscrituras() == 1)
                    {
                        // Actualiza información en la delegacion
                        SqlConnection con = new SqlConnection();
                        SqlCommand cmd = new SqlCommand();
                        clsConfiguracion.Cargar_Datos();
                        con.ConnectionString = clsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        string str = "";

                        str = ".dbo.MovEscrituras set  FechaUltimaMod=getdate(), enviar=1, IdEmpModifica= '" + claveUsuario + "' ,FechaDeCancelacion=getdate(), Cancelado=1, NumEmpCancelo= '" + claveUsuario + "', MotivoDeCancelacion= '" + txtObservaciones.Text + "',";
                        str = str + " SecuenciaDeCancelacion=(select MAX(isnull(SecuenciaDeCancelacion,0))+1 from MovEscrituras where NumEscritura='" + numEscritura + "') , TipoCancelacion=" + tipoCancelacion + " where Cancelado=0 and NumEscritura= '" + numEscritura + "' ";
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "Update " + strServer + " " + str;
                        con.Open();
                        filasDel = cmd.ExecuteNonQuery();
                        if (filasDel > 0)
                        {
                            con.Close();
                            // Insertar nuevo registro en el seguimiento
                            ClsSeguimiento.idelemento = numEscritura;
                            ClsSeguimiento.idaccion = Tipo_Accion.CancelacionDeTramite_Escritura;
                            ClsSeguimiento.idoperador = claveUsuario;
                            ClsSeguimiento.fechaoperacion = DateTime.Now;
                            ClsSeguimiento.fecharegistro = DateTime.Now;
                            ClsSeguimiento.cantidadoperacion = 0;
                            ClsSeguimiento.estatus = "A";
                            ClsSeguimiento.soporte_sustento = "";
                            ClsSeguimiento.observaciones = txtObservaciones.Text+ " "+ txtOficio.Text;
                            if (ClsSeguimiento.Guarda_Seguimiento2(strServer) == true)
                            {

                                query = ClsSeguimiento.query;
                                con.Open();

                                try
                                {// Insertar nuevo registro en logOperaciones
                                    string strlog = "";
                                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                                    ClsConfiguracion.Cargar_Datos();
                                    con = new SqlConnection();
                                    cmd = new SqlCommand();
                                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                    cmd.Connection = con;
                                    con.Open();
                                    strlog = ".dbo.LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wCancelarTramiteEscritura','Varias','" + txtContrato.Text.Trim() + "','Cancelación de Tramite  de Escritura', 'NumEscritura:" + numEscritura + ",:Filas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "')";
                                    cmd.CommandText = "Insert into " + strServer.Trim() + " " + strlog;
                                    cmd.CommandTimeout = 0;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                                catch { }
                            }

                            //Actualizó la información en la BdEstatal
                            if (filasDel > 0)
                            {
                                strServer = clsFunciones.servidorvinculado(0);
                                con.Open();

                                cmd.CommandText = "Update " + strServer + " " + str;
                                filasEst = cmd.ExecuteNonQuery();
                                if (filasEst > 0)
                                {
                                    con.Close();
                                    // Insertar nuevo registro en el seguimiento
                                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                                    ClsConfiguracion.Cargar_Datos();
                                    con = new SqlConnection();
                                    cmd = new SqlCommand();
                                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                    cmd.Connection = con;
                                    con.Open();
                                    cmd.CommandText = "Insert into " + strServer + " " + query;
                                    cmd.CommandTimeout = 0;
                                    if (cmd.ExecuteNonQuery() == 1)
                                    {
                                        try
                                        {  // Insertar nuevo registro en logoperaciones
                                            ClsConfiguracion = new ClassConfiguracion();
                                            ClsConfiguracion.Cargar_Datos();
                                            con = new SqlConnection();
                                            cmd = new SqlCommand();
                                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                            cmd.Connection = con;
                                            con.Open();
                                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wCancelarTramiteEscritura','Varias','" + txtContrato.Text.Trim() + "','Cancelación de Tramite  de Escritura', 'NumEscritura:" + numEscritura + ",:Filas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "')";
                                            cmd.CommandText = str;
                                            cmd.CommandTimeout = 0;
                                            cmd.ExecuteNonQuery();
                                            con.Close();
                                        }
                                        catch { }
                                    }
                                }

                                MessageBox.Show("Se realizó con exito la cancelación del tramite de Escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                                limpiarDatos();
                                gboxConexion.Visibility = Visibility.Hidden;
                            }

                        }
                        else
                        {
                            MessageBox.Show("No se realizó la cancelación del trámite de Escritura de forma correcta\nFilas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                            limpiarDatos();
                            gboxConexion.Visibility = Visibility.Hidden;

                        }

                    }
                     
                   /***************************************************************************************** 
                     Metodo 2 de Cancelación:
                      No exite un registro en movescrituras, solo existe el dato en Historico Pagos
                    *****************************************************************************************
                    */
                    else 
                    {
                        // Actualiza información en la delegacion
                        SqlConnection con = new SqlConnection();
                        SqlCommand cmd = new SqlCommand();
                        clsConfiguracion.Cargar_Datos();
                        con.ConnectionString = clsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        //string str = "";

                        //str = ".dbo.HistoricoPagos set  FechaUltimaMod=getdate(), enviar=1,  TipoMov=130, IdEmpModifica= '" + claveUsuario + "' , Observaciones= '" + txtObservaciones.Text + " Fecha:'+convert(varchar,getdate())";
                        //str =str+"where Cancelado=0 and NumContrato= '" + txtContrato.Text + "' and TipoMov=10 ";
                        //cmd.CommandTimeout = 0;
                        //cmd.CommandText = "Update " + strServer + " " + str;

                        cmd.CommandText = strServer + ".dbo.SP_CancelarTramiteEscritura";                      
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("@numContrato", txtContrato.Text));
                        cmd.Parameters.Add(new SqlParameter("@idEmpleado", claveUsuario));
                        cmd.Parameters.Add(new SqlParameter("@motivo",  txtObservaciones.Text+ " "+txtOficio.Text));
                        cmd.Parameters.Add(new SqlParameter("@tipoCancelado",1));

                        con.Open();
                        filasDel = cmd.ExecuteNonQuery();
                        if (filasDel > 0)
                        {
                            con.Close();                            
                            
                                query = ClsSeguimiento.query;
                                con.Open();

                                try
                                {// Insertar nuevo registro en logOperaciones
                                    string strlog = "";
                                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                                    ClsConfiguracion.Cargar_Datos();
                                    con = new SqlConnection();
                                    cmd = new SqlCommand();
                                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                    cmd.Connection = con;
                                    con.Open();
                                    strlog = ".dbo.LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wCancelarTramiteEscritura','Varias','" + txtContrato.Text.Trim() + "','Cancelación de Tramite  de Escritura', 'NumEscritura:" + numEscritura + ",:Filas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "')";
                                    cmd.CommandText = "Insert into " + strServer.Trim() + " " + strlog;
                                    cmd.CommandTimeout = 0;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                                catch { }
                            

                            //Actualizó la información en la BdEstatal
                            if (filasDel > 0)
                            {
                                strServer = clsFunciones.servidorvinculado(0);
                                con.Open();
                                cmd.CommandText = strServer + ".dbo.SP_CancelarTramiteEscritura";
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add(new SqlParameter("@numContrato", txtContrato.Text));
                                cmd.Parameters.Add(new SqlParameter("@idEmpleado", claveUsuario));
                                cmd.Parameters.Add(new SqlParameter("@motivo", txtObservaciones.Text + " " + txtOficio.Text));
                                cmd.Parameters.Add(new SqlParameter("@tipoCancelado", 1));
                                //cmd.CommandText = "Update " + strServer + " " + str;
                                filasEst = cmd.ExecuteNonQuery();
                                if (filasEst > 0)
                                {
                                    con.Close();
                                      try
                                        {  // Insertar nuevo registro en logoperaciones
                                          string str="";
                                            ClassConfiguracion  ClsConfiguracion = new ClassConfiguracion();
                                            ClsConfiguracion.Cargar_Datos();
                                            con = new SqlConnection();
                                            cmd = new SqlCommand();
                                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                            cmd.Connection = con;
                                            con.Open();
                                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wCancelarTramiteEscritura','Varias','" + txtContrato.Text.Trim() + "','Cancelación de Tramite  de Escritura', 'NumEscritura:" + numEscritura + ",:Filas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "')";
                                            cmd.CommandText = str;
                                            cmd.CommandTimeout = 0;
                                            cmd.ExecuteNonQuery();
                                            con.Close();
                                        }
                                        catch { }
                                    
                                }

                                MessageBox.Show("Se realizó con exito la cancelación del tramite de Escritura. Favor de revisar que el edo de cuenta aparezca de manera correcta.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                                limpiarDatos();
                                gboxConexion.Visibility = Visibility.Hidden;
                            }

                        }
                        else
                        {
                            MessageBox.Show("No se realizó la cancelación del trámite de Escritura de forma correcta\nFilas afectadas Del:" + filasDel + "\n Filas afectdas Estatal:" + filasEst + "", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                            limpiarDatos();
                            gboxConexion.Visibility = Visibility.Hidden;

                        }

                    }

                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }



        private void Window_Loaded(object sender, RoutedEventArgs e)    
        {
                try
                {
                    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();                    
                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wCancelarTramiteEscrituracion','Varias','','Accesó a la ventana Cancelación de Tramite de Escrituración',NULL)";
                    cmd.CommandText = str;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { } 
        }

        private void txtContrato_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtContrato.Text.Length == 0)
            {
                limpiarDatos();             
                rbCancelacion.IsChecked = false;
                rbDevolucion.IsChecked = false;
                gboxConexion.Visibility = Visibility.Hidden;               
            }
        }

        private void rbCancelacion_Checked(object sender, RoutedEventArgs e)
        {
            tipoCancelacion = 2;
            filasDebeAfectar = 5;
            strTitulo = "CANCELACIÓN  DE TRÁMITE DE ESCRITURA Y DEVOLUCION DE DINERO";
            strFecha = "FECHA DE CANCELACION";
            strTexto = "CANCELACIÓN DE TRAMITE DE ESCRITURA Y DEVOLUCION DE DINERO";
            
        }

        private void rbDevolucion_Checked(object sender, RoutedEventArgs e)
        {
            tipoCancelacion = 1;
            filasDebeAfectar = 5;
            strTitulo = "CANCELACIÓN DE TRÁMITE DE ESCRITURA";
            strFecha = "FECHA DE CANCELACIÓN";
            strTexto = "CANCELACIÓN DE TRAMITE DE ESCRITURA DEL MUNICIPIO";
            
        }

        private void cmd_imprimir_Click(object sender, RoutedEventArgs e)
        {
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            HojaCancelacion  objRpt = new HojaCancelacion();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
            Window2 window2 = new Window2();
            WindowsFormsHost host = new WindowsFormsHost();
            DataSet ds = new DataSet();
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_ImprimirEscrituraDevueltaADelegacion";           
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@NumeroContrato", txtContrato.Text));
            cmd.Parameters.Add(new SqlParameter("@NumeroEscritura", ""));  

            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);


            ReportObject rptTitulo = objRpt.Section2.ReportObjects["Text3"];
            TextObject Titulo = (TextObject)rptTitulo;
            Titulo.Text = strTitulo;


            ReportObject rptFecha = objRpt.Section2.ReportObjects["Text5"];
            TextObject Fecha = (TextObject)rptFecha;
            Fecha.Text = strFecha;

            ReportObject rptTexto = objRpt.Section2.ReportObjects["Text11"];
            TextObject Texto = (TextObject)rptTexto;
            Texto.Text = strTexto;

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Entrega','MovEscrituras','" + txtContrato.Text + "','Visualizó y/o imprimió la hoja de cancelacion de tramite de escritura',"+numEscritura+")";
                cmd.CommandText = str;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }

        }

        private void txtObservaciones_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        
        
    }
}
