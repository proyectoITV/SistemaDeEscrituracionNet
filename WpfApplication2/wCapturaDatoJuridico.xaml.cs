using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wCapturaDatoJuridico.xaml
    /// </summary>
    public partial class wCapturaDatoJuridico : Window
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        public ClassSeguimiento ClsSeguimiento;
        public string strNumContrato = "";
        public string strNumEscritura = "";
        public int clave_usuario = 0;
        public int tipo_usuario = 0;
        public int vDelegacion, vTecnica, vFinanzas, VJuridico;


        public wCapturaDatoJuridico()
        {
            InitializeComponent();
        }

        // Lógica de Omisión de Vistos Buenos
        public bool omitirVoBoDel { get; set; }
        public bool omitirVoBoTec { get; set; }
        public bool omitirVoBoFin { get; set; }

        // Campo de Observaciones (Opcional)
        public string Observaciones { get; set; }

        // Campo para validación visual del CAPTCHA
        string strMensaje = "El código de validación es obligatorio";

        public void cargarDetalle()
        {
            //Metodo que muestra la informacion detallada del tramite de escritura
            string str;
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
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
            str = str + " where contratos.cancelado =0   and contratos.numcontrato='" + strNumContrato + "'";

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
                lblContrato.Content = renglon.Row.ItemArray[0].ToString();
                lblSolicitante.Content = renglon.Row.ItemArray[1].ToString();
                lblMunicipio.Content = renglon.Row.ItemArray[2].ToString();
                lblColonia.Content = renglon.Row.ItemArray[3].ToString();
                lblSector.Content = renglon.Row.ItemArray[4].ToString();
                lblFila.Content = renglon.Row.ItemArray[5].ToString();
                lblManzana.Content = renglon.Row.ItemArray[6].ToString();
                lblLote.Content = renglon.Row.ItemArray[7].ToString();


            }
            catch { }
        }
        private void btnAprobar_Click(object sender, RoutedEventArgs e)
        {



            string dato_capturado = txtNumEscrituraIngreso.Text;

            if (dato_capturado.Trim() == strNumEscritura.Trim())
            //if (dato_capturado == conjuntoCaracteres)
            {
                if (omitirVoBoFin && omitirVoBoTec && omitirVoBoDel)
                {
                    strMensaje = "Se omiten los VoBo áreas (Finanzas, Técnica y Delegación).";
                }
                else if (omitirVoBoFin && omitirVoBoTec)
                {

                    strMensaje = "Se omiten VoBo Finanzas y Técnica.";
                }
                else if (omitirVoBoFin && omitirVoBoDel)
                {

                    strMensaje = "Se omiten VoBo Finanzas y Delegación.";
                }
                else if (omitirVoBoTec && omitirVoBoDel)
                {

                    strMensaje = "Se omiten VoBo Técnica y Delegación.";
                }
                else if (omitirVoBoFin)
                {

                    strMensaje = "Se omite VoBo Finanzas. ";
                }
                else if (omitirVoBoTec)
                {

                    strMensaje = "Se omite VoBo Técnica.";
                }
                else if (omitirVoBoDel)
                {

                    strMensaje = "Se omite VoBo Delegación";
                }
                else
                {
                    strMensaje = "No se omiten áreas. Se requieren TODAS los VoBo.";


                }
                ((wSeguimiento)this.Owner).dato_capturado = txtNumEscrituraIngreso.Text;
                ((wSeguimiento)this.Owner).VoBoDel = omitirVoBoDel;
                ((wSeguimiento)this.Owner).VoBoFin = omitirVoBoFin;
                ((wSeguimiento)this.Owner).VoBoTec = omitirVoBoTec;
                ((wSeguimiento)this.Owner).strMensaje = strMensaje;
                ((wSeguimiento)this.Owner).ObservacionesJuridico = txtObservaciones.Text;
                ((wSeguimiento)this.Owner).Autorizacion_Juridica();
                this.Close();
            }
            else
            {
                MessageBox.Show("El dato capturado para validacion no concuerda con el que aparece en la pantalla...", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

            }






        }

        private void Window_Closed(object sender, EventArgs e)
        {
            this.Owner.IsEnabled = true;
        }

        private void chkOmitirDelegacion_Checked(object sender, RoutedEventArgs e)
        {
            omitirVoBoDel = true;
        }

        private void chkOmitirFinanzas_Checked(object sender, RoutedEventArgs e)
        {
            omitirVoBoFin = true;
        }

        private void chkOmitirTecnica_Checked(object sender, RoutedEventArgs e)
        {
            omitirVoBoTec = true;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (vDelegacion == 1)
            {

                chkOmitirDelegacion.IsEnabled = false;
            }
            else { chkOmitirDelegacion.IsEnabled = true; }


            if (vFinanzas == 1)
            {

                chkOmitirFinanzas.IsEnabled = false;
            }
            else { chkOmitirFinanzas.IsEnabled = true; }

            if (vTecnica == 1)
            {
                chkOmitirTecnica.IsEnabled = false;
            }
            else { chkOmitirTecnica.IsEnabled = true; }
            cargarDetalle();

        }

        
    }
}