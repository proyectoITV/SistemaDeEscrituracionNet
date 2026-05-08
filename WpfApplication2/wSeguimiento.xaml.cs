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
using System.Threading;
using System.Data;
using System.Windows.Forms.Integration;
using CrystalDecisions.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using Microsoft.Windows.Controls;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    
    //public partial class wSeguimiento : Window
    //{
    //    public Boolean SeguimientoConsulta = false;
    //    ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
    //    public ClassSeguimiento ClsSeguimiento;
    //    ClassFunciones clsFunciones = new ClassFunciones();
    //    Boolean PermisoAprobar = false, CorreccionJuridico = false, PermisoRechazar=false;
    //    Boolean permiso_reimprimir = false;
    //    public string cadenaConexion;
    //    public string dato_capturado;
    //    public string notificacion;
    //    public string contrato;
    //    public string strOperacion = "PENDIENTES";
    //    //   public string strDelegacion;
    //    public string strContrato = "";
    //    public int claveUsuario = 0;
    //    public int tipoUsuario;
    //    string clave_escritura = "";
    //    string idlote = "";
    //    //  string connection = "";
    //    public string strFechaInicio = "";
    //    public string strFechaTermino = "";
    //    public string ObservacionesTecnica = "";
    //    public string ObservacionesFinanzas = "";
    //    string strIdEstatus = "";
    //    string fechamodificacion;
    //    int vDelegacion, vTecnica, vFinanzas, VJuridico;
    //    int intIdDelegacion = 0;
    //    int idDelegacion;
    //    public int intEstatus;
    //    int intLiberaciones = 0;
    //    int intIdmunicipio = 0, intIdColonia = 0;
    //    DateTime dFechaInicio;
    //    DateTime dFechaTermino;
    //    DateTime inicioModulo;
    //    Boolean boolTodas = false;
    //    int valor;
    //    int top = 0;
    //    UMensaje uc_image = new UMensaje();       
    //    ClassFtp classftp = new ClassFtp();
    //    public string nomUsuario = "";
       
    //    public wSeguimiento()
    //    {
    //        InitializeComponent();
    //    }

    //    private void Window_Loaded(object sender, RoutedEventArgs e)
    //    {
            
    //        top = 200;
                
    //        cargarMunicipio();
    //        cargarDelegacion();
    //        ClsSeguimiento = new ClassSeguimiento();

    //        try
    //        {
    //            DateTime hoy = DateTime.Today;
    //            //ValidarPermisos();               //tipoUsuario = tipoUsuario;


               
    //            ClsConfiguracion.Cargar_Datos();
    //            if (ClsConfiguracion.iddelegacion == 06 || ClsConfiguracion.iddelegacion == 0)
    //            {
    //                dtpFechaInicio.Text = "14/05/2012";
    //            }
    //            else if (ClsConfiguracion.iddelegacion == 01)
    //            {
    //                dtpFechaInicio.Text = "03/12/2012";
    //            }
    //            else if (ClsConfiguracion.iddelegacion == 03 || ClsConfiguracion.iddelegacion == 05 || ClsConfiguracion.iddelegacion == 20)
    //            { dtpFechaInicio.Text = "01/02/2013"; }
    //            else if (ClsConfiguracion.iddelegacion == 10 || ClsConfiguracion.iddelegacion == 09 || ClsConfiguracion.iddelegacion == 15)
    //            {
    //                dtpFechaInicio.Text = "17/09/2013";
    //            }
    //            else if (ClsConfiguracion.iddelegacion == 11 || ClsConfiguracion.iddelegacion == 13)
    //            { dtpFechaInicio.Text = "07/10/2013"; }
    //            else if (ClsConfiguracion.iddelegacion == 12 || ClsConfiguracion.iddelegacion == 07 || ClsConfiguracion.iddelegacion == 08 || ClsConfiguracion.iddelegacion == 02 || ClsConfiguracion.iddelegacion == 65
    //                  || ClsConfiguracion.iddelegacion == 19 || ClsConfiguracion.iddelegacion == 17 || ClsConfiguracion.iddelegacion == 18
    //                  || ClsConfiguracion.iddelegacion == 04 || ClsConfiguracion.iddelegacion == 66 || ClsConfiguracion.iddelegacion == 14 || ClsConfiguracion.iddelegacion == 67 || ClsConfiguracion.iddelegacion == 68 || ClsConfiguracion.iddelegacion == 04 || ClsConfiguracion.iddelegacion == 69
    //                )
    //            {
    //                dtpFechaInicio.Text = "02/12/2013";
    //            }



    //            dtpFechaTermino.Text = hoy.ToString("dd/MM/yyyy");

    //            if (CorreccionJuridico == true)
    //                cmd_Aprobar.IsEnabled = true;
    //            //para determinar el grupo de privilegios que tiene el usuario


    //            SqlConnection con = new SqlConnection();

    //            SqlCommand cmd = new SqlCommand();

    //            switch (tipoUsuario)
    //            {
    //                case 58:
    //                    //  chkLiberaciones.Visibility = Visibility.Visible;
    //                    chkLiberaciones.Visibility = Visibility.Hidden;
    //                    //   this.Title = "Modulo para personal de Delegacion";
    //                    break;
    //                case 59:
    //                    //this.Title = "Modulo para personal de Area Tecnica";
    //                    chkLiberaciones.Visibility = Visibility.Hidden;
    //                    break;
    //                case 60:
    //                    //   this.Title = "Modulo para personal de Area de Finanzas";
    //                    chkLiberaciones.Visibility = Visibility.Hidden;
    //                    break;
    //                case 61:
    //                    // this.Title = "Modulo para personal de Area Juridica";
    //                    // chkLiberaciones.Visibility = Visibility.Visible;
    //                    cboxEstatus.Items.Add("POR APROBAR");
    //                    break;
    //                default:
    //                    this.Title = "Modulo general para Seguimiento de Escrituracion";
    //                    cboxEstatus.Items.Add("POR APROBAR");
    //                    break;
    //            }


                
    //            dtpFechaTermino.Text = hoy.ToString("dd/MM/yyyy");

    //            //cmdMostrar_Click(sender, e);
    //           if (tipoUsuario == 61)
    //           {
    //              // cboxEstatus.SelectedIndex = 9;
    //               cboxEstatus.SelectedIndex = 10;

    //               cmdMostrar_Click(sender, e);
    //           }
    //           //else if (tipoUsuario == )
    //           //{
    //           //    cboxEstatus.SelectedIndex = 9;

    //           //    cmdMostrar_Click(sender, e);
    //           //}
    //           else
    //           {

    //               cboxEstatus.SelectedIndex = 0;

    //               cmdMostrar_Click(sender, e);

    //           }
    //           fechamodificacion = ModificacionFecha();
    //           ValidarPermisos(); 

    //        }
    //        catch (System.Exception ex)
    //        {
    //            MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }
    //      lblCargandoEstadisticas.Content = "Cargando Estadisticas!!....";
    //      // new System.Threading.Thread(Totales).Start();

    //        try
    //        {
    //            ClsConfiguracion = new ClassConfiguracion();
    //            ClsConfiguracion.Cargar_Datos();
    //            SqlConnection con = new SqlConnection();
    //            SqlCommand cmd = new SqlCommand();
    //            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //            cmd.Connection = con;
    //            con.Open();
    //            // Registrar las escrituras como empaquetada paqenv = 1
    //            string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Accesó a la ventana seguimiento ',NULL)";
    //            cmd.CommandText = str;
    //            cmd.ExecuteNonQuery();
    //            con.Close();
    //        }
    //        catch { }
           

    //    }

    //    void cargarDelegacion()
    //    {
    //        DataSet ds = new DataSet();
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        con.ConnectionString = cadenaConexion;
    //        cmd = new SqlCommand("SELECT IDDELEGACION, DELEGACION FROM DELEGACIONES WHERE TIPO=0 ORDER BY DELEGACION", con);
    //        SqlDataAdapter sqlDa = new SqlDataAdapter();
    //        sqlDa.SelectCommand = cmd;
    //        sqlDa.Fill(ds);
    //        cboxDelegacion.DataContext = ds.Tables[0].DefaultView;
    //        cboxDelegacion.DisplayMemberPath = "DELEGACION";
    //        cboxDelegacion.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
    //    }
        
    //    void cargarMunicipio()
    //    {

    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        DataSet ds = new DataSet();
    //        SqlConnection con = new SqlConnection(cadenaConexion);
    //        SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);
    //        SqlDataAdapter sqlDa = new SqlDataAdapter();
    //        sqlDa.SelectCommand = cmd;
    //        sqlDa.Fill(ds);
    //        cboxMunicipio.DataContext = ds.Tables[0].DefaultView;
    //        cboxMunicipio.DisplayMemberPath = "Municipio";
    //        cboxMunicipio.SelectedValuePath = "idmunicipio";
    //        cboxMunicipio.SelectedIndex = 0;
    //    }
        
    //    void cargarColonia()
    //    {

    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        DataSet ds = new DataSet();
    //        SqlConnection con = new SqlConnection(cadenaConexion);
    //        SqlCommand cmd = new SqlCommand("select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia", con);
    //        SqlDataAdapter sqlDa = new SqlDataAdapter();
    //        sqlDa.SelectCommand = cmd;
    //        sqlDa.Fill(ds);
    //        cboxColonia.DataContext = ds.Tables[0].DefaultView;
    //        cboxColonia.DisplayMemberPath = "Colonia";
    //        cboxColonia.SelectedValuePath = "IdColonia";
    //        //cboxColonia.SelectedIndex = 0;
    //    }

    //    string ModificacionFecha()
    //    {
    //        string fecha = DateTime.Today.Year.ToString();
    //        if (DateTime.Today.Month < 10)
    //        {
    //            fecha = fecha + "0" + DateTime.Today.Month.ToString();
    //        }
    //        else
    //        {
    //            fecha = fecha + DateTime.Today.Month.ToString();
    //        }

    //        if (DateTime.Today.Day < 10)
    //        {
    //            fecha = fecha + "0" + DateTime.Today.Day.ToString();
    //        }
    //        else
    //        {
    //            fecha = fecha + DateTime.Today.Day.ToString();
    //        }
    //        return fecha;

    //    }
        
    //    void ValidarPermisos()
    //    {
    //        cmd_Cronologia.IsEnabled = false;
    //        int clave_permiso;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        SqlDataReader lectura;
    //        string str;
    //        str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + "and IdEstatus=0 order by idactividad asc";
    //        cmd.CommandText = str;
    //        con.ConnectionString = cadenaConexion;
    //        // cadenaConexion = ((Menu)this.Owner).ClsConfiguracion.Cadena_conexion;
    //        cmd.Connection = con;
    //        con.Open();
    //        lectura = cmd.ExecuteReader();
    //        bool continuar;
    //        continuar = lectura.HasRows;
    //        while (continuar)
    //        {
    //            if (lectura.Read())
    //            {
    //                clave_permiso = lectura.GetInt16(0);
    //                switch (clave_permiso)
    //                {

    //                    case 59:
    //                        cmd_Aprobar.IsEnabled = true;
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoAprobar = true;
    //                        break;
    //                    case 60:
    //                        cmd_Aprobar.IsEnabled = true;
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoAprobar = true;
    //                        tipoUsuario = 60;
    //                        break;
    //                    case 61:
    //                        cmd_Aprobar.IsEnabled = true;
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoAprobar = true;
    //                        break;
    //                    case 71:
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoRechazar = true;
    //                        break;
    //                    case 72:
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoRechazar = true;
    //                        break;
    //                    case 73:
    //                        cmdRechazar.IsEnabled = true;
    //                        PermisoRechazar = true;
    //                        break;
    //                    case 89:
    //                        CorreccionJuridico = true;
    //                        cmd_Aprobar.IsEnabled = true;
    //                        PermisoAprobar = false;
    //                        break;
    //                    case 86:
    //                        cmd_Aprobar.IsEnabled = false;
    //                        cmdRechazar.IsEnabled = false;
    //                        // PermisoAprobar = true;
    //                        break;
    //                    case 87:
    //                        cmd_Aprobar.IsEnabled = false;
    //                        cmdRechazar.IsEnabled = false;
    //                        break;
    //                    case 78:
    //                        permiso_reimprimir= true;
    //                        break;
    //                    case 145:
    //                        cmdRecepExp.Visibility = Visibility.Visible;
    //                        break;
    //                    case 178:
    //                        cmd_Cronologia.IsEnabled = true;
    //                        break;
                       
    //                }
    //            }

    //            else
    //            {
    //                continuar = false;
    //                break;
    //            }
    //        }
    //        if (SeguimientoConsulta == true)
    //        {
    //            cmd_Aprobar.IsEnabled = false;
    //            cmdRechazar.IsEnabled = false;
    //            PermisoAprobar = false;
    //        }

    //    }
        
    //    void ObtenerValores(string Escritura, string Contrato)
    //    {
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str;
    //        str = "SP_ObtenerEstatusContrato";
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.Add(new SqlParameter("@numEscritura", Escritura));
    //        cmd.Parameters.Add(new SqlParameter("@numContrato", Contrato));
    //        cmd.Parameters.Add("@return_Del", SqlDbType.Int).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@return_Tec", SqlDbType.Int).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@return_Fin", SqlDbType.Int).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@return_Jur", SqlDbType.Int).Direction = ParameterDirection.Output;
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.Open();
    //        cmd.CommandTimeout = 0;
    //        cmd.ExecuteNonQuery();
    //        vDelegacion = (int)cmd.Parameters["@return_Del"].Value;
    //        vFinanzas = (int)cmd.Parameters["@return_Fin"].Value;
    //        vTecnica = (int)cmd.Parameters["@return_Tec"].Value;
    //        VJuridico = (int)cmd.Parameters["@return_Jur"].Value;
    //    }
        
    //    void habilitarBotones()
    //    {
    //        cmdMostrar.IsEnabled = true;
    //        cmdImprimir.IsEnabled = true;
    //        cmdBuscar.IsEnabled = true;
    //        cmdSalir.IsEnabled = true;
    //        cmd_Aprobar.IsEnabled = true;
    //        cmdRechazar.IsEnabled = true;
    //        cmd_Detalles.IsEnabled = true;
    //        cmd_Cronologia.IsEnabled = true;


    //    }
        
    //    void DeshabilitarBotones()
    //    {
    //        cmdMostrar.IsEnabled = false;
    //        cmdImprimir.IsEnabled = false;
    //        cmdBuscar.IsEnabled = false;
    //        cmdSalir.IsEnabled = false;
    //        cmd_Aprobar.IsEnabled = false;
    //        cmdRechazar.IsEnabled = false;
    //        cmd_Detalles.IsEnabled = false;
    //        cmd_Cronologia.IsEnabled = false;


    //    }

    //    public Boolean ValidarSiEstaImpresa(string numContrato)
    //    {
    //        Boolean PudeDetener = false;

    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;

    //        str = "SELECT   isnull(MovEscrituras.EscImp,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            valor = System.Convert.ToInt32(cmd.ExecuteScalar());
    //        }
    //        catch (Exception ex)
    //        {

    //            //
    //            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            valor = 0;
    //        }

    //        con.Close();
    //        if (valor == 1)
    //        {
    //            PudeDetener = false;
    //        }

    //        else
    //        {
    //            PudeDetener = true;
    //        }
    //        return PudeDetener;
    //    }
    //    public Boolean ValidarSiRegresoRegistroPublico(string numContrato)
    //    {
    //        Boolean PudeDetener = false;

    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;

    //        str = "SELECT   isnull(MovEscrituras.IRPP,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            valor = System.Convert.ToInt32(cmd.ExecuteScalar());
    //        }
    //        catch (Exception ex)
    //        {

    //            //
    //            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            valor = 0;
    //        }

    //        con.Close();
    //        if (valor ==1)
    //        {
    //            PudeDetener = false;
    //        }

    //        else
    //        {
    //            PudeDetener = true;
    //        }
    //        return PudeDetener;
    //    }
       
    //    public Boolean ValidarContratoCancelado(string numContrato)
    //    {
    //        Boolean contratocancelado = false;

    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;

    //        str = "SELECT   contratos.cancelado FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            valor = System.Convert.ToInt32(cmd.ExecuteScalar());
    //        }
    //        catch (Exception ex)
    //        {

    //            //
    //            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            valor = 0;
    //        }

    //        con.Close();
    //        if (valor == 0)
    //        {
    //            contratocancelado = false;
    //        }

    //        else
    //        {
    //            contratocancelado = true;
    //        }
    //        return contratocancelado;
    //    }
       
    //    public Boolean ValidarLiberacion(string numContrato)
    //    {
    //        Boolean booLibreacion = false;
           
    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;

    //        str = "SELECT   isnull(MovEscrituras.TipoSolicitud,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            valor = System.Convert.ToInt32(cmd.ExecuteScalar());
    //        }
    //        catch (Exception ex)
    //        {

    //            //
    //            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            valor = 0;
    //        }

    //        con.Close();
    //        if (valor != 5 && valor!=7)
    //        {
    //            booLibreacion = false;
    //        }
           
    //        else
    //        {
    //            booLibreacion = true;
    //        }
    //        return booLibreacion;
    //    }
       
    //    void EstatusEscritura(string Contrato, int usuario)
    //    {
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str;
    //        str = "SP_EEstatusEscritura";
    //        cmd.CommandType = CommandType.StoredProcedure;
    //        cmd.Parameters.Add(new SqlParameter("@USUARIO", usuario));
    //        cmd.Parameters.Add(new SqlParameter("@CONTRATO", Contrato));
    //        cmd.Parameters.Add("@ESTATUS", SqlDbType.Int).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@FECHA_INICIO", SqlDbType.DateTime).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@FECHA_FINAL", SqlDbType.DateTime).Direction = ParameterDirection.Output;
    //        cmd.Parameters.Add("@IDDELEGACION", SqlDbType.Int).Direction = ParameterDirection.Output;
         
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.Open();
    //        cmd.CommandTimeout = 0;
    //        cmd.ExecuteNonQuery();
    //        intEstatus = (int)cmd.Parameters["@ESTATUS"].Value;
    //        if (cmd.Parameters["@FECHA_INICIO"].Value.ToString() != "") { dFechaInicio = (DateTime)cmd.Parameters["@FECHA_INICIO"].Value; }
    //        if (cmd.Parameters["@FECHA_FINAL"].Value.ToString() != "") { dFechaTermino = (DateTime)cmd.Parameters["@FECHA_FINAL"].Value; } 
    //        //dFechaTermino = (DateTime)cmd.Parameters["@FECHA_FINAL"].Value;
    //        if (cmd.Parameters["@IDDELEGACION"].Value.ToString() != "") { idDelegacion = (int)cmd.Parameters["@IDDELEGACION"].Value; }          
    //        //idDelegacion = (int)cmd.Parameters["@IDDELEGACION"].Value;
           
    //    }

    //    public void Autotiza_tecnica()
    //    {


    //        ObtenerValores(clave_escritura, strContrato);

    //        decimal medida;
    //        decimal validacion;
    //        object sender = null;
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        String str;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;            // se verifica si la superficie concuerda para el lote si es asi
    //        str = "SELECT distinct isnull(lot.superficie,0)  ";
    //              str = str + "from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //        //where  Cancelado=0 and MovEscrituras.NumEscritura= '" + clave_escritura + "' ";
    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            validacion = System.Convert.ToDecimal(cmd.ExecuteScalar());
    //        }
    //        catch
    //        {
    //            validacion = 0;
    //        }
    //        con.Close();
    //        medida = System.Convert.ToDecimal(dato_capturado);



    //        if ((Decimal.Round(medida, 2) - Decimal.Round(validacion, 2) < System.Convert.ToDecimal(0.015)) && (Decimal.Round(medida, 2) - Decimal.Round(validacion, 2) > System.Convert.ToDecimal(-0.015)))
    //        {


    //            con.Open();
    //            // se ejecuta el update de otro modo no se ejecuta
    //            if (vTecnica == 3)
    //            {
    //                if (vDelegacion == 2)
    //                {  
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobtec = 1,MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vFinanzas == 2)
    //                { 
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1,aprobfin = 4 Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; 
    //                    str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1,  MovEsc.aprobtec = 1, MovEsc.aprobfin = 4 , MovEsc.Doc_OK=1 ,  MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (VJuridico == 2)
    //                { 
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobtec = 1,aprobjur = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' "; 
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobjur = 4,  MovEsc.Doc_OK=1 ,  MovEsc.IdEmpModifica= '" + claveUsuario + "'"; 
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else
    //                { //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update  MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //            }
    //            else
    //                if (vTecnica == 2)
    //                {
    //                    if (vDelegacion == 3)
    //                    {
    //                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobtec = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobtec = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
    //                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                    }
    //                    else if (vFinanzas == 3)
    //                    {
    //                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, aprobfin = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "'where  Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobfin = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                    }
    //                    else if (VJuridico == 3)
    //                    {
    //                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, aprobjur =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobjur =4, MovEsc.Doc_OK=1, IdEmpModifica= '" + claveUsuario + "'";
    //                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                    }
    //                    else
    //                    {
    //                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                    }
    //                }
    //                else
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }

    //            cmd.CommandText = str;
    //            if (cmd.ExecuteNonQuery() == 1)
    //            {
    //                con.Close();
    //                ClsSeguimiento.idelemento = clave_escritura;
    //                ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Tecnica;
    //                ClsSeguimiento.idoperador = claveUsuario;
    //                ClsSeguimiento.fechaoperacion = DateTime.Now;
    //                ClsSeguimiento.fecharegistro = DateTime.Now;
    //                ClsSeguimiento.cantidadoperacion = 0;
    //                ClsSeguimiento.soporte_sustento = "";
    //                ClsSeguimiento.observaciones = ObservacionesTecnica;
    //                ClsSeguimiento.estatus = "A";
    //                if (ClsSeguimiento.Guarda_Seguimiento() == true)
    //                {
    //                    ClsSeguimiento.InsertarRegistro(clave_escritura);
    //                    System.Windows.RoutedEventArgs argumento;
    //                    object vacio = null;
    //                    argumento = (System.Windows.RoutedEventArgs)vacio;
    //                    MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
    //                    try
    //                    {
    //                        ClsConfiguracion = new ClassConfiguracion();
    //                        ClsConfiguracion.Cargar_Datos();
    //                        con = new SqlConnection();
    //                        cmd = new SqlCommand();
    //                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                        cmd.Connection = con;
    //                        con.Open();
    //                        // Registrar las escrituras como empaquetada paqenv = 1
    //                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área técnica de trámite de escrituración',NULL)";
    //                        cmd.CommandText = str;
    //                        cmd.ExecuteNonQuery();
    //                        con.Close();
    //                    }
    //                    catch { }
    //                    cmdMostrar_Click(sender, e);
    //                }
    //            }

    //        }
    //        else
    //        {
    //            MessageBox.Show("El dato capturado para validacion no concuerda con la medida de la superficie registrada para el lote...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

    //        }

    //    }
        
    //    public void Autorizacion_Finanzas()
    //    {

    //        ObtenerValores(clave_escritura, strContrato);
    //        string str;
    //        decimal importe;
    //        decimal validacion;
    //        object sender = null;
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        // se verifica si el importe capturado concuerda con el total abonado, si es asi

    //        str = "SELECT isnull(sum(montopagorecibido),0) from historicopagos inner join lotes on historicopagos.numcontrato = lotes.numcontrato";
    //        str = str + " collate Latin1_General_CI_AS inner join MovEscrituras on lotes.idlote = MovEscrituras.idlote and lotes.NumEscritura = MovEscrituras.NumEscritura ";
    //        str = str + " where   historicopagos.tipomov in (3,13,18,19,41,43,58,62,63,74,75,76,77,78,79)";
    //        str = str + " and historicopagos.Cancelado=0 and MovEscrituras.Cancelado=0 and  lotes.numcontrato=  '" + strContrato + "' ";
    //        cmd.CommandText = str;
    //        con.Open();
    //        try
    //        {
    //            validacion = System.Convert.ToDecimal(cmd.ExecuteScalar());
    //        }
    //        catch
    //        {
    //            validacion = 0;
    //        }
    //        con.Close();

    //       // importe = System.Convert.ToDecimal(dato_capturado);
    //        //igualo para evitar la validación
    //        importe = validacion;

    //            if ((Decimal.Round(importe, 2) - Decimal.Round(validacion, 2) < System.Convert.ToDecimal(0.015)) && (Decimal.Round(importe, 2) - Decimal.Round(validacion, 2) > System.Convert.ToDecimal(-0.015)))
    //        {
    //            // se ejecuta el update de otro modo no se ejecuta
    //            if (vFinanzas == 3)
    //            {
    //                if (vDelegacion == 2)
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vTecnica == 2)
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 1, aprobtec = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (VJuridico == 2)
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 1, aprobjur = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 1, MovEsc.aprobjur = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else { 
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //            }
    //            else if (vFinanzas == 2)
    //            {
    //                if (vDelegacion == 3)
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobfin = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobfin = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vTecnica == 3)
    //                {
    //                  //  str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobtec = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (VJuridico == 3)
    //                {

    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobjur =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobjur =4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //            }
    //            else
    //            {

    //              //  str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1 , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //            }


    //            cmd.CommandText = str;
    //            con.Open();
    //            cmd.ExecuteNonQuery();
    //            con.Close();
    //            ClsSeguimiento.idelemento = clave_escritura;
    //            ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Finanzas;
    //            ClsSeguimiento.idoperador = claveUsuario;
    //            ClsSeguimiento.fechaoperacion = DateTime.Now;
    //            ClsSeguimiento.fecharegistro = DateTime.Now;
    //            ClsSeguimiento.cantidadoperacion = 0;
    //            ClsSeguimiento.soporte_sustento = "";
    //            ClsSeguimiento.estatus = "A";
    //            ClsSeguimiento.observaciones = ObservacionesFinanzas;
    //            if (ClsSeguimiento.Guarda_Seguimiento() == true)
    //            {
    //                ClsSeguimiento.InsertarRegistro(clave_escritura);
    //                System.Windows.RoutedEventArgs argumento;
    //                object vacio = null;
    //                argumento = (System.Windows.RoutedEventArgs)vacio;
    //                MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    con = new SqlConnection();
    //                    cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();
    //                    // Registrar las escrituras como empaquetada paqenv = 1
    //                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área administrativa de trámite de escrituración',NULL)";
    //                    cmd.CommandText = str;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();
    //                }
    //                catch { }
    //                cmdMostrar_Click(sender, e);
    //            }
    //            else { cmdMostrar_Click(sender, e); }
    //        }
    //        else
    //        {
    //            MessageBox.Show("El dato capturado para validacion no concuerda con la suma de abonos registrados en la cuenta del lote...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

    //        }



    //    }
        
    //    public void Autorizacion_Juridica()
    //    {
    //        ObtenerValores(clave_escritura, strContrato);

    //        string str;
    //        object sender = null;
    //        string numero_escritura = "";
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        //// se verifica la fecha de nacimiento del solicitante, si es correcto el dato

    //        str = "SELECT RTRIM(LTRIM(movescrituras.NumEscritura)) from solicitantes inner join solicitudes on ";
    //        str= str+" solicitantes.idsolicitante = solicitudes.idsolicitante inner join contratos on solicitudes.idprograma = contratos.idprograma"; 
    //        str= str+" and solicitudes.iddelegacion = contratos.iddelegacion ";
    //        str= str+" and solicitudes.folio = contratos.folio inner join lotes on contratos.idlote = lotes.idlote ";
    //        str= str+" and contratos.numcontrato = lotes.numcontrato collate  Latin1_General_CI_AS inner join ";
    //        str = str + " MovEscrituras on lotes.idlote = MovEscrituras.idlote and  lotes.NumEscritura = MovEscrituras.NumEscritura";
    //        str= str+" where MovEscrituras.Cancelado=0 and  contratos.cancelado = 0 and MovEscrituras.NumEscritura= '" + clave_escritura + "' ";

    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            numero_escritura = System.Convert.ToString(cmd.ExecuteScalar());
    //        }
    //        catch
    //        {
    //            numero_escritura = "0";
    //        }
    //        con.Close();

    //        if (CorreccionJuridico == true)
    //        {
    //            dato_capturado = numero_escritura;
    //        }

    //        if (dato_capturado.Trim() == numero_escritura.Trim())
    //        //if (dato_capturado == conjuntoCaracteres)
    //        {

    //            // se ejecuta el update de otro modo no se ejecuta
    //            if (VJuridico == 3)
    //            {
    //                if (vDelegacion == 2)
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vTecnica == 2)
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobtec = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vFinanzas == 2)
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobfin = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobfin = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }

    //            }
    //            else if (VJuridico == 2)
    //            {
    //                if (vDelegacion == 3)
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, aprobdel = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vTecnica == 3)
    //                {
    //                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobtec = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else if (vFinanzas == 3)
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobfin =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobfin =4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }
    //                else
    //                {
    //                   // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //                }

    //            }

    //            else
    //            {

    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, IdEmpModifica= '" + claveUsuario + "'  where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'"; 
    //            }



    //            cmd.CommandText = str;
    //            con.Open();
    //            cmd.ExecuteNonQuery();
    //            con.Close();

    //            ClsSeguimiento.idelemento = clave_escritura;
    //            if (CorreccionJuridico==true){
    //                ClsSeguimiento.idaccion = Tipo_Accion.Correccion_Juridico;
    //            }else
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Juridico;
                  
    //            }
    //            ClsSeguimiento.idoperador = claveUsuario;
    //            ClsSeguimiento.fechaoperacion = DateTime.Now;
    //            ClsSeguimiento.fecharegistro = DateTime.Now;
    //            ClsSeguimiento.cantidadoperacion = 0;
    //            ClsSeguimiento.soporte_sustento = "";
    //            ClsSeguimiento.estatus = "A";
    //            ClsSeguimiento.observaciones = "";
    //            if (ClsSeguimiento.Guarda_Seguimiento() == true)
    //            {
    //                ClsSeguimiento.InsertarRegistro(clave_escritura);

    //                System.Windows.RoutedEventArgs argumento;
    //                object vacio = null;
    //                argumento = (System.Windows.RoutedEventArgs)vacio;
    //                MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    con = new SqlConnection();
    //                    cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();
    //                    // Registrar las escrituras como empaquetada paqenv = 1
    //                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área júridica-trámite de escrituración',NULL)";
    //                    cmd.CommandText = str;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();
    //                }
    //                catch { }
    //                cmdMostrar_Click(sender, e);
    //            }
    //        }
    //        else
    //        {
    //            MessageBox.Show("El dato capturado para validacion no concuerda con el que aparece en la pantalla...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

    //        }


    //    }
        
    //    public void Registrar_Rechazo()
    //    {
    //        fechamodificacion = ModificacionFecha();

    //        object sender = null;
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str = "";
    //        //if (tipoUsuario == 58)
    //        //{
    //        //    if (notificacion == "DELEGACION")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobdel=2 , Doc_OK=0 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "TECNICA")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "FINANZAS")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "JURIDICO")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobjur=3 where  NumEscritura= '" + clave_escritura + "' "; }

    //        //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
    //        //}
    //        //else
    //        if (tipoUsuario == 59)
    //        {

    //            if (notificacion == "DELEGACION")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(),  enviar=1, aprobtec = 2 , aprobdel=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 ,Doc_OK=0, aprobfin=3, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 ,MovEsc.Doc_OK=0, MovEsc.aprobfin=3, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                
    //            }
    //            else if (notificacion == "JURIDICO")
    //            { 
    //               // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2  ,Doc_OK=0, aprobjur=3 , IdEmpModifica= '" + claveUsuario + "'where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2  ,MovEsc.Doc_OK=0, aprobjur=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Tecnica;


    //        }
    //        else if (tipoUsuario == 60)
    //        {
    //            if (notificacion == "DELEGACION")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , aprobdel=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            {
    //               // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            {
    //               // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "JURIDICO")
    //            { 
    //               // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobjur=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobjur=3 ,MovEsc.Doc_OK=0, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }


    //            // se activa campo de finanzas

    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Finanzas;

    //        }
    //        else
    //        {

    //            if (notificacion == "DELEGACION")
    //            {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                 str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobdel=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                 str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            {   
    //                ///str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2  , MovEsc.aprobfin=3, MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "JURIDICO")
    //            {    //str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else
    //            {
    //               // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }

    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;


    //        }
    //        cmd.CommandText = str;
    //        con.Open();
    //        cmd.ExecuteNonQuery();
    //        con.Close();
    //        ClsSeguimiento.idelemento = clave_escritura;

    //        ClsSeguimiento.idoperador = claveUsuario;
    //        ClsSeguimiento.fechaoperacion = DateTime.Now;
    //        ClsSeguimiento.fecharegistro = DateTime.Now;
    //        ClsSeguimiento.cantidadoperacion = 0;
    //        ClsSeguimiento.estatus = "A";
    //        ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
    //        ClsSeguimiento.observaciones = dato_capturado;
    //        ClsSeguimiento.Guarda_Seguimiento();
    //        ClsSeguimiento.InsertarRegistro(clave_escritura);
    //        System.Windows.RoutedEventArgs argumento;
    //        object vacio = null;
    //        argumento = (System.Windows.RoutedEventArgs)vacio;

    //        MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //        try
    //        {
    //            ClsConfiguracion = new ClassConfiguracion();
    //            ClsConfiguracion.Cargar_Datos();
    //            con = new SqlConnection();
    //            cmd = new SqlCommand();
    //            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //            cmd.Connection = con;
    //            con.Open();
    //            // Registrar las escrituras como empaquetada paqenv = 1
    //             str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Detención de trámite',NULL)";
    //            cmd.CommandText = str;
    //            cmd.ExecuteNonQuery();
    //            con.Close();
    //        }
    //        catch { }
    //        cmdMostrar_Click(sender, e);
           

    //    }

    //    public string ObtenerTipoUsuario(int tipo)
    //    {
    //        if (tipo == 59)
    //        { return "TECNICA"; }
    //         else if (tipo == 60)
    //        { return "FINANZAS"; }
    //        else if (tipo == 61)
    //        { return "JURIDICO"; }
    //        else
    //        { return "DELEGACION"; }
            
           
    //    }
        
    //    public void Recepcion_Expediente()
    //    {
    //        fechamodificacion = ModificacionFecha();

    //        object sender = null;
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str = "";

    //        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, ExpedienteRecibido=1 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
    //        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.aprobJur=NULL, MovEsc.enviar=1, MovEsc.ExpedienteRecibido=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";

    //        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Expediente;
    //        cmd.CommandText = str;
    //        con.Open();
    //        cmd.ExecuteNonQuery();
    //        con.Close();
    //        ClsSeguimiento.idelemento = clave_escritura;
    //        ClsSeguimiento.idoperador = claveUsuario;
    //        ClsSeguimiento.fechaoperacion = DateTime.Now;
    //        ClsSeguimiento.fecharegistro = DateTime.Now;
    //        ClsSeguimiento.cantidadoperacion = 0;
    //        ClsSeguimiento.estatus = "A";
    //        ClsSeguimiento.soporte_sustento =  ObtenerTipoUsuario(tipoUsuario);
    //        ClsSeguimiento.observaciones = dato_capturado;
    //        ClsSeguimiento.Guarda_Seguimiento();
    //        ClsSeguimiento.InsertarRegistro(clave_escritura);
    //        System.Windows.RoutedEventArgs argumento;
    //        object vacio = null;
    //        argumento = (System.Windows.RoutedEventArgs)vacio;

    //        MessageBox.Show("Se registró la recepción del expediente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //        try
    //        {
    //            ClsConfiguracion = new ClassConfiguracion();
    //            ClsConfiguracion.Cargar_Datos();
    //            con = new SqlConnection();
    //            cmd = new SqlCommand();
    //            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //            cmd.Connection = con;
    //            con.Open();
    //            // Registrar las escrituras como empaquetada paqenv = 1
    //            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Recepcion del Expediente (Tramite de Escritura)',NULL)";
    //            cmd.CommandText = str;
    //            cmd.ExecuteNonQuery();
    //            con.Close();
    //        }
    //        catch { }
    //        cmdMostrar_Click(sender, e);
           


    //    }
    //    //public void Registrar_Finca()
    //    //{


    //    //    SqlConnection con = new SqlConnection();
    //    //    SqlCommand cmd = new SqlCommand();
    //    //    String str;
    //    //    con.ConnectionString = cadenaConexion;
    //    //    cmd.Connection = con;

    //    //    str = "update MovEscrituras set aprobdel = 1, aprobtec = 1, aprobjur = 1, aprobfin = 1, escimp = 1, rf=1, CertNot = 1, IRPP = 1 ,IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
    //    //    cmd.CommandText = str;
    //    //    con.Open();
    //    //    cmd.ExecuteNonQuery();
    //    //    con.Close();
    //    //    ClsSeguimiento.idelemento = clave_escritura;
    //    //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Juridico;
    //    //    ClsSeguimiento.idoperador = claveUsuario;
    //    //    ClsSeguimiento.fechaoperacion = DateTime.Now;
    //    //    ClsSeguimiento.fecharegistro = DateTime.Now;
    //    //    ClsSeguimiento.cantidadoperacion = 0;
    //    //    ClsSeguimiento.soporte_sustento = "";
    //    //    ClsSeguimiento.observaciones = " Escritura concluida FINCA " + dato_capturado;
    //    //    ClsSeguimiento.Guarda_Seguimiento();
    //    //    ClsSeguimiento.InsertarRegistro(clave_escritura);

    //    //    System.Windows.RoutedEventArgs argumento;
    //    //    object vacio = null;
    //    //    argumento = (System.Windows.RoutedEventArgs)vacio;

    //    //}
    //    public void Detencion_Juridico(string accion, string opcion, string observaciones,int reimpresion)
    //    {
    //        string str = "";
    //        ClsConfiguracion = new ClassConfiguracion();
    //        ClsConfiguracion.Cargar_Datos();
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //        cmd.Connection = con;
    //        string observaciones2 = "";
    //        object sender = null;
    //        string strlOG = ""; 

    //        RoutedEventArgs e = null;
    //        ClsSeguimiento = new ClassSeguimiento();
    //        if (accion=="Detener")
    //        {
    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;
    //            if (opcion == "DELEGACION")
    //            {
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2 , aprobdel=3 ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 2 , MovEsc.aprobdel=3 ";
    //            }
    //            else if (opcion == "TECNICA")
    //            {
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv=0, aprobjur = 2 , aprobtec=3  ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.paqenv=0, MovEsc.aprobjur = 2 , MovEsc.aprobtec=3  ";
    //            }
    //            else if (opcion == "FINANZAS")
    //            {
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2  , aprobfin=3";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 2  , MovEsc.aprobfin=3";
    //            }
    //            else if (opcion == "JURIDICO")
    //            {
    //               // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3  ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 3  ";
    //            }
    //            else if (opcion == "JURIDICO-PLANTILLA")
    //            {
    //               // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 5  ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 5  ";
    //            }

    //          //  if (reimpresion == 0 && validar() > 0)
    //          //  {
    //          //      if (reimpresion == 0)
    //          //      {
    //          //          if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reimpresion?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
    //          //          {

    //          //              str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //          //              observaciones2 = "REIMPRESION DE LA ESCRITURA";
    //          //              strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + "Activo la reimpresión de la escritura; Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
    //          //          }
    //          //          else
    //          //          {
    //          //              str = str + ", EscImp=1 , IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //          //              strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
    //          //          }

    //          //      }
    //          //      else
    //          //      {
    //          //          str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //          //          observaciones2 = "REIMPRESION DE LA ESCRITURA";
    //          //          strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Activo la reimpresión de la escritura; Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
    //          //      }
    //          //  }
    //          //  else
    //          //{
    //             // str = str + ",  IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //              str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //              strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Notificación: "+opcion + "','NumEsc:" + clave_escritura + "')";
    //          // }

    //            cmd.CommandText = str;
    //            con.Open();
    //            if (cmd.ExecuteNonQuery() == 1)
    //            {


    //                con.Close();
                   
    //                ClsSeguimiento.idelemento = clave_escritura;                    
    //                ClsSeguimiento.idoperador = claveUsuario;
    //                ClsSeguimiento.fechaoperacion = DateTime.Now;
    //                ClsSeguimiento.fecharegistro = DateTime.Now;
    //                ClsSeguimiento.cantidadoperacion = 0;
    //                ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + opcion;
    //                ClsSeguimiento.estatus = "A";
    //                ClsSeguimiento.observaciones = observaciones + "; " + observaciones2;
    //                ClsSeguimiento.Guarda_Seguimiento();
    //                ClsSeguimiento.InsertarRegistro(clave_escritura);
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    con = new SqlConnection();
    //                    cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();                    
    //                    cmd.CommandText = strlOG;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();



                       
    //                }
    //                catch { }
    //                System.Windows.RoutedEventArgs argumento;
    //                object vacio = null;
    //                argumento = (System.Windows.RoutedEventArgs)vacio;
    //                MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                cmdMostrar_Click(sender, e);
    //            }
    //            else
    //            {
    //                MessageBox.Show("No se pudo registrar la detención de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //                return;
    //            }


    //        }
    //        else if (accion == "Enviar")
    //        {


    //            string strEnvio = "";

    //            int ultimaaccion =validar();

    //            //Certificacion
    //            //   str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1" ;
    //            if (opcion == "CERTIFICACION")
    //            {
    //                strEnvio = "CERTIFICACION";                   
    //               // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.CerNot=0 ,MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.CerNot=0 ,MovEsc.FirmasInt=0,MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0";
                  
    //            }
    //            //Firmas Internas
    //            else if (opcion == "FIRMAS INTERNAS")
    //            {
    //                strEnvio = "FIRMAS INTERNAS";                    
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasInt=0,MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0 ";
                  
    //            }
    //            //Firmas Director Juridico
    //            else if (opcion == "FIRMAS DIRECTOR JURIDICO")
    //            {
    //                strEnvio = "FIRMAS JURIDICO";
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0 ";
                  
    //            }
    //            //Firmas Director General 
    //            else if (opcion == "FIRMAS DIRECTOR GENERAL")
    //            {
    //                strEnvio = "FIRMAS DIRECTOR GENERAL";               
    //                //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
    //                 str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0";
                   
                
    //            }
    //            //Sello y Firma
    //            else if (opcion == "SELLO Y FIRMA")
    //            {
    //                strEnvio = "SELLO Y FIRMA";                    
    //               // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.SelloNot=0,MovEsc.IRPP=0 ";
                  
    //            }
    //            //Registro Publico
    //            else if (opcion == "REGISTRO PUBLICO")
    //            {
    //                strEnvio = "IRPP";                  
    //               // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.IRPP=0 ";
    //                str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.IRPP=0 ";
                 
    //            }
    //            else
    //            {
    //                MessageBox.Show("No se ha seleccionado a donde se va volver enviar la escritura", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //                return;
    //            }


    //            if (ultimaaccion == 68) // FIRMAS INTERNAS
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Certificacion;
    //            }
    //            if (ultimaaccion == 69) // FIRMAS INTERNAS
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasInternas;
    //            }
    //            else if (ultimaaccion == 94) //DIRECTOR JURIDICO
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorJur;
    //            }
    //            else if (ultimaaccion == 82) //DIRECTOR GENERAL
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorGral;
    //            }
    //            else if (ultimaaccion == 81) //SELLO Y FIRMA
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_SelloFirma;
    //            }

    //            else if (ultimaaccion == 70) //REGISTRO PUBLICO
    //            {
    //                ClsSeguimiento.idaccion = Tipo_Accion.Rececpicon_RPP;
    //            }

    //            if (reimpresion == 0)
    //            {
    //                if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reipresion?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
    //                {
    //                    //str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                    str = str + " , MovEsc.EscImp=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                       
    //                    observaciones2 = "REIMPRESION DE LA ESCRITURA";
    //                    strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + "; Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
    //                }
    //                else
    //                {
    //                    //str = str + ",  IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                    str = str + ",  MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //                    strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";
    //                }

    //            }
    //            else
    //            {
    //                //str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                str = str + " , MovEsc.EscImp=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //                observaciones2 = "LA REIMPRESION DE LA ESCRITURA";
    //                strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + "; Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
    //            }


            

    //            con.Open();
    //            cmd.CommandText = str;
    //            if (cmd.ExecuteNonQuery() == 1)
    //            {
    //                con.Close();
    //                //  registrar en seguimiento la operacion de impresion de la escritura
    //                ClsSeguimiento.idelemento = clave_escritura;                    
    //                ClsSeguimiento.idoperador = claveUsuario;
    //                ClsSeguimiento.fechaoperacion = DateTime.Now;
    //                ClsSeguimiento.fecharegistro = DateTime.Now;
    //                ClsSeguimiento.cantidadoperacion = 0;
    //                ClsSeguimiento.soporte_sustento = "";
    //                ClsSeguimiento.estatus = "A";
    //                ClsSeguimiento.observaciones = "SE ACTIVO EL REENVIO DE LA SOLICITUD A " + strEnvio + ";"+observaciones2+", MOTIVO: " + observaciones + "";
    //                ClsSeguimiento.Guarda_Seguimiento();
    //                ClsSeguimiento.InsertarRegistro(clave_escritura);
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    con = new SqlConnection();
    //                    cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();
    //                    // Registrar las escrituras como empaquetada paqenv = 1
    //                    ///str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";
    //                    strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
    //                    cmd.CommandText = strlOG;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();




    //                }
    //                catch { }
    //                System.Windows.RoutedEventArgs argumento;
    //                object vacio = null;
    //                argumento = (System.Windows.RoutedEventArgs)vacio;
    //                MessageBox.Show("Se registro que el reenvio del trámite a " + strEnvio, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                cmdMostrar_Click(sender, e);


    //            }/*
    //            else if (reimpresion==1  && accion=="")
    //            {
    //                int ultimaaccion = validar();
    //                if (observaciones == "")
    //                {
    //                    MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //                    return;
    //                }

    //                if (ultimaaccion == 68) // FIRMAS INTERNAS
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Certificacion;                      
    //                }
    //                if (ultimaaccion == 69) // FIRMAS INTERNAS
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasInternas;
    //                }
    //                else if (ultimaaccion == 94) //DIRECTOR JURIDICO
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorJur;
    //                }
    //                else if (ultimaaccion == 82) //DIRECTOR GENERAL
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorGral;
    //                }
    //                else if (ultimaaccion == 81) //SELLO Y FIRMA
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_SelloFirma;
    //                }

    //                else if (ultimaaccion == 70) //REGISTRO PUBLICO
    //                {
    //                    ClsSeguimiento.idaccion = Tipo_Accion.Rececpicon_RPP;
    //                }
                   
    //                con.Open();
    //                str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, escimp = 0 , paqenv=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and numescritura = '" + clave_escritura + "' ";
    //                cmd.CommandText = str;

    //                        if (cmd.ExecuteNonQuery() == 1)
    //                {
    //                    con.Close();


    //                            //  registrar en seguimiento la operacion de impresion de la escritura

    //                    ClsSeguimiento.idelemento = clave_escritura;
    //                    ClsSeguimiento.idoperador = claveUsuario;
    //                    ClsSeguimiento.fechaoperacion = DateTime.Now;
    //                    ClsSeguimiento.fecharegistro = DateTime.Now;
    //                    ClsSeguimiento.cantidadoperacion = 0;
    //                    ClsSeguimiento.soporte_sustento = "";
    //                    ClsSeguimiento.estatus = "A";
    //                    ClsSeguimiento.observaciones = "SE ACTIVO LA REIMPRESION DE LA ESCRITURA, MOTIVO: " + observaciones;
    //                    ClsSeguimiento.Guarda_Seguimiento();
    //                    ClsSeguimiento.InsertarRegistro(clave_escritura);
                       
    //                    try
    //                    {
    //                        ClsConfiguracion = new ClassConfiguracion();
    //                        ClsConfiguracion.Cargar_Datos();
    //                        con = new SqlConnection();
    //                        cmd = new SqlCommand();
    //                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                        cmd.Connection = con;
    //                        con.Open();
    //                        // Registrar las escrituras como empaquetada paqenv = 1
    //                        ///str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";

    //                        cmd.CommandText = strlOG;
    //                        cmd.ExecuteNonQuery();
    //                        con.Close();




    //                    }
    //                    catch { }
    //                    System.Windows.RoutedEventArgs argumento;
    //                    object vacio = null;
    //                    argumento = (System.Windows.RoutedEventArgs)vacio;
    //                    MessageBox.Show("Se registro que el reenvio del trámite a " + strEnvio, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                    cmdMostrar_Click(sender, e);
    //                }
    //                else
    //                {
    //                    MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //                }
    //            }*/

    //            else
    //            {
    //                MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //                return;
    //            }

    //        }






            
    //    }

    //    public void Registrar_()
    //    {
    //        fechamodificacion = ModificacionFecha();

    //        object sender = null;
    //        RoutedEventArgs e = null;
    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str = "";
    //        //if (tipoUsuario == 58)
    //        //{
    //        //    if (notificacion == "DELEGACION")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobdel=2 , Doc_OK=0 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "TECNICA")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "FINANZAS")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
    //        //    else if (notificacion == "JURIDICO")
    //        //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobjur=3 where  NumEscritura= '" + clave_escritura + "' "; }

    //        //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
    //        //}
    //        //else
    //        if (tipoUsuario == 59)
    //        {

    //            if (notificacion == "DELEGACION")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(),  enviar=1, aprobtec = 2 , aprobdel=3 ,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec=2 ,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec=2 ,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
    //                 str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 ,Doc_OK=0, aprobfin=3 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 ,MovEsc.Doc_OK=0, MovEsc.aprobfin=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "JURIDICO")
    //            {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2  ,Doc_OK=0, aprobjur=3 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2  ,MovEsc.Doc_OK=0, MovEsc.aprobjur=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }

    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Tecnica;


    //        }
    //        else if (tipoUsuario == 60)
    //        {
    //            if (notificacion == "DELEGACION")
    //            {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , aprobdel=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "JURIDICO")
    //            {   
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobjur=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobjur=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }


    //            // se activa campo de finanzas

    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Finanzas;

    //        }
    //        else
    //        {

    //            if (notificacion == "DELEGACION")
    //            { 
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobdel=3,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "TECNICA")
    //            {
    //                //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "FINANZAS")
    //            {
    //                 //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2  , MovEsc.aprobfin=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                 str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }
    //            else if (notificacion == "JURIDICO")
    //            {  
    //                //str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
    //                str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
    //            }

    //            ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;


    //        }
    //        cmd.CommandText = str;
    //        con.Open();
    //        cmd.ExecuteNonQuery();
    //        con.Close();
    //        ClsSeguimiento.idelemento = clave_escritura;

    //        ClsSeguimiento.idoperador = claveUsuario;
    //        ClsSeguimiento.fechaoperacion = DateTime.Now;
    //        ClsSeguimiento.fecharegistro = DateTime.Now;
    //        ClsSeguimiento.cantidadoperacion = 0;
    //        ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
    //        ClsSeguimiento.observaciones = dato_capturado;
    //        ClsSeguimiento.estatus = "A";
    //        ClsSeguimiento.Guarda_Seguimiento();
    //        ClsSeguimiento.InsertarRegistro(clave_escritura);
    //        System.Windows.RoutedEventArgs argumento;
    //        object vacio = null;
    //        argumento = (System.Windows.RoutedEventArgs)vacio;

    //        MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //        cmdMostrar_Click(sender, e);
    //       // Totales();

    //    }

    //    void Pendientes()
    //    {

    //        try
    //        {
    //           // Totales();
    //            SqlConnection con = new SqlConnection();
    //            SqlDataAdapter ad = new SqlDataAdapter();
    //            SqlCommand cmd = new SqlCommand();
    //            string str;
    //            if (boolTodas == true)
    //            {
    //                str = "SP_DatosSolicitudesPendientes1";
                    

    //                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //            }
    //            else
    //            {
    //                str = "SP_EDatosSolicitudesPendientes_Top";
                   

    //                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //                cmd.Parameters.Add(new SqlParameter("Top", top));
    //            }

                
    //            cmd.CommandType = CommandType.StoredProcedure;
               
    //            cmd.CommandText = str;
    //            ad.SelectCommand = cmd;
    //            con.ConnectionString = cadenaConexion;
    //            cmd.Connection = con;
    //            cmd.CommandTimeout = 0;
    //            DataSet ds = new DataSet();
    //            ad.Fill(ds);
    //            con.Close();


    //            this.Dispatcher.Invoke((ThreadStart)delegate
    //            {
    //                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

    //                try
    //                {
    //                    localizar(strContrato);
    //                }
    //                catch { }
    //                stpMensaje.Children.Remove(uc_image);
    //                habilitarBotones();
    //                ValidarPermisos();

    //                if (PermisoAprobar == true)
    //                {
    //                    cmd_Aprobar.IsEnabled = true;
    //                    cmdRechazar.IsEnabled = true;
    //                    if (tipoUsuario == 61 && strOperacion == "PENDIENTES")
    //                    {
    //                       // cmdRechazar.IsEnabled = false;
    //                        cmd_Aprobar.IsEnabled = false;
    //                    }
    //                }
    //                else
    //                {
    //                    cmdRechazar.IsEnabled = false;
    //                    cmd_Aprobar.IsEnabled = false;
    //                }
    //                if (PermisoRechazar == true)
    //                {
    //                    cmdRechazar.IsEnabled = true;

    //                }


    //            });


    //        }
    //        catch (System.Exception ex)
    //        {
    //            MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }


    //    }
        
    //    void Corregidas()
    //    {
    //        // new System.Threading.Thread(Totales).Start();          

    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;
            
        
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesCorregidas1";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesCorregidas_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }

    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);

    //        con.Close();


    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            //for (int i = 0; i < dgSeguimiento.Items.Count; i++)
    //            //{
    //            //    // buscar la clave de la escritura a modificar

    //            //    renglon = (System.Data.DataRowView)dgSeguimiento.Items[i];
    //            //    if (renglon.Row.ItemArray[0].ToString() == "1")                    
    //            //}
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();

    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            //if (PermisoAprobar == true)
    //            //{
    //            //    cmdRechazar.IsEnabled = true;
    //            //    cmd_Aprobar.IsEnabled = true;
    //            //}
    //            //else if (CorreccionJuridico == true && PermisoAprobar == false)
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = false;
    //            //}
    //            if (PermisoAprobar == true || CorreccionJuridico == true)
    //            {

    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = true;


    //            }
    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //            if (PermisoRechazar == true)
    //            {
    //                cmdRechazar.IsEnabled = true;

    //            }

    //            //if (permiso_reimprimir == true)
    //            //{
    //            //    cmdReimpresion.Visibility = Visibility.Visible;

    //            //}

    //        });

           


    //    }
        
    //    void EnTramite()
    //    {
    //       // Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str;
            

            
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesEnTramite";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesEnTramite_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }

    //        cmd.CommandText = str;
    //        cmd.CommandTimeout = 0;
    //        ad.SelectCommand = cmd;
           


    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);


    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            if (PermisoAprobar == true)
    //            {
    //                cmd_Aprobar.IsEnabled = true;
    //                cmdRechazar.IsEnabled = false;
    //            }
    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //            if (PermisoRechazar == true)
    //            {
    //                cmdRechazar.IsEnabled = true;

    //            }



    //        });




    //    }

     
    //    void Aprobados()
    //    {
    //       // Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str;
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesAutorizadas1";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                
    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesAutorizadas_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);


    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
              

    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            if (PermisoAprobar == true)
    //            {
    //                cmd_Aprobar.IsEnabled = false;
    //                cmdRechazar.IsEnabled = true;
    //            }
    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //            if (PermisoRechazar == true)
    //            {
    //                cmdRechazar.IsEnabled = true;

    //            }
    //            //if (permiso_reimprimir == true)
    //            //{
    //            //    cmdReimpresion.Visibility = Visibility.Visible;

    //            //}


    //        });




    //    }
        
    //    void Entregadas()
    //    {
    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        string str;
    //        str = "SP_DatosSolicitudesEntregadas1";
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesEntregadas1";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesEntregadas_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandType = CommandType.StoredProcedure;

            

    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;

    //        cmd.CommandTimeout = 0;
    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);


    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }
    //            //if (PermisoAprobar == true)
    //            //{
    //            //    cmd_Aprobar.IsEnabled = false;
    //            //    cmdRechazar.IsEnabled = false;
    //            //}
    //            //else
    //            //{
    //            cmdRechazar.IsEnabled = false;
    //            cmd_Aprobar.IsEnabled = false;
    //            // }


    //        });




    //    }
        
    //    void Detenidos()
    //    {
    //       // Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;
          
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesDetenidas1";


    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesDetenidas_Top";


    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandType = CommandType.StoredProcedure;
                       
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);

    //        con.Close();


    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            //if (PermisoAprobar == true)
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = true;
    //            //}
    //            if (PermisoAprobar == true || CorreccionJuridico == true)
    //            {

    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = true;
    //            }

    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
                


    //        });



    //    }
        
    //    void Rechazados()
    //    {
    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;
         
         
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesRechazadas";
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesRechazadas_Top";             
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandType = CommandType.StoredProcedure;
            
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);

    //        con.Close();


    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            //if (PermisoAprobar == true)
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = true;
    //            //}
    //            //else
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = false;
    //            //}
    //            cmdRechazar.IsEnabled = false;
    //            cmd_Aprobar.IsEnabled = false;

    //        });



    //    }
        
    //    void Finiquitados()
    //    {
    //      //  Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;
          
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesFinalizadas1";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesFinalizadas_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }

           
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);

    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }
    //            cmd_Aprobar.IsEnabled = false;
    //            cmdRechazar.IsEnabled = false;

    //        });




    //    }
        
    //    void Devueltos()
    //    {
    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;            
    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesDevueltos";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesDevueltos_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }


    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);


    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            if (PermisoAprobar == true || CorreccionJuridico == true)
    //            {
    //                //if (tipoUsuario == 59)
    //                //{
    //                //    cmdRechazar.IsEnabled = true;
    //                //    cmd_Aprobar.IsEnabled = true;
    //                //}
    //                if (PermisoRechazar == true && PermisoAprobar == true)
    //                {
    //                    cmdRechazar.IsEnabled = true;
    //                    cmd_Aprobar.IsEnabled = true;
    //                }
    //                else if (PermisoRechazar == true && PermisoAprobar == false)
    //                {
    //                    cmdRechazar.IsEnabled = true;
    //                    cmd_Aprobar.IsEnabled = false;
    //                }
    //                //else
    //                //{
    //                //    cmdRechazar.IsEnabled = true;
    //                //    cmd_Aprobar.IsEnabled = true;
    //                //}
    //            }

    //            else if (PermisoRechazar == true && PermisoAprobar == false)
    //            {
    //                cmdRechazar.IsEnabled = true;
    //                cmd_Aprobar.IsEnabled = false;
    //            }

    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
               



    //        });




    //    }
        
    //    void PorAprobar()
    //    {
    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;
           

    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesPorAprobarJuridico";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesPorAprobarJuridico_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;


    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);


    //        con.Close();

    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;


    //            cmdMostrar.IsEnabled = true;
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            if (PermisoAprobar == true && PermisoRechazar==true)
    //            {
    //                cmdRechazar.IsEnabled = true;
    //                cmd_Aprobar.IsEnabled = true;
    //            }
    //            else if (CorreccionJuridico == true && PermisoAprobar == false)
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //            else if (PermisoRechazar == true && PermisoAprobar == false)
    //            {
    //                cmdRechazar.IsEnabled = true;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //            else
    //            {
    //                cmdRechazar.IsEnabled = false;
    //                cmd_Aprobar.IsEnabled = false;
    //            }
    //        });




    //    }
        
    //    void DevueltosADelegacion()
    //    {
    //        //Totales();
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        string str;


    //        if (boolTodas == true)
    //        {
    //            str = "SP_DatosSolicitudesDevueltasADelegacion";
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EDatosSolicitudesDevueltasADelegacion_Top";
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
    //        }
    //        cmd.CommandType = CommandType.StoredProcedure;

    //        cmd.CommandText = str;
    //        ad.SelectCommand = cmd;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        cmd.CommandTimeout = 0;

    //        DataSet ds = new DataSet();
    //        ad.Fill(ds);

    //        con.Close();


    //        this.Dispatcher.Invoke((ThreadStart)delegate
    //        {
    //            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //            dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
    //            stpMensaje.Children.Remove(uc_image);
    //            habilitarBotones();
    //            ValidarPermisos();
    //            try
    //            {
    //                localizar(strContrato);
    //            }
    //            catch { }

    //            //if (PermisoAprobar == true)
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = true;
    //            //}
    //            //else
    //            //{
    //            //    cmdRechazar.IsEnabled = false;
    //            //    cmd_Aprobar.IsEnabled = false;
    //            //}
    //            cmdRechazar.IsEnabled = false;
    //           cmd_Aprobar.IsEnabled = false;

    //        });


            


    //    }


    //    void Vencidas()
    //    {

    //        try
    //        {
    //            // Totales();
    //            SqlConnection con = new SqlConnection();
    //            SqlDataAdapter ad = new SqlDataAdapter();
    //            SqlCommand cmd = new SqlCommand();
    //            string str;
    //            if (boolTodas == true)
    //            {
    //                str = "SP_DatosSolicitudesVencidas";


    //                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //            }
    //            else
    //            {
    //                str = "SP_EDatosSolicitudesVencidas_Top";


    //                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //                cmd.Parameters.Add(new SqlParameter("Top", top));
    //            }


    //            cmd.CommandType = CommandType.StoredProcedure;

    //            cmd.CommandText = str;
    //            ad.SelectCommand = cmd;
    //            con.ConnectionString = cadenaConexion;
    //            cmd.Connection = con;
    //            cmd.CommandTimeout = 0;
    //            DataSet ds = new DataSet();
    //            ad.Fill(ds);
    //            con.Close();


    //            this.Dispatcher.Invoke((ThreadStart)delegate
    //            {
    //                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
    //                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

    //                try
    //                {
    //                    localizar(strContrato);
    //                }
    //                catch { }
    //                stpMensaje.Children.Remove(uc_image);
    //                habilitarBotones();
    //                ValidarPermisos();

    //                if (PermisoAprobar == true)
    //                {
    //                    cmd_Aprobar.IsEnabled = true;
    //                    cmdRechazar.IsEnabled = true;
    //                    if (tipoUsuario == 61 && strOperacion == "PENDIENTES")
    //                    {
    //                        // cmdRechazar.IsEnabled = false;
    //                        cmd_Aprobar.IsEnabled = false;
    //                    }
    //                }
    //                else
    //                {
    //                    cmdRechazar.IsEnabled = false;
    //                    cmd_Aprobar.IsEnabled = false;
    //                }
    //                if (PermisoRechazar == true)
    //                {
    //                    cmdRechazar.IsEnabled = true;

    //                }


    //            });


    //        }
    //        catch (System.Exception ex)
    //        {
    //            MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }


    //    }

    //    void Totales()
    //    {
           
    //        try
    //        {
    //           intIdDelegacion=ClsConfiguracion.iddelegacion;
    //            SqlConnection con = new SqlConnection();
    //            SqlDataAdapter ad = new SqlDataAdapter();
    //            SqlCommand cmd = new SqlCommand();
    //            con.ConnectionString = cadenaConexion;
    //            cmd.Connection = con;
    //            string str;
    //            str = "SP_ValoresStatus1";
    //            cmd.CommandType = CommandType.StoredProcedure;

    //            //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            //cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            //cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            //cmd.Parameters.Add(new SqlParameter("liberaciones", intLiberaciones));
    //            cmd.Parameters.Add("@return_Autorizadas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Rechazadas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Detenidas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Pendientes", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Finalizadas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Entregadas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_devueltos", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_corregidas", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.Parameters.Add("@return_Total", SqlDbType.Int).Direction = ParameterDirection.Output;
    //            cmd.CommandText = str;
    //            ad.SelectCommand = cmd;
    //            //valor devuelto             
    //            con.Open();
    //            cmd.CommandTimeout = 0;
    //            cmd.ExecuteNonQuery();
               
    //            this.Dispatcher.Invoke((ThreadStart)delegate
    //            {
    //                //Totales();

    //                lblCanAutorizados.Content = (int)cmd.Parameters["@return_Autorizadas"].Value;
    //                lblCanRechazados.Content = (int)cmd.Parameters["@return_Rechazadas"].Value;
    //                lblCanDetenidos.Content = (int)cmd.Parameters["@return_Detenidas"].Value;
    //                lblCanPendientes.Content = (int)cmd.Parameters["@return_Pendientes"].Value;
    //                lblCanEntregadas.Content = (int)cmd.Parameters["@return_Entregadas"].Value;
    //                int can = (int)cmd.Parameters["@return_Finalizadas"].Value + Convert.ToInt16(lblCanEntregadas.Content);
    //                lblCanFinalizados.Content = (int)cmd.Parameters["@return_Finalizadas"].Value;
    //                lblCanDevueltos.Content = (int)cmd.Parameters["@return_devueltos"].Value;
    //                lblCanCorregidas.Content = (int)cmd.Parameters["@return_corregidas"].Value;
    //                lblTotales.Content = (int)cmd.Parameters["@return_Autorizadas"].Value + (int)cmd.Parameters["@return_Rechazadas"].Value + (int)cmd.Parameters["@return_Detenidas"].Value + (int)cmd.Parameters["@return_Pendientes"].Value + (int)cmd.Parameters["@return_devueltos"].Value;
    //                int valor = (int)cmd.Parameters["@return_Autorizadas"].Value - can;
    //                lblEnProceso.Content = valor;
    //                lblCargandoEstadisticas.Content = "";

    //            });
    //            con.Close();
                
    //        }
    //        catch (System.Exception ex)
    //        {
    //            MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }


    //    }
        
    //    int validar()
    //    {
    //        /*Metodo que se utiliza para validar el ultimo registro del seguimiento.*/

    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        string str;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        //Identificamos ultima acción
    //        str = "select idaccion from Seguimiento where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A') and IdElemento='" + clave_escritura + "'";
    //        con.Open();
    //        cmd.CommandText = str;
    //        int accion = Convert.ToInt32(cmd.ExecuteScalar());

    //        if (accion == 68 || (accion == 69) || (accion == 94) || (accion == 82) || (accion == 81) || (accion == 70))
    //        {
    //            return accion;
    //        }
    //        else
    //        {
    //            return -1;
    //        }
    //    }
        
    //    int validarVobo(string clave_escritura)
    //    {
    //        /*Metodo que se utiliza para validar el ultimo registro del seguimiento.*/

    //        SqlConnection con = new SqlConnection();
    //        SqlCommand cmd = new SqlCommand();
    //        string str;
    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;
    //        //Identificamos ultima acción
    //        str = "select idaccion from Seguimiento inner join movescrituras on seguimiento.idelemento=movescrituras.numescritura where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A' and IdAccion not in(85)) and IdElemento='" + clave_escritura + "' and Movescrituras.cancelado=0 and MovEscrituras.EscImp=1";
    //        con.Open();
    //        cmd.CommandText = str;
    //        int accion = Convert.ToInt32(cmd.ExecuteScalar());

    //        if ((accion == 59) || (accion == 59) || (accion == 60) || (accion == 61) ||
    //            (accion == 68) || (accion == 69) || (accion == 70) || (accion == 81)||(accion == 82) || (accion == 88) || (accion == 94) )

    //        {

    //             con = new SqlConnection();
    //             cmd = new SqlCommand();
    //            string  str1;
    //            con.ConnectionString = cadenaConexion;
    //            cmd.Connection = con;
    //            //Identificamos ultima acción
    //            str1 = "select soporte_sustento from Seguimiento inner join movescrituras on seguimiento.idelemento=movescrituras.numescritura where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A') and IdElemento='" + clave_escritura + "' and Movescrituras.cancelado=0 and MovEscrituras.EscImp=1";
    //            con.Open();
    //            cmd.CommandText = str1;
    //            string comentario =cmd.ExecuteScalar().ToString();
    //            if (comentario == "REGRESO: ERROR")
    //                accion = 61;
                
    //            return accion;
    //        }
    //        else
    //        {
    //            return -1;
    //        }
    //    }

    //    public void cmdMostrar_Click(object sender, RoutedEventArgs e)
    //    {
    //        if (chkTodas.IsChecked == true)
    //        {
    //            boolTodas = true;
    //        }
    //        else { boolTodas = false; }
    //        DeshabilitarBotones();
    //        clave_escritura = "";
    //        strFechaInicio = dtpFechaInicio.Text;
    //        strFechaTermino = dtpFechaTermino.Text;
    //        if (cboxDelegacion.SelectedIndex == -1)
    //            intIdDelegacion = 0;
    //        else
    //        {
    //            intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue.ToString());

    //        }
    //        if (cboxEstatus.SelectedIndex == -1)
    //        {
    //            MessageBox.Show("Seleccione el esatus que desea consultar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            return;
    //        }
    //        if (dtpFechaInicio.Text == "")
    //        {
    //            MessageBox.Show("Seleccione el rango de fecha", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            return;
    //        }
    //        if (dtpFechaTermino.Text == "")
    //        {
    //            MessageBox.Show("Seleccione el rango de fecha", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            return;
    //        }



    //        if (cboxEstatus.Text == "PENDIENTES")
    //        {


    //            try
    //            {
    //                label15.Content = "PENDIENTES";
    //                strOperacion = "PENDIENTES";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Pendientes).Start();
    //                //ValidarPermisos();

    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }



    //        }
    //        else if (cboxEstatus.Text == "APROBADOS")
    //        {

    //            try
    //            {
    //                label15.Content = "APROBADOS";
    //                strOperacion = "APROBADOS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Aprobados).Start();
    //                //ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }
    //        }
    //        else if (cboxEstatus.Text == "EN PAUSA Y/O DEVUELTAS")
    //        {
    //            try
    //            {
    //                label15.Content = "EN PAUSA Y/O DEVUELTAS";
    //                strOperacion = "DETENIDOS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Detenidos).Start();
    //                // ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }
    //        }
    //        else if (cboxEstatus.Text == "FINALIZADAS")
    //        {
    //            try
    //            {
    //                label15.Content = "FINALIZADAS EN RESGUARDO";
    //                strOperacion = "FINALIZADOS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Finiquitados).Start();
    //                //ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "PARA REVISIÓN")
    //        {
    //            try
    //            {
    //                label15.Content = "PARA REVISIÓN";
    //                strOperacion = "DEVUELTOS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Devueltos).Start();
    //                //ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "CORREGIDAS")
    //        {
    //            try
    //            {
    //                label15.Content = "CORREGIDAS";
    //                strOperacion = "CORREGIDAS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Corregidas).Start();
    //                // ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "ENTREGADAS")
    //        {
    //            try
    //            {
    //                label15.Content = "ENTREGADAS";
    //                strOperacion = "ENTREGADAS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Entregadas).Start();
    //                //ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }


    //        }
    //        else if (cboxEstatus.Text == "RECHAZADAS")
    //        {
    //            try
    //            {
    //                label15.Content = "RECHAZADAS";
    //                strOperacion = "RECHAZADOS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Rechazados).Start();
    //                //ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }


    //        else if (cboxEstatus.Text == "POR APROBAR")
    //        {
    //            try
    //            {
    //                label15.Content = "POR APROBAR";
    //                strOperacion = "POR APROBAR";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(PorAprobar).Start();
    //                //// ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "EN TRAMITE")
    //        {
    //            try
    //            {
    //                label15.Content = "EN TRAMITE";
    //                strOperacion = "EN TRAMITE";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(EnTramite).Start();
    //                //// ValidarPermisos();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "CANCELADAS")
    //        {
    //            try
    //            {
    //                label15.Content = "CANCELADAS";
    //                strOperacion = "DEVOLUCIONES";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(DevueltosADelegacion).Start();
    //                //// ValidarPermisos();

    //                DevueltosADelegacion();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }
    //        else if (cboxEstatus.Text == "VENCIDAS")
    //        {
    //            try
    //            {
    //                label15.Content = "VENCIDAS";
    //                strOperacion = "VENCIDAS";
    //                this.stpMensaje.Children.Add(uc_image);
    //                new System.Threading.Thread(Vencidas).Start();
    //                //// ValidarPermisos();

    //                Vencidas();
    //            }
    //            catch (System.Exception ex)
    //            {
    //                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }

    //        }

    //        else
    //        {
    //            MessageBox.Show("Porfavor Seleccione el estatus", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }


    //        //lblTotal.Visibility = Visibility.Visible;
    //        lblTotalCantidad.Visibility = Visibility.Visible;

    //        // en base al tipo de usuario cargar los datos en el grid 
    //        // solo los que estan pendientes de aprobar o rechazar  
    //    }
        
    //    private void cmd_Aprobar_Click(object sender, RoutedEventArgs e)
    //    {

    //        CapturaDato ventanaauxiliar;

    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //            System.Data.DataRowView renglon;
    //            renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //            clave_escritura = renglon.Row.ItemArray[0].ToString();
    //            strContrato = renglon.Row.ItemArray[1].ToString();
    //            if (tipoUsuario == 58)
    //            {
    //                MessageBox.Show("Error la autorizacion por parte de delegacion no se realiza en esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }
    //            else
    //            {
    //                if (tipoUsuario == 59)
    //                {
    //                    // se activa el campo de tecnica
    //                    // pregunta la superficie a manera de validacion antes de aprobar el tramite
    //                    ventanaauxiliar = new CapturaDato();
    //                    ventanaauxiliar.Owner = this;
    //                    ventanaauxiliar.letrero = "Superficie del Lote?";
    //                    ventanaauxiliar.titulo = "Captura para verificacion";
    //                    ventanaauxiliar.operacion = "aut_tec";
    //                    ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                    this.IsEnabled = false;
    //                    ventanaauxiliar.ShowDialog();



    //                }
    //                else
    //                {
    //                    if (tipoUsuario == 60)
    //                    {
    //                        // se activa campo de finanzas
    //                        // pregunta importe de los pagos a manera de validacion antes de aprobar el tramite
    //                        ////ventanaauxiliar = new CapturaDato();
    //                        ////ventanaauxiliar.Owner = this;
    //                        ////ventanaauxiliar.letrero = "Total Abonado?";
    //                        ////ventanaauxiliar.titulo = "Captura para verificacion";
    //                        ////ventanaauxiliar.operacion = "aut_fin";
    //                        ////ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                        ////this.IsEnabled = false;
    //                        ////ventanaauxiliar.ShowDialog();


    //                        wCapturaDato ventana = new wCapturaDato();
    //                        ventana.strNumContrato = strContrato;
    //                        ventana.strNumEscritura =clave_escritura ;
    //                        ventana.clave_usuario = claveUsuario;
    //                        ventana.NombrePersonal = nomUsuario;
    //                        ventana.Owner = this;
    //                        ventana.ShowDialog();



    //                    }
    //                    else
    //                    {
    //                        // se activa campo de juridico

    //                        if (CorreccionJuridico == true)
    //                        {
    //                            Autorizacion_Juridica();
    //                        }
    //                        else
    //                        {

    //                            // pregunta fecha de nacimiento del solicitante a manera de validacion antes de aprobar el tramite
    //                            ventanaauxiliar = new CapturaDato();
    //                            ventanaauxiliar.Owner = this;
    //                            ventanaauxiliar.letrero = "Introduzca Número de Trámite";
    //                            ventanaauxiliar.titulo = "Captura para verificacion";
    //                            ventanaauxiliar.operacion = "aut_jur";
    //                            ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                            this.IsEnabled = false;
    //                            ventanaauxiliar.ShowDialog();
    //                        }

    //                    }
    //                }
    //            }

    //        }
    //        else
    //        {
    //            MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }


    //    }
        
    //    private void cmdRechazar_Click(object sender, RoutedEventArgs e)
    //    {

    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //            System.Data.DataRowView renglon;

    //            renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //            clave_escritura = renglon.Row.ItemArray[0].ToString();
    //            strContrato = renglon.Row.ItemArray[1].ToString();


    //            if (tipoUsuario == 58)
    //            {
    //                MessageBox.Show("La Delegacion no detiene tramites a traves de esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            }
    //            else
    //            {
    //                //if (ValidarSiEstaImpresa(strContrato) == false)
    //                //{
    //                //    MessageBox.Show("No es posible realizar la detención la escritura ya fue impresa, favor de revisar la cronologia.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //                //    return;
    //                //}
                    
    //                int ultimaaccion=validar();
    //                if (tipoUsuario == 61)
    //                {
                        
    //                    wDetenerSolicitud detenersolicitud = new wDetenerSolicitud();


    //                    if (ultimaaccion <= 0)
    //                    {
    //                        detenersolicitud.rbVolverEnviar.Visibility = Visibility.Hidden;
    //                        detenersolicitud.chkReimpresion.Visibility = Visibility.Hidden;
    //                    }


    //                    detenersolicitud.ulaccion = ultimaaccion;
    //                    detenersolicitud.tipousuario = tipoUsuario;
    //                    detenersolicitud.clave_escritura = clave_escritura;
    //                    detenersolicitud.Owner = this;
    //                    detenersolicitud.Show();
    //                }
    //                else
    //                {
    //                    CapturaDato ventanaauxiliar;
    //                    ventanaauxiliar = new CapturaDato();
    //                    ventanaauxiliar.Owner = this;
    //                    ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
    //                    ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
    //                    ventanaauxiliar.letrero = "Observaciones:";
    //                    ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
    //                    ventanaauxiliar.operacion = "rechazo";
    //                    this.IsEnabled = false;
    //                    ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                    ventanaauxiliar.Show();
    //                }
                    
    //                //detenersolicitud.clave_escritura = clave_escritura;
    //                //detenersolicitud.numcontrato = strContrato;
    //                //detenersolicitud.claveUsuario = claveUsuario;
    //                //detenersolicitud.fechaFinal = dtpFechaTermino.Text;
    //                //detenersolicitud.fechaInicio = dtpFechaInicio.Text;
    //                //detenersolicitud.idEstatus = cboxEstatus.SelectedIndex;
                   

    //                //CapturaDato ventanaauxiliar;
    //                //ventanaauxiliar = new CapturaDato();
    //                //ventanaauxiliar.Owner = this;
    //                //ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
    //                //ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
    //                //ventanaauxiliar.letrero = "Observaciones:";
    //                //ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
    //                //ventanaauxiliar.operacion = "rechazo";
    //                //this.IsEnabled = false;
    //                //ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                //ventanaauxiliar.Show();


    //            }

    //        }
    //        else
    //        {
    //            MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }


    //    }

    //    private void cmd_Detalle_Click(object sender, RoutedEventArgs e)
    //    {

    //        //if (dgSeguimiento.SelectedItems.Count > 0)
    //        //{
    //        //    System.Data.DataRowView renglon;
    //        //    try
    //        //    {
    //        //        renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //        //        clave_escritura = renglon.Row.ItemArray[0].ToString();
    //        //        strContrato = renglon.Row.ItemArray[1].ToString();
    //        //    }
    //        //    catch { }

    //        //    //     this.IsEnabled = false;
    //        //    DetallesSolicitud detalles = new DetallesSolicitud();
    //        //    detalles.claveUsuario = claveUsuario;
    //        //    detalles.Owner = this;
    //        //    detalles.num_contrato = strContrato;
    //        //    detalles.ShowDialog(); ;
    //        //}
    //        //else
    //        //{

    //        //    MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        //}
    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //            System.Data.DataRowView renglon;
    //            try
    //            {
    //                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //                clave_escritura = renglon.Row.ItemArray[0].ToString();
    //                strContrato = renglon.Row.ItemArray[1].ToString();
    //            }
    //            catch { }

    //            //     this.IsEnabled = false;
    //            wDetalles_Solicitud detalles = new wDetalles_Solicitud();
    //            detalles.claveUsuario = claveUsuario;
    //            detalles.Owner = this;
    //            detalles.num_contrato = strContrato;
    //            detalles.ShowDialog(); ;
    //        }
    //        else
    //        {

    //            MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }


    //    }
        
    //    private void cmd_Cronologia_Click(object sender, RoutedEventArgs e)
    //    {



    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //            System.Data.DataRowView renglon;
    //            try
    //            {
    //                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];

    //                clave_escritura = renglon.Row.ItemArray[0].ToString();
    //                strContrato = renglon.Row.ItemArray[1].ToString();
    //            }
    //            catch
    //            { }

    //            //  this.IsEnabled = false;
    //            Cronologia frmcronologia = new Cronologia();
    //            frmcronologia.consultaseg = SeguimientoConsulta;
    //            frmcronologia.Owner = this;
    //            frmcronologia.claveUsuario = claveUsuario;
    //            frmcronologia.numEscritura = clave_escritura;
    //            frmcronologia.numContrato = strContrato;
    //            frmcronologia.intTipoUsuario = tipoUsuario;
    //            frmcronologia.ShowDialog();
    //        }
    //        else
    //        {

    //            MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }
    //    }

    //    public void localizar(string numerocontrato)
    //    {
    //        Boolean encontrado;
    //        System.Data.DataRowView renglon;
    //        int indice;
    //        if (numerocontrato != "")
    //        //recorrer la lista hasta localizar la clave del tramite de escritura
    //        {

    //            indice = 0;
    //            encontrado = false;

    //            while (indice < dgSeguimiento.Items.Count)
    //            {

    //                renglon = (System.Data.DataRowView)dgSeguimiento.Items[indice];

    //                contrato = renglon.Row.ItemArray[1].ToString();

    //                if (contrato.Trim() == numerocontrato.Trim())
    //                {
    //                    dgSeguimiento.SelectedIndex = indice;
    //                    indice = dgSeguimiento.Items.Count + 1;
    //                    //ListViewEmployeeDetails.ScrollIntoView(ListViewEmployeeDetails.SelectedItem);
    //                    //ListViewItem dato = ListViewEmployeeDetails.ItemContainerGenerator.ContainerFromItem(ListViewEmployeeDetails.SelectedItem) as ListViewItem;
    //                    encontrado = true;
    //                }
    //                else
    //                {
    //                    indice = indice + 1;
    //                }



    //            }

    //            if (encontrado)
    //            {
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    SqlConnection con = new SqlConnection();
    //                    SqlCommand cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();
    //                    // Registrar las escrituras como empaquetada paqenv = 1
    //                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + numerocontrato + "','Busco un tramite de escritura ',NULL)";
    //                    cmd.CommandText = str;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();
    //                }
    //                catch { }
    //               MessageBox.Show("Clave localizada exitosamente!!!...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                strContrato = "";
    //            }
    //            else
    //            {
    //                MessageBox.Show("Error no se encontro la clave solicitada dentro de la lista...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //            }


    //        }
    //        else { }

    //    }

    //    public void Determinar(string numContrato)
    //    {
           
    //        decimal valorleido;
    //        string strIdDelegacion;
    //        try
    //        {
    //            strIdDelegacion = numContrato.Substring(0, 2);


    //            if (strIdDelegacion == "06" || strIdDelegacion == "0")
    //                dtpFechaInicio.Text = "14/05/2012";
    //            else if (strIdDelegacion == "01")
    //                dtpFechaInicio.Text = "03/12/2012";
    //            else if (strIdDelegacion == "03" || strIdDelegacion == "05" || strIdDelegacion == "20")
    //                dtpFechaInicio.Text = "01/02/2013";
    //            else if (strIdDelegacion == "10" || strIdDelegacion == "09" || strIdDelegacion == "15")
    //                dtpFechaInicio.Text = "17/09/2013";
    //            else if (strIdDelegacion == "11" || strIdDelegacion == "13")
    //                dtpFechaInicio.Text = "07/10/2013";
    //            else if (strIdDelegacion == "12" || strIdDelegacion == "07" || strIdDelegacion == "08" || strIdDelegacion == "02" || strIdDelegacion == "65"
    //                     || strIdDelegacion == "19" || strIdDelegacion == "17" || strIdDelegacion == "18"
    //                     || strIdDelegacion == "04" || strIdDelegacion == "66" || strIdDelegacion == "14" || strIdDelegacion == "67" || strIdDelegacion == "68" || strIdDelegacion == "69"
    //                   )
    //                dtpFechaInicio.Text = "02/12/2013";


    //            inicioModulo = Convert.ToDateTime(dtpFechaInicio.Text);

    //        }
    //        catch { }


    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;

    //        str = "SELECT   COUNT(MOVESCRITURAS.NUMESCRITURA) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote ";
    //        str = str + "  inner join contratos on lotes.idlote = Contratos.idlote";
    //        str = str + " where      contratos.numcontrato= '" + numContrato + "' ";


    //        cmd.CommandText = str;

    //        con.Open();
    //        try
    //        {
    //            valorleido = System.Convert.ToDecimal(cmd.ExecuteScalar());
    //        }
    //        catch (Exception ex)
    //        {
 
    //            //
    //            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //            valorleido = 0;
    //        }

    //        con.Close();



    //        if (valorleido > 0)
    //        {

    //            DateTime FechaCaptura = DateTime.Now;
    //            str = "SELECT TOP(1)  movescrituras.FechaCaptura FROM movescrituras inner join lotes";
    //            str = str + " on  Lotes.idlote= Movescrituras.idlote   inner join contratos on lotes.idlote = Contratos.idlote";
    //            str = str + " where    contratos.numcontrato = '" + numContrato + "' ORDER BY MovEscrituras.FechaCaptura Desc ";


    //            cmd.CommandText = str;

    //            con.Open();
    //            try
    //            {
    //                FechaCaptura = System.Convert.ToDateTime(cmd.ExecuteScalar());
    //            }
    //            catch (Exception ex)
    //            {

    //                //
    //                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //                valorleido = 0;
    //            }

    //            con.Close();

    //            EstatusEscritura(numContrato, tipoUsuario);
    //            //str = "SELECT    ";
    //            if (ValidarContratoCancelado(numContrato) == true)
    //            {
    //               MessageBox.Show("No es posible realizar la busqueda, el contrato se encuentra cancelado", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                return;
    //            }

    //            if ((tipoUsuario == 61 || tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60) && intEstatus!=12)
    //            {
    //                if (FechaCaptura < inicioModulo)
    //                {
    //                    MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + FechaCaptura.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                    return;
    //                }
    //            }
    //            if (ValidarLiberacion(numContrato) == true)
    //            {
    //                if (valor == 5)
    //                {
    //                    MessageBox.Show("Se trata de un trámite de Liberación.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                }
    //                else { MessageBox.Show("Se trata de un trámite de Historico.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information); }
    //                return;
    //            }


    //            else if (intEstatus == 1)
    //            {
    //                //if (tipoUsuario == 61 || tipoUsuario == 58 || tipoUsuario == 59 )
    //                //{
    //                //    if (dFechaInicio < inicioModulo)
    //                //    {
    //                //        MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + dFechaInicio.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                //        return;
    //                //    }
    //                //}

    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                //con.Close();
    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                cboxEstatus.SelectedIndex = 1;
    //                strOperacion = "APROBADOS";
    //                cmdMostrar_Click(sender, e);
    //            }



    //            if (intEstatus == 2 )
    //            {

    //                MessageBox.Show("El tramite esta en la lista de solicitudes en pausa y/o devueltas", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Information);
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                con.Close();

    //                cboxEstatus.SelectedIndex = 2;
    //                strOperacion = "DETENIDOS";
    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            if ( intEstatus == 4)
    //            {

    //                MessageBox.Show("El tramite esta en la lista de solicitudes corregidas", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Information);
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                con.Close();

    //                cboxEstatus.SelectedIndex = 5;
    //                strOperacion = "CORREGIDAS";
    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                cmdMostrar_Click(sender, e);

    //            }



    //            else if (intEstatus == 3 || intEstatus == 5)
    //            {
    //                MessageBox.Show("El tramite esta en la lista de solicitudes para revisión", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                cboxEstatus.SelectedIndex = 4;
    //                strOperacion = "DEVUELTOS";
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 6)
    //            {
    //                MessageBox.Show("El tramite esta en la lista de finalizadas en resguardo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                strOperacion = "FINALIZADAS";
    //                cboxEstatus.SelectedIndex = 3;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 7)
    //            {
    //                MessageBox.Show("El tramite esta en la lista de las entregadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                cboxEstatus.SelectedIndex = 6;
    //                strOperacion = "ENTREGADAS";
    //                cmdMostrar_Click(sender, e);
    //            }

    //            else if (intEstatus == 8)
    //            {
    //                MessageBox.Show("El tramite esta en la lista de aprobadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


    //                strOperacion = "APROBADAS";
    //                cboxEstatus.SelectedIndex = 1;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 9)
    //            {
    //                MessageBox.Show("La escritura fue enviada a la delegación para su resguardo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


    //                strOperacion = "FINALIZADAS";
    //                cboxEstatus.SelectedIndex = 3;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 10)
    //            {
    //                MessageBox.Show("La escritura se encuentra en la lista de Rechazadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


    //                strOperacion = "RECHAZADAS";
    //                cboxEstatus.SelectedIndex = 9;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 11)
    //            {
    //                MessageBox.Show("La escritura se encuentra de por aprobar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


    //                strOperacion = "POR APROBAR";
    //                cboxEstatus.SelectedIndex = 10;
    //                cmdMostrar_Click(sender, e);

    //            }
    //            else if (intEstatus == 12)
    //            {

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                strOperacion = "CANCELACIONES";
    //                cboxEstatus.SelectedIndex = 7;
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");

    //                if(dtpFechaInicio.Text == "01/01/0001")
    //                {
    //                    MessageBox.Show("No se encontró un trámite de escritura para este contrato.\n Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                       
    //                 }else{

    //                string texto = clsFunciones.ValidarTramiteCancelado(numContrato);
    //                if (texto != "")
    //                { MessageBox.Show("Este contrato no tiene un trámite de escritura activo.\nA continuación se muestran los datos del ultimo trámite de escrituración que fue cancelado y devuelto a la delegación.\n\n" + texto, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information); }
    //                else
    //                {
    //                    MessageBox.Show("Este contrato no tiene un trámite de escritura activo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                }
    //                cmdMostrar_Click(sender, e);
    //                }
    //            }



    //            else if (intEstatus == 0)
    //            {

    //                if (tipoUsuario == 61)
    //                {
    //                    if (dFechaInicio < inicioModulo)
    //                    {
    //                        MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + dFechaInicio.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
    //                        return;
    //                    }
    //                }
    //                MessageBox.Show("El tramite esta en la lista de pendientes", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //                object sender = null;
    //                RoutedEventArgs e = null;
    //                //cboxEstatus.SelectedIndex = 0;
    //                //con.Close();
    //                //con.Close();
    //                dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
    //                dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
    //                strOperacion = "PENDIENTES";
    //                cboxEstatus.SelectedIndex = 0;
    //                cmdMostrar_Click(sender, e);


    //            }

    //        }
    //        else
    //        {

    //            MessageBox.Show("No se encontró un trámite de escritura para este contrato.\n Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }

    //    }
        
    //    private void btnImprimir_Click(object sender, RoutedEventArgs e)
    //    {
    //        if (chkTodas.IsChecked == true)
    //        {
    //            boolTodas = true;
    //        }
    //        else { boolTodas = false; }
    //        ReporteSolicitudes objRpt = new ReporteSolicitudes();
    //        CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

    //        Window2 window2 = new Window2();
    //        string str;


    //        WindowsFormsHost host = new WindowsFormsHost();

    //        DataSet ds = new DataSet();
    //        SqlCommand cmd = new SqlCommand();
    //        SqlConnection con = new SqlConnection();

    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        if (boolTodas == true)
    //        {
    //            str = "SP_ImprimirSolicitudes1";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

    //        }
    //        else
    //        {
    //            str = "SP_EImprimirSolicitudes_Top";
    //            cmd.CommandType = CommandType.StoredProcedure;
    //            cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
    //            cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
    //            cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
    //            cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
    //            cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
    //            cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
    //            cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
    //            cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
    //            cmd.Parameters.Add(new SqlParameter("Top", top));
               
    //        }

    //        cmd.CommandText = str;
    //        cmd.CommandTimeout = 0;
    //        ad.SelectCommand = cmd;

    //        con.ConnectionString = cadenaConexion;

    //        cmd.Connection = con;
    //        con.Open();


    //        ad.Fill(ds);
    //        objRpt.SetDataSource(ds.Tables[0]);

    //        if (tipoUsuario == 58)
    //        {
    //            ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
    //            TextObject op = (TextObject)rptObject;
    //            op.Text = "AREA: DELEGACION";
    //        }
    //        if (tipoUsuario == 59)
    //        {
    //            ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
    //            TextObject op = (TextObject)rptObject;
    //            op.Text = "AREA: TECNICA";
    //        }
    //        if (tipoUsuario == 60)
    //        {
    //            ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
    //            TextObject op = (TextObject)rptObject;
    //            op.Text = "AREA: FINANZAS";
    //        }
    //        if (tipoUsuario == 61)
    //        {
    //            ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
    //            TextObject op = (TextObject)rptObject;
    //            op.Text = "AREA: JURIDICO";
    //        }

    //        if (strOperacion == "DEVOLUCIONES")
    //        {
    //            ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
    //            TextObject opTitulo = (TextObject)rptObjectTitulo;
    //            opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";
    //        }
    //       else if (strOperacion == "DETENIDOS")
    //        {
    //            ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
    //            TextObject opTitulo = (TextObject)rptObjectTitulo;
    //            opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA EN PAUSA Y/O DEVUELTAS";
    //        }
    //        else if (strOperacion == "DEVUELTOS")
    //        {
    //            ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
    //            TextObject opTitulo = (TextObject)rptObjectTitulo;
    //            opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA PARA REVISIÓN";
    //        }
    //        else
    //        {
    //            ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
    //            TextObject opTitulo = (TextObject)rptObjectTitulo;
    //            opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA " + strOperacion;
    //        }

    //        ReportObject rptFechaInicio = objRpt.Section1.ReportObjects["txtFechaInicio"];
    //        TextObject FechaInicio = (TextObject)rptFechaInicio;
    //        FechaInicio.Text = strFechaInicio;

    //        ReportObject rptFechaTermino = objRpt.Section1.ReportObjects["txtFechaTermino"];
    //        TextObject FechaTermino = (TextObject)rptFechaTermino;
    //        FechaTermino.Text = strFechaTermino;


    //        ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
    //        TextObject Total = (TextObject)rptTotal;
    //        Total.Text = ds.Tables[0].Rows.Count.ToString();

    //        ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
    //        TextObject opUsuario = (TextObject)rpUsuario;
    //        opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

    //        crystalReportViewer2.ReportSource = objRpt;
    //        host.Child = crystalReportViewer2;
    //        window2.Master.Children.Add(host);
    //        window2.ShowDialog();

    //    }

    //    private void lst_Cronologia_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {

    //    }
       
    //    private void cboxDelegacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue);
    //    }
        
    //    private void cboxEstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        strIdEstatus = cboxEstatus.SelectedIndex.ToString();
    //    }

    //    private void dtpFechaInicio_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        strFechaInicio = dtpFechaInicio.SelectedDate.ToString();
    //        strFechaInicio = strFechaInicio.Substring(0, 10);
    //        //   strFechaInicio = dtpFechaInicio.Text.Substring(6, 4) + dtpFechaInicio.Text.Substring(3, 2) + dtpFechaInicio.Text.Substring(0, 2);

    //    }
       
    //    private void dtpFechaTermino_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        strFechaTermino = dtpFechaTermino.SelectedDate.ToString();
    //        strFechaTermino = strFechaTermino.Substring(0, 10);

    //    }

    //    private void cmdBuscar_Click(object sender, RoutedEventArgs e)
    //    {
    //        BuscarSolicitud buscaSolicitud = new BuscarSolicitud(); 
    //        buscaSolicitud.Owner = this;
    //        buscaSolicitud.ShowDialog();

    //        // this.Hide();
    //    }

    //    void MensajeSatus(string numContrato)
    //    {
    //        SqlConnection con = new SqlConnection();
    //        SqlDataAdapter ad = new SqlDataAdapter();
    //        SqlCommand cmd = new SqlCommand();

    //        con.ConnectionString = cadenaConexion;
    //        cmd.Connection = con;

    //        cmd.CommandText = "SELECT isnull(MovEscrituras.aprobdel, 0)    FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";
    //        con.Open();
    //        string aprobDel = cmd.ExecuteScalar().ToString();

    //        cmd.CommandText = "SELECT isnull(MovEscrituras.aprobtec, 0)   FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";

    //        string aprobTec = cmd.ExecuteScalar().ToString();

    //        cmd.CommandText = "SELECT isnull(MovEscrituras.aprobfin, 0)   FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";

    //        string aprobFin = cmd.ExecuteScalar().ToString();

    //        if (aprobDel == "0") aprobDel = "PENDIENTE";
    //        if (aprobTec == "0") aprobTec = "PENDIENTE";
    //        if (aprobFin == "0") aprobFin = "PENDIENTE";
    //        if (aprobDel == "1") aprobDel = "APROBADO";
    //        if (aprobTec == "1") aprobTec = "APROBADO";
    //        if (aprobFin == "1") aprobFin = "APROBADO";
    //        if (aprobDel == "2") aprobDel = "DETENDIDO";
    //        if (aprobTec == "2") aprobTec = "DETENIDO";
    //        if (aprobFin == "2") aprobFin = "DETENIDO";
    //        MessageBox.Show("DELEGACION:  " + aprobDel + "\nTECNICA:         " + aprobTec + "\nFINANZAS:       " + aprobFin, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

    //    }

    //    private void Hyperlink_Click_1(object sender, RoutedEventArgs e)
    //    {
    //        try
    //        {
    //            // intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue);
    //            cboxEstatus.SelectedIndex = 5;
    //            label15.Content = "CORREGIDAS";

    //            strOperacion = "CORREGIDAS";
    //            this.stpMensaje.Children.Add(uc_image);
    //            cmdMostrar.IsEnabled = false;
    //            new System.Threading.Thread(Corregidas).Start();


    //        }
    //        catch (System.Exception ex)
    //        {
    //            MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }
    //    }

    //    private void textBlock1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    //    {
    //        if (cboxMunicipio.Visibility == Visibility.Visible)
    //        {
    //            cboxMunicipio.Visibility = Visibility.Hidden;
    //            cboxColonia.Visibility = Visibility.Hidden;
    //            lblMunicipio.Visibility = Visibility.Hidden;
    //            lblColonia.Visibility = Visibility.Hidden;
    //            cboxMunicipio.SelectedValue = 0;
    //        }
    //        else
    //        {
    //            cboxColonia.Visibility = Visibility.Visible;
    //            cboxMunicipio.Visibility = Visibility.Visible;
    //            lblMunicipio.Visibility = Visibility.Visible;
    //            lblColonia.Visibility = Visibility.Visible;
    //        }
    //    }

    //    private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
    //        cargarColonia();
    //    }

    //    private void cboxColonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
    //    }

    //    private void cmdSalir_Click(object sender, RoutedEventArgs e)
    //    {
    //        this.Close();
    //    }

    //    private void Window_KeyDown(object sender, KeyEventArgs e)
    //    {
    //        if (e.Key == Key.B && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
    //        {
    //            BuscarSolicitud buscaSolicitud = new BuscarSolicitud();
    //            buscaSolicitud.Owner = this;
    //            buscaSolicitud.ShowDialog();
    //            buscaSolicitud.txt_contrato.Focus();
    //        }


    //    }
        
    //    private void dgSeguimiento_RowEditEnding(object sender, Microsoft.Windows.Controls.DataGridRowEditEndingEventArgs e)
    //    {
    //        e.Row.Header = (e.Row.GetIndex() + 1).ToString();
    //    }

    //    private void dgSeguimiento_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //    {
    //        //    try
    //        //    {
    //        //        DataGridRow row = (DataGridRow)dgSeguimiento.ItemContainerGenerator.ContainerFromIndex(indice);
    //        //        if (row == null)
    //        //        {
    //        //            // May be virtualized, bring into view and try again.
    //        //            dgSeguimiento.UpdateLayout();
    //        //            dgSeguimiento.ScrollIntoView(dgSeguimiento.Items[indice]);
    //        //            row = (DataGridRow)dgSeguimiento.ItemContainerGenerator.ContainerFromIndex(indice);
    //        //        }  
    //        //    }
    //        //    catch { }
    //    }

    //    private void chLiberaciones_Checked(object sender, RoutedEventArgs e)
    //    {
    //        if (chkLiberaciones.IsChecked == true)
    //        {
    //            intLiberaciones = 1;
    //        }
    //        // else { intLiberaciones = 0; }
    //        cmdMostrar_Click(sender, e);
    //    }

    //    private void chkLiberaciones_Unchecked(object sender, RoutedEventArgs e)
    //    {
    //        intLiberaciones = 0;
    //        cmdMostrar_Click(sender, e);
    //    }

    //    private void cmdCancelar_Click(object sender, RoutedEventArgs e)
    //    {
    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //            System.Data.DataRowView renglon;

    //            renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //            clave_escritura = renglon.Row.ItemArray[0].ToString();

    //            if (tipoUsuario == 58)
    //            {
    //                MessageBox.Show("La Delegacion no cancela tramites a traves de esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            }
    //            else
    //            {
    //                CapturaDato ventanaauxiliar;
    //                ventanaauxiliar = new CapturaDato();
    //                ventanaauxiliar.Owner = this;
    //                ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
    //                ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
    //                ventanaauxiliar.letrero = "Observaciones:";
    //                ventanaauxiliar.titulo = "Comentarios sobre la cancelación del tramite";
    //                ventanaauxiliar.operacion = "cancelacion";
    //                this.IsEnabled = false;
    //                ventanaauxiliar.tipo_usuario = tipoUsuario;
    //                ventanaauxiliar.Show();

    //            }

    //        }
    //        else
    //        {
    //            MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
    //        }
    //    }

    //    private void cmdReimpresion_Click(object sender, RoutedEventArgs e)
    //    {
    //        //actualizar valor de escimp
    //        ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
    //        SqlConnection con = new SqlConnection();

    //        SqlCommand cmd = new SqlCommand();

    //        String str;


    //        int i;
    //        System.Data.DataRowView renglon;

    //        //recorrer todos los renglones verificar cuales estan seleccionados

          

    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
              
    //            try
    //            {
    //                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //                clave_escritura = renglon.Row.ItemArray[0].ToString();
    //                strContrato = renglon.Row.ItemArray[1].ToString();
    //            }
    //            catch { }
    //            //int ultimaaccion = validarVobo(clave_escritura);
    //            //if (ultimaaccion != 58 && ultimaaccion != 59 && ultimaaccion != 60 && ultimaaccion !=61)
    //            //{
    //            //    MessageBox.Show("No es posible activar la reimpesion de escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //            //    return;
    //            //}


    //            if (ValidarSiRegresoRegistroPublico(strContrato) == false)
    //            {
    //                MessageBox.Show("No es posible reactivar la reimpresion, la escritura fue marcada que regreso de registro publico, favor de revisar la cronologia.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //                return;
    //            }
    //                con.ConnectionString = cadenaConexion;

    //                cmd.Connection = con;

    //                // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???
    //                //str = " SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', enviar=1, escimp = 0 , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and  numescritura = '" + clave_escritura + "' ";
    //                str = " SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', MovEsc.enviar=1, MovEsc.escimp = 0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";   
    //                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";   
    //             cmd.CommandText = str;
    //                con.Open();
    //                cmd.ExecuteNonQuery();
    //                con.Close();


    //                //registrar en seguimiento la operacion de impresion de la escritura

    //                ClsSeguimiento.idelemento = clave_escritura;
    //                ClsSeguimiento.idaccion = Tipo_Accion.Reimpresion_Escritura;
    //                ClsSeguimiento.idoperador = claveUsuario;
    //                ClsSeguimiento.fechaoperacion = DateTime.Now;
    //                ClsSeguimiento.fecharegistro = DateTime.Now;
    //                ClsSeguimiento.cantidadoperacion = 0;
    //                ClsSeguimiento.soporte_sustento = "";
    //                ClsSeguimiento.estatus = "A";
    //                ClsSeguimiento.observaciones = "SE REACTIVÓ PARA REIMPRESION";
    //                ClsSeguimiento.Guarda_Seguimiento();
    //                ClsSeguimiento.InsertarRegistro(clave_escritura);
    //                try
    //                {
    //                    ClsConfiguracion = new ClassConfiguracion();
    //                    ClsConfiguracion.Cargar_Datos();
    //                    con = new SqlConnection();
    //                    cmd = new SqlCommand();
    //                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
    //                    cmd.Connection = con;
    //                    con.Open();
    //                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Reactivo la impresion de la escritura','NumEscritura:"+clave_escritura+"')";
    //                    cmd.CommandText = str;
    //                    cmd.ExecuteNonQuery();
    //                    con.Close();


    //                    System.Windows.RoutedEventArgs argumento;
    //                    object vacio = null;
    //                    argumento = (System.Windows.RoutedEventArgs)vacio;                  
    //                    MessageBox.Show("Se reactivon exito la impresion de la escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //                    cmdMostrar_Click(sender, e);
    //                }
    //                catch { }
                    
                
    //        }
    //        else
    //        {

    //            MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }

    //    }

    //    private void cmdRecepExp_Click(object sender, RoutedEventArgs e)
    //    {
    //        CapturaDato ventanaauxiliar;

    //        if (dgSeguimiento.SelectedItems.Count > 0)
    //        {
    //          System.Data.DataRowView renglon;
    //          renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
    //          clave_escritura = renglon.Row.ItemArray[0].ToString();
    //          strContrato = renglon.Row.ItemArray[1].ToString();                
                   
    //          ventanaauxiliar = new CapturaDato();
    //          ventanaauxiliar.Owner = this;
    //          ventanaauxiliar.letrero = "Comentarios";
    //          ventanaauxiliar.titulo = "Recepcion de Expediente";
    //          ventanaauxiliar.operacion = "RecExp";
    //          ventanaauxiliar.tipo_usuario = tipoUsuario;
    //          this.IsEnabled = false;
    //          ventanaauxiliar.ShowDialog();
    //        }
    //        else
    //        {
    //            MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
    //        }

    //    }

    //    private void Image_ImageFailed(object sender, ExceptionRoutedEventArgs e)
    //    {

    //    }

    //}


    public partial class wSeguimiento : Window
    {
        public Boolean SeguimientoConsulta = false;
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        ClassFunciones clsFunciones = new ClassFunciones();
        Boolean PermisoAprobar = false, CorreccionJuridico = false, PermisoRechazar = false;
        Boolean permiso_reimprimir = false;
        public string cadenaConexion;
        public string dato_capturado;
        public string notificacion;
        public string contrato;
        public string strOperacion = "PENDIENTES";
        //   public string strDelegacion;
        public string strContrato = "";
        public int claveUsuario = 0;
        public int tipoUsuario;
        string clave_escritura = "";
        string idlote = "";
        //  string connection = "";
        public string strFechaInicio = "";
        public string strFechaTermino = "";
        public string ObservacionesTecnica = "";
        public string ObservacionesFinanzas = "";
        public string ObservacionesJuridico = "";
        string strIdEstatus = "";
        string fechamodificacion;
        int vDelegacion, vTecnica, vFinanzas, VJuridico;
        int intIdDelegacion = 0;
        int idDelegacion;
        public int intEstatus;
        int intLiberaciones = 0;
        int intIdmunicipio = 0, intIdColonia = 0;
        DateTime dFechaInicio;
        DateTime dFechaTermino;
        DateTime inicioModulo;
        Boolean boolTodas = false;
        int valor;
        int top = 0;
        public string strMensaje = "";
        UMensaje uc_image = new UMensaje();
        ClassFtp classftp = new ClassFtp();

        public Boolean VoBoDel = false;
        public Boolean VoBoFin = false;
        public Boolean VoBoTec = false;

        public string nomUsuario = "";

        public wSeguimiento()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            top = 200;

            cargarMunicipio();
            cargarDelegacion();
            ClsSeguimiento = new ClassSeguimiento();

            try
            {
                DateTime hoy = DateTime.Today;
                //ValidarPermisos();               //tipoUsuario = tipoUsuario;



                ClsConfiguracion.Cargar_Datos();
                if (ClsConfiguracion.iddelegacion == 06 || ClsConfiguracion.iddelegacion == 0)
                {
                    dtpFechaInicio.Text = "14/05/2012";
                }
                else if (ClsConfiguracion.iddelegacion == 01)
                {
                    dtpFechaInicio.Text = "03/12/2012";
                }
                else if (ClsConfiguracion.iddelegacion == 03 || ClsConfiguracion.iddelegacion == 05 || ClsConfiguracion.iddelegacion == 20)
                { dtpFechaInicio.Text = "01/02/2013"; }
                else if (ClsConfiguracion.iddelegacion == 10 || ClsConfiguracion.iddelegacion == 09 || ClsConfiguracion.iddelegacion == 15)
                {
                    dtpFechaInicio.Text = "17/09/2013";
                }
                else if (ClsConfiguracion.iddelegacion == 11 || ClsConfiguracion.iddelegacion == 13)
                { dtpFechaInicio.Text = "07/10/2013"; }
                else if (ClsConfiguracion.iddelegacion == 12 || ClsConfiguracion.iddelegacion == 07 || ClsConfiguracion.iddelegacion == 08 || ClsConfiguracion.iddelegacion == 02 || ClsConfiguracion.iddelegacion == 65
                      || ClsConfiguracion.iddelegacion == 19 || ClsConfiguracion.iddelegacion == 17 || ClsConfiguracion.iddelegacion == 18
                      || ClsConfiguracion.iddelegacion == 04 || ClsConfiguracion.iddelegacion == 66 || ClsConfiguracion.iddelegacion == 14 || ClsConfiguracion.iddelegacion == 67 || ClsConfiguracion.iddelegacion == 68 || ClsConfiguracion.iddelegacion == 04 || ClsConfiguracion.iddelegacion == 69
                    )
                {
                    dtpFechaInicio.Text = "02/12/2013";
                }



                dtpFechaTermino.Text = hoy.ToString("dd/MM/yyyy");

                if (CorreccionJuridico == true)
                    cmd_Aprobar.IsEnabled = true;
                //para determinar el grupo de privilegios que tiene el usuario


                SqlConnection con = new SqlConnection();

                SqlCommand cmd = new SqlCommand();
                cboxEstatus.Items.Add("RECIBIDAS-JURIDICO");
                switch (tipoUsuario)
                {
                    case 58:
                        //  chkLiberaciones.Visibility = Visibility.Visible;
                        chkLiberaciones.Visibility = Visibility.Hidden;
                        //   this.Title = "Modulo para personal de Delegacion";
                        break;
                    case 59:
                        //this.Title = "Modulo para personal de Area Tecnica";
                        chkLiberaciones.Visibility = Visibility.Hidden;
                        break;
                    case 60:
                        //   this.Title = "Modulo para personal de Area de Finanzas";
                        chkLiberaciones.Visibility = Visibility.Hidden;
                        break;
                    case 61:
                        // this.Title = "Modulo para personal de Area Juridica";
                        // chkLiberaciones.Visibility = Visibility.Visible;
                        cboxEstatus.Items.Add("POR APROBAR");
                        // cboxEstatus.Items.Add("RECIBIDAS-JURIDICO");
                        break;
                    default:
                        this.Title = "Modulo general para Seguimiento de Escrituracion";
                        // cboxEstatus.Items.Add("POR APROBAR");
                        //cboxEstatus.Items.Add("RECIBIDAS-JURIDICO");
                        break;
                }



                dtpFechaTermino.Text = hoy.ToString("dd/MM/yyyy");

                //cmdMostrar_Click(sender, e);
                if (tipoUsuario == 61)
                {
                    // cboxEstatus.SelectedIndex = 9;
                    // cboxEstatus.SelectedIndex = 10;
                    cboxEstatus.SelectedIndex = 10;

                    cmdMostrar_Click(sender, e);
                }
                else if (tipoUsuario == 58 ||  tipoUsuario == 60)
                {
                    // cboxEstatus.SelectedIndex = 9;
                    // cboxEstatus.SelectedIndex = 10;
                    cboxEstatus.SelectedIndex = 0;

                    cmdMostrar_Click(sender, e);
                }
              
                else
                {

                    //cboxEstatus.SelectedIndex = 0; //PENDIENTES
                    cboxEstatus.SelectedIndex = 10; //RECIBDAS JURIDICO
                    cmdMostrar_Click(sender, e);

                }
                fechamodificacion = ModificacionFecha();
                ValidarPermisos();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            lblCargandoEstadisticas.Content = "Cargando Estadisticas!!....";
            // new System.Threading.Thread(Totales).Start();

            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Accesó a la ventana seguimiento ',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }


        }

        void cargarDelegacion()
        {
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = cadenaConexion;
            cmd = new SqlCommand("SELECT IDDELEGACION, DELEGACION FROM DELEGACIONES WHERE TIPO=0 ORDER BY DELEGACION", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxDelegacion.DataContext = ds.Tables[0].DefaultView;
            cboxDelegacion.DisplayMemberPath = "DELEGACION";
            cboxDelegacion.SelectedValuePath = ds.Tables[0].Columns["IdDelegacion"].ToString();
        }

        void cargarMunicipio()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadenaConexion);
            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxMunicipio.DataContext = ds.Tables[0].DefaultView;
            cboxMunicipio.DisplayMemberPath = "Municipio";
            cboxMunicipio.SelectedValuePath = "idmunicipio";
            cboxMunicipio.SelectedIndex = 0;
        }

        void cargarColonia()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection(cadenaConexion);
            SqlCommand cmd = new SqlCommand("select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxColonia.DataContext = ds.Tables[0].DefaultView;
            cboxColonia.DisplayMemberPath = "Colonia";
            cboxColonia.SelectedValuePath = "IdColonia";
            //cboxColonia.SelectedIndex = 0;
        }

        string ModificacionFecha()
        {
            string fecha = DateTime.Today.Year.ToString();
            if (DateTime.Today.Month < 10)
            {
                fecha = fecha + "0" + DateTime.Today.Month.ToString();
            }
            else
            {
                fecha = fecha + DateTime.Today.Month.ToString();
            }

            if (DateTime.Today.Day < 10)
            {
                fecha = fecha + "0" + DateTime.Today.Day.ToString();
            }
            else
            {
                fecha = fecha + DateTime.Today.Day.ToString();
            }
            return fecha;

        }

        void ValidarPermisos()
        {
            cmd_Cronologia.IsEnabled = false;
            int clave_permiso;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            string str;
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario + "and IdEstatus=0 order by idactividad asc";
            cmd.CommandText = str;
            con.ConnectionString = cadenaConexion;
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

                        case 59:
                            cmd_Aprobar.IsEnabled = true;
                            cmdRechazar.IsEnabled = true;
                            PermisoAprobar = true;
                            break;
                        case 60:
                            cmd_Aprobar.IsEnabled = true;
                            cmdRechazar.IsEnabled = true;
                            PermisoAprobar = true;
                            tipoUsuario = 60;
                            break;
                        case 61:
                            cmd_Aprobar.IsEnabled = true;
                            cmdRechazar.IsEnabled = true;
                            PermisoAprobar = true;
                            break;
                        case 71:
                            cmdRechazar.IsEnabled = true;
                            PermisoRechazar = true;
                            break;
                        case 72:
                            cmdRechazar.IsEnabled = true;
                            PermisoRechazar = true;
                            break;
                        case 73:
                            cmdRechazar.IsEnabled = true;
                            PermisoRechazar = true;
                            break;
                        case 89:
                            CorreccionJuridico = true;
                            cmd_Aprobar.IsEnabled = true;
                            PermisoAprobar = false;
                            break;
                        case 86:
                            cmd_Aprobar.IsEnabled = false;
                            cmdRechazar.IsEnabled = false;
                            // PermisoAprobar = true;
                            break;
                        case 87:
                            cmd_Aprobar.IsEnabled = false;
                            cmdRechazar.IsEnabled = false;
                            break;
                        case 78:
                            permiso_reimprimir = true;
                            break;
                        case 145:
                            cmdRecepExp.Visibility = Visibility.Visible;
                            break;
                        case 178:
                            cmd_Cronologia.IsEnabled = true;
                            break;

                    }
                }

                else
                {
                    continuar = false;
                    break;
                }
            }
            if (SeguimientoConsulta == true)
            {
                cmd_Aprobar.IsEnabled = false;
                cmdRechazar.IsEnabled = false;
                PermisoAprobar = false;
            }

        }

        public void ObtenerValores(string Escritura, string Contrato)
        {
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str;
            str = "SP_ObtenerEstatusContrato";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@numEscritura", Escritura));
            cmd.Parameters.Add(new SqlParameter("@numContrato", Contrato));
            cmd.Parameters.Add("@return_Del", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Tec", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Fin", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@return_Jur", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            vDelegacion = (int)cmd.Parameters["@return_Del"].Value;
            vFinanzas = (int)cmd.Parameters["@return_Fin"].Value;
            vTecnica = (int)cmd.Parameters["@return_Tec"].Value;
            VJuridico = (int)cmd.Parameters["@return_Jur"].Value;
        }

        void habilitarBotones()
        {
            cmdMostrar.IsEnabled = true;
            cmdImprimir.IsEnabled = true;
            cmdBuscar.IsEnabled = true;
            cmdSalir.IsEnabled = true;
            cmd_Aprobar.IsEnabled = true;
            cmdRechazar.IsEnabled = true;
            cmd_Detalles.IsEnabled = true;
            cmd_Cronologia.IsEnabled = true;


        }

        void DeshabilitarBotones()
        {
            cmdMostrar.IsEnabled = false;
            cmdImprimir.IsEnabled = false;
            cmdBuscar.IsEnabled = false;
            cmdSalir.IsEnabled = false;
            cmd_Aprobar.IsEnabled = false;
            cmdRechazar.IsEnabled = false;
            cmd_Detalles.IsEnabled = false;
            cmd_Cronologia.IsEnabled = false;


        }

        public Boolean ValidarSiEstaImpresa(string numContrato)
        {
            Boolean PudeDetener = false;

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   isnull(MovEscrituras.EscImp,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valor = System.Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valor = 0;
            }

            con.Close();
            if (valor == 1)
            {
                PudeDetener = false;
            }

            else
            {
                PudeDetener = true;
            }
            return PudeDetener;
        }
        public Boolean ValidarSiRegresoRegistroPublico(string numContrato)
        {
            Boolean PudeDetener = false;

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   isnull(MovEscrituras.IRPP,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valor = System.Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valor = 0;
            }

            con.Close();
            if (valor == 1)
            {
                PudeDetener = false;
            }

            else
            {
                PudeDetener = true;
            }
            return PudeDetener;
        }

        public Boolean ValidarContratoCancelado(string numContrato)
        {
            Boolean contratocancelado = false;

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   contratos.cancelado FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valor = System.Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valor = 0;
            }

            con.Close();
            if (valor == 0)
            {
                contratocancelado = false;
            }

            else
            {
                contratocancelado = true;
            }
            return contratocancelado;
        }

        public Boolean ValidarLiberacion(string numContrato)
        {
            Boolean booLibreacion = false;

            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   isnull(MovEscrituras.TipoSolicitud,0) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valor = System.Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valor = 0;
            }

            con.Close();
            if (valor != 5 && valor != 7)
            {
                booLibreacion = false;
            }

            else
            {
                booLibreacion = true;
            }
            return booLibreacion;
        }

        void EstatusEscritura(string Contrato, int usuario)
        {
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str;
            str = "SP_EEstatusEscritura";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@USUARIO", usuario));
            cmd.Parameters.Add(new SqlParameter("@CONTRATO", Contrato));
            cmd.Parameters.Add("@ESTATUS", SqlDbType.Int).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@FECHA_INICIO", SqlDbType.DateTime).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@FECHA_FINAL", SqlDbType.DateTime).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@IDDELEGACION", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            intEstatus = (int)cmd.Parameters["@ESTATUS"].Value;
            if (cmd.Parameters["@FECHA_INICIO"].Value.ToString() != "") { dFechaInicio = (DateTime)cmd.Parameters["@FECHA_INICIO"].Value; }
            if (cmd.Parameters["@FECHA_FINAL"].Value.ToString() != "") { dFechaTermino = (DateTime)cmd.Parameters["@FECHA_FINAL"].Value; }
            //dFechaTermino = (DateTime)cmd.Parameters["@FECHA_FINAL"].Value;
            if (cmd.Parameters["@IDDELEGACION"].Value.ToString() != "") { idDelegacion = (int)cmd.Parameters["@IDDELEGACION"].Value; }
            //idDelegacion = (int)cmd.Parameters["@IDDELEGACION"].Value;

        }

        public void Autotiza_tecnica()
        {


            ObtenerValores(clave_escritura, strContrato);

            decimal medida;
            decimal validacion;
            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;            // se verifica si la superficie concuerda para el lote si es asi
            str = "SELECT distinct isnull(lot.superficie,0)  ";
            str = str + "from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
            //where  Cancelado=0 and MovEscrituras.NumEscritura= '" + clave_escritura + "' ";
            cmd.CommandText = str;

            con.Open();
            try
            {
                validacion = System.Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch
            {
                validacion = 0;
            }
            con.Close();
            medida = System.Convert.ToDecimal(dato_capturado);



            if ((Decimal.Round(medida, 2) - Decimal.Round(validacion, 2) < System.Convert.ToDecimal(0.015)) && (Decimal.Round(medida, 2) - Decimal.Round(validacion, 2) > System.Convert.ToDecimal(-0.015)))
            {


                con.Open();
                // se ejecuta el update de otro modo no se ejecuta
                if (vTecnica == 3)
                {
                    if (vDelegacion == 2)
                    {
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobtec = 1,MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vFinanzas == 2)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1,aprobfin = 4 Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' "; 
                        str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1,  MovEsc.aprobtec = 1, MovEsc.aprobfin = 4 , MovEsc.Doc_OK=1 ,  MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (VJuridico == 2)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobtec = 1,aprobjur = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' "; 
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobjur = 4,  MovEsc.Doc_OK=1 ,  MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else
                    { //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update  MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                }
                else
                    if (vTecnica == 2)
                    {
                        if (vDelegacion == 3)
                        {
                            //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobtec = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                            str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobtec = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
                            str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                        }
                        else if (vFinanzas == 3)
                        {
                            //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, aprobfin = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "'where  Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                            str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobfin = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                            str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                        }
                        else if (VJuridico == 3)
                        {
                            //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, aprobjur =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                            str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.aprobjur =4, MovEsc.Doc_OK=1, IdEmpModifica= '" + claveUsuario + "'";
                            str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                        }
                        else
                        {
                            //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                            str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                            str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                        }
                    }
                    else
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }

                cmd.CommandText = str;
                if (cmd.ExecuteNonQuery() == 1)
                {
                    con.Close();
                    ClsSeguimiento.idelemento = clave_escritura;
                    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Tecnica;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "";
                    ClsSeguimiento.observaciones = ObservacionesTecnica;
                    ClsSeguimiento.estatus = "A";
                    if (ClsSeguimiento.Guarda_Seguimiento() == true)
                    {
                        ClsSeguimiento.InsertarRegistro(clave_escritura);
                        System.Windows.RoutedEventArgs argumento;
                        object vacio = null;
                        argumento = (System.Windows.RoutedEventArgs)vacio;
                        MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área técnica de trámite de escrituración',NULL)";
                            cmd.CommandText = str;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }
                        cmdMostrar_Click(sender, e);
                    }
                }

            }
            else
            {
                MessageBox.Show("El dato capturado para validacion no concuerda con la medida de la superficie registrada para el lote...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

            }

        }

        public void Autorizacion_Finanzas()
        {

            ObtenerValores(clave_escritura, strContrato);
            string str;
            decimal importe;
            decimal validacion;
            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            // se verifica si el importe capturado concuerda con el total abonado, si es asi

            str = "SELECT isnull(sum(montopagorecibido),0) from historicopagos inner join lotes on historicopagos.numcontrato = lotes.numcontrato";
            str = str + " collate Latin1_General_CI_AS inner join MovEscrituras on lotes.idlote = MovEscrituras.idlote and lotes.NumEscritura = MovEscrituras.NumEscritura ";
            str = str + " where   historicopagos.tipomov in (3,13,18,19,41,43,58,62,63,74,75,76,77,78,79)";
            str = str + " and historicopagos.Cancelado=0 and MovEscrituras.Cancelado=0 and  lotes.numcontrato=  '" + strContrato + "' ";
            cmd.CommandText = str;
            con.Open();
            try
            {
                validacion = System.Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch
            {
                validacion = 0;
            }
            con.Close();

            // importe = System.Convert.ToDecimal(dato_capturado);
            //igualo para evitar la validación
            importe = validacion;

            if ((Decimal.Round(importe, 2) - Decimal.Round(validacion, 2) < System.Convert.ToDecimal(0.015)) && (Decimal.Round(importe, 2) - Decimal.Round(validacion, 2) > System.Convert.ToDecimal(-0.015)))
            {
                // se ejecuta el update de otro modo no se ejecuta
                if (vFinanzas == 3)
                {
                    if (vDelegacion == 2)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vTecnica == 2)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 1, aprobtec = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (VJuridico == 2)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 1, aprobjur = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 1, MovEsc.aprobjur = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                }
                else if (vFinanzas == 2)
                {
                    if (vDelegacion == 3)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobfin = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobfin = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vTecnica == 3)
                    {
                        //  str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobtec = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (VJuridico == 3)
                    {

                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, aprobjur =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.aprobjur =4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                }
                else
                {

                    //  str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 1 , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }


                cmd.CommandText = str;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                ClsSeguimiento.idelemento = clave_escritura;
                ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Finanzas;
                ClsSeguimiento.idoperador = claveUsuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = "";
                ClsSeguimiento.estatus = "A";
                ClsSeguimiento.observaciones = ObservacionesFinanzas;
                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                {
                    ClsSeguimiento.InsertarRegistro(clave_escritura);
                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área administrativa de trámite de escrituración',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    cmdMostrar_Click(sender, e);
                }
                else { cmdMostrar_Click(sender, e); }
            }
            else
            {
                MessageBox.Show("El dato capturado para validacion no concuerda con la suma de abonos registrados en la cuenta del lote...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

            }



        }
        public void Autorizacion_Juridica()
        {
            ObtenerValores(clave_escritura, strContrato);

            string str;
            object sender = null;

            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            if (dato_capturado.Trim() == clave_escritura)
            //if (dato_capturado == conjuntoCaracteres)
            {
                str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1";
                if (VoBoDel == true)
                    str = str + ",AprobDel=1"; ;
                if (VoBoFin == true)
                    str = str + ",AprobFin=1";
                if (VoBoTec == true)
                    str = str + ",AprobTec=1";

                str = str + ", MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";

                cmd.CommandText = str;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                ClsSeguimiento.idelemento = clave_escritura;
                if (CorreccionJuridico == true)
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Correccion_Juridico;
                }
                else
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Juridico;

                }
                ClsSeguimiento.idoperador = claveUsuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = "";
                ClsSeguimiento.estatus = "A";
                ClsSeguimiento.observaciones = ObservacionesJuridico + ". " + strMensaje;
                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                {
                    ClsSeguimiento.InsertarRegistro(clave_escritura);

                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se registro el tramite como aprobado.\n" + strMensaje, "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área júridica-trámite de escrituración',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    cmdMostrar_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("El dato capturado para validacion no concuerda con el que aparece en la pantalla...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }

        //cambio de Nombre 20/01/2026
        public void Autorizacion_JuridicaAtes()
        {
            ObtenerValores(clave_escritura, strContrato);

            string str;
            object sender = null;
            string numero_escritura = "";
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            //// se verifica la fecha de nacimiento del solicitante, si es correcto el dato

            str = "SELECT RTRIM(LTRIM(movescrituras.NumEscritura)) from solicitantes inner join solicitudes on ";
            str = str + " solicitantes.idsolicitante = solicitudes.idsolicitante inner join contratos on solicitudes.idprograma = contratos.idprograma";
            str = str + " and solicitudes.iddelegacion = contratos.iddelegacion ";
            str = str + " and solicitudes.folio = contratos.folio inner join lotes on contratos.idlote = lotes.idlote ";
            str = str + " and contratos.numcontrato = lotes.numcontrato collate  Latin1_General_CI_AS inner join ";
            str = str + " MovEscrituras on lotes.idlote = MovEscrituras.idlote and  lotes.NumEscritura = MovEscrituras.NumEscritura";
            str = str + " where MovEscrituras.Cancelado=0 and  contratos.cancelado = 0 and MovEscrituras.NumEscritura= '" + clave_escritura + "' ";

            cmd.CommandText = str;

            con.Open();
            try
            {
                numero_escritura = System.Convert.ToString(cmd.ExecuteScalar());
            }
            catch
            {
                numero_escritura = "0";
            }
            con.Close();

            if (CorreccionJuridico == true)
            {
                dato_capturado = numero_escritura;
            }

            if (dato_capturado.Trim() == numero_escritura.Trim())
            //if (dato_capturado == conjuntoCaracteres)
            {

                // se ejecuta el update de otro modo no se ejecuta
                if (VJuridico == 3)
                {
                    if (vDelegacion == 2)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, aprobdel = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vTecnica == 2)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobtec = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vFinanzas == 2)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobfin = 4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobfin = 4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }

                }
                else if (VJuridico == 2)
                {
                    if (vDelegacion == 3)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, aprobdel = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobdel = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vTecnica == 3)
                    {
                        //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobtec = 4, Doc_OK=1 , IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobtec = 4, MovEsc.Doc_OK=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else if (vFinanzas == 3)
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, aprobfin =4, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.aprobfin =4, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }
                    else
                    {
                        // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 1, Doc_OK=1, IdEmpModifica= '" + claveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 1, MovEsc.Doc_OK=1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    }

                }

                else
                {

                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 1, IdEmpModifica= '" + claveUsuario + "'  where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 1, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }



                cmd.CommandText = str;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                ClsSeguimiento.idelemento = clave_escritura;
                if (CorreccionJuridico == true)
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Correccion_Juridico;
                }
                else
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Juridico;

                }
                ClsSeguimiento.idoperador = claveUsuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = "";
                ClsSeguimiento.estatus = "A";
                ClsSeguimiento.observaciones = "";
                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                {
                    ClsSeguimiento.InsertarRegistro(clave_escritura);

                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se registro el tramite como aprobado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Aprobación del área júridica-trámite de escrituración',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    cmdMostrar_Click(sender, e);
                }
            }
            else
            {
                MessageBox.Show("El dato capturado para validacion no concuerda con el que aparece en la pantalla...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

            }


        }

        public void Registrar_Rechazo()
        {
            fechamodificacion = ModificacionFecha();

            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str = "";
            //if (tipoUsuario == 58)
            //{
            //    if (notificacion == "DELEGACION")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobdel=2 , Doc_OK=0 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "TECNICA")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "FINANZAS")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "JURIDICO")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobjur=3 where  NumEscritura= '" + clave_escritura + "' "; }

            //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
            //}
            //else
            if (tipoUsuario == 59)
            {

                if (notificacion == "DELEGACION")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(),  enviar=1, aprobtec = 2 , aprobdel=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 ,Doc_OK=0, aprobfin=3, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 ,MovEsc.Doc_OK=0, MovEsc.aprobfin=3, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";

                }
                else if (notificacion == "JURIDICO")
                {
                    // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2  ,Doc_OK=0, aprobjur=3 , IdEmpModifica= '" + claveUsuario + "'where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2  ,MovEsc.Doc_OK=0, aprobjur=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Tecnica;


            }
            else if (tipoUsuario == 60)
            {
                if (notificacion == "DELEGACION")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , aprobdel=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {
                    // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "JURIDICO")
                {
                    // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobjur=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobjur=3 ,MovEsc.Doc_OK=0, MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }


                // se activa campo de finanzas

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Finanzas;

            }
            else
            {

                if (notificacion == "DELEGACION")
                {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 ,MovEsc.EscImp=3, MovEsc.aprobdel=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    ///str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2  , MovEsc.aprobfin=3, MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "JURIDICO")
                {    //str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else
                {
                    // str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobjur = 2 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobjur = 2 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;


            }
            cmd.CommandText = str;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            ClsSeguimiento.idelemento = clave_escritura;

            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
            ClsSeguimiento.observaciones = dato_capturado;
            ClsSeguimiento.Guarda_Seguimiento();
            ClsSeguimiento.InsertarRegistro(clave_escritura);
            System.Windows.RoutedEventArgs argumento;
            object vacio = null;
            argumento = (System.Windows.RoutedEventArgs)vacio;

            MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Detención de trámite',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            cmdMostrar_Click(sender, e);


        }

        public string ObtenerTipoUsuario(int tipo)
        {
            if (tipo == 59)
            { return "TECNICA"; }
            else if (tipo == 60)
            { return "FINANZAS"; }
            else if (tipo == 61)
            { return "JURIDICO"; }
            else
            { return "DELEGACION"; }


        }

        public void Recepcion_Expediente()
        {
            fechamodificacion = ModificacionFecha();

            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str = "";

            //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, ExpedienteRecibido=1 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' ";
            str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.aprobJur=NULL, MovEsc.enviar=1, MovEsc.ExpedienteRecibido=1 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
            str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";

            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Expediente;
            cmd.CommandText = str;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            ClsSeguimiento.idelemento = clave_escritura;
            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.soporte_sustento = ObtenerTipoUsuario(tipoUsuario);
            ClsSeguimiento.observaciones = dato_capturado;
            ClsSeguimiento.Guarda_Seguimiento();
            ClsSeguimiento.InsertarRegistro(clave_escritura);
            System.Windows.RoutedEventArgs argumento;
            object vacio = null;
            argumento = (System.Windows.RoutedEventArgs)vacio;

            MessageBox.Show("Se registró la recepción del expediente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + contrato + "','Recepcion del Expediente (Tramite de Escritura)',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            cmdMostrar_Click(sender, e);



        }
        //public void Registrar_Finca()
        //{


        //    SqlConnection con = new SqlConnection();
        //    SqlCommand cmd = new SqlCommand();
        //    String str;
        //    con.ConnectionString = cadenaConexion;
        //    cmd.Connection = con;

        //    str = "update MovEscrituras set aprobdel = 1, aprobtec = 1, aprobjur = 1, aprobfin = 1, escimp = 1, rf=1, CertNot = 1, IRPP = 1 ,IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' ";
        //    cmd.CommandText = str;
        //    con.Open();
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //    ClsSeguimiento.idelemento = clave_escritura;
        //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Juridico;
        //    ClsSeguimiento.idoperador = claveUsuario;
        //    ClsSeguimiento.fechaoperacion = DateTime.Now;
        //    ClsSeguimiento.fecharegistro = DateTime.Now;
        //    ClsSeguimiento.cantidadoperacion = 0;
        //    ClsSeguimiento.soporte_sustento = "";
        //    ClsSeguimiento.observaciones = " Escritura concluida FINCA " + dato_capturado;
        //    ClsSeguimiento.Guarda_Seguimiento();
        //    ClsSeguimiento.InsertarRegistro(clave_escritura);

        //    System.Windows.RoutedEventArgs argumento;
        //    object vacio = null;
        //    argumento = (System.Windows.RoutedEventArgs)vacio;

        //}
        public void Detencion_Juridico(string accion, string opcion, string observaciones, int reimpresion)
        {
            string str = "";
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            string observaciones2 = "";
            object sender = null;
            string strlOG = "";

            RoutedEventArgs e = null;
            ClsSeguimiento = new ClassSeguimiento();
            if (accion == "Detener")
            {
                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;
                if (opcion == "DELEGACION")
                {
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2 , aprobdel=3 ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 2 , MovEsc.aprobdel=3 ";
                }
                else if (opcion == "TECNICA")
                {
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv=0, aprobjur = 2 , aprobtec=3  ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.paqenv=0, MovEsc.aprobjur = 2 , MovEsc.aprobtec=3  ";
                }
                else if (opcion == "FINANZAS")
                {
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2  , aprobfin=3";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 2  , MovEsc.aprobfin=3";
                }
                else if (opcion == "JURIDICO")
                {
                    // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3  ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 3  ";
                }
                else if (opcion == "JURIDICO-PLANTILLA")
                {
                    // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 5  ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.paqenv=0, MovEsc.aprobjur = 5  ";
                }

                //  if (reimpresion == 0 && validar() > 0)
                //  {
                //      if (reimpresion == 0)
                //      {
                //          if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reimpresion?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                //          {

                //              str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                //              observaciones2 = "REIMPRESION DE LA ESCRITURA";
                //              strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + "Activo la reimpresión de la escritura; Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
                //          }
                //          else
                //          {
                //              str = str + ", EscImp=1 , IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                //              strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
                //          }

                //      }
                //      else
                //      {
                //          str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                //          observaciones2 = "REIMPRESION DE LA ESCRITURA";
                //          strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Activo la reimpresión de la escritura; Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
                //      }
                //  }
                //  else
                //{
                // str = str + ",  IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','" + ClsSeguimiento.idaccion + ";Notificación: " + opcion + "','NumEsc:" + clave_escritura + "')";
                // }

                cmd.CommandText = str;
                con.Open();
                if (cmd.ExecuteNonQuery() == 1)
                {


                    con.Close();

                    ClsSeguimiento.idelemento = clave_escritura;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + opcion;
                    ClsSeguimiento.estatus = "A";
                    ClsSeguimiento.observaciones = observaciones + "; " + observaciones2;
                    ClsSeguimiento.Guarda_Seguimiento();
                    ClsSeguimiento.InsertarRegistro(clave_escritura);
                    try
                    {
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();
                        con = new SqlConnection();
                        cmd = new SqlCommand();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        cmd.CommandText = strlOG;
                        cmd.ExecuteNonQuery();
                        con.Close();




                    }
                    catch { }
                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    cmdMostrar_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("No se pudo registrar la detención de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


            }
            else if (accion == "Enviar")
            {


                string strEnvio = "";

                int ultimaaccion = validar();

                //Certificacion
                //   str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1" ;
                if (opcion == "CERTIFICACION")
                {
                    strEnvio = "CERTIFICACION";
                    // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.CerNot=0 ,MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.CerNot=0 ,MovEsc.FirmasInt=0,MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0";

                }
                //Firmas Internas
                else if (opcion == "FIRMAS INTERNAS")
                {
                    strEnvio = "FIRMAS INTERNAS";
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasInt=0,MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0 ";

                }
                //Firmas Director Juridico
                else if (opcion == "FIRMAS DIRECTOR JURIDICO")
                {
                    strEnvio = "FIRMAS JURIDICO";
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasDirJur=0,MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0 ";

                }
                //Firmas Director General 
                else if (opcion == "FIRMAS DIRECTOR GENERAL")
                {
                    strEnvio = "FIRMAS DIRECTOR GENERAL";
                    //str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.FirmasDirGral=0, MovEsc.SelloNot=0,MovEsc.IRPP=0";


                }
                //Sello y Firma
                else if (opcion == "SELLO Y FIRMA")
                {
                    strEnvio = "SELLO Y FIRMA";
                    // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.SelloNot=0,MovEsc.IRPP=0 ";

                }
                //Registro Publico
                else if (opcion == "REGISTRO PUBLICO")
                {
                    strEnvio = "IRPP";
                    // str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.IRPP=0 ";
                    str = "SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.IRPP=0 ";

                }
                else
                {
                    MessageBox.Show("No se ha seleccionado a donde se va volver enviar la escritura", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }


                if (ultimaaccion == 68) // FIRMAS INTERNAS
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Certificacion;
                }
                if (ultimaaccion == 69) // FIRMAS INTERNAS
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasInternas;
                }
                else if (ultimaaccion == 94) //DIRECTOR JURIDICO
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorJur;
                }
                else if (ultimaaccion == 82) //DIRECTOR GENERAL
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorGral;
                }
                else if (ultimaaccion == 81) //SELLO Y FIRMA
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_SelloFirma;
                }

                else if (ultimaaccion == 70) //REGISTRO PUBLICO
                {
                    ClsSeguimiento.idaccion = Tipo_Accion.Rececpicon_RPP;
                }

                if (reimpresion == 0)
                {
                    if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reipresion?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        //str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        str = str + " , MovEsc.EscImp=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";

                        observaciones2 = "REIMPRESION DE LA ESCRITURA";
                        strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + "; Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
                    }
                    else
                    {
                        //str = str + ",  IdEmpModifica= '" + claveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        str = str + ",  MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                        str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                        strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";
                    }

                }
                else
                {
                    //str = str + " , EscImp=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                    str = str + " , MovEsc.EscImp=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                    observaciones2 = "LA REIMPRESION DE LA ESCRITURA";
                    strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + "; Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
                }




                con.Open();
                cmd.CommandText = str;
                if (cmd.ExecuteNonQuery() == 1)
                {
                    con.Close();
                    //  registrar en seguimiento la operacion de impresion de la escritura
                    ClsSeguimiento.idelemento = clave_escritura;
                    ClsSeguimiento.idoperador = claveUsuario;
                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                    ClsSeguimiento.fecharegistro = DateTime.Now;
                    ClsSeguimiento.cantidadoperacion = 0;
                    ClsSeguimiento.soporte_sustento = "";
                    ClsSeguimiento.estatus = "A";
                    ClsSeguimiento.observaciones = "SE ACTIVO EL REENVIO DE LA SOLICITUD A " + strEnvio + ";" + observaciones2 + ", MOTIVO: " + observaciones + "";
                    ClsSeguimiento.Guarda_Seguimiento();
                    ClsSeguimiento.InsertarRegistro(clave_escritura);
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
                        ///str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";
                        strlOG = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Activo Reimpresion de la escritura" + "','NumEsc:" + clave_escritura + "')";
                        cmd.CommandText = strlOG;
                        cmd.ExecuteNonQuery();
                        con.Close();




                    }
                    catch { }
                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se registro que el reenvio del trámite a " + strEnvio, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    cmdMostrar_Click(sender, e);


                }/*
                else if (reimpresion==1  && accion=="")
                {
                    int ultimaaccion = validar();
                    if (observaciones == "")
                    {
                        MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (ultimaaccion == 68) // FIRMAS INTERNAS
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Certificacion;                      
                    }
                    if (ultimaaccion == 69) // FIRMAS INTERNAS
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasInternas;
                    }
                    else if (ultimaaccion == 94) //DIRECTOR JURIDICO
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorJur;
                    }
                    else if (ultimaaccion == 82) //DIRECTOR GENERAL
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorGral;
                    }
                    else if (ultimaaccion == 81) //SELLO Y FIRMA
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_SelloFirma;
                    }

                    else if (ultimaaccion == 70) //REGISTRO PUBLICO
                    {
                        ClsSeguimiento.idaccion = Tipo_Accion.Rececpicon_RPP;
                    }
                   
                    con.Open();
                    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, escimp = 0 , paqenv=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and numescritura = '" + clave_escritura + "' ";
                    cmd.CommandText = str;

                            if (cmd.ExecuteNonQuery() == 1)
                    {
                        con.Close();


                                //  registrar en seguimiento la operacion de impresion de la escritura

                        ClsSeguimiento.idelemento = clave_escritura;
                        ClsSeguimiento.idoperador = claveUsuario;
                        ClsSeguimiento.fechaoperacion = DateTime.Now;
                        ClsSeguimiento.fecharegistro = DateTime.Now;
                        ClsSeguimiento.cantidadoperacion = 0;
                        ClsSeguimiento.soporte_sustento = "";
                        ClsSeguimiento.estatus = "A";
                        ClsSeguimiento.observaciones = "SE ACTIVO LA REIMPRESION DE LA ESCRITURA, MOTIVO: " + observaciones;
                        ClsSeguimiento.Guarda_Seguimiento();
                        ClsSeguimiento.InsertarRegistro(clave_escritura);
                       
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
                            ///str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Se activo el reenvio del trámite a " + strEnvio + " " + "','NumEsc:" + clave_escritura + "')";

                            cmd.CommandText = strlOG;
                            cmd.ExecuteNonQuery();
                            con.Close();




                        }
                        catch { }
                        System.Windows.RoutedEventArgs argumento;
                        object vacio = null;
                        argumento = (System.Windows.RoutedEventArgs)vacio;
                        MessageBox.Show("Se registro que el reenvio del trámite a " + strEnvio, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        cmdMostrar_Click(sender, e);
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }*/

                else
                {
                    MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

            }







        }

        public void Registrar_()
        {
            fechamodificacion = ModificacionFecha();

            object sender = null;
            RoutedEventArgs e = null;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str = "";
            //if (tipoUsuario == 58)
            //{
            //    if (notificacion == "DELEGACION")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobdel=2 , Doc_OK=0 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "TECNICA")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "FINANZAS")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobtec=3 where  NumEscritura= '" + clave_escritura + "' "; }
            //    else if (notificacion == "JURIDICO")
            //    { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobdel = 2 ,Doc_OK=0, aprobjur=3 where  NumEscritura= '" + clave_escritura + "' "; }

            //    ClsSeguimiento.idaccion = Tipo_Accion.VoBo_Delegacion;
            //}
            //else
            if (tipoUsuario == 59)
            {

                if (notificacion == "DELEGACION")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(),  enviar=1, aprobtec = 2 , aprobdel=3 ,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(),  MovEsc.enviar=1, MovEsc.aprobtec = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec=2 ,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec=2 ,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 ,Doc_OK=0, aprobfin=3 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2 ,MovEsc.Doc_OK=0, MovEsc.aprobfin=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "JURIDICO")
                {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2  ,Doc_OK=0, aprobjur=3 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobtec = 2  ,MovEsc.Doc_OK=0, MovEsc.aprobjur=3 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Tecnica;


            }
            else if (tipoUsuario == 60)
            {
                if (notificacion == "DELEGACION")
                {   //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , aprobdel=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1, MovEsc.aprobfin = 2 , MovEsc.aprobdel=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "' ";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "JURIDICO")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobjur=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,  MovEsc.aprobfin = 2 , MovEsc.aprobjur=3 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }


                // se activa campo de finanzas

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Finanzas;

            }
            else
            {

                if (notificacion == "DELEGACION")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0  , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobdel=3,MovEsc.Doc_OK=0  , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "TECNICA")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2 , MovEsc.aprobtec=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "FINANZAS")
                {
                    //str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur = 2  , MovEsc.aprobfin=3,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }
                else if (notificacion == "JURIDICO")
                {
                    //str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where cancelado=0 and   NumEscritura= '" + clave_escritura + "' ";
                    str = "update MovEsc set  MovEsc.FechaUltimaMod=getdate(), MovEsc.enviar=1,MovEsc.aprobjur=2 ,MovEsc.Doc_OK=0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                    str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                }

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Juridico;


            }
            cmd.CommandText = str;
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            ClsSeguimiento.idelemento = clave_escritura;

            ClsSeguimiento.idoperador = claveUsuario;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
            ClsSeguimiento.observaciones = dato_capturado;
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.Guarda_Seguimiento();
            ClsSeguimiento.InsertarRegistro(clave_escritura);
            System.Windows.RoutedEventArgs argumento;
            object vacio = null;
            argumento = (System.Windows.RoutedEventArgs)vacio;

            MessageBox.Show("Se registro el tramite como detenido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            cmdMostrar_Click(sender, e);
            // Totales();

        }

        void Pendientes()
        {

            try
            {
                // Totales();
                SqlConnection con = new SqlConnection();
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                string str;
                if (boolTodas == true)
                {
                    str = "SP_DatosSolicitudesPendientes1";


                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

                }
                else
                {
                    str = "SP_EDatosSolicitudesPendientes_Top";


                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                    cmd.Parameters.Add(new SqlParameter("Top", top));
                }


                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                con.ConnectionString = cadenaConexion;
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                DataSet ds = new DataSet();
                ad.Fill(ds);
                con.Close();


                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                    dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

                    try
                    {
                        localizar(strContrato);
                    }
                    catch { }
                    stpMensaje.Children.Remove(uc_image);
                    habilitarBotones();
                    ValidarPermisos();

                    if (PermisoAprobar == true)
                    {
                        cmd_Aprobar.IsEnabled = true;
                        cmdRechazar.IsEnabled = true;
                        //Se comento dato a que ahora juridico puede aprobar y pasar po alto tramites que incluso no hayan sido probados por las demas areas
                        //21/01/2026
                        //if (tipoUsuario == 61 && strOperacion == "PENDIENTES")
                        //{
                        //   // cmdRechazar.IsEnabled = false;
                        //    cmd_Aprobar.IsEnabled = false;
                        //}
                    }
                    else
                    {
                        cmdRechazar.IsEnabled = false;
                        cmd_Aprobar.IsEnabled = false;
                    }
                    if (PermisoRechazar == true)
                    {
                        cmdRechazar.IsEnabled = true;

                    }


                });


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        void Corregidas()
        {
            // new System.Threading.Thread(Totales).Start();          

            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;


            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesCorregidas1";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesCorregidas_Top";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);

            con.Close();


            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                //for (int i = 0; i < dgSeguimiento.Items.Count; i++)
                //{
                //    // buscar la clave de la escritura a modificar

                //    renglon = (System.Data.DataRowView)dgSeguimiento.Items[i];
                //    if (renglon.Row.ItemArray[0].ToString() == "1")                    
                //}
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();

                try
                {
                    localizar(strContrato);
                }
                catch { }

                //if (PermisoAprobar == true)
                //{
                //    cmdRechazar.IsEnabled = true;
                //    cmd_Aprobar.IsEnabled = true;
                //}
                //else if (CorreccionJuridico == true && PermisoAprobar == false)
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = false;
                //}
                if (PermisoAprobar == true || CorreccionJuridico == true)
                {

                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = true;


                }
                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
                if (PermisoRechazar == true)
                {
                    cmdRechazar.IsEnabled = true;

                }

                //if (permiso_reimprimir == true)
                //{
                //    cmdReimpresion.Visibility = Visibility.Visible;

                //}

            });




        }

        void EnTramite()
        {
            // Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str;



            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesEnTramite";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesEnTramite_Top";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }

            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;



            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                if (PermisoAprobar == true)
                {
                    cmd_Aprobar.IsEnabled = true;
                    cmdRechazar.IsEnabled = false;
                }
                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
                if (PermisoRechazar == true)
                {
                    cmdRechazar.IsEnabled = true;

                }



            });




        }


        void Aprobados()
        {
            // Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str;
            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesAutorizadas1";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesAutorizadas_Top";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;


                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                if (PermisoAprobar == true)
                {
                    cmd_Aprobar.IsEnabled = false;
                    cmdRechazar.IsEnabled = true;
                }
                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
                if (PermisoRechazar == true)
                {
                    cmdRechazar.IsEnabled = true;

                }
                //if (permiso_reimprimir == true)
                //{
                //    cmdReimpresion.Visibility = Visibility.Visible;

                //}


            });




        }

        void Entregadas()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            string str;
            str = "SP_DatosSolicitudesEntregadas1";
            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesEntregadas1";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesEntregadas_Top";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandType = CommandType.StoredProcedure;



            cmd.CommandText = str;
            ad.SelectCommand = cmd;

            cmd.CommandTimeout = 0;
            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }
                //if (PermisoAprobar == true)
                //{
                //    cmd_Aprobar.IsEnabled = false;
                //    cmdRechazar.IsEnabled = false;
                //}
                //else
                //{
                cmdRechazar.IsEnabled = false;
                cmd_Aprobar.IsEnabled = false;
                // }


            });




        }

        void Detenidos()
        {
            // Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;

            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesDetenidas1";


                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesDetenidas_Top";


                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);

            con.Close();


            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                //if (PermisoAprobar == true)
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = true;
                //}
                if (PermisoAprobar == true || CorreccionJuridico == true)
                {

                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = true;
                }

                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }



            });



        }

        void Rechazados()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;


            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesRechazadas";
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesRechazadas_Top";
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);

            con.Close();


            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                //if (PermisoAprobar == true)
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = true;
                //}
                //else
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = false;
                //}
                cmdRechazar.IsEnabled = false;
                cmd_Aprobar.IsEnabled = false;

            });



        }

        void Finiquitados()
        {
            //  Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;

            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesFinalizadas1";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesFinalizadas_Top";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }


            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);

            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }
                cmd_Aprobar.IsEnabled = false;
                cmdRechazar.IsEnabled = false;

            });




        }

        void Devueltos()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;
            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesDevueltos";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesDevueltos_Top";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }


            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                if (PermisoAprobar == true || CorreccionJuridico == true)
                {
                    //if (tipoUsuario == 59)
                    //{
                    //    cmdRechazar.IsEnabled = true;
                    //    cmd_Aprobar.IsEnabled = true;
                    //}
                    if (PermisoRechazar == true && PermisoAprobar == true)
                    {
                        cmdRechazar.IsEnabled = true;
                        cmd_Aprobar.IsEnabled = true;
                    }
                    else if (PermisoRechazar == true && PermisoAprobar == false)
                    {
                        cmdRechazar.IsEnabled = true;
                        cmd_Aprobar.IsEnabled = false;
                    }
                    //else
                    //{
                    //    cmdRechazar.IsEnabled = true;
                    //    cmd_Aprobar.IsEnabled = true;
                    //}
                }

                else if (PermisoRechazar == true && PermisoAprobar == false)
                {
                    cmdRechazar.IsEnabled = true;
                    cmd_Aprobar.IsEnabled = false;
                }

                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }




            });




        }

        void PorAprobar()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;


            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesPorAprobarJuridico";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesPorAprobarJuridico_Top";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;


            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;


                cmdMostrar.IsEnabled = true;
                try
                {
                    localizar(strContrato);
                }
                catch { }

                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                if (PermisoAprobar == true && PermisoRechazar == true)
                {
                    cmdRechazar.IsEnabled = true;
                    cmd_Aprobar.IsEnabled = true;
                }
                else if (CorreccionJuridico == true && PermisoAprobar == false)
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
                else if (PermisoRechazar == true && PermisoAprobar == false)
                {
                    cmdRechazar.IsEnabled = true;
                    cmd_Aprobar.IsEnabled = false;
                }
                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
            });




        }

        void pendientesrecibidasJuridico()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;


            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesPendientesRecibidasJuridico";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesPendientesRecibidasJuridico_Top";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;


            DataSet ds = new DataSet();
            ad.Fill(ds);


            con.Close();

            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;


                cmdMostrar.IsEnabled = true;
                try
                {
                    localizar(strContrato);
                }
                catch { }

                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                if (PermisoAprobar == true && PermisoRechazar == true)
                {
                    cmdRechazar.IsEnabled = true;
                    cmd_Aprobar.IsEnabled = true;
                }
                else if (CorreccionJuridico == true && PermisoAprobar == false)
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
                else if (PermisoRechazar == true && PermisoAprobar == false)
                {
                    cmdRechazar.IsEnabled = true;
                    cmd_Aprobar.IsEnabled = false;
                }
                else
                {
                    cmdRechazar.IsEnabled = false;
                    cmd_Aprobar.IsEnabled = false;
                }
            });




        }

        void DevueltosADelegacion()
        {
            //Totales();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str;


            if (boolTodas == true)
            {
                str = "SP_DatosSolicitudesDevueltasADelegacion";
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

            }
            else
            {
                str = "SP_EDatosSolicitudesDevueltasADelegacion_Top";
                cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                cmd.Parameters.Add(new SqlParameter("Top", top));
            }
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            cmd.CommandTimeout = 0;

            DataSet ds = new DataSet();
            ad.Fill(ds);

            con.Close();


            this.Dispatcher.Invoke((ThreadStart)delegate
            {
                lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                dgSeguimiento.DataContext = ds.Tables[0].DefaultView;
                stpMensaje.Children.Remove(uc_image);
                habilitarBotones();
                ValidarPermisos();
                try
                {
                    localizar(strContrato);
                }
                catch { }

                //if (PermisoAprobar == true)
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = true;
                //}
                //else
                //{
                //    cmdRechazar.IsEnabled = false;
                //    cmd_Aprobar.IsEnabled = false;
                //}
                cmdRechazar.IsEnabled = false;
                cmd_Aprobar.IsEnabled = false;

            });





        }


        void Vencidas()
        {

            try
            {
                // Totales();
                SqlConnection con = new SqlConnection();
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                string str;
                if (boolTodas == true)
                {
                    str = "SP_DatosSolicitudesVencidas";


                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

                }
                else
                {
                    str = "SP_EDatosSolicitudesVencidas_Top";


                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                    cmd.Parameters.Add(new SqlParameter("Top", top));
                }


                cmd.CommandType = CommandType.StoredProcedure;

                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                con.ConnectionString = cadenaConexion;
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                DataSet ds = new DataSet();
                ad.Fill(ds);
                con.Close();


                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
                    dgSeguimiento.DataContext = ds.Tables[0].DefaultView;

                    try
                    {
                        localizar(strContrato);
                    }
                    catch { }
                    stpMensaje.Children.Remove(uc_image);
                    habilitarBotones();
                    ValidarPermisos();

                    if (PermisoAprobar == true)
                    {
                        cmd_Aprobar.IsEnabled = true;
                        cmdRechazar.IsEnabled = true;
                        if (tipoUsuario == 61 && strOperacion == "PENDIENTES")
                        {
                            // cmdRechazar.IsEnabled = false;
                            cmd_Aprobar.IsEnabled = false;
                        }
                    }
                    else
                    {
                        cmdRechazar.IsEnabled = false;
                        cmd_Aprobar.IsEnabled = false;
                    }
                    if (PermisoRechazar == true)
                    {
                        cmdRechazar.IsEnabled = true;

                    }


                });


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        void Totales()
        {

            try
            {
                intIdDelegacion = ClsConfiguracion.iddelegacion;
                SqlConnection con = new SqlConnection();
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = cadenaConexion;
                cmd.Connection = con;
                string str;
                str = "SP_ValoresStatus1";
                cmd.CommandType = CommandType.StoredProcedure;

                //cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                //cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                //cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                //cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                //cmd.Parameters.Add(new SqlParameter("liberaciones", intLiberaciones));
                cmd.Parameters.Add("@return_Autorizadas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Rechazadas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Detenidas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Pendientes", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Finalizadas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Entregadas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_devueltos", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_corregidas", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@return_Total", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                //valor devuelto             
                con.Open();
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();

                this.Dispatcher.Invoke((ThreadStart)delegate
                {
                    //Totales();

                    lblCanAutorizados.Content = (int)cmd.Parameters["@return_Autorizadas"].Value;
                    lblCanRechazados.Content = (int)cmd.Parameters["@return_Rechazadas"].Value;
                    lblCanDetenidos.Content = (int)cmd.Parameters["@return_Detenidas"].Value;
                    lblCanPendientes.Content = (int)cmd.Parameters["@return_Pendientes"].Value;
                    lblCanEntregadas.Content = (int)cmd.Parameters["@return_Entregadas"].Value;
                    int can = (int)cmd.Parameters["@return_Finalizadas"].Value + Convert.ToInt16(lblCanEntregadas.Content);
                    lblCanFinalizados.Content = (int)cmd.Parameters["@return_Finalizadas"].Value;
                    lblCanDevueltos.Content = (int)cmd.Parameters["@return_devueltos"].Value;
                    lblCanCorregidas.Content = (int)cmd.Parameters["@return_corregidas"].Value;
                    lblTotales.Content = (int)cmd.Parameters["@return_Autorizadas"].Value + (int)cmd.Parameters["@return_Rechazadas"].Value + (int)cmd.Parameters["@return_Detenidas"].Value + (int)cmd.Parameters["@return_Pendientes"].Value + (int)cmd.Parameters["@return_devueltos"].Value;
                    int valor = (int)cmd.Parameters["@return_Autorizadas"].Value - can;
                    lblEnProceso.Content = valor;
                    lblCargandoEstadisticas.Content = "";

                });
                con.Close();

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        int validar()
        {
            /*Metodo que se utiliza para validar el ultimo registro del seguimiento.*/

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            //Identificamos ultima acción
            str = "select idaccion from Seguimiento where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A') and IdElemento='" + clave_escritura + "'";
            con.Open();
            cmd.CommandText = str;
            int accion = Convert.ToInt32(cmd.ExecuteScalar());

            if (accion == 68 || (accion == 69) || (accion == 94) || (accion == 82) || (accion == 81) || (accion == 70))
            {
                return accion;
            }
            else
            {
                return -1;
            }
        }

        int validarVobo(string clave_escritura)
        {
            /*Metodo que se utiliza para validar el ultimo registro del seguimiento.*/

            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            //Identificamos ultima acción
            str = "select idaccion from Seguimiento inner join movescrituras on seguimiento.idelemento=movescrituras.numescritura where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A' and IdAccion not in(85)) and IdElemento='" + clave_escritura + "' and Movescrituras.cancelado=0 and MovEscrituras.EscImp=1";
            con.Open();
            cmd.CommandText = str;
            int accion = Convert.ToInt32(cmd.ExecuteScalar());

            if ((accion == 59) || (accion == 59) || (accion == 60) || (accion == 61) ||
                (accion == 68) || (accion == 69) || (accion == 70) || (accion == 81) || (accion == 82) || (accion == 88) || (accion == 94))
            {

                con = new SqlConnection();
                cmd = new SqlCommand();
                string str1;
                con.ConnectionString = cadenaConexion;
                cmd.Connection = con;
                //Identificamos ultima acción
                str1 = "select soporte_sustento from Seguimiento inner join movescrituras on seguimiento.idelemento=movescrituras.numescritura where Consecutivo=(select MAX(Consecutivo)from Seguimiento where IdElemento='" + clave_escritura + "' and idaccion!=0 and Estatus='A') and IdElemento='" + clave_escritura + "' and Movescrituras.cancelado=0 and MovEscrituras.EscImp=1";
                con.Open();
                cmd.CommandText = str1;
                string comentario = cmd.ExecuteScalar().ToString();
                if (comentario == "REGRESO: ERROR")
                    accion = 61;

                return accion;
            }
            else
            {
                return -1;
            }
        }

        public void cmdMostrar_Click(object sender, RoutedEventArgs e)
        {
            if (chkTodas.IsChecked == true)
            {
                boolTodas = true;
            }
            else { boolTodas = false; }
            DeshabilitarBotones();
            clave_escritura = "";
            strFechaInicio = dtpFechaInicio.Text;
            strFechaTermino = dtpFechaTermino.Text;
            if (cboxDelegacion.SelectedIndex == -1)
                intIdDelegacion = 0;
            else
            {
                intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue.ToString());

            }
            if (cboxEstatus.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el esatus que desea consultar", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dtpFechaInicio.Text == "")
            {
                MessageBox.Show("Seleccione el rango de fecha", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dtpFechaTermino.Text == "")
            {
                MessageBox.Show("Seleccione el rango de fecha", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }



            if (cboxEstatus.Text == "PENDIENTES")
            {


                try
                {
                    label15.Content = "PENDIENTES";
                    strOperacion = "PENDIENTES";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Pendientes).Start();
                    //ValidarPermisos();

                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }



            }
            else if (cboxEstatus.Text == "APROBADOS")
            {

                try
                {
                    label15.Content = "APROBADOS";
                    strOperacion = "APROBADOS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Aprobados).Start();
                    //ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (cboxEstatus.Text == "EN PAUSA Y/O DEVUELTAS")
            {
                try
                {
                    label15.Content = "EN PAUSA Y/O DEVUELTAS";
                    strOperacion = "DETENIDOS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Detenidos).Start();
                    // ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else if (cboxEstatus.Text == "FINALIZADAS")
            {
                try
                {
                    label15.Content = "FINALIZADAS EN RESGUARDO";
                    strOperacion = "FINALIZADOS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Finiquitados).Start();
                    //ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "PARA REVISIÓN")
            {
                try
                {
                    label15.Content = "PARA REVISIÓN";
                    strOperacion = "DEVUELTOS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Devueltos).Start();
                    //ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "CORREGIDAS")
            {
                try
                {
                    label15.Content = "CORREGIDAS";
                    strOperacion = "CORREGIDAS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Corregidas).Start();
                    // ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "ENTREGADAS")
            {
                try
                {
                    label15.Content = "ENTREGADAS";
                    strOperacion = "ENTREGADAS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Entregadas).Start();
                    //ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }


            }
            else if (cboxEstatus.Text == "RECHAZADAS")
            {
                try
                {
                    label15.Content = "RECHAZADAS";
                    strOperacion = "RECHAZADOS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Rechazados).Start();
                    //ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }


            else if (cboxEstatus.Text == "POR APROBAR")
            {
                try
                {
                    label15.Content = "POR APROBAR";
                    strOperacion = "POR APROBAR";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(PorAprobar).Start();
                    //// ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "EN TRAMITE")
            {
                try
                {
                    label15.Content = "EN TRAMITE";
                    strOperacion = "EN TRAMITE";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(EnTramite).Start();
                    //// ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "CANCELADAS")
            {
                try
                {
                    label15.Content = "CANCELADAS";
                    strOperacion = "DEVOLUCIONES";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(DevueltosADelegacion).Start();
                    //// ValidarPermisos();

                    DevueltosADelegacion();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "VENCIDAS")
            {
                try
                {
                    label15.Content = "VENCIDAS";
                    strOperacion = "VENCIDAS";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(Vencidas).Start();
                    //// ValidarPermisos();

                    Vencidas();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }
            else if (cboxEstatus.Text == "RECIBIDAS-JURIDICO")
            {
                try
                {
                    label15.Content = "RECIBIDAS-JURIDICO";
                    strOperacion = "RECIBIDAS-JURIDICO";
                    this.stpMensaje.Children.Add(uc_image);
                    new System.Threading.Thread(pendientesrecibidasJuridico).Start();
                    //// ValidarPermisos();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

            }


            else
            {
                MessageBox.Show("Porfavor Seleccione el estatus", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


            //lblTotal.Visibility = Visibility.Visible;
            lblTotalCantidad.Visibility = Visibility.Visible;

            // en base al tipo de usuario cargar los datos en el grid 
            // solo los que estan pendientes de aprobar o rechazar  
        }

        private void cmd_Aprobar_Click(object sender, RoutedEventArgs e)
        {

            CapturaDato ventanaauxiliar;

            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;
                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                clave_escritura = renglon.Row.ItemArray[0].ToString().Trim();
                strContrato = renglon.Row.ItemArray[1].ToString();
                if (tipoUsuario == 58)
                {
                    MessageBox.Show("Error la autorizacion por parte de delegacion no se realiza en esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    if (tipoUsuario == 59)
                    {
                        // se activa el campo de tecnica
                        // pregunta la superficie a manera de validacion antes de aprobar el tramite
                        ventanaauxiliar = new CapturaDato();
                        ventanaauxiliar.Owner = this;
                        ventanaauxiliar.letrero = "Superficie del Lote?";
                        ventanaauxiliar.titulo = "Captura para verificacion";
                        ventanaauxiliar.operacion = "aut_tec";
                        ventanaauxiliar.tipo_usuario = tipoUsuario;
                        this.IsEnabled = false;
                        ventanaauxiliar.ShowDialog();



                    }
                    else
                    {
                        if (tipoUsuario == 60)
                        {
                            // se activa campo de finanzas
                            // pregunta importe de los pagos a manera de validacion antes de aprobar el tramite
                            ////ventanaauxiliar = new CapturaDato();
                            ////ventanaauxiliar.Owner = this;
                            ////ventanaauxiliar.letrero = "Total Abonado?";
                            ////ventanaauxiliar.titulo = "Captura para verificacion";
                            ////ventanaauxiliar.operacion = "aut_fin";
                            ////ventanaauxiliar.tipo_usuario = tipoUsuario;
                            ////this.IsEnabled = false;
                            ////ventanaauxiliar.ShowDialog();


                            wCapturaDato ventana = new wCapturaDato();
                            ventana.strNumContrato = strContrato;
                            ventana.strNumEscritura = clave_escritura;
                            ventana.clave_usuario = claveUsuario;
                            ventana.NombrePersonal = nomUsuario;
                            ventana.Owner = this;
                            ventana.ShowDialog();



                        }
                        else
                        {
                            // se activa campo de juridico

                            if (CorreccionJuridico == true)
                            {
                                Autorizacion_Juridica();
                            }
                            else
                            {

                                //// pregunta fecha de nacimiento del solicitante a manera de validacion antes de aprobar el tramite
                                ventanaauxiliar = new CapturaDato();
                                ventanaauxiliar.Owner = this;
                                ventanaauxiliar.letrero = "Introduzca Número de Trámite";
                                ventanaauxiliar.titulo = "Captura para verificacion";
                                ventanaauxiliar.operacion = "aut_jur";
                                ventanaauxiliar.tipo_usuario = tipoUsuario;
                                this.IsEnabled = false;
                                ventanaauxiliar.ShowDialog();


                                ////19/01/2026
                                ////NUEVA PROGRAMACIÓN  PARA OMISION DE VOVBO DE TENNICA Y FINANZAS
                                //wCapturaDatoJuridico ventanajuridico = new wCapturaDatoJuridico();
                                //ObtenerValores(clave_escritura, strContrato);
                                //ventanajuridico.vDelegacion = vDelegacion;
                                //ventanajuridico.vFinanzas = vFinanzas;
                                //ventanajuridico.vTecnica = vTecnica;

                                //ventanajuridico.Owner = this;
                                //ventanajuridico.strNumEscritura = clave_escritura;
                                //ventanajuridico.strNumContrato = strContrato;
                                //ventanajuridico.tipo_usuario = tipoUsuario;
                                //this.IsEnabled = false;
                                //ventanajuridico.ShowDialog();

                            }

                        }
                    }
                }

            }
            else
            {
                MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }

        private void cmdRechazar_Click(object sender, RoutedEventArgs e)
        {

            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;

                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                clave_escritura = renglon.Row.ItemArray[0].ToString();
                strContrato = renglon.Row.ItemArray[1].ToString();


                if (tipoUsuario == 58)
                {
                    MessageBox.Show("La Delegacion no detiene tramites a traves de esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    //if (ValidarSiEstaImpresa(strContrato) == false)
                    //{
                    //    MessageBox.Show("No es posible realizar la detención la escritura ya fue impresa, favor de revisar la cronologia.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    //    return;
                    //}

                    int ultimaaccion = validar();
                    if (tipoUsuario == 61)
                    {

                        wDetenerSolicitud detenersolicitud = new wDetenerSolicitud();


                        if (ultimaaccion <= 0)
                        {
                            detenersolicitud.rbVolverEnviar.Visibility = Visibility.Hidden;
                            detenersolicitud.chkReimpresion.Visibility = Visibility.Hidden;
                        }


                        detenersolicitud.ulaccion = ultimaaccion;
                        detenersolicitud.tipousuario = tipoUsuario;
                        detenersolicitud.clave_escritura = clave_escritura;
                        detenersolicitud.Owner = this;
                        detenersolicitud.Show();
                    }
                    else
                    {
                        CapturaDato ventanaauxiliar;
                        ventanaauxiliar = new CapturaDato();
                        ventanaauxiliar.Owner = this;
                        ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.letrero = "Observaciones:";
                        ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
                        ventanaauxiliar.operacion = "rechazo";
                        this.IsEnabled = false;
                        ventanaauxiliar.tipo_usuario = tipoUsuario;
                        ventanaauxiliar.Show();
                    }

                    //detenersolicitud.clave_escritura = clave_escritura;
                    //detenersolicitud.numcontrato = strContrato;
                    //detenersolicitud.claveUsuario = claveUsuario;
                    //detenersolicitud.fechaFinal = dtpFechaTermino.Text;
                    //detenersolicitud.fechaInicio = dtpFechaInicio.Text;
                    //detenersolicitud.idEstatus = cboxEstatus.SelectedIndex;


                    //CapturaDato ventanaauxiliar;
                    //ventanaauxiliar = new CapturaDato();
                    //ventanaauxiliar.Owner = this;
                    //ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
                    //ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
                    //ventanaauxiliar.letrero = "Observaciones:";
                    //ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
                    //ventanaauxiliar.operacion = "rechazo";
                    //this.IsEnabled = false;
                    //ventanaauxiliar.tipo_usuario = tipoUsuario;
                    //ventanaauxiliar.Show();


                }

            }
            else
            {
                MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void cmd_Detalle_Click(object sender, RoutedEventArgs e)
        {

            //if (dgSeguimiento.SelectedItems.Count > 0)
            //{
            //    System.Data.DataRowView renglon;
            //    try
            //    {
            //        renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
            //        clave_escritura = renglon.Row.ItemArray[0].ToString();
            //        strContrato = renglon.Row.ItemArray[1].ToString();
            //    }
            //    catch { }

            //    //     this.IsEnabled = false;
            //    DetallesSolicitud detalles = new DetallesSolicitud();
            //    detalles.claveUsuario = claveUsuario;
            //    detalles.Owner = this;
            //    detalles.num_contrato = strContrato;
            //    detalles.ShowDialog(); ;
            //}
            //else
            //{

            //    MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            //}
            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;
                try
                {
                    renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                    clave_escritura = renglon.Row.ItemArray[0].ToString();
                    strContrato = renglon.Row.ItemArray[1].ToString();
                }
                catch { }

                //     this.IsEnabled = false;
                wDetalles_Solicitud detalles = new wDetalles_Solicitud();
                detalles.claveUsuario = claveUsuario;
                detalles.Owner = this;
                detalles.num_contrato = strContrato;
                detalles.ShowDialog(); ;
            }
            else
            {

                MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


        }

        private void cmd_Cronologia_Click(object sender, RoutedEventArgs e)
        {



            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;
                try
                {
                    renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];

                    clave_escritura = renglon.Row.ItemArray[0].ToString();
                    strContrato = renglon.Row.ItemArray[1].ToString();
                }
                catch
                { }

                //  this.IsEnabled = false;
                Cronologia frmcronologia = new Cronologia();
                frmcronologia.consultaseg = SeguimientoConsulta;
                frmcronologia.Owner = this;
                frmcronologia.claveUsuario = claveUsuario;
                frmcronologia.numEscritura = clave_escritura;
                frmcronologia.numContrato = strContrato;
                frmcronologia.intTipoUsuario = tipoUsuario;
                frmcronologia.ShowDialog();
            }
            else
            {

                MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        public void localizar(string numerocontrato)
        {
            Boolean encontrado;
            System.Data.DataRowView renglon;
            int indice;
            if (numerocontrato != "")
            //recorrer la lista hasta localizar la clave del tramite de escritura
            {

                indice = 0;
                encontrado = false;

                while (indice < dgSeguimiento.Items.Count)
                {

                    renglon = (System.Data.DataRowView)dgSeguimiento.Items[indice];

                    contrato = renglon.Row.ItemArray[1].ToString();

                    if (contrato.Trim() == numerocontrato.Trim())
                    {
                        dgSeguimiento.SelectedIndex = indice;
                        indice = dgSeguimiento.Items.Count + 1;
                        //ListViewEmployeeDetails.ScrollIntoView(ListViewEmployeeDetails.SelectedItem);
                        //ListViewItem dato = ListViewEmployeeDetails.ItemContainerGenerator.ContainerFromItem(ListViewEmployeeDetails.SelectedItem) as ListViewItem;
                        encontrado = true;
                    }
                    else
                    {
                        indice = indice + 1;
                    }



                }

                if (encontrado)
                {
                    try
                    {
                        ClsConfiguracion = new ClassConfiguracion();
                        ClsConfiguracion.Cargar_Datos();
                        SqlConnection con = new SqlConnection();
                        SqlCommand cmd = new SqlCommand();
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        cmd.Connection = con;
                        con.Open();
                        // Registrar las escrituras como empaquetada paqenv = 1
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + numerocontrato + "','Busco un tramite de escritura ',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    MessageBox.Show("Clave localizada exitosamente!!!...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    strContrato = "";
                }
                else
                {
                    MessageBox.Show("Error no se encontro la clave solicitada dentro de la lista...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                }


            }
            else { }

        }

        public void Determinar(string numContrato)
        {

            decimal valorleido;
            string strIdDelegacion;
            try
            {
                strIdDelegacion = numContrato.Substring(0, 2);


                if (strIdDelegacion == "06" || strIdDelegacion == "0")
                    dtpFechaInicio.Text = "14/05/2012";
                else if (strIdDelegacion == "01")
                    dtpFechaInicio.Text = "03/12/2012";
                else if (strIdDelegacion == "03" || strIdDelegacion == "05" || strIdDelegacion == "20")
                    dtpFechaInicio.Text = "01/02/2013";
                else if (strIdDelegacion == "10" || strIdDelegacion == "09" || strIdDelegacion == "15")
                    dtpFechaInicio.Text = "17/09/2013";
                else if (strIdDelegacion == "11" || strIdDelegacion == "13")
                    dtpFechaInicio.Text = "07/10/2013";
                else if (strIdDelegacion == "12" || strIdDelegacion == "07" || strIdDelegacion == "08" || strIdDelegacion == "02" || strIdDelegacion == "65"
                         || strIdDelegacion == "19" || strIdDelegacion == "17" || strIdDelegacion == "18"
                         || strIdDelegacion == "04" || strIdDelegacion == "66" || strIdDelegacion == "14" || strIdDelegacion == "67" || strIdDelegacion == "68" || strIdDelegacion == "69"
                       )
                    dtpFechaInicio.Text = "02/12/2013";


                inicioModulo = Convert.ToDateTime(dtpFechaInicio.Text);

            }
            catch { }


            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT   COUNT(MOVESCRITURAS.NUMESCRITURA) FROM movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote ";
            str = str + "  inner join contratos on lotes.idlote = Contratos.idlote";
            str = str + " where      contratos.numcontrato= '" + numContrato + "' ";


            cmd.CommandText = str;

            con.Open();
            try
            {
                valorleido = System.Convert.ToDecimal(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                valorleido = 0;
            }

            con.Close();



            if (valorleido > 0)
            {

                DateTime FechaCaptura = DateTime.Now;
                str = "SELECT TOP(1)  movescrituras.FechaCaptura FROM movescrituras inner join lotes";
                str = str + " on  Lotes.idlote= Movescrituras.idlote   inner join contratos on lotes.idlote = Contratos.idlote";
                str = str + " where    contratos.numcontrato = '" + numContrato + "' ORDER BY MovEscrituras.FechaCaptura Desc ";


                cmd.CommandText = str;

                con.Open();
                try
                {
                    FechaCaptura = System.Convert.ToDateTime(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {

                    //
                    MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    valorleido = 0;
                }

                con.Close();

                EstatusEscritura(numContrato, tipoUsuario);
                //str = "SELECT    ";
                if (ValidarContratoCancelado(numContrato) == true)
                {
                    MessageBox.Show("No es posible realizar la busqueda, el contrato se encuentra cancelado", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if ((tipoUsuario == 61 || tipoUsuario == 58 || tipoUsuario == 59 || tipoUsuario == 60) && intEstatus != 12)
                {
                    if (FechaCaptura < inicioModulo)
                    {
                        MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + FechaCaptura.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        return;
                    }
                }
                if (ValidarLiberacion(numContrato) == true)
                {
                    if (valor == 5)
                    {
                        MessageBox.Show("Se trata de un trámite de Liberación.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                    else { MessageBox.Show("Se trata de un trámite de Historico.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information); }
                    return;
                }


                else if (intEstatus == 1)
                {
                    //if (tipoUsuario == 61 || tipoUsuario == 58 || tipoUsuario == 59 )
                    //{
                    //    if (dFechaInicio < inicioModulo)
                    //    {
                    //        MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + dFechaInicio.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    //        return;
                    //    }
                    //}

                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    //con.Close();
                    object sender = null;
                    RoutedEventArgs e = null;
                    cboxEstatus.SelectedIndex = 1;
                    strOperacion = "APROBADOS";
                    cmdMostrar_Click(sender, e);
                }



                if (intEstatus == 2)
                {

                    MessageBox.Show("El tramite esta en la lista de solicitudes en pausa y/o devueltas", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Information);
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    con.Close();

                    cboxEstatus.SelectedIndex = 2;
                    strOperacion = "DETENIDOS";
                    object sender = null;
                    RoutedEventArgs e = null;
                    cmdMostrar_Click(sender, e);

                }
                if (intEstatus == 4)
                {

                    MessageBox.Show("El tramite esta en la lista de solicitudes corregidas", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Information);
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    con.Close();

                    cboxEstatus.SelectedIndex = 5;
                    strOperacion = "CORREGIDAS";
                    object sender = null;
                    RoutedEventArgs e = null;
                    cmdMostrar_Click(sender, e);

                }



                else if (intEstatus == 3 || intEstatus == 5)
                {
                    MessageBox.Show("El tramite esta en la lista de solicitudes para revisión", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    object sender = null;
                    RoutedEventArgs e = null;
                    cboxEstatus.SelectedIndex = 4;
                    strOperacion = "DEVUELTOS";
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 6)
                {
                    MessageBox.Show("El tramite esta en la lista de finalizadas en resguardo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    strOperacion = "FINALIZADAS";
                    cboxEstatus.SelectedIndex = 3;
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 7)
                {
                    MessageBox.Show("El tramite esta en la lista de las entregadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    object sender = null;
                    RoutedEventArgs e = null;
                    cboxEstatus.SelectedIndex = 6;
                    strOperacion = "ENTREGADAS";
                    cmdMostrar_Click(sender, e);
                }

                else if (intEstatus == 8)
                {
                    MessageBox.Show("El tramite esta en la lista de aprobadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


                    strOperacion = "APROBADAS";
                    cboxEstatus.SelectedIndex = 1;
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 9)
                {
                    MessageBox.Show("La escritura fue enviada a la delegación para su resguardo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


                    strOperacion = "FINALIZADAS";
                    cboxEstatus.SelectedIndex = 3;
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 10)
                {
                    MessageBox.Show("La escritura se encuentra en la lista de Rechazadas", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


                    strOperacion = "RECHAZADAS";
                    cboxEstatus.SelectedIndex = 9;
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 11)
                {
                    MessageBox.Show("La escritura se encuentra de por aprobar", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");


                    strOperacion = "POR APROBAR";
                    cboxEstatus.SelectedIndex = 11;
                    cmdMostrar_Click(sender, e);

                }
                else if (intEstatus == 12)
                {

                    object sender = null;
                    RoutedEventArgs e = null;
                    strOperacion = "CANCELACIONES";
                    cboxEstatus.SelectedIndex = 7;
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");

                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");

                    if (dtpFechaInicio.Text == "01/01/0001")
                    {
                        MessageBox.Show("No se encontró un trámite de escritura para este contrato.\n Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

                    }
                    else
                    {

                        string texto = clsFunciones.ValidarTramiteCancelado(numContrato);
                        if (texto != "")
                        { MessageBox.Show("Este contrato no tiene un trámite de escritura activo.\nA continuación se muestran los datos del ultimo trámite de escrituración que fue cancelado y devuelto a la delegación.\n\n" + texto, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information); }
                        else
                        {
                            MessageBox.Show("Este contrato no tiene un trámite de escritura activo", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                        }
                        cmdMostrar_Click(sender, e);
                    }
                }



                else if (intEstatus == 0)
                {

                    if (tipoUsuario == 61)
                    {
                        if (dFechaInicio < inicioModulo)
                        {
                            MessageBox.Show("Trámite realizado antes de la implementación del módulo.\n Fecha de captura: " + dFechaInicio.ToString("dd/MM/yyyy") + "\n Inicio del Modulo: " + inicioModulo.ToString("dd/MM/yyyy"), "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                            return;
                        }
                    }
                    MessageBox.Show("El tramite esta en la lista de pendientes", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    object sender = null;
                    RoutedEventArgs e = null;
                    //cboxEstatus.SelectedIndex = 0;
                    //con.Close();
                    //con.Close();
                    dtpFechaInicio.Text = dFechaInicio.ToString("dd/MM/yyyy");
                    dtpFechaTermino.Text = dFechaTermino.ToString("dd/MM/yyyy");
                    strOperacion = "PENDIENTES";
                    cboxEstatus.SelectedIndex = 0;
                    cmdMostrar_Click(sender, e);


                }

            }
            else
            {

                MessageBox.Show("No se encontró un trámite de escritura para este contrato.\n Favor de revisar los datos.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void btnImprimir_Click(object sender, RoutedEventArgs e)
        {
            if (chkTodas.IsChecked == true)
            {
                boolTodas = true;
            }
            else { boolTodas = false; }



            Window2 window2 = new Window2();
            string str;


            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();
            SqlCommand cmd = new SqlCommand();
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();


            if (strOperacion == "RECIBIDAS-JURIDICO")
            {


                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                ReporteSolicitudesRecibidasExp objRpt1 = new ReporteSolicitudesRecibidasExp();
                ReportObject rptObjectTitulo = objRpt1.Section1.ReportObjects["texTitulo"];
                TextObject opTitulo = (TextObject)rptObjectTitulo;
                opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA RECIBAS EN JURIDICO Y ESTAN PENDIENTES DE APROBAR";

                if (boolTodas == true)
                {
                    str = "SP_ImprimirSolicitudes1";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

                }
                else
                {
                    str = "SP_EImprimirSolicitudes_Top";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                    cmd.Parameters.Add(new SqlParameter("Top", top));

                }

                cmd.CommandText = str;
                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;

                con.ConnectionString = cadenaConexion;

                cmd.Connection = con;
                con.Open();


                ad.Fill(ds);
                objRpt1.SetDataSource(ds.Tables[0]);

                if (tipoUsuario == 58)
                {
                    ReportObject rptObject = objRpt1.Section1.ReportObjects["Text3"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: DELEGACION";
                }
                if (tipoUsuario == 59)
                {
                    ReportObject rptObject = objRpt1.Section1.ReportObjects["Text3"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: TECNICA";
                }
                if (tipoUsuario == 60)
                {
                    ReportObject rptObject = objRpt1.Section1.ReportObjects["Text3"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: FINANZAS";
                }
                if (tipoUsuario == 61)
                {
                    ReportObject rptObject = objRpt1.Section1.ReportObjects["Text3"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: JURIDICO";
                }


                ReportObject rptFechaInicio1 = objRpt1.Section1.ReportObjects["txtFechaInicio"];
                TextObject FechaInicio1 = (TextObject)rptFechaInicio1;
                FechaInicio1.Text = strFechaInicio;

                ReportObject rptFechaTermino1 = objRpt1.Section1.ReportObjects["txtFechaTermino"];
                TextObject FechaTermino1 = (TextObject)rptFechaTermino1;
                FechaTermino1.Text = strFechaTermino;


                ReportObject rptTotal1 = objRpt1.Section1.ReportObjects["txtTotal"];
                TextObject Total1 = (TextObject)rptTotal1;
                Total1.Text = ds.Tables[0].Rows.Count.ToString();

                ReportObject rpUsuario1 = objRpt1.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario1 = (TextObject)rpUsuario1;
                opUsuario1.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;
                crystalReportViewer2.ReportSource = objRpt1;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
                window2.ShowDialog();
            }

            else
            {
                CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();
                ReporteSolicitudes objRpt = new ReporteSolicitudes();

                if (boolTodas == true)
                {
                    str = "SP_ImprimirSolicitudes1";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));

                }
                else
                {
                    str = "SP_EImprimirSolicitudes_Top";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("OPERACION", strOperacion));
                    cmd.Parameters.Add(new SqlParameter("FechaInicio", strFechaInicio));
                    cmd.Parameters.Add(new SqlParameter("FechaTermino", strFechaTermino));
                    cmd.Parameters.Add(new SqlParameter("IdDelegacion", intIdDelegacion));
                    cmd.Parameters.Add(new SqlParameter("tipo_usuario", tipoUsuario));
                    cmd.Parameters.Add(new SqlParameter("IdMunicipio", intIdmunicipio));
                    cmd.Parameters.Add(new SqlParameter("IdColonia", intIdColonia));
                    cmd.Parameters.Add(new SqlParameter("Liberaciones", intLiberaciones));
                    cmd.Parameters.Add(new SqlParameter("Top", top));

                }

                cmd.CommandText = str;
                cmd.CommandTimeout = 0;
                ad.SelectCommand = cmd;

                con.ConnectionString = cadenaConexion;

                cmd.Connection = con;
                con.Open();


                ad.Fill(ds);
                objRpt.SetDataSource(ds.Tables[0]);

                if (tipoUsuario == 58)
                {
                    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: DELEGACION";
                }
                if (tipoUsuario == 59)
                {
                    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: TECNICA";
                }
                if (tipoUsuario == 60)
                {
                    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: FINANZAS";
                }
                if (tipoUsuario == 61)
                {
                    ReportObject rptObject = objRpt.Section1.ReportObjects["Text15"];
                    TextObject op = (TextObject)rptObject;
                    op.Text = "AREA: JURIDICO";
                }

                if (strOperacion == "DEVOLUCIONES")
                {
                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA CANCELADAS";
                }
                else if (strOperacion == "DETENIDOS")
                {
                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA EN PAUSA Y/O DEVUELTAS";
                }
                else if (strOperacion == "DEVUELTOS")
                {
                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA PARA REVISIÓN";
                }

                else
                {
                    ReportObject rptObjectTitulo = objRpt.Section1.ReportObjects["texTitulo"];
                    TextObject opTitulo = (TextObject)rptObjectTitulo;
                    opTitulo.Text = "LISTADO DE SOLICITUDES DE ESCRITURA " + strOperacion;
                }

                ReportObject rptFechaInicio = objRpt.Section1.ReportObjects["txtFechaInicio"];
                TextObject FechaInicio = (TextObject)rptFechaInicio;
                FechaInicio.Text = strFechaInicio;

                ReportObject rptFechaTermino = objRpt.Section1.ReportObjects["txtFechaTermino"];
                TextObject FechaTermino = (TextObject)rptFechaTermino;
                FechaTermino.Text = strFechaTermino;


                ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
                TextObject Total = (TextObject)rptTotal;
                Total.Text = ds.Tables[0].Rows.Count.ToString();

                ReportObject rpUsuario = objRpt.Section2.ReportObjects["TextUsuario"];
                TextObject opUsuario = (TextObject)rpUsuario;
                opUsuario.Text = ClsConfiguracion.nomserverEsc.Substring(0, ClsConfiguracion.nomserverEsc.Length - 4) + "***  BD " + ClsConfiguracion.nombaseEsc + " ID " + claveUsuario;

                crystalReportViewer2.ReportSource = objRpt;
                host.Child = crystalReportViewer2;
                window2.Master.Children.Add(host);
                window2.ShowDialog();
            }



        }

        private void lst_Cronologia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void cboxDelegacion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue);
        }

        private void cboxEstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            strIdEstatus = cboxEstatus.SelectedIndex.ToString();
        }

        private void dtpFechaInicio_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            strFechaInicio = dtpFechaInicio.SelectedDate.ToString();
            strFechaInicio = strFechaInicio.Substring(0, 10);
            //   strFechaInicio = dtpFechaInicio.Text.Substring(6, 4) + dtpFechaInicio.Text.Substring(3, 2) + dtpFechaInicio.Text.Substring(0, 2);

        }

        private void dtpFechaTermino_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            strFechaTermino = dtpFechaTermino.SelectedDate.ToString();
            strFechaTermino = strFechaTermino.Substring(0, 10);

        }

        private void cmdBuscar_Click(object sender, RoutedEventArgs e)
        {
            BuscarSolicitud buscaSolicitud = new BuscarSolicitud();
            buscaSolicitud.Owner = this;
            buscaSolicitud.ShowDialog();

            // this.Hide();
        }

        void MensajeSatus(string numContrato)
        {
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;

            cmd.CommandText = "SELECT isnull(MovEscrituras.aprobdel, 0)    FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";
            con.Open();
            string aprobDel = cmd.ExecuteScalar().ToString();

            cmd.CommandText = "SELECT isnull(MovEscrituras.aprobtec, 0)   FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";

            string aprobTec = cmd.ExecuteScalar().ToString();

            cmd.CommandText = "SELECT isnull(MovEscrituras.aprobfin, 0)   FROM MOVESCRITURAS  inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where contratos.numcontrato = '" + numContrato + "' ";

            string aprobFin = cmd.ExecuteScalar().ToString();

            if (aprobDel == "0") aprobDel = "PENDIENTE";
            if (aprobTec == "0") aprobTec = "PENDIENTE";
            if (aprobFin == "0") aprobFin = "PENDIENTE";
            if (aprobDel == "1") aprobDel = "APROBADO";
            if (aprobTec == "1") aprobTec = "APROBADO";
            if (aprobFin == "1") aprobFin = "APROBADO";
            if (aprobDel == "2") aprobDel = "DETENDIDO";
            if (aprobTec == "2") aprobTec = "DETENIDO";
            if (aprobFin == "2") aprobFin = "DETENIDO";
            MessageBox.Show("DELEGACION:  " + aprobDel + "\nTECNICA:         " + aprobTec + "\nFINANZAS:       " + aprobFin, "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

        }

        private void Hyperlink_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                // intIdDelegacion = Convert.ToInt32(cboxDelegacion.SelectedValue);
                cboxEstatus.SelectedIndex = 5;
                label15.Content = "CORREGIDAS";

                strOperacion = "CORREGIDAS";
                this.stpMensaje.Children.Add(uc_image);
                cmdMostrar.IsEnabled = false;
                new System.Threading.Thread(Corregidas).Start();


            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void textBlock1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (cboxMunicipio.Visibility == Visibility.Visible)
            {
                cboxMunicipio.Visibility = Visibility.Hidden;
                cboxColonia.Visibility = Visibility.Hidden;
                lblMunicipio.Visibility = Visibility.Hidden;
                lblColonia.Visibility = Visibility.Hidden;
                cboxMunicipio.SelectedValue = 0;
            }
            else
            {
                cboxColonia.Visibility = Visibility.Visible;
                cboxMunicipio.Visibility = Visibility.Visible;
                lblMunicipio.Visibility = Visibility.Visible;
                lblColonia.Visibility = Visibility.Visible;
            }
        }

        private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdmunicipio = Convert.ToInt32(cboxMunicipio.SelectedValue);
            cargarColonia();
        }

        private void cboxColonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            intIdColonia = Convert.ToInt32(cboxColonia.SelectedValue);
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.B && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                BuscarSolicitud buscaSolicitud = new BuscarSolicitud();
                buscaSolicitud.Owner = this;
                buscaSolicitud.ShowDialog();
                buscaSolicitud.txt_contrato.Focus();
            }


        }



        private void dgSeguimiento_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            e.Row.Header = (e.Row.GetIndex() + 1).ToString();
        }
        private void dgSeguimiento_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //    try
            //    {
            //        DataGridRow row = (DataGridRow)dgSeguimiento.ItemContainerGenerator.ContainerFromIndex(indice);
            //        if (row == null)
            //        {
            //            // May be virtualized, bring into view and try again.
            //            dgSeguimiento.UpdateLayout();
            //            dgSeguimiento.ScrollIntoView(dgSeguimiento.Items[indice]);
            //            row = (DataGridRow)dgSeguimiento.ItemContainerGenerator.ContainerFromIndex(indice);
            //        }  
            //    }
            //    catch { }
        }

        private void chLiberaciones_Checked(object sender, RoutedEventArgs e)
        {
            if (chkLiberaciones.IsChecked == true)
            {
                intLiberaciones = 1;
            }
            // else { intLiberaciones = 0; }
            cmdMostrar_Click(sender, e);
        }

        private void chkLiberaciones_Unchecked(object sender, RoutedEventArgs e)
        {
            intLiberaciones = 0;
            cmdMostrar_Click(sender, e);
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;

                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                clave_escritura = renglon.Row.ItemArray[0].ToString().Trim();

                if (tipoUsuario == 58)
                {
                    MessageBox.Show("La Delegacion no cancela tramites a traves de esta pantalla", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    CapturaDato ventanaauxiliar;
                    ventanaauxiliar = new CapturaDato();
                    ventanaauxiliar.Owner = this;
                    ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
                    ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
                    ventanaauxiliar.letrero = "Observaciones:";
                    ventanaauxiliar.titulo = "Comentarios sobre la cancelación del tramite";
                    ventanaauxiliar.operacion = "cancelacion";
                    this.IsEnabled = false;
                    ventanaauxiliar.tipo_usuario = tipoUsuario;
                    ventanaauxiliar.Show();

                }

            }
            else
            {
                MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void cmdReimpresion_Click(object sender, RoutedEventArgs e)
        {
            //actualizar valor de escimp
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;


           // int i=0;
            System.Data.DataRowView renglon;

            //recorrer todos los renglones verificar cuales estan seleccionados



            if (dgSeguimiento.SelectedItems.Count > 0)
            {

                try
                {
                    renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                    clave_escritura = renglon.Row.ItemArray[0].ToString();
                    strContrato = renglon.Row.ItemArray[1].ToString();
                }
                catch { }
                //int ultimaaccion = validarVobo(clave_escritura);
                //if (ultimaaccion != 58 && ultimaaccion != 59 && ultimaaccion != 60 && ultimaaccion !=61)
                //{
                //    MessageBox.Show("No es posible activar la reimpesion de escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                //    return;
                //}


                if (ValidarSiRegresoRegistroPublico(strContrato) == false)
                {
                    MessageBox.Show("No es posible reactivar la reimpresion, la escritura fue marcada que regreso de registro publico, favor de revisar la cronologia.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                con.ConnectionString = cadenaConexion;

                cmd.Connection = con;

                // Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???
                //str = " SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', enviar=1, escimp = 0 , IdEmpModifica= '" + claveUsuario + "' where  cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                str = " SET DATEFORMAT dmy; update MovEsc set MovEsc.FechaUltimaMod='" + DateTime.Now.ToString("dd/MM/yyyy hh:mm") + "', MovEsc.enviar=1, MovEsc.escimp = 0 , MovEsc.IdEmpModifica= '" + claveUsuario + "'";
                str = str + " from MovEscrituras as MovEsc inner join lotes as lot on MovEsc.idlote=lot.idLote inner join contratos as con on lot.idLote=con.IdLote where MovEsc.Cancelado=0 and  con.NumContrato= '" + strContrato + "'";
                cmd.CommandText = str;
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();


                //registrar en seguimiento la operacion de impresion de la escritura

                ClsSeguimiento.idelemento = clave_escritura;
                ClsSeguimiento.idaccion = Tipo_Accion.Reimpresion_Escritura;
                ClsSeguimiento.idoperador = claveUsuario;
                ClsSeguimiento.fechaoperacion = DateTime.Now;
                ClsSeguimiento.fecharegistro = DateTime.Now;
                ClsSeguimiento.cantidadoperacion = 0;
                ClsSeguimiento.soporte_sustento = "";
                ClsSeguimiento.estatus = "A";
                ClsSeguimiento.observaciones = "SE REACTIVÓ PARA REIMPRESION";
                ClsSeguimiento.Guarda_Seguimiento();
                ClsSeguimiento.InsertarRegistro(clave_escritura);
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'wSeguimiento','Varias','" + strContrato + "','Reactivo la impresion de la escritura','NumEscritura:" + clave_escritura + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();


                    System.Windows.RoutedEventArgs argumento;
                    object vacio = null;
                    argumento = (System.Windows.RoutedEventArgs)vacio;
                    MessageBox.Show("Se reactivon exito la impresion de la escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmdMostrar_Click(sender, e);
                }
                catch { }


            }
            else
            {

                MessageBox.Show("Seleccione un registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void cmdRecepExp_Click(object sender, RoutedEventArgs e)
        {
            CapturaDato ventanaauxiliar;

            if (dgSeguimiento.SelectedItems.Count > 0)
            {
                System.Data.DataRowView renglon;
                renglon = (System.Data.DataRowView)dgSeguimiento.SelectedItems[0];
                clave_escritura = renglon.Row.ItemArray[0].ToString();
                strContrato = renglon.Row.ItemArray[1].ToString();

                ventanaauxiliar = new CapturaDato();
                ventanaauxiliar.Owner = this;
                ventanaauxiliar.letrero = "Comentarios";
                ventanaauxiliar.titulo = "Recepcion de Expediente";
                ventanaauxiliar.operacion = "RecExp";
                ventanaauxiliar.tipo_usuario = tipoUsuario;
                this.IsEnabled = false;
                ventanaauxiliar.ShowDialog();
            }
            else
            {
                MessageBox.Show("Error no ha seleccionado datos", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void Image_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {

        }

    }

    class StatusConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value.ToString() == "1";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {

            if ((bool)value)
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }

    public class SituacionConverter : System.Windows.Data.IValueConverter
    {

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            //string rawPriority = ((string)value).ToLower();
            if (value.ToString() == "1" || value.ToString()=="True")
            {
                return "DarkRed";
            }
           

            else
            {
                return "Black";
            }
        }
   

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {

            throw new NotImplementedException();

        }

    }

    class ImagenConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType,
    object parameter, System.Globalization.CultureInfo culture)
        {

            return new Uri(@"C:\\Vivienda/Escrituracion/IMAGENES/" + value.ToString().Trim() + ".png", UriKind.Absolute);
        }
        public object ConvertBack(object value, Type targetType,
        object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

}
