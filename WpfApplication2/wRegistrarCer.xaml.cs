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
using CrystalDecisions.CrystalReports.Engine;
using WpfApplication2.REPORTES;
using System.Web.UI.WebControls;
using Microsoft.Windows.Controls;
using WpfApplication2.CLASES;
using System.Data.SqlClient;
using System.Data;

namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for wRegistrarCer.xaml
    /// </summary>
    public partial class wRegistrarCer : Window
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        public int clave_empleado;
        public int tipoUsuario;

       public string OficioSol;
       public string FechaOficioSol;
       public string FincaAnt;
       public string PlanoAnt;
       public string Decreto1Ant;
       public string OficioIRC;
       public string FolioEntradaIRC;
       public string FechaEntradaIRC;
       public string OficioEntrega;
       public string FechaEntrega;
       string resultado="error";
        public wRegistrarCer()
        {
            InitializeComponent();
        }

        int intIdmunicipio;
        int intIdColonia;
 

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cargarMunicipio();
        }

        void cargarMunicipio()
        {
            ClsConfiguracion.Cargar_Datos();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            string str = "select Municipios.Municipio, Municipios.idmunicipio from municipios inner join CatalogoDeMandantes as catMand on catMand.IdMunicipio=Municipios.IdMunicipio";
            str = str + " group by Municipios.Municipio, Municipios.idmunicipio order by  Municipios.Municipio asc";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.DisplayMemberPath = "Municipio";
            cbox_municipio.SelectedValuePath = "idmunicipio";
            cbox_municipio.SelectedIndex = 0;
        }

        private void cmdMostrar_Click(object sender, RoutedEventArgs e)
        {
            mostrarInformacion("0");
        }

        

        private void cboxMunicipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            intIdmunicipio = Convert.ToInt32(cbox_municipio.SelectedValue);
            cargarColonia();
        }

        void cargarColonia()
        {

            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            string str = "select Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , IdColonia from CatColonia Where IdMunicipio=" + intIdmunicipio + " order by Colonia";
            SqlCommand cmd = new SqlCommand(str, con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_colonia.DataContext = ds.Tables[0].DefaultView;
            cbox_colonia.DisplayMemberPath = "Colonia";
            cbox_colonia.SelectedValuePath = "IdColonia";
            //cboxColonia.SelectedIndex = 0;
        }

        private void cbox_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            intIdmunicipio = Convert.ToInt32(cbox_municipio.SelectedValue);
            cargarColonia();
        }


      public  void mostrarInformacion(string elegido)
        {

            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();

            string str = "";
            str = str + " SELECT    " + elegido + " as elegido, SegCer.IdSeguimiento, Lotes.idlote, MUNICIPIOS.Municipio,CatColonia.IdMunicipio,  CatColonia.IdColonia,CatColonia.Colonia, catcolonia.NOMBRE_OFICIAL,Lotes.seccion, Lotes.fila, REPLACE(Lotes.manzana,'@','''') AS manzana, Lotes.lote,Lotes.Version_Plano,";
            str = str + " SegCer.SolicitudDeCertificado,convert(varchar,SegCer.FechaSolicitud,103) as FechaSolicitud,  ";
            str = str + "   CASE WHEN (SegCer.EstatusRegreso='0')THEN 'CORRECTO' WHEN (SegCer.EstatusRegreso='1') THEN 'DEEEGADO' ELSE '' END AS EstatusRegreso,SolventacionOficio,SolventacionFecha,OficioEnvioIRC,FolioEntradaIRC,  convert(varchar,SegCer.FechaEntradaIRC,103) as FechaEntradaIRC ,EntregaDocOficio, convert(varchar,SegCer.EntregaDocFecha,103) as EntregaDocFecha  FROM    Lotes INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia";
            str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";  
            str = str + "  left join SeguimientoCertificados AS SegCer on SegCer.IdLote=Lotes.idLote";
       
            if (intIdmunicipio.ToString() != "" && intIdmunicipio.ToString() != "0")
            {
                str = str + " where Lotes.IdMunicipio = " + intIdmunicipio;
                if (intIdColonia.ToString() != "" && intIdColonia.ToString() != "0")
                {
                    str = str + " and CatColonia.idColonia = " + intIdColonia;
                }
                if (txtManzana.Text != "")
                {
                    str = str + " and Lotes.manzana = '" + txtManzana.Text + "'";
                }
                if (txtLote.Text != "")
                {
                    str = str + " and Lotes.lote='" + txtLote.Text + "'";
                }
            }
            //and lot.seccion=lotes.seccion and lot.fila=lotes.fila
            str=str+"  and Version_Plano=(select  MAX(version_Plano) from lotes as lot where IdMunicipio="+ intIdmunicipio+" and idcolonia="+ intIdColonia;
            str = str + "   and lot.manzana=lotes.manzana and lot.lote=lotes.lote) ";
            str = str + "    ORDER BY  Municipios.Municipio, CatColonia.NOMBRE_OFICIAL, ";
            str = str + " cASE WHEN IsNumeric(Lotes.Manzana) = 1 THEN RIGHT(Replicate('0', 21) + Lotes.Manzana, 20) WHEN IsNumeric(Lotes.Manzana) = 0 THEN LEFT(Lotes.Manzana + Replicate('', 21), 20) ELSE Lotes.Manzana end asc";
            str = str + " ,CASE WHEN IsNumeric(lotes.lote) = 1 THEN RIGHT(Replicate('0', 21) + lotes.lote, 20) WHEN IsNumeric(lotes.lote) = 0 THEN LEFT(lotes.lote + Replicate('', 21), 20) ELSE lotes.lote END asc ";
            cmd.CommandText = str;

            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            con.Close();
            GridPuente.DataContext = ds.Tables[0].DefaultView;
        }

        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
      {
          try
          {
              intIdColonia = Convert.ToInt32(cbox_colonia.SelectedValue.ToString());
          }
          catch { }
            
        }

        private void GridPuente_PreviewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
        }

        private void GridPuente_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {

            int intIdSeguimientoSel = 0;
            double idlote = 0;
            if (GridPuente.SelectedItem == null)
            {
                MessageBox.Show("No hay registros seleccionados");
                return;
            }
            else
            {
                    try
                    {
             
                        DataRowView dr = GridPuente.SelectedItem as DataRowView;
                        DataRow dr1 = dr.Row;
                        //if (dr1.ItemArray[0] == null)
                        //{ intIdSeguimientoSel = 0; }
                        //else


                        string estaseleccionado;

                        estaseleccionado = dr.Row.ItemArray[0].ToString();
                        try
                        {
                            intIdSeguimientoSel = Convert.ToInt32(dr1.ItemArray[1]);
                        }
                        catch (Exception ex)
                        {
                            intIdSeguimientoSel = 0;
                        }

                        idlote = Convert.ToDouble(dr1.ItemArray[2]);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

            wCapturaSolCert editarSolCert = new wCapturaSolCert();
            editarSolCert.Owner = this;
            //editarMandatoIndividual.numEscritura = intIdMandanteSel;
            editarSolCert.clave_empleado = clave_empleado;
            editarSolCert.cadenaConexion = ClsConfiguracion.Cadena_conexion; ;
            editarSolCert.floatIdLote = idlote;
            editarSolCert.intIdSeguimientoSel = intIdSeguimientoSel;
            editarSolCert.Show();
        }
        }


     public   void GuardarInofrmacion()
    {

        SqlConnection con = new SqlConnection();
        SqlDataAdapter ad = new SqlDataAdapter();
        SqlCommand cmd = new SqlCommand();
        int intIdSeguimientoSel = 0;

        //recorrer todos los renglones verificar cuales estan seleccionados

        for (int i = 0; i < GridPuente.Items.Count - 1; i++)
        {
            // buscar la clave de la escritura a modificar


            string estaseleccionado;
            System.Data.DataRowView renglon = (DataRowView)GridPuente.Items[i];
            estaseleccionado = renglon.Row.ItemArray[0].ToString();
            string idlote = renglon.Row.ItemArray[2].ToString();
            if (estaseleccionado == "1")
            {

                string accion = ExisteRegistro(idlote.ToString());

                if (accion == "insert")
                {


                    string str = "Insert into SeguimientoCertificados(FechaCrea,IdEmpCrea,IdLote,SolicitudDeCertificado,FechaSolicitud,AntecedenteFinca,AntecedentePlano,AntecedenteDecreto1,OficioEnvioIRC,FolioEntradaIRC,FechaEntradaIRC,EntregaDocOficio ,EntregaDocFecha)";
                    str = str + " values('" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "','" + clave_empleado + "','" + idlote + "','" + OficioSol + "',convert(date,'" + FechaOficioSol + "',105),'" + FincaAnt + "','" + PlanoAnt + "','" +  Decreto1Ant + "','" + OficioIRC + "','" + FolioEntradaIRC + "',convert(date,'" + FechaEntradaIRC + "',105),'" + OficioEntrega + "',convert(date,'" + FechaEntrega + "',105))";

                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd = new SqlCommand(str, con);
                    cmd.CommandText = str;
                    con.Open();
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            resultado = "exito";

                            try
                            {

                                con = new SqlConnection();
                                cmd = new SqlCommand();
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
                else
                {

                    try
                    {
                       
                        intIdSeguimientoSel = Convert.ToInt32(renglon.Row.ItemArray[1].ToString());
                    }
                    catch (Exception ex)
                    {
                        intIdSeguimientoSel = 0;
                    }

                    string str = "Update SeguimientoCertificados set IdEmpModifica='" + clave_empleado + "', FechaUltimaMod='" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "', SolicitudDeCertificado='" + OficioSol + "', FechaSolicitud=" + "convert(date,'" + FechaOficioSol+ "',105)" + ",OficioEnvioIRC='" + OficioIRC + "',FolioEntradaIRC='" + FolioEntradaIRC + "',FechaEntradaIRC=" + "convert(date,'" + FechaEntradaIRC + "',105)" + ",";
                    str = str + "  TipoEntrega='D',EntregaDocOficio='" + OficioEntrega + "',EntregaDocFecha=" + "convert(date,'" + FechaEntrega + "',105),AntecedenteDecreto1='"+Decreto1Ant+"',AntecedenteFinca='"+FincaAnt+"',AntecedentePlano='"+PlanoAnt+"'";
                    str = str + " where IdSeguimiento='" + intIdSeguimientoSel + "'";
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd = new SqlCommand(str, con);
                    cmd.CommandText = str;
                    con.Open();
                    try
                    {
                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            resultado = "exito";

                            try
                            {

                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                cmd.Connection = con;
                                con.Open();
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wCapturaSolCert','SeguimientoCertificados','" + intIdSeguimientoSel + "','Editó información referente al SeguimientoCertificado', 'IdSeguimiento:" + intIdSeguimientoSel + "')";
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
            }
           

           
            // new System.Threading.Thread(EscriturasEnvidas).Start();
            // EscriturasEnvidas();
            // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion

        }  
         if(resultado=="exito")
         {
             MessageBox.Show("Se guardó la informacion con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
             
             
         }
        mostrarInformacion("0");




    }


     public string ExisteRegistro(string idlote)
     {
         int valorleido = 0;
         SqlConnection con = new SqlConnection();

         SqlDataAdapter ad = new SqlDataAdapter();

         SqlCommand cmd = new SqlCommand();

         String str;

         con.ConnectionString = ClsConfiguracion.Cadena_conexion;

         cmd.Connection = con;

         str = "SELECT   COUNT(SeguimientoCertificados.IdSeguimiento) FROM SeguimientoCertificados  where idlote='" + idlote + "' group by idlote";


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
             return "update";
         }
         else
         {
             return "insert";
         }

     }


        private void cmdAgrupar_Click(object sender, RoutedEventArgs e)
        {
            int  idcolonia=0;
            int idmunicipio = 0;
            string estaseleccionado;
            Boolean entro = false;
            int contador = 0;
            //OBETENEMOS EL PRIMERO CERTIFICADO SELECCIONADO PARA COMPRAR SI TODOS LOS DEMAS PERTENECEN AL MISMO OFICIO.
            string solicitudCerTem = ""; ;
            
               
         
                for (int i = 0; i < GridPuente.Items.Count - 1; i++)
                {
                    // buscar la clave de la escritura a modificar
                    System.Data.DataRowView renglon = (DataRowView)GridPuente.Items[i];
                    estaseleccionado = renglon.Row.ItemArray[0].ToString();                  
                    if (estaseleccionado == "1")
                    {
                        solicitudCerTem = renglon.Row.ItemArray[13].ToString();
                        entro = true;
                        break;
                    }
                }
            



            //if (GridPuente.SelectedItem == null)
            //{
            //    MessageBox.Show("No hay registros seleccionados");
            //    return;
            //}
            //else {


                string idlote;
          
                string solicitudCer;
             
                for (int i = 0; i < GridPuente.Items.Count - 1; i++)
                {
                    // buscar la clave de la escritura a modificar
                    System.Data.DataRowView renglon = (DataRowView)GridPuente.Items[i];
                    estaseleccionado = renglon.Row.ItemArray[0].ToString();
                    solicitudCer = renglon.Row.ItemArray[13].ToString();
                    if (estaseleccionado == "1")
                    {
                        contador = contador + 1;
                                          
                          idlote = renglon.Row.ItemArray[2].ToString();
                         idmunicipio = Convert.ToInt32(renglon.Row.ItemArray[4].ToString());
                         idcolonia = Convert.ToInt32( renglon.Row.ItemArray[5].ToString());
                         solicitudCer = renglon.Row.ItemArray[13].ToString();
                         if (solicitudCerTem != solicitudCer)
                        {
                            MessageBox.Show("Los registros seleccionados no pertenecen al mismo oficio");
                            mostrarInformacion("0");
                            return;
                        }
                       
                    }
                    

                }

                if (entro == true)
                {
                    wSolicitarCertificado editarSolCert = new wSolicitarCertificado();
                    editarSolCert.oficioCertificado = solicitudCerTem;
                    editarSolCert.idcoloniasol = idcolonia;
                    editarSolCert.idmunicipiosol = idmunicipio;
                    editarSolCert.clave_empleado = clave_empleado;
                    editarSolCert.lblcontador.Content = contador;
                    editarSolCert.Owner = this;
                    editarSolCert.Show();
                }
                else {
                    
                        MessageBox.Show("No se ha seleccionado ningun registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    
                }

                
           // }
         



          
        }

        private void chk_todos_Checked(object sender, RoutedEventArgs e)
        {
            mostrarInformacion("1");
        }

        private void chk_todos_Unchecked(object sender, RoutedEventArgs e)
        {
            mostrarInformacion("0");
        }

        public void cancelarRegistro()
        {
            
  
        string intIdSeguimientoSel = "0";

        //recorrer todos los renglones verificar cuales estan seleccionados

        for (int i = 0; i < GridPuente.Items.Count - 1; i++)
        {
            // buscar la clave de la escritura a modificar
            DataSet ds = new DataSet();
            SqlConnection con = new SqlConnection();
     

            string estaseleccionado;
            System.Data.DataRowView renglon = (DataRowView)GridPuente.Items[i];
            estaseleccionado = renglon.Row.ItemArray[0].ToString();
             intIdSeguimientoSel = renglon.Row.ItemArray[1].ToString();
            string idlote = renglon.Row.ItemArray[2].ToString();
            if (estaseleccionado == "1")
            {
                string str = "Update SeguimientoCertificados set IdEmpModifica='" + clave_empleado + "', FechaUltimaMod='" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "', SolicitudDeCertificado=null, FechaSolicitud=null,OficioEnvioIRC=null,FolioEntradaIRC=null,FechaEntradaIRC=null,SolventacionOficio=null";
                str = str + " ,SolventacionFecha=null, EstatusRegreso=null, Observaciones=null, Titular=null,Finca=null,TipoEntrega=null,EntregaDocOficio=null,EntregaDocFecha=null,AntecedenteDecreto1=null,AntecedenteFinca=null,AntecedentePlano=null ";
                str = str + " where SolicitudDeCertificado='" + OficioSol + "' and IdSeguimiento='" + intIdSeguimientoSel + "'";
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
                        resultado = "exito";
                    
                    
                        try
                        {

                            con = new SqlConnection();
                            cmd = new SqlCommand();                           
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wCapturaSolCert','SeguimientoCertificados','" + intIdSeguimientoSel + "','Canceló la informacion del regisitro al SeguimientoCertificado', 'IdSeguimiento:" + intIdSeguimientoSel + "')";
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            cmd.ExecuteNonQuery();
                            con.Close();
                         
                        }
                        catch { }

                    }
                    else { MessageBox.Show("No se puedo cancelar el registro", "Error", MessageBoxButton.OK, MessageBoxImage.Error); resultado = "error"; }
                }
                catch { MessageBox.Show("No se puedo cancelar el registro", "Error", MessageBoxButton.OK, MessageBoxImage.Error); resultado = "error"; }
            }



            // new System.Threading.Thread(EscriturasEnvidas).Start();
            // EscriturasEnvidas();
            // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion

        }
        if (resultado == "exito")
        {
            MessageBox.Show("El paquete se cancelo con exito", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);


        }
        mostrarInformacion("0");
        }
    }
}
