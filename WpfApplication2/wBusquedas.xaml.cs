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

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wBusquedas.xaml
    /// </summary>
    public partial class wBusquedas : Window
       
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public string frm_padre;
        string  clave_colonia,clave_municipio;
         string numerocontrato="";
        public wBusquedas()
        {
            InitializeComponent();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            cmd_BuscarNombre.IsEnabled = false;
            cmd_BuscaLote.IsEnabled = true;
            GridBusquedaPorNombre.Visibility = Visibility.Visible;
            GridBusquedaPorLote.Visibility = Visibility.Hidden;
       
        //    txtNombre.Focus();
            txtNombre.Text = "";
        }
        public void cargarMunicipio()
        {
            DataSet ds = new DataSet();
           
            SqlConnection con = new SqlConnection(ClsConfiguracion.Cadena_conexion);
            SqlCommand cmd = new SqlCommand("select Municipio, idmunicipio from municipios order by idmunicipio", con);           
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cbox_municipio.DataContext = ds.Tables[0].DefaultView;
            cbox_municipio.DisplayMemberPath = "Municipio";
            cbox_municipio.SelectedValuePath = "idmunicipio";    
        }

        public void cargarDelegacion()
        {
            DataSet ds = new DataSet();

            SqlConnection con = new SqlConnection(ClsConfiguracion.Cadena_conexion);
            SqlCommand cmd = new SqlCommand("select Delegacion, iddelegacion from delegaciones order by iddelegacion", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);            
            cboxDelegacion.DataContext = ds.Tables[0].DefaultView;
            cboxDelegacion.DisplayMemberPath = "Delegacion";
            cboxDelegacion.SelectedValuePath = "iddelegacion";
        }


        public void cargarPrograma()
        {
            DataSet ds = new DataSet();

            SqlConnection con = new SqlConnection(ClsConfiguracion.Cadena_conexion);
            SqlCommand cmd = new SqlCommand("select Programa, idprograma from programa order by programa", con);
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            sqlDa.Fill(ds);
            cboxPrograma.DataContext = ds.Tables[0].DefaultView;
            cboxPrograma.DisplayMemberPath = "Programa";
            cboxPrograma.SelectedValuePath = "idprograma";
        }

        private void cmd_BuscaLote_Click(object sender, RoutedEventArgs e)
        {
            cbox_municipio.Focus();
            cmd_BuscarNombre.IsEnabled = true;
            cmd_BuscarFolio.IsEnabled = true;      
            cmd_BuscaLote.IsEnabled = false;
            GridBusquedaPorNombre.Visibility = Visibility.Hidden;
            GridBusquedaPorFolio.Visibility = Visibility.Hidden;
            GridBusquedaPorLote.Visibility = Visibility.Visible;
            txbBusqueda.Text = "Busqueda por lote";
            cargarMunicipio();
            cbox_municipio.Focus();
            

        }

        private void cmd_BuscarNombre_Click(object sender, RoutedEventArgs e)
        {
            limpiarDatos();
            cmd_BuscarNombre.IsEnabled = false;
            cmd_BuscarFolio.IsEnabled = true;
            cmd_BuscaLote.IsEnabled = true;
            GridBusquedaPorNombre.Visibility = Visibility.Visible;
            GridBusquedaPorLote.Visibility = Visibility.Hidden;
            GridBusquedaPorFolio.Visibility = Visibility.Hidden;
            txbBusqueda.Text = "Busqueda por nombre";           
            txtNombre.Focus();
            txtNombre.Text = "";
        }
        private void cmd_BuscarFolio_Click(object sender, RoutedEventArgs e)
        {
            cmd_BuscarNombre.IsEnabled = true;
            cmd_BuscarFolio.IsEnabled = false;
            cmd_BuscaLote.IsEnabled = true;
            txbBusqueda.Text = "Busqueda por folio"; 
            GridBusquedaPorNombre.Visibility = Visibility.Hidden;
            GridBusquedaPorLote.Visibility = Visibility.Hidden;
            GridBusquedaPorFolio.Visibility = Visibility.Visible;
            cboxPrograma.Focus();
            cargarDelegacion();
            cargarPrograma();
            
        }


        private void cmd_Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public void BusquedaPorLote()
        {
            try
            {
                clave_municipio = cbox_municipio.SelectedValue.ToString();
            }
            catch { }
            if (clave_municipio == "")
            {
                clave_municipio = "0";
            }

            if (clave_colonia == "")
            {
                clave_colonia = "0";
            }

            System.Data.DataRowView renglon;
          
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            string str;           con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
             str = "  SELECT distinct isnull(contratos.numcontrato,0),solicitantes.nombre, solicitantes.paterno, solicitantes.materno , ";
            str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,''))))='') or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,'')))) = '0') then '' else ''end) + ' ' +  Lotes.con_quien1 as col1,  ";
            str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,'')))) = '0')  then '' else '' end) + ' ' +  Lotes.con_quien2 as col2, ";
            str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,'')))) = '0') then '' else '' end) + ' ' +  Lotes.con_quien3 as col3, ";
            str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,'')))) = '0') then '' else '' end) + ' ' +  Lotes.con_quien4 as col4, lotes.superficie ";
            str = str + "from  contratos INNER JOIN solicitudes ON contratos.IdDelegacion = solicitudes.IdDelegacion AND contratos.IdPrograma = solicitudes.IdPrograma AND  Contratos.Folio = solicitudes.Folio ";
            str = str + "INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN Lotes ON contratos.IdLote = Lotes.idLote AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS ";
            str = str + "INNER JOIN  MovEscrituras on MovEscrituras.idlote=Lotes.idlote  and MovEscrituras.NumEscritura=Lotes.NumEscritura  inner join CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            str = str + "where MovEScrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and ";

            if (clave_municipio != "" && clave_municipio != "0")
            {
                str = str + "  Lotes.IdMunicipio = " + clave_municipio;
                if (clave_colonia != "" && clave_colonia != "0")
                    str = str + " and Lotes.idColonia = " + clave_colonia;

                if (txtSeccion.Text != "")
                    str = str + " and Lotes.Seccion = '" + txtSeccion.Text + "'";

                if (txtFila.Text != "")
                    str = str + "  Lotes.Fila='" + txtFila.Text + "'";

                if (txt_manzana.Text != "")
                    str = str + " and Lotes.manzana = '" + txt_manzana.Text + "'";

                if (txt_lote.Text != "")
                    str = str + " and Lotes.lote='" + txt_lote.Text + "'";
            }
            try
            {
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                cmd.Connection = con;
                con.Open();
                cmd.CommandTimeout = 0;
                DataSet ds = new DataSet();
                ad.Fill(ds);
                con.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    listViewDatos.ItemsSource = ds.Tables[0].DefaultView;
                    con.Close();
                    renglon = (System.Data.DataRowView)listViewDatos.Items[0];
                    numerocontrato = renglon.Row.ItemArray[0].ToString();
                    lblNombreLote.Content = renglon.Row.ItemArray[1].ToString();
                    lblApellidosLote.Content = renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[3].ToString();
                    lblCol1.Content = renglon.Row.ItemArray[4].ToString();
                    lblCol2.Content = renglon.Row.ItemArray[5].ToString();
                    lblCol3.Content = renglon.Row.ItemArray[6].ToString();
                    lblCol4.Content = renglon.Row.ItemArray[7].ToString();
                    lblsuperficieR.Content = renglon.Row.ItemArray[8].ToString();
                }
                else { numerocontrato = ""; }


                txtContratoLote.Text = numerocontrato;


                if (numerocontrato == "")
                    MessageBox.Show("No fue posible localizar un tramite de escrituracion para un lote con las caracteristicas proporcionadas...", "Advertencia",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
            catch { }
        }
        public void buscarPorNombre()
        {
            
            string str;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;          
            str = "SP_BuscaNumEscrituraNombre";
            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.CommandText = str;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@nombre", txtNombre.Text));
            cmd.Parameters.Add(new SqlParameter("@paterno", txtPaterno.Text));
            cmd.Parameters.Add(new SqlParameter("@materno", txtMaterno.Text));
            ad.SelectCommand = cmd;
            cmd.CommandTimeout = 0;
            con.Open();
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            dgNombres.ItemsSource = ds.Tables[0].DefaultView;

            //try
            //{
            //    numerocontrato = System.Convert.ToString(cmd.ExecuteScalar());
            //  txtContratoNombre.Text = numerocontrato;
            //}
            //catch
            //{
            //    numerocontrato = "";
            //}
            con.Close();
           
            if ( ds.Tables[0].Rows.Count <= 0)
                MessageBox.Show("No fue posible localizar un tramite de escrituracion con las caracteristicas proporcionadas...", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        public void buscarPorFolio()
        {
            System.Data.DataRowView renglon;
           
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            string str; con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
            str = "  SELECT distinct isnull(contratos.numcontrato,0),solicitantes.nombre, solicitantes.paterno, solicitantes.materno ,case WHEN( contratos.Cancelado=1) then 'CANCELADO'ELSE 'VIGENTE' END ";
            //str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,''))))='') or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros1)) + ' MTS.' end) + ' ' +  Lotes.con_quien1 as col1,  ";
            //str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,'')))) = '0')  then '' else convert(varchar,convert(decimal(10,2),Lotes.metros2)) + ' MTS.' end) + ' ' +  Lotes.con_quien2 as col2, ";
            //str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros3)) + ' MTS.' end) + ' ' +  Lotes.con_quien3 as col3, ";
            //str = str + "(case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,'')))) = '0') then '' else convert(varchar,convert(decimal(10,2),Lotes.metros4)) + ' MTS.' end) + ' ' +  Lotes.con_quien4 as col4 ";
            str = str + "from  contratos INNER JOIN solicitudes ON contratos.IdDelegacion = solicitudes.IdDelegacion AND contratos.IdPrograma = solicitudes.IdPrograma AND  Contratos.Folio = solicitudes.Folio ";
            str = str + "INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN Lotes ON contratos.IdLote = Lotes.idLote AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS ";
            str = str + "INNER JOIN  MovEscrituras on MovEscrituras.idlote=Lotes.idlote and MovEscrituras.NumEscritura=Lotes.NumEscritura  inner join CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            str = str + "where MovEscrituras.Cancelado=0 and  CONTRATOS.Cancelado = 0 and solicitudes.iddelegacion =" + cboxDelegacion.SelectedValue + " and solicitudes.idprograma=" + cboxPrograma.SelectedValue + " and solicitudes.folio=" + txtFolio.Text;;

       
            try
            {
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                cmd.Connection = con;
                con.Open();
                cmd.CommandTimeout = 0;

                DataSet ds = new DataSet();

                ad.Fill(ds);

                con.Close();

                if (ds.Tables[0].Rows.Count > 0)
                {
                    listViewDatos.ItemsSource = ds.Tables[0].DefaultView;
                    con.Close();
                    renglon = (System.Data.DataRowView)listViewDatos.Items[0];
                    txtContratoFolio.Text = renglon.Row.ItemArray[0].ToString();
                    numerocontrato = renglon.Row.ItemArray[0].ToString();
                    lblBeneficiarioNombre.Content = renglon.Row.ItemArray[1].ToString();
                    lblBeneficiarioApellidos.Content = renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[3].ToString();
                    lblEstatus.Content = renglon.Row.ItemArray[4].ToString();
                }
                else { numerocontrato = ""; }

                if (numerocontrato == "")
                    MessageBox.Show("No fue posible localizar un tramite de escrituracion para un lote con las caracteristicas proporcionadas...", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch { }
        }
        
        public void limpiarDatos()
        {
            txtNombre.Text = "";
            txtMaterno.Text = "";
            txtPaterno.Text = "";
            dgNombres.ItemsSource = null;
            txtSeccion.Text = "";
            txtFila.Text = "";
            txt_manzana.Text = "";
            txt_lote.Text="";
            cbox_municipio.SelectedIndex = 0;
            
            
        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtPaterno.Focus();
            }
        }

        private void txtPaterno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMaterno.Focus();
            }
        }
        private void txtMaterno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                buscarPorNombre();
                dgNombres.Focus();
            }
        }

        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {
            if (frm_padre == "Autorizacion")
            {       
                ((wAutorizacionEspecial)this.Owner).txtContrato.Text=numerocontrato;
                ((wAutorizacionEspecial)this.Owner).txtContrato.Focus();
                ((wAutorizacionEspecial)this.Owner).txtContrato.IsEnabled = true;

            }
            else if (frm_padre == "Solicitud")
            {
                ((Solicitud)this.Owner).txtNumescritura.Text = "";
                ((Solicitud)this.Owner).txtNumcontrato.Text = numerocontrato;             
               ((Solicitud)this.Owner).txtNumcontrato.Focus();
            }
            else if (frm_padre == "CancelarTramite")
            {
                ((wCancelarTramiteEscrituracion)this.Owner).txtContrato.Text = numerocontrato;
                ((wCancelarTramiteEscrituracion)this.Owner).txtContrato.Focus();
            }
            else if (frm_padre == "Seguimiento")
            {

                ((BuscarSolicitud)this.Owner).txt_contrato.Text = numerocontrato;
               
            }


            this.Owner.Visibility = Visibility.Visible;
            this.Close();
        }

        private void cbox_colonia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            // String str;

            System.Data.DataRowView renglon;

            renglon = (System.Data.DataRowView)cbox_colonia.SelectedItem;
            try
            {
                clave_colonia = renglon.Row.ItemArray[1].ToString();

                //  clave_colonia = cbox_colonia.SelectedValue.ToString();
            }
            catch { }
            if (clave_municipio == "")
            {
                cbox_municipio.Focus();
            }

            if (clave_colonia == "")
            {
                cbox_municipio.Focus();
            }
        }

        private void cbox_municipio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            System.Data.DataRowView renglon;

            renglon = (System.Data.DataRowView)cbox_municipio.SelectedItem;

            clave_colonia = "";
            //clave_municipio = renglon.Row.ItemArray[1].ToString();
            try
            {
                clave_municipio = cbox_municipio.SelectedValue.ToString();
            }
            catch { }
            if (clave_municipio != "0")
            {
                DataSet ds = new DataSet();
                SqlConnection con = new SqlConnection(ClsConfiguracion.Cadena_conexion);
                SqlCommand cmd = new SqlCommand("select  Colonia +'  ('+NOMBRE_OFICIAL+')' as Colonia , idColonia from Catcolonia where idmunicipio = " + clave_municipio + " order by Colonia", con);
                SqlDataAdapter sqlDa = new SqlDataAdapter();
                sqlDa.SelectCommand = cmd;
                sqlDa.Fill(ds);
                cbox_colonia.DataContext = ds.Tables[0].DefaultView;
                cbox_colonia.DisplayMemberPath = "Colonia";
                cbox_colonia.SelectedValuePath = "idColonia";
            }
        }

        private void cbox_municipio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cbox_colonia.Focus();
            }
        }

        private void cbox_colonia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtSeccion.Focus(); 
            }
        }

        private void txtSeccion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtFila.Focus();
            }
        }

        private void txtFila_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_manzana.Focus();
            }
        }

        private void txt_manzana_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_lote.Focus();
            }
        }

        private void txt_lote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                BusquedaPorLote();
                txtContratoLote.Focus();
            }
        }

        private void txtContratoLote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Aceptar.Focus();
            }

        }

        private void dgNombres_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Aceptar.Focus();
            }
        }

        private void txtFolio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                buscarPorFolio();
                txtContratoFolio.Focus();
            }
        }

        private void cboxPrograma_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxDelegacion.Focus();
               
            }
        }

        private void cboxDelegacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtFolio.Focus();
            }
        }

        private void lblContratoFolio_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Aceptar.Focus();
            }
        }

        private void dgNombres_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            numerocontrato = txtContratoNombre.Text;
        }

        private void txtNombre_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNombre.Text = "";
        }

        private void dgNombres_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (frm_padre == "Autorizacion")
            {
                ((wAutorizacionEspecial)this.Owner).txtContrato.Text = numerocontrato;
                ((wAutorizacionEspecial)this.Owner).txtContrato.Focus();
            }
            else if (frm_padre == "Solicitud")
            {
                ((Solicitud)this.Owner).txtNumescritura.Text = "";
                ((Solicitud)this.Owner).txtNumcontrato.Text = numerocontrato;
                ((Solicitud)this.Owner).txtNumcontrato.Focus();
            }
            else if (frm_padre == "CancelarTramite")
            {
                ((wCancelarTramiteEscrituracion)this.Owner).txtContrato.Text = numerocontrato;
                ((wCancelarTramiteEscrituracion)this.Owner).txtContrato.Focus();
            }
            else if (frm_padre == "Seguimiento")
            {

                ((BuscarSolicitud)this.Owner).txt_contrato.Text = numerocontrato;

            }


            this.Owner.Visibility = Visibility.Visible;
            this.Close();

        }

        
        
        
    }
}
