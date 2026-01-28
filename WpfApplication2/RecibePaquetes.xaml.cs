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
using System.Threading;
using System.Windows.Forms.Integration;

using Microsoft.Windows.Controls;




namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para RecibePaquetes.xaml
    /// </summary>
    /// 


          
    public partial class RecibePaquetes : Window
    {

        //private string clave_escritura;
        //private string estaseleccionado;
        public string str;
        string stEstatus;
        public ClassSeguimiento ClsSeguimiento;
        public ClassConfiguracion ClsConfiguracion;
        //string clave_paquete = "";
        public int strClaveUsuario = 0;
        Boolean entro = false;
        string fechamodificacion;    
        public string cadenaConexion;
        public int tipoUsuario;
        string TipoEnvio="";

    //    RecibirPaquetesImprimir reporte = new RecibirPaquetesImprimir();
        public RecibePaquetes()
        {
            InitializeComponent();
            ClsSeguimiento = new ClassSeguimiento();
        }

        public string ModificacionFecha()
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //obtener y cargar la lista de paquetes en transito

            cboxTipoPaquete.Items.Add("DELEGACION");
            cboxTipoPaquete.Items.Add("CERTIFICACION");
            cboxTipoPaquete.Items.Add("FIRMAS INTERNAS");
            cboxTipoPaquete.Items.Add("FIRMAS DIRECTOR JURIDICO");
            cboxTipoPaquete.Items.Add("FIRMAS DIRECTOR GENERAL");
            
            cboxTipoPaquete.Items.Add("SELLO Y FIRMA");
            cboxTipoPaquete.Items.Add("IRPP");
            //cboxNotificar.Items.Add("DELEGACION");
            //cboxNotificar.Items.Add("TECNICA");
            //cboxNotificar.Items.Add("FINANZAS");
            //cboxNotificar.Items.Add("JURIDICO");
            //cboxNotificar.Items.Add("JURIDICO-PLANTILLA");   
            fechamodificacion = ModificacionFecha();

            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                //Alamcenamos en logOperaciones que se acceso a la ventana Recibe Paquetes
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','-','Accesó a la ventana de recibir paquetes ',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
        }

        private void Carga_Combo()
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            DataSet ds = new DataSet();
            int idaccion = 0;
            SqlConnection con = new SqlConnection();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            con.Open();
            if (cboxTipoPaquete.SelectedValue.ToString() == "DELEGACION")
                idaccion = 64;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "CERTIFICACION")
                idaccion = 62;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "SELLO Y FIRMA")
                idaccion = 79;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "FIRMAS INTERNAS")
                idaccion = 63;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "FIRMAS DIRECTOR GENERAL")
                idaccion = 80;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "IRPP")
                idaccion = 65;
            else if (cboxTipoPaquete.SelectedValue.ToString() == "FIRMAS DIRECTOR JURIDICO")
                idaccion = 93;

            SqlCommand cmd = new SqlCommand("select distinct soporte_sustento from seguimiento where idaccion=" + idaccion + " and idelemento in ( select distinct numescritura from MovEscrituras where paqenv = 1 )", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);

            con.Close();
        }

        public void Cargar_Grid(string elegido)
        {


            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            String str;
            str = "SELECT    DISTINCT  " + elegido + " as elegido, MovEscrituras.NumEscritura, DELEGACIONES.Delegacion, CatColonia.Colonia, contratos.Manzana, contratos.Lote, ISNULL(solicitantes.Nombre,'')";
            str = str + " + ' ' + ISNULL(solicitantes.paterno,'') + ' ' + ISNULL(solicitantes.Materno,'') AS Persona,ISNULL(Lotes.seccion,'0')as seccion,ISNULL( Lotes.Fila,'0') as Fila ,  catcolonia.plantilladeescritura,  seguimiento.Soporte_Sustento, seguimiento.Observaciones,  seguimiento.FechaOperacion,seguimiento.FechaRegistro,seguimiento.Estatus, contratos.numcontrato";
            str = str + " FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion";

            str = str + " AND solicitudes.IdPrograma = contratos.IdPrograma AND solicitudes.Folio = contratos.Folio INNER JOIN ";
            str = str + " solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN";
            str = str + " Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS INNER JOIN ";
            str = str + " CatColonia   ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
           //    str = str + " and contratos.IdMunicipioL = CatColonia.IdMunicipio ";
           // str = str + " AND contratos.IdColoniaL = CatColonia.IdColonia";
            str = str + "  INNER JOIN MovEscrituras ON Lotes.idLote = MovEscrituras.idlote and Lotes.NumEscritura = MovEscrituras.NumEscritura and contratos.idlote=MovEscrituras.idlote INNER JOIN";
            str = str + " DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion";
            str = str + " AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio";
            str = str + " inner join seguimiento on MovEscrituras.numescritura = seguimiento.idelemento";
            //str = str+" and contratos.fechacaptura=(select Max(contratos.fechacaptura) from contratos where contratos.idlote=Lotes.idlote )";
            str = str + " WHERE  MovEscrituras.Cancelado = 0 and CONTRATOS.Cancelado = 0 and (MovEscrituras.escimp=1) and (MovEscrituras.paqenv=1)";
            str = str + " and MovEscrituras.aprobdel = 1  and  MovEscrituras.aprobtec = 1 and  MovEscrituras.aprobfin = 1  and MovEscrituras.aprobjur = 1";
            if (cboxTipoPaquete.SelectedIndex == 0)
            {

                str = str + " and MovEscrituras.CerNot=1 and MovEscrituras.FirmasInt=1 and MovEscrituras.FirmasDirJur=1 and MovEscrituras.FirmasDirGral=1 and MovEscrituras.SelloNot=1  and MovEscrituras.IRPP=1";
                str = str + " and seguimiento.IdAccion =64   and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 64 and seguimiento.idelemento=MovEscrituras.NumEscritura) ";
            }
            else if (cboxTipoPaquete.SelectedIndex == 1)
            {
                
                str = str + " and seguimiento.IdAccion =62 and (MovEscrituras.CerNot=0 or MovEscrituras.CerNot is null)";                
                str = str + " and  (MovEscrituras.FirmasInt=0 or MovEscrituras.FirmasInt is null) AND (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null) AND (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 62 and seguimiento.idelemento=MovEscrituras.NumEscritura) ";

            }
            else if (cboxTipoPaquete.SelectedIndex == 2)
            {

                str = str + " and seguimiento.IdAccion =63 and MovEscrituras.CerNot=1 and  (MovEscrituras.FirmasInt=0 or MovEscrituras.FirmasInt is null)";               
                str = str + " and (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null) AND (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 63 and seguimiento.idelemento=MovEscrituras.NumEscritura) ";

            }
            else if (cboxTipoPaquete.SelectedIndex == 3)
            {

                str = str + " and seguimiento.IdAccion =93 and MovEscrituras.CerNot=1 and MovEscrituras.FirmasInt=1 and (MovEscrituras.FirmasDirJur=0 or MovEscrituras.FirmasDirJur is null)";
                str = str + " and (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)  and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion =93 and seguimiento.idelemento=MovEscrituras.NumEscritura)";
            }
            else if (cboxTipoPaquete.SelectedIndex == 4)
            {

                str = str + " and seguimiento.IdAccion =80 and MovEscrituras.CerNot=1 and MovEscrituras.FirmasInt=1 and MovEscrituras.FirmasDirJur=1 and  (MovEscrituras.FirmasDirGral=0 or MovEscrituras.FirmasDirGral is null)";
                str = str + " and (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 80 and seguimiento.idelemento=MovEscrituras.NumEscritura) ";
            }

            else if (cboxTipoPaquete.SelectedIndex == 5)
            {

                str = str + " and seguimiento.IdAccion =79 and MovEscrituras.CerNot=1 and MovEscrituras.FirmasInt=1 ";
                str = str + " and MovEscrituras.FirmasDirJur=1 and MovEscrituras.FirmasDirGral=1 and  (MovEscrituras.SelloNot=0 or MovEscrituras.SelloNot is null) and  (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 79 and seguimiento.idelemento=MovEscrituras.NumEscritura) ";
            }
            else if (cboxTipoPaquete.SelectedIndex == 6)
            {

                str = str + " and seguimiento.IdAccion =65 and MovEscrituras.CerNot=1 and MovEscrituras.FirmasInt=1 and MovEscrituras.FirmasDirJur=1";
                str = str + " and MovEscrituras.FirmasDirGral=1 and MovEscrituras.SelloNot=1  and (MovEscrituras.IRPP=0 or MovEscrituras.IRPP is null)";
                str = str + " and seguimiento.FechaOperacion= (select Max(seguimiento.FechaOperacion) from Seguimiento where seguimiento.IdAccion = 65 and seguimiento.idelemento=MovEscrituras.NumEscritura)";
            }

            // si se selecciona un paquete en especial agregar el codigo de paquete en el filtrado
            str = str + " and (seguimiento.soporte_sustento = '" + txtOficio.Text + "' or Contratos.Numcontrato= '" + txtOficio.Text + "')";

            str = str + " ORDER BY MovEscrituras.NumEscritura DESC ";
            //str = "SELECT top 100 NumEscritura, Persona1, aprobdel, aprobtec, aprobfin, aprobjur, case when (aprobdel=2 or aprobtec=2 or aprobfin=2 or aprobjur= 2) then 2 else case when (aprobdel=0 or aprobtec=0 or aprobfin=0 or aprobjur= 0) then 0 else 1 end end as rechazado    FROM MovEscrituras order by NumEscritura desc ";

            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            con.Open();
            cmd.Connection = con;

            DataSet ds = new DataSet();

            ad.Fill(ds);

            // ListViewEscrituras.DataContext = ds.Tables[0].DefaultView;
            Paquetes.DataContext = ds.Tables[0].DefaultView;     
          
            lblTotalCantidad.Content = ds.Tables[0].Rows.Count.ToString();
            con.Close();
 


        }

        public void cmd_Regresar_Click(object sender, RoutedEventArgs e)
        {

            this.Owner.Visibility = Visibility.Visible;
            this.Close();
       // this.Close();
        }

        

        private void chk_todos_Unchecked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("0");
           
            
        }

        private void chk_todos_Checked(object sender, RoutedEventArgs e)
        {
            Cargar_Grid("1");            
            
        }

        private void cboxTipoPaquete_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Carga_Combo();


        }

        private void cboxPaquetes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //clave_paquete = cboxPaquetes.SelectedValue.ToString();
            // Cargar_Grid("0");
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            object ID = ((Button)sender).CommandParameter;

        }

        private void Paquetes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

     
        private void cmdImprimir_Click(object sender, RoutedEventArgs e)
        {

            //reporte.Owner = this;

          //  reporte.Show();

        }

        public void cmd_Refrescar_Click(object sender, RoutedEventArgs e)
        {


            if ((cboxTipoPaquete.SelectedIndex == -1) )
            {
                MessageBox.Show("Seleccione el tipo de paquete", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            else if (txtOficio.Text == "")
            {
                MessageBox.Show("Especifique el parametro de busqueda", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else { Cargar_Grid("0"); }
            
        }




        private void cmdRecibirTodos_Click(object sender, RoutedEventArgs e)
        {
            string estaseleccionado;
            string clave_escritura;
            string contrato = "";
            // MessageBox.Show(ClsSeguimiento.iddelegacion.ToString(), "boton");
            switch (cboxEstatus.SelectedIndex)
            {
                case -1:
                    MessageBox.Show("Seleccione el estatus de la escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                case 0:
                    MessageBox.Show("Seleccione el estatus de la escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                case 1:
                    stEstatus = "CORRECTO";
                    break;
                case 2:
                    stEstatus = "ERROR";
                    break;
                case 3:
                    stEstatus = "RECHAZADO";
                    break;

            }


            for (int i = 0; i < Paquetes.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar



                System.Data.DataRowView renglon = (DataRowView)Paquetes.Items[i];
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
                contrato = renglon.Row.ItemArray[15].ToString();

                if (estaseleccionado == "1")
                {
                    entro = true;

                    // string consecutivo = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[1].ToString();
                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    con.ConnectionString = cadenaConexion;
                    cmd.Connection = con;
                    con.ConnectionString = cadenaConexion; ;
                    /// con.Open();
                    cmd.Connection = con;

                    //registrar en seguimiento la operacion de empaque y envio de la escritura
                    switch (cboxTipoPaquete.SelectedIndex)
                    {
                        case 0:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Delegacion;
                            TipoEnvio="Delegacion";
                            break;
                        case 1:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Certificacion;
                             TipoEnvio="Cerfificacion";
                            break;
                        case 2:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasInternas;
                             TipoEnvio="Firmas Internas";
                            break;
                        case 3:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorJur;
                             TipoEnvio="Firmas Director Juridico";
                            break;
                        case 4:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_FirmasDirectorGral;
                             TipoEnvio="Firmas Director General";
                            break;
                        case 5:
                            ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_SelloFirma;
                             TipoEnvio="Sello y Firma";
                            break;
                        case 6:
                            ClsSeguimiento.idaccion = Tipo_Accion.Rececpicon_RPP;
                             TipoEnvio="Registro Publico";
                            break;
                    }
                    if (stEstatus == "CORRECTO")
                    {

                        //determinar el tipo de repecion en funcion del valor del combo 
                        switch (cboxTipoPaquete.SelectedIndex)
                        {
                            case 0:

                                break;
                            case 1:
                                str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1 , FirmasInt = 0 ,FirmasDirJur = 0, FirmasDirGral = 0 , SelloNot = 0 , IRPP = 0, IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and numescritura = '" + clave_escritura + "' ";
                                break;
                            case 2:
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1, FirmasInt = 1 ,FirmasDirJur = 0, FirmasDirGral = 0 , SelloNot = 0 , IRPP = 0, IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and numescritura = '" + clave_escritura + "' ";
                                break;
                            case 3:
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1, FirmasInt = 1 ,FirmasDirJur = 1 , FirmasDirGral = 0 , SelloNot = 0 , IRPP = 0, IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                                //C=C+1;
                                // Console.WriteLine(C);
                                break;
                            case 4:
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1, FirmasInt = 1 ,FirmasDirJur = 1, FirmasDirGral = 1 , SelloNot = 0 , IRPP = 0, IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                                break;
                            case 5:
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1, FirmasInt = 1 ,FirmasDirJur = 1, FirmasDirGral = 1 , SelloNot = 1 , IRPP = 0, IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                                break;
                            case 6:
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0, CerNot = 1, FirmasInt = 1 ,FirmasDirJur = 1, FirmasDirGral = 1 , SelloNot = 1 , IRPP = 1 , IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                                break;
                        }


                        cmd.CommandText = str;
                        con.Open();
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            con.Close();
                            ClsSeguimiento.idelemento = clave_escritura;
                            ClsSeguimiento.idoperador = strClaveUsuario;
                            ClsSeguimiento.fechaoperacion = DateTime.Now;
                            ClsSeguimiento.fecharegistro = DateTime.Now;
                            ClsSeguimiento.cantidadoperacion = 0;
                            ClsSeguimiento.soporte_sustento = "REGRESO: " + stEstatus; ;
                            ClsSeguimiento.observaciones = txtObservaciones.Text;
                            ClsSeguimiento.estatus = "A";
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
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','" + contrato + "','" + ClsSeguimiento.idaccion + " Correcta', 'NumEsc:" + clave_escritura + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                            catch { }
                        }
                        else { MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + contrato+"", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error); }
                    }
                    else if (stEstatus == "ERROR")
                    {
                            
                                str = "SET DATEFORMAT dmy;update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv = 0,  IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                     
                        


                        cmd.CommandText = str;
                        con.Open();
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            con.Close();
                            ClsSeguimiento.idelemento = clave_escritura;
                            ClsSeguimiento.idoperador = strClaveUsuario;
                            ClsSeguimiento.fechaoperacion = DateTime.Now;
                            ClsSeguimiento.fecharegistro = DateTime.Now;
                            ClsSeguimiento.cantidadoperacion = 0;
                            ClsSeguimiento.soporte_sustento = "REGRESO: " + stEstatus; ;
                            ClsSeguimiento.observaciones = txtObservaciones.Text;
                            ClsSeguimiento.estatus = "A";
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
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','" + contrato + "','" + ClsSeguimiento.idaccion + " Error', 'NumEsc:" + clave_escritura + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                            catch { }
                        }
                        else { MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + contrato+"", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error); }
                         

                        //if (rbDetener.IsChecked == true)
                        //{
                        //    rbVolverEnviar.IsEnabled = false;
                        //    cboxEnvio.Items.Clear();
                        //    if (cboxNotificar.SelectedIndex == -1)
                        //    {
                        //        MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        //        return;
                        //    }
                        //    if (txtObservaciones.Text == "")
                        //    {
                        //        MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        //        return;
                        //    }
                        //    if (chkReimpresion.IsChecked == false)
                        //    {
                        //        if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reimpresion?\nEn caso de si ser necesario, porfavor seleccione la opcion SI y elija Reimprimir.", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        //        {
                        //            return;
                        //        }
                        //    }

                        //    string notificacion = cboxNotificar.SelectedValue.ToString();
                         
                        //    if (notificacion == "DELEGACION")
                        //    {
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2 , aprobdel=3 ";
                        //    }
                        //    else if (notificacion == "TECNICA")
                        //    {
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv=0, aprobjur = 2 , aprobtec=3  ";
                        //    }
                        //    else if (notificacion == "FINANZAS")
                        //    {
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2  , aprobfin=3";
                        //    }
                        //    else if (notificacion == "JURIDICO")
                        //    {
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3  ";
                        //    }
                        //    else if (notificacion == "JURIDICO-PLANTILLA")
                        //    {
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 5  ";
                        //    }


                        //    if (chkReimpresion.IsChecked == true)
                        //    {
                        //        str = str + " , EscImp=0  , IdEmpModifica= '" + strClaveUsuario + "' where  cancelado=0 and NumEscritura= '" + clave_escritura + "' ";

                        //    }
                        //    else
                        //    {
                        //        str = str + ", EscImp=1 , IdEmpModifica= '" + strClaveUsuario + "'  where cancelado=0 and  NumEscritura= '" + clave_escritura + "' ";
                        //    }
                        //    //str = str + " , EscImp=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1,MovEscrituras.FirmasDirJur=1,MovEscrituras.FirmasDirGral=1, MovEscrituras.SelloNot=1,MovEscrituras.IRPP=6, MovEscrituras.EscEnt=0 where  NumEscritura= '" + clave_escritura + "' ";

                          

                        //    cmd.CommandText = str;
                        //    con.Open();
                        //    if (cmd.ExecuteNonQuery() == 1)
                        //    {
                        //        con.Close();
                        //        ClsSeguimiento.idelemento = clave_escritura;
                        //        ClsSeguimiento.idaccion = Tipo_Accion.Recepcion_Error;
                        //        ClsSeguimiento.idoperador = strClaveUsuario;
                        //        ClsSeguimiento.fechaoperacion = DateTime.Now;
                        //        ClsSeguimiento.fecharegistro = DateTime.Now;
                        //        ClsSeguimiento.cantidadoperacion = 0;
                        //        ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
                        //        ClsSeguimiento.estatus = "A";
                        //        ClsSeguimiento.observaciones = txtObservaciones.Text;
                        //        ClsSeguimiento.Guarda_Seguimiento();
                        //        ClsSeguimiento.InsertarRegistro(clave_escritura);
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
                        //            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','" + contrato + "','" + ClsSeguimiento.idaccion+" "+TipoEnvio+ "','NumEsc:" + clave_escritura + "')";
                                   
                        //            cmd.CommandText = str;
                        //            cmd.ExecuteNonQuery();
                        //            con.Close();
                        //        }
                        //        catch { }
                        //    }
                        //    else
                        //    {
                        //        MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //    }


                        //}
                        //else if (chkReimpresion.IsChecked == true && rbDetener.IsChecked == false && rbVolverEnviar.IsChecked == false)
                        //{
                        //    if (txtObservaciones.Text == "")
                        //    {
                        //        MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        //        return;
                        //    }
                        //    con.Open();
                        //    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, escimp = 0 , paqenv=0 , IdEmpModifica= '" + strClaveUsuario + "' where cancelado=0 and numescritura = '" + clave_escritura + "' ";
                        //    cmd.CommandText = str;

                        //    if (cmd.ExecuteNonQuery() == 1)
                        //    {
                        //        con.Close();


                        //        //  registrar en seguimiento la operacion de impresion de la escritura

                        //        ClsSeguimiento.idelemento = clave_escritura;
                        //        ClsSeguimiento.idoperador = strClaveUsuario;
                        //        ClsSeguimiento.fechaoperacion = DateTime.Now;
                        //        ClsSeguimiento.fecharegistro = DateTime.Now;
                        //        ClsSeguimiento.cantidadoperacion = 0;
                        //        ClsSeguimiento.soporte_sustento = "REGRESO:" + stEstatus;
                        //        ClsSeguimiento.estatus = "A";
                        //        ClsSeguimiento.observaciones = "SE ACTIVO LA REIMPRESION DE LA ESCRITURA, MOTIVO: " + txtObservaciones.Text;
                        //        ClsSeguimiento.Guarda_Seguimiento();
                        //        ClsSeguimiento.InsertarRegistro(clave_escritura);
                        //    }
                        //    else
                        //    {
                        //        MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //    }
                        //}
                        //else if (rbVolverEnviar.IsChecked == true)
                        //{


                        //    string strEnvio = "";
                        //    if (cboxEnvio.SelectedIndex == -1)
                        //    {
                        //        MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //        return;
                        //    }
                        //    if (txtObservaciones.Text == "")
                        //    {
                        //        MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //        return;
                        //    }
                        //    if (chkReimpresion.IsChecked == false)
                        //    {
                        //        if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reipresion?\nEn caso de que su respuesta sea 'SI' , porfavor seleccione la opcion Reimprimir.", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                        //        {
                        //            return;
                        //        }

                        //    }
                        //    //Certificacion
                        //    //   str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1" ;
                        //    if (cboxEnvio.Text == "CERTIFICACION")
                        //    {
                        //        strEnvio = "CERTIFICACION";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.CerNot=0 ,MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
                        //    }
                        //    //Firmas Internas
                        //    else if (cboxEnvio.Text == "FIRMAS INTERNAS")
                        //    {
                        //        strEnvio = "FIRMAS INTERNAS";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                        //    }
                        //    //Firmas Director Juridico
                        //    else if (cboxEnvio.Text == "FIRMAS JURIDICO")
                        //    {
                        //        strEnvio = "FIRMAS JURIDICO";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                        //    }
                        //    //Firmas Director General 
                        //    else if (cboxEnvio.Text == "FIRMAS DIRECTOR GENERAL")
                        //    {
                        //        strEnvio = "FIRMAS DIRECTOR GENERAL";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0";
                        //    }
                        //    //Sello y Firma
                        //    else if (cboxEnvio.Text == "SELLO Y FIRMA")
                        //    {
                        //        strEnvio = "SELLO Y FIRMA";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0 ";
                        //    }
                        //    //Registro Publico
                        //    else if (cboxEnvio.Text == "REGISTRO PUBLICO")
                        //    {
                        //        strEnvio = "IRPP";
                        //        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, MovEscrituras.IRPP=0 ";
                        //    }
                        //    else
                        //    {
                        //        MessageBox.Show("Error al realizar el renvio de la escritura", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        //        return;
                        //    }

                        //    if (chkReimpresion.IsChecked == true)
                        //    {
                        //        str = str + " , MovEscrituras.paqEnv=0 ,EscImp=0 , IdEmpModifica= '" + strClaveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";

                        //    }
                        //    else
                        //    {
                        //        str = str + ", MovEscrituras.paqEnv=0 ,EscImp=1 , IdEmpModifica= '" + strClaveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";
                        //    }

                            //con.Open();
                            ////    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, escimp = 1 , paqenv=0 where  numescritura = '" + clave_escritura + "' ";
                            //cmd.CommandText = str;

                            //if (cmd.ExecuteNonQuery() == 1)
                            //{
                            //    con.Close();


                            //    //  registrar en seguimiento la operacion de impresion de la escritura

                            //    ClsSeguimiento.idelemento = clave_escritura;
                            //    ClsSeguimiento.idoperador = strClaveUsuario;
                            //    ClsSeguimiento.fechaoperacion = DateTime.Now;
                            //    ClsSeguimiento.fecharegistro = DateTime.Now;
                            //    ClsSeguimiento.cantidadoperacion = 0;
                            //    ClsSeguimiento.soporte_sustento = "REGRESO:" + stEstatus;
                            //    ClsSeguimiento.estatus = "A";
                            //    ClsSeguimiento.observaciones = "SE ACTIVO EL REENVIO DE LA SOLICITUD A " + strEnvio + ", MOTIVO: " + txtObservaciones.Text;
                            //    ClsSeguimiento.Guarda_Seguimiento();
                            //    ClsSeguimiento.InsertarRegistro(clave_escritura);
                            //}

                            //else
                            //{
                            //    MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            //}
                        }




                        //else if (rbReimpresion.IsChecked == false || rbDetener.IsChecked == false)
                        //{
                        //    MessageBox.Show("Especifique la actividad a seguir de la escritura!!", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //    return;
                        //}



                    }


                /*

                else if (stEstatus == "RECHAZADO")
                {
                       
                        
                    //rbVolverEnviar.IsEnabled = false;
                    cboxEnvio.Items.Clear();
                    if (cboxNotificar.SelectedIndex == -1)
                    {
                        MessageBox.Show("Por favor seleccione el Área a notificar. ", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (txtObservaciones.Text == "")
                    {
                        MessageBox.Show("Especifique las observaciones de la solicitud", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (txtOficioEnvio.Text == "")
                    {
                        MessageBox.Show("Especifique el número de oficio con el que el trámite se retorna delegacion", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }


                    string notificacion = cboxNotificar.SelectedValue.ToString();
                    if (notificacion == "DELEGACION")
                    {
                        str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=GETDATE(), enviar=1,  paqenv=0, aprobjur =2 , aprobdel=3  ,aprobtec = 2 ,aprobFin = 2";
                    }
                    //else if (notificacion == "TECNICA")
                    //{
                    //    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, paqenv=0, aprobjur = 2, aprobtec=3  , aprobdel=2, MovEscrituras.aprobFin = 2";
                    //}
                    //else if (notificacion == "FINANZAS")
                    //{
                    //    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 2  , aprobfin=3, aprobdel=2  ,aprobtec = 2";
                    //}
                    //else if (notificacion == "JURIDICO")
                    //{
                    //    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3, aprobtec=2  , aprobdel=2, MovEscrituras.aprobFin = 2 ";
                    //}
                    //else if (notificacion == "JURIDICO-PLANTILLA")
                    //{
                    //    str = "SET DATEFORMAT dmy; update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  paqenv=0, aprobjur = 3 ,aprobtec=2  , aprobdel=2, MovEscrituras.aprobFin = 2 ";
                    //}



                    str = str + ",   MovEscrituras.CerNot=2,MovEscrituras.FirmasInt=2,MovEscrituras.FirmasDirJur=2,MovEscrituras.FirmasDirGral=2, MovEscrituras.SelloNot=2,MovEscrituras.IRPP=2, EscImp=2 ,EscEnt=2 , IdEmpModifica= '" + strClaveUsuario + "' where Cancelado=0 and NumEscritura= '" + clave_escritura + "' ";

                    // se activa campo de juridico

                    cmd.CommandText = str;
                    con.Open();
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        con.Close();
                        ClsSeguimiento.idelemento = clave_escritura;
                        ClsSeguimiento.idaccion = Tipo_Accion.Escritura_Rechazada;
                        ClsSeguimiento.idoperador = strClaveUsuario;
                        ClsSeguimiento.fechaoperacion = DateTime.Now;
                        ClsSeguimiento.fecharegistro = DateTime.Now;
                        ClsSeguimiento.cantidadoperacion = 0;
                        ClsSeguimiento.soporte_sustento = "NOTIFICACION: " + notificacion;
                        ClsSeguimiento.estatus = "A";
                        ClsSeguimiento.observaciones = txtObservaciones.Text+"-OFICIO: "+txtOficioEnvio.Text;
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
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + strClaveUsuario + ",'RecibePaquetes','Varias','" + contrato + "','Rechazó de escritura','NumEsc:" + clave_escritura + "')";
                            cmd.CommandText = str;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar la recepcion de la solicitud: " + clave_escritura, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    }


                }
            }*/
            }

                if (entro == true)
                {
                    MessageBox.Show("Se registro el retorno de  la solicitud de escritura", "Exito",MessageBoxButton.OK, MessageBoxImage.Information);
                    Cargar_Grid("0");
                    txtObservaciones.Text = "";
                    //  cboxEstatus.SelectedIndex = 0;
                    cboxNotificar.SelectedIndex = -1;
                    gbAccionSiguiente.IsEnabled = false;
                }
                else
                {
                    MessageBox.Show("No hay solicitudes seleccionadas", "Error",MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }



                // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion


            
        }
       
        //private void Paquetes_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        //{

        //    string strEscritura="";
        //    string strOficio = "";
        //    string strFechaEnvio = "";
        //    string strDelegacion = "";
        //    string strcolonia = "";
        //    string strManzana = "";
        //    string strLote = "";
        //    try
        //    {
        //         strEscritura = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[1].ToString();
        //         strOficio = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[8].ToString();
        //         strFechaEnvio = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[11].ToString();
        //         strDelegacion = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[2].ToString();
        //         strcolonia = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[3].ToString();
        //         strManzana = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[4].ToString();
        //        strLote = ((DataRowView)Paquetes.Items[Paquetes.SelectedIndex]).Row[5].ToString();
        //    }
        //    catch { }
            
        //    DetalleRecibir Detalles = new DetalleRecibir();
        //    Detalles.txtFechaEnvio.Text = strFechaEnvio;
        //    Detalles.txtNumEscritura.Text = strEscritura;
        //    Detalles.txtOficio.Text = strOficio;
        //    Detalles.txtFechaRecibir.Text = DateTime.Today.ToString("dd/MM/yyyy");
        //    Detalles.TipoPaquete = Convert.ToInt16(cboxTipoPaquete.SelectedIndex.ToString());
            
        //    Detalles.ClaveUsuario = ((Menu)this.Owner).clave_usuario;
        //    Detalles.txtManzana.Text = strManzana;
        //    Detalles.txtColonia.Text = strcolonia;
        //    Detalles.txtLote.Text = strLote;
        //    Detalles.txtDelegacion.Text = strDelegacion;
        //    Detalles.Owner = this;           
        //    Detalles.ShowDialog();

            
        //}

        private void rbDetener_Checked(object sender, RoutedEventArgs e)
        {
            rbVolverEnviar.IsChecked = false;
            cboxEnvio.Items.Clear();
            rbReimpresion.IsChecked = false;
            cboxNotificar.IsEnabled = true;
            if(cboxEstatus.SelectedIndex ==3)
            { rbVolverEnviar.IsEnabled = false; }
            if (cboxEstatus.SelectedIndex == 2)
            { rbVolverEnviar.IsEnabled = true; }
            
        }

        private void rbReimpresion_Checked(object sender, RoutedEventArgs e)
        {
            rbDetener.IsChecked = false;
           
        }

        private void cboxEstatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cboxEstatus.SelectedIndex == 2)
            {
                chkReimpresion.IsEnabled = true;
                rbVolverEnviar.IsEnabled = true;
                gbAccionSiguiente.IsEnabled = true;
                rbDetener.Content = "Detener";
                cboxNotificar.Items.Clear();
                cboxNotificar.Items.Add("DELEGACION");
                cboxNotificar.Items.Add("TECNICA");
                cboxNotificar.Items.Add("FINANZAS");
                cboxNotificar.Items.Add("JURIDICO");
                cboxNotificar.Items.Add("JURIDICO-PLANTILLA");
                txtOficioEnvio.Visibility = Visibility.Hidden;
                lblOficio.Visibility = Visibility.Hidden;

            }
            if (cboxEstatus.SelectedIndex == 1 )
            {
                gbAccionSiguiente.IsEnabled = false;
                rbDetener.IsChecked = false;
                rbReimpresion.IsChecked = false;             
                rbVolverEnviar.IsChecked = false;
                rbDetener.Content = "Detener";
          
                cboxEnvio.Items.Clear();
                cboxNotificar.Items.Clear();
                cboxNotificar.Items.Add("DELEGACION");
                cboxNotificar.Items.Add("TECNICA");
                cboxNotificar.Items.Add("FINANZAS");
                cboxNotificar.Items.Add("JURIDICO");
                cboxNotificar.Items.Add("JURIDICO-PLANTILLA");
                txtOficioEnvio.Visibility = Visibility.Hidden;
                lblOficio.Visibility = Visibility.Hidden;
            }
            else if (cboxEstatus.SelectedIndex == 3)
            {

                chkReimpresion.IsEnabled = false;
                rbDetener.IsChecked = true;
                gbAccionSiguiente.IsEnabled = true;
                rbReimpresion.IsEnabled = false;
                rbVolverEnviar.IsEnabled = false;
                rbDetener.Content = "Rechazar";
                cboxNotificar.Items.Clear();
                cboxNotificar.Items.Add("DELEGACION");            
                cboxEnvio.Items.Clear();
                txtOficioEnvio.Visibility = Visibility.Visible;
                lblOficio.Visibility = Visibility.Visible;
            }
        }

        private void Paquetes_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            e.Row.Header=(e.Row.GetIndex()+ 1).ToString();
           
        }

        private void rbVolverEnviar_Checked(object sender, RoutedEventArgs e)
        {
            rbDetener.IsChecked = false;
        //    rbReimpresion.IsChecked = false;
            cboxEnvio.IsEnabled = true;
            OpcionesRevertir();
        }
        public void OpcionesRevertir()
        {


            if (cboxTipoPaquete.SelectedIndex == 1)
            {
                  
                  cboxEnvio.Items.Add("CERTIFICACION");
           
            }
            if (cboxTipoPaquete.SelectedIndex == 2)
            {
             
                cboxEnvio.Items.Add("CERTIFICACION");
                cboxEnvio.Items.Add("FIRMAS INTERNAS");
              
            }
            if (cboxTipoPaquete.SelectedIndex == 3)
            {
                cboxEnvio.Items.Add("CERTIFICACION");
                cboxEnvio.Items.Add("FIRMAS INTERNAS");
                cboxEnvio.Items.Add("FIRMAS JURIDICO");
               
         
            }
            if (cboxTipoPaquete.SelectedIndex == 4)
            {
               
                cboxEnvio.Items.Add("CERTIFICACION");
                cboxEnvio.Items.Add("FIRMAS INTERNAS");
                cboxEnvio.Items.Add("FIRMAS JURIDICO");
                cboxEnvio.Items.Add("FIRMAS DIRECTOR GENERAL");
       
            
            }
            if (cboxTipoPaquete.SelectedIndex == 5)
            {
             
                cboxEnvio.Items.Add("CERTIFICACION");
                cboxEnvio.Items.Add("FIRMAS INTERNAS");
                cboxEnvio.Items.Add("FIRMAS JURIDICO");
                cboxEnvio.Items.Add("FIRMAS DIRECTOR GENERAL");
                cboxEnvio.Items.Add("SELLO Y FIRMA");
           
            }
            if (cboxTipoPaquete.SelectedIndex == 6)
            {
           
                cboxEnvio.Items.Add("CERTIFICACION");
                cboxEnvio.Items.Add("FIRMAS INTERNAS");
                cboxEnvio.Items.Add("FIRMAS JURIDICO");
                cboxEnvio.Items.Add("FIRMAS DIRECTOR GENERAL");
                cboxEnvio.Items.Add("SELLO Y FIRMA");
                cboxEnvio.Items.Add("REGISTRO PUBLICO");
            }





        }

        private void rbVolverEnviar_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxEnvio.IsEnabled = false;
        }

        private void rbDetener_Unchecked(object sender, RoutedEventArgs e)
        {
            cboxNotificar.IsEnabled = false;
            if (cboxEstatus.SelectedIndex == 3)
            { rbVolverEnviar.IsChecked = false; }
        }

      

    }
 

}


