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
using System.Globalization;
using WpfApplication2.REPORTES;
using WpfApplication2.CLASES;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.Shared;
using System.Threading;
using System.Windows.Forms.Integration;


namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for wCapturaSolCert.xaml
    /// </summary>
    public partial class wCapturaSolCert : Window
    {
        public wCapturaSolCert()
        {
            InitializeComponent();
        }
        public int clave_empleado;
        public string cadenaConexion;
        public int tipoUsuario;
        public int intIdSeguimientoSel;
        public double floatIdLote;
        string accion = "insert";
        string tipoentrega = "F";
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public void cargarDatoslote()
        {
             string str;
            // txtNUmEscritura.Text = num_escritura;
            
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

             str = " SElect Municipios.Municipio,	CatColonia.Colonia, lotes.seccion, lotes.fila, REPLACE(Lotes.manzana,'@','''') AS manzana, Lotes.Lote,";
             str = str + "  SUBSTRING(Antecedentes.Decreto1,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto1)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto1)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Decreto1)+1),";
             str = str + "  SUBSTRING(Antecedentes.Decreto2,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto2)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Decreto2)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Decreto2)+1),";            
            str = str + " SUBSTRING(Antecedentes.Plano,  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Plano)+(case when  CHARINDEX('BAJO LOS DATOS:', Antecedentes.Plano)>0 then LEN('BAJO LOS DATOS:')ELSE 0 END),LEN(Antecedentes.Plano)+1)";
            
             str = str + " FROM    Lotes INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
             str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
             str = str + "INNER JOIN Antecedentes on Antecedentes.IdLote=Lotes.IdLote WHERE Lotes.IdLote= "+floatIdLote;
           

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            cmd.CommandTimeout = 0;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            listViewDetalles.ItemsSource = ds.Tables[0].DefaultView;
            con.Close();
            System.Data.DataRowView renglon;
            try
            {
                renglon = (System.Data.DataRowView)listViewDetalles.Items[0];

                txtMunicipio.Text = renglon.Row.ItemArray[0].ToString();
                txtColonia.Text = renglon.Row.ItemArray[1].ToString();
                txtSeccion.Text = renglon.Row.ItemArray[2].ToString();
                txtFila.Text = renglon.Row.ItemArray[3].ToString();
                txtManzana.Text = renglon.Row.ItemArray[4].ToString();
                txtLote.Text = renglon.Row.ItemArray[5].ToString();
                txtdecreto1.Text=renglon.Row.ItemArray[6].ToString();
                txtFincaAnt.Text = renglon.Row.ItemArray[7].ToString();              
                txtPlanoAnt.Text = renglon.Row.ItemArray[8].ToString();
            }
            catch { }
        }

        public void cargarDatosCertificado()
        {
            string str;
            // txtNUmEscritura.Text = num_escritura;

            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SElect SolicitudDeCertificado,FechaSolicitud,OficioEnvioIRC,FolioEntradaIRC,FechaEntradaIRC,SolventacionOficio,SolventacionFecha,EstatusRegreso,";
            str = str + " Observaciones,Titular ,Finca,TipoEntrega,EntregaDocOficio ,EntregaDocFecha,IdEmpModifica,FechaUltimaMod,AntecedenteDecreto1,AntecedenteFinca ,AntecedentePlano ";
            str = str + " FROM   SeguimientoCertificados ";
            str = str + "WHERE SeguimientoCertificados.IdSeguimiento= " + intIdSeguimientoSel;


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

                txtOficioSol.Text = renglon.Row.ItemArray[0].ToString();
                dtpFechaOficioSol.Text = renglon.Row.ItemArray[1].ToString();
                txtOficioIRC.Text = renglon.Row.ItemArray[2].ToString();
                txtFolioEntradaIRC.Text = renglon.Row.ItemArray[3].ToString();
                dtpFechaEntradaIRC.Text = renglon.Row.ItemArray[4].ToString();
                txtOficioSolv.Text = renglon.Row.ItemArray[5].ToString();
                dtpFechaSolv.Text = renglon.Row.ItemArray[6].ToString();
                try
                {
                    if (System.Convert.ToInt32(renglon.Row.ItemArray[7].ToString()) == 0)
                    {
                        cboxEstatusSolv.SelectedIndex = 0;
                    }
                    else if (System.Convert.ToInt32(renglon.Row.ItemArray[7].ToString()) == 1)
                    {
                        cboxEstatusSolv.SelectedIndex = 1;
                    }
                    else
                    {
                        cboxEstatusSolv.SelectedIndex = -1;
                    }
                }catch
                {cboxEstatusSolv.SelectedIndex = -1;}
               
                txtObservacionesDen.Text = renglon.Row.ItemArray[8].ToString();
                txtFinca.Text = renglon.Row.ItemArray[9].ToString();
                txtTitular.Text = renglon.Row.ItemArray[10].ToString();
               
                txtOficioEntrega.Text=renglon.Row.ItemArray[12].ToString();
                dtpFechaEntrega.Text = renglon.Row.ItemArray[13].ToString();

                txtdecreto1.Text=renglon.Row.ItemArray[16].ToString();
                txtFincaAnt.Text=renglon.Row.ItemArray[17].ToString();
                txtPlanoAnt.Text = renglon.Row.ItemArray[18].ToString();
            }
            catch { }
        }

        public string Versihaymasregistros(string solcer)
        {
            int valorleido=0;
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   COUNT(SeguimientoCertificados.IdSeguimiento) FROM SeguimientoCertificados  where SolicitudDeCertificado='" + solcer + "' group by SolicitudDeCertificado";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valorleido = System.Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valorleido = 0;
            }

            con.Close();
            if (valorleido >= 1)
            {
                return "D";
            }
            else {
                return "F";
            }

        }



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //dtpFechaEntradaIRC.Text = DateTime.Today.Date.ToString();
            //dtpFechaEntrega.Text = DateTime.Today.Date.ToString();
            //dtpFechaOficioSol.Text = DateTime.Today.Date.ToString();
            //dtpFechaSolv.Text = DateTime.Today.Date.ToString();
          
            cargarDatoslote();
            if (intIdSeguimientoSel == 0)
            {
                accion = "insert";
            }
            else {
                accion = "update";
                cargarDatosCertificado();
            } 
        }

        private void cboxEstatusSolv_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idEstatus;
            idEstatus = Convert.ToInt32(cboxEstatusSolv.SelectedIndex.ToString());
            if (idEstatus == 0)
            {
                gboxCorrecto.Visibility = Visibility.Visible;
                gboxDenegado.Visibility = Visibility.Hidden;
            }
            else if (idEstatus == 1)
            {
                gboxCorrecto.Visibility = Visibility.Hidden;
                gboxDenegado.Visibility = Visibility.Visible;
            }
            else {
                gboxCorrecto.Visibility = Visibility.Hidden;
                gboxDenegado.Visibility = Visibility.Hidden;
            }
        }

        private void cmdGuardar_Click(object sender, RoutedEventArgs e)
        {

            if (txtOficioSol.Text.Trim()=="")
            {
                MessageBox.Show("Faltan algunos datos favor de revisarlos antes de guardar");
                return;
            }
            ClsConfiguracion.Cargar_Datos();

            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???

            if (accion == "insert")
            {
                tipoentrega=Versihaymasregistros(txtOficioSol.Text.Trim());
                if (tipoentrega == "D")
                {
                    
                    string strUdpate = "Update SeguimientoCertificados set TipoEntrega='D' where SolicitudDeCertificado='" + txtOficioSol.Text.Trim() + "'";
                    SqlCommand cmmd = new SqlCommand(strUdpate, con);
                    cmmd.CommandText = strUdpate;
                    con.Open();
                    try
                    {
                        if (cmmd.ExecuteNonQuery() == 1)
                        {
                        }

                    }
                    catch { }
                    con.Close();
                }
                string str = "Insert into SeguimientoCertificados(FechaCrea,IdEmpCrea,IdLote,SolicitudDeCertificado,FechaSolicitud,AntecedenteFinca,AntecedentePlano,OficioEnvioIRC,FolioEntradaIRC,FechaEntradaIRC,SolventacionOficio,SolventacionFecha,EstatusRegreso,Observaciones,Titular,Finca,TipoEntrega,EntregaDocOficio,EntregaDocFecha,AntecedenteDecreto1)";
                str = str + " values('" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "','" + clave_empleado + "','" + floatIdLote + "','" + txtOficioSol.Text.Trim() + "',convert(date,'" + dtpFechaOficioSol.Text + "',105),'" + txtFincaAnt.Text.Trim() + "','" + txtPlanoAnt.Text.Trim() + "','" + txtOficioIRC.Text.Trim() + "','"+ txtFolioEntradaIRC.Text + "',convert(date,'" + dtpFechaEntradaIRC.Text+ "',105)" + ",'"+ txtOficioSolv.Text
                    + "',convert(date,'" + dtpFechaSolv.Text + "',105) ,'" + cboxEstatusSolv.SelectedIndex + "','" +txtObservacionesDen.Text.Trim()+"','"+txtTitular.Text.Trim()+"','"+ txtFinca.Text.Trim()+"','"+tipoentrega.Trim()+"','"+txtOficioEntrega.Text.Trim() +"',convert(date,'" + dtpFechaEntrega.Text+ "',105),'"+txtdecreto1.Text+"')";
                SqlCommand cmd = new SqlCommand(str, con);
                cmd.CommandText = str;
                con.Open();
                try
                {
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Información agregada con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ((wRegistrarCer)this.Owner).mostrarInformacion("0");
                        this.Close();

                        try
                        {

                            con = new SqlConnection();
                            cmd = new SqlCommand();
                            con.ConnectionString = cadenaConexion;
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wCapturaSolCert','SeguimientoCertfificados','" + intIdSeguimientoSel + "','Editó información referente al SeguimientoCertificado', 'IdSeguimiento:" + intIdSeguimientoSel + "')";
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }

                    }
                    else { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
                catch { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
                con.Close();
            
            }
            else {

                tipoentrega=Versihaymasregistros(txtOficioSol.Text);

                string str = "Update SeguimientoCertificados set IdEmpModifica='" + clave_empleado + "', FechaUltimaMod='" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "', SolicitudDeCertificado='" + txtOficioSol.Text.Trim() + "', FechaSolicitud=" + "convert(date,'" + dtpFechaOficioSol.Text + "',105)"  +",OficioEnvioIRC='" + txtOficioIRC.Text + "',FolioEntradaIRC='" + txtFolioEntradaIRC.Text + "',FechaEntradaIRC=" + "convert(date,'" + dtpFechaEntradaIRC.Text+ "',105)" + ",SolventacionOficio='" + txtOficioSolv.Text + "'";
                str = str + " ,SolventacionFecha=" + "convert(date,'" + dtpFechaSolv.Text + "',105)" + ", EstatusRegreso='" + cboxEstatusSolv.SelectedIndex + "', Observaciones='" + txtObservacionesDen.Text.Trim() + "', Titular='" + txtTitular.Text.Trim() + "',Finca='" + txtFinca.Text.Trim() + "',TipoEntrega='" + tipoentrega.Trim() + "',EntregaDocOficio='" + txtOficioEntrega.Text.Trim() + "',EntregaDocFecha=" + "convert(date,'" + dtpFechaEntrega.Text + "',105),AntecedenteDecreto1='" + txtdecreto1.Text + "',AntecedenteFinca='" + txtFincaAnt.Text + "',AntecedentePlano='" + txtPlanoAnt.Text + "'";
                str = str + " where IdSeguimiento='" + intIdSeguimientoSel + "'";
                SqlCommand cmd = new SqlCommand(str, con);
                cmd.CommandText = str;
                con.Open();
                try
                {
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Información agregada con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ((wRegistrarCer)this.Owner).mostrarInformacion("0");
                        this.Close();
                        try
                        {

                            con = new SqlConnection();
                            cmd = new SqlCommand();
                            con.ConnectionString = cadenaConexion;
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wCapturaSolCert','SeguimientoCertificados','" + intIdSeguimientoSel + "','Editó información referente al SeguimientoCertificado', 'IdSeguimiento:" + intIdSeguimientoSel + "')";
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                            con.Close();
                            this.Close();
                        }
                        catch { }

                    }
                    else { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
                catch { MessageBox.Show("No se puedo agregar la información", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
                con.Close();
            }
          
        }

        

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {

            if (txtOficioSol.Text.Trim() == "" || txtOficioIRC.Text.Trim() == "")
            {
                MessageBox.Show("Faltan algunos datos favor de revisarlos antes de imprimir");
                return;
            }
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            OficioSolicitudIndividual objRpt = new OficioSolicitudIndividual();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();

            str = "SP_ImprimirOficioCertificadoInd";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@IdSeguimiento", intIdSeguimientoSel));


            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            //ReportObject rpUsuario = objRpt.Section5.ReportObjects["TextUsuario"];
            //TextObject opUsuario = (TextObject)rpUsuario;
            //opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
            crystalReportViewer2.ReportSource = objRpt;
            host.Child = crystalReportViewer2;
            window2.Master.Children.Add(host);
            window2.ShowDialog();



           
          
        }

        private void cmdCancelarEnvio_Click(object sender, RoutedEventArgs e)
        {

            if (txtOficioSol.Text.Trim() == "" || txtOficioIRC.Text.Trim() == "")
            {
                MessageBox.Show("Faltan algunos datos, es imposible cancelar el registro");
                return;
            }

            if (MessageBox.Show("¿Esta seguro de realizar cancelar el regisitro?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SqlConnection con = new SqlConnection();
                
    

                string str = "Update SeguimientoCertificados set IdEmpModifica='" + clave_empleado + "', FechaUltimaMod='" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "', SolicitudDeCertificado=null, FechaSolicitud=null,OficioEnvioIRC=null,FolioEntradaIRC=null,FechaEntradaIRC=null,SolventacionOficio=null";
                str = str + " ,SolventacionFecha=null, EstatusRegreso=null, Observaciones=null, Titular=null,Finca=null,TipoEntrega=null,EntregaDocOficio=null,EntregaDocFecha=null,AntecedenteDecreto1=null,AntecedenteFinca=null,AntecedentePlano=null ";
                str = str + " where IdSeguimiento='" + intIdSeguimientoSel + "'";
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand(str, con);
                cmd.CommandText = str;
                con.Open();
                try
                {
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Registro Cancelado con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                        ((wRegistrarCer)this.Owner).mostrarInformacion("0");
                        this.Close();
                        try
                        {

                            con = new SqlConnection();
                            cmd = new SqlCommand();
                            con.ConnectionString = cadenaConexion;
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wCapturaSolCert','SeguimientoCertificados','" + intIdSeguimientoSel + "','Editó información referente al SeguimientoCertificado', 'IdSeguimiento:" + intIdSeguimientoSel + "')";
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                            con.Close();
                            this.Close();
                        }
                        catch { }

                    }
                    else { MessageBox.Show("No se puedo cancelar el registro", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
                catch { MessageBox.Show("No se puedo cancelar el registro", "Error", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

       
    }
}
