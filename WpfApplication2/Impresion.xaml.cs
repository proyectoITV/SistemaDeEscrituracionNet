using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Security.Cryptography;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using System.Windows.Forms.Integration;
using ThoughtWorks.QRCode.Codec;
using System.Diagnostics;
using WpfApplication2.REPORTES;
using Microsoft.Office.Interop.Word;
using System.Drawing.Printing;



namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para Impresion.xaml
    /// </summary>
    public partial class Impresion : System.Windows.Window
    {
        string strEstadoCivil = "CASADO (A)";
      // string  strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
       string strDatosGestor = "";
        string strGestor = "";
        string strDirectorJuridico = "";
        string strPerDirJuridico = "";
        string strTestigo1 = "";
        string strTestigo2 = "";
        int intTipoEscritura = 0;
        string strCuartaCalusula = "SE ACTÚA COMO GESTOR A TITULO GRATUITO, EN CUMPLIMIENTO A LA DESIGNACIÓN Y NOMBRAMIENTO QUE EFECTUARA A SU PERSONA EL DIRECTOR GENERAL DEL INSTITUTO TAMAULIPECO DE VIVIENDA Y URBANISMO, ATENTO A LO ESTABLECIDO POR EL CÓDIGO CIVIL VIGENTE EN SUS ARTÍCULOS 1372, 1373 Y 1377.";
        string numcontratoRechazo = "";
        Boolean permiso_imprimir = false;
        Boolean permiso_reimprimir = false;
        Boolean permiso_revisar = false;
        string numeroContrato = "";
        public string OficioAutorizacion;
        public DateTime FechaAutorizacion;
        private string clave_escritura;
        private string estaseleccionado;
        public ClassSeguimiento ClsSeguimiento;
        ClassConfiguracion ClsConfiguracion;
        public ClassLetra Convertidor;
        string costofijo = "$16,500.00";
        public object vacio;
        private string fileName;
        System.Drawing.Bitmap bmp;
        object filename;
        object filepdf;
        Boolean imprimir = true;
        Boolean entro=false;
        public string dato_capturado;
        public string notificacion;
        int contador = 0;
        object Bbackground = true;
        object Range = Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintAllDocument;
        object Copies = 2;
        object PageType = Microsoft.Office.Interop.Word.WdPrintOutPages.wdPrintAllPages;
        object PrintToFile = false;
        object Collate = false;
        //  object ActivePrinterMacGX = missing;
        object ManualDuplexPrint = false;
        object PrintZoomColumn = 1;
        object PrintZoomRow = 1;

        object missingValue = System.Reflection.Missing.Value;

        Microsoft.Office.Interop.Word.ApplicationClass ac;
       Microsoft.Office.Interop.Word.Application app;

       Microsoft.Office.Interop.Word.Document document;
        string fechamodificacion = "";
        string strContrato="";
        public object copies = "2";
        public object pages = "";
        public object from = "1";
        public object to = "1";
        public object range = Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintFromTo;
        public object items = Microsoft.Office.Interop.Word.WdPrintOutItem.wdPrintDocumentContent;
        public object pageType = Microsoft.Office.Interop.Word.WdPrintOutPages.wdPrintAllPages;
        public object oTrue = true;
        public object oFalse = false;
        public string cadenaConexion;
        public int claveUsuario = 0;
        public int tipoUsuario;
        string targetPath = @"\\192.168.159.7\pes2";
       // string targetPath = @"\\192.168.159.7\Sistema de vivienda";

       

        public Impresion()
        {
            InitializeComponent();
            ClsSeguimiento = new ClassSeguimiento();
            Convertidor = new ClassLetra();

        }

        public void TerminarProceso()
        {
            foreach (Process proceso in Process.GetProcesses())
            {

                if (proceso.ProcessName == "WINWORD.EXE" || proceso.ProcessName == "WINWORD")
                {

                    proceso.Kill();

                }
            }
        }

        public void cargarEdoCivilGestor(string gestor)
        {
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();

                SqlConnection con = new SqlConnection();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();

                //gestor = gestor.Substring(gestor.IndexOf('.') + 1);
                //  string str = "select  top(1)  DirectorJuridico, Gestor,Testigo1,Testigo2,DatosGestor,CuartaClausula ";
                string str = "select IdEdoCivil from PERSONAL ";
                str = str + " where (UPPER(isnull(PERSONAL.Nombre,'')) +' '+ UPPER(isnull(PERSONAL.Paterno,''))+' '+";
                str = str + "   UPPER(isnull(PERSONAL.Materno,'')))=(UPPER('" + gestor.Trim() + "') )";
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                //  con.ConnectionString = connection;
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                int intIdEdoCivil = 0;
                con.Open();
                try
                {
                    intIdEdoCivil = System.Convert.ToInt16(cmd.ExecuteScalar());
                }
                catch
                {
                    intIdEdoCivil = 0;
                }
                if (intIdEdoCivil == 2)
                {
                    strEstadoCivil = "SOLTERO(A)";
                }
                else 
                {
                    strEstadoCivil = "CASADO(A)";
                }

                con.Close();




            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }


        }
        void ObtenerFecha()
        {
            fechamodificacion = DateTime.Today.Year.ToString();
            if (DateTime.Today.Month < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Month.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Month.ToString();
            }

            if (DateTime.Today.Day < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Day.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Day.ToString();
            }

        }
        private bool validacion_previa()
        {
            bool fallo;
            fallo = false;
            // revisar si alguno aun no tiene definida la plantilla a usar


            //recorrer todos los renglones verificar cuales estan seleccionados

            for (int i = 0; i < dgEscrituras.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar


                string estaseleccionado;
                System.Data.DataRowView renglon = (DataRowView)dgEscrituras.Items[i];
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
                if (estaseleccionado == "1")
                {
                    //clave_escritura = renglon.Row.ItemArray[1].ToString();
                    estaseleccionado = renglon.Row.ItemArray[8].ToString();

                    if (estaseleccionado == "")
                    {
                        //mensaje algunos candidatos no tienen aun definida la plantilla a usar
                        MessageBox.Show("Favor de verificar antes de intentar imprimmir, algunos candidatos aun no tienen definida la plantilla a usar...", "Advertencia!",MessageBoxButton.OK,MessageBoxImage.Warning);
                        fallo = true;
                        i = dgEscrituras.Items.Count + 2;
                        
                        
                    }
                }

            }

            //revisar si alguna colonia aun no tiene asignado el nombre oficial 
           

            for (int i = 0; i < dgEscrituras.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar


                string estaseleccionado;
                System.Data.DataRowView renglon = (DataRowView)dgEscrituras.Items[i];
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
                if (estaseleccionado == "1")
                {
                    //clave_escritura = renglon.Row.ItemArray[1].ToString();
                    estaseleccionado = renglon.Row.ItemArray[9].ToString();

                    if (estaseleccionado == "SIN_NOMBRE_OFICIAL")
                    {
                        //mensaje algunos candidatos no tienen aun definida la plantilla a usar
                        MessageBox.Show("Favor de verificar antes de intentar imprimmir, algunos candidatos aun no tienen definido el nombre oficial de la colonia...", "Advertencia!");
                        fallo = true;
                        i =dgEscrituras.Items.Count + 2;
                    }
                }

            }
           
            //revisar si alguna colonia aun no tiene asignado el número de finca 

            //for (int i = 0; i < dgEscrituras.Items.Count - 1; i++)
            //{
            //    // buscar la clave de la escritura a modificar


            //    string estaseleccionado;
            //    System.Data.DataRowView renglon = (DataRowView)dgEscrituras.Items[i];
            //    estaseleccionado = renglon.Row.ItemArray[0].ToString();
            //    clave_escritura = renglon.Row.ItemArray[1].ToString();
            //    if (estaseleccionado == "1")
            //    {
            //        //clave_escritura = renglon.Row.ItemArray[1].ToString();
            //        estaseleccionado = renglon.Row.ItemArray[14].ToString();

            //        if (estaseleccionado == "0" || estaseleccionado ==null)
            //        {
            //            //mensaje algunos candidatos no tienen aun definida la plantilla a usar
            //            MessageBox.Show("Favor de verificar antes de intentar imprimmir, algunos candidatos aun no tienen definido el número de finca...", "Advertencia!");
            //            fallo = true;
            //            i = dgEscrituras.Items.Count + 2;
            //        }
            //    }

            //}

            return fallo;
        }

        public void cargarFirmas()
        {
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();

                SqlConnection con = new SqlConnection();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();


              //  string str = "select  top(1)  DirectorJuridico, Gestor,Testigo1,Testigo2,DatosGestor,CuartaClausula ";
                string str = "select  top(1)  DirectorJuridico, Gestor,Testigo1,Testigo2,PersonalidadJuridica ";
                str = str + " FROM  version";
                cmd.CommandText = str;
                ad.SelectCommand = cmd;                
                cmd.Connection = con;
                cmd.CommandTimeout = 0;
                DataSet ds = new DataSet();
                ad.Fill(ds);                
                System.Data.DataRowView renglon;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    listviewEscrituras.ItemsSource = ds.Tables[0].DefaultView;
                    con.Close();
                    renglon = (System.Data.DataRowView)listviewEscrituras.Items[0];
                    strDirectorJuridico = renglon.Row.ItemArray[0].ToString();
                    strGestor = renglon.Row.ItemArray[1].ToString();
                    strTestigo1 = renglon.Row.ItemArray[2].ToString();
                    strTestigo2 = renglon.Row.ItemArray[3].ToString();
                    strPerDirJuridico = renglon.Row.ItemArray[4].ToString();
                    //strDatosGestor = renglon.Row.ItemArray[4].ToString();
                    //strCuartaCalusula = renglon.Row.ItemArray[5].ToString();

                }
                else
                {
                    strDirectorJuridico = "";
                    strGestor = "";
                    strTestigo1= "";
                    strTestigo2 = "";
                    strPerDirJuridico = ""; 
                    //strDatosGestor="";
                    //strCuartaCalusula = "";

                }

            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }
        
        private void cmd_Imprimir_Click(object sender, RoutedEventArgs e)
        {
            entro = false;
           
            if (validacion_previa())
            {
                // detener
                return;
            }
          

            int i;
            System.Data.DataRowView renglon=null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            if (imprimir == true)
            {
                for (i = 0; i < dgEscrituras.Items.Count-1; i++)
                {
                    // buscar la clave de la escritura a modificar
                    try
                    {
                        renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
                    }
                    catch { //MessageBox.Show("No se ha seleccioado ningun registro"); 
                    }
                    estaseleccionado = renglon.Row.ItemArray[0].ToString();
                    clave_escritura = renglon.Row.ItemArray[1].ToString();

                    if (estaseleccionado == "1")
                    {
                        entro = true;
                        SqlConnection con = new SqlConnection();

                        SqlCommand cmd = new SqlCommand();

                        String str;

                        con.ConnectionString = cadenaConexion;

                        cmd.Connection = con;

                        SqlDataAdapter ad = new SqlDataAdapter();
  
                       cmd.CommandText = "SP_BuscaDatosEscrituras";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new SqlParameter("NumEscritura", clave_escritura));
                        ad.SelectCommand = cmd;
                        //cargarlos en un listview temporal
                        DataSet ds = new DataSet();

                        try
                        {
                           ad.Fill(ds);
                           listViewPuente.DataContext = ds.Tables[0].DefaultView;
                           con.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error",MessageBoxButton.OK,MessageBoxImage.Error);
                            return;
                        }
                        fileName = renglon.Row.ItemArray[8].ToString();                      
                      
                        cargarFirmas();                       
                        //borrar el archivo de copia antes de tratar de generar uno nuevo
                        try
                        {
                            TerminarProceso();
                            File.Delete(fileName + claveUsuario.ToString());

                        }
                        catch (Exception ex)

                        { MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error",MessageBoxButton.OK,MessageBoxImage.Error); }

                        //abrir el archivo de la plantilla
                        try
                        {
                            File.Copy(fileName, fileName + claveUsuario.ToString());
                        }
                      catch (Exception error)
                                          {
                                            MessageBox.Show(error.Message, "Error ",MessageBoxButton.OK,MessageBoxImage.Error);
                                            return;
                                         }

                        filename = fileName + claveUsuario.ToString();

                        ac = new Microsoft.Office.Interop.Word.ApplicationClass();
                        app = ac.Application;

                        document = app.Documents.OpenOld(ref filename, ref missingValue, ref missingValue,
                                                ref missingValue, ref missingValue, ref missingValue,
                                                ref missingValue, ref missingValue, ref missingValue, ref missingValue);

                        object myTrue = true; // Print in background
                        object myFalse = false;



                        // I'm setting all of the alerts to be off as I am trying to get
                        // this to print in the background
                        app.DisplayAlerts = Microsoft.Office.Interop.Word.WdAlertLevel.wdAlertsNone;

                        document.Activate();

                        //reemplazar los datos desde el listview hacia los VC del documento
                     try
                       {

                      

                            renglon = (System.Data.DataRowView)listViewPuente.Items[0];

                         
                         // =================ANTECEDENTES=====================================

                            
                            intTipoEscritura = Convert.ToInt32(renglon.Row.ItemArray[47].ToString());                        

                            //=================ANTECEDENTES=====================================
                            //DECRETO1
                            RemplazaString("VCSL164", renglon.Row.ItemArray[27].ToString());

                            //DECRETO2
                            RemplazaString("VCSL165", renglon.Row.ItemArray[28].ToString());

                            //PLAN,PLANO
                            RemplazaString("VCSL166", renglon.Row.ItemArray[30].ToString());

                            //EV-CION
                            RemplazaString("VCSL168", renglon.Row.ItemArray[31].ToString());
                            //=========================PRECIO==================================

                            //PRECIO
                            RemplazaString("VCSL167", renglon.Row.ItemArray[29].ToString());
                            // si se vendio, precio de venta

                      

                            // NOMBRE DEL SOLICITANTE EVALUA QUE TIPO DE ESCRITURA ES PARA CONCATENAR AL GESTOR 

                            //if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length)>1 && strGestor.Trim()!="")
                            //{
                                
                            //    string textoGestor = strGestor + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();
                            //    RemplazaString("VC08", textoGestor);
                            //}
                            //else { RemplazaString("VC08", renglon.Row.ItemArray[0].ToString()); }
                            

                            if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                            {
                                string textoGestor = "";
                               
                                if (renglon.Row.ItemArray[48].ToString().Length > 1)
                                {
                                   
                                  
                                    cargarEdoCivilGestor(renglon.Row.ItemArray[48].ToString());
                                    strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                    textoGestor = renglon.Row.ItemArray[48].ToString() + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();

                                }
                                else
                                {
                                    cargarEdoCivilGestor(strGestor);
                                    strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                    textoGestor = strGestor + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();
                                    RemplazaString("VC08", textoGestor);
                                }
                                RemplazaString("VC08", textoGestor);
                            }
                            else { RemplazaString("VC08", renglon.Row.ItemArray[0].ToString()); }




                            //// DIRECCION
                            //RemplazaString("VC12", renglon.Row.ItemArray[1].ToString());

                            // MUNICIPIO
                            RemplazaString("VCSL108", renglon.Row.ItemArray[12].ToString());

                            // NOMBRE OFICIAL DE LA COLONIA
                            RemplazaString("VCSL110", renglon.Row.ItemArray[2].ToString());
                            // SECCION
                            RemplazaString("VCSL171", renglon.Row.ItemArray[36].ToString());
                            // FILA
                            RemplazaString("VCSL172", renglon.Row.ItemArray[37].ToString());


                            //LOTE
                            RemplazaString("VCSL117", renglon.Row.ItemArray[3].ToString());

                            //MANZANA

                            RemplazaString("VCSL118", renglon.Row.ItemArray[4].ToString().Replace('@', Convert.ToChar(39)));

                            //SUPERFICIE
                         //   RemplazaString("VCSL119", String.Format("{0:######0.00}", renglon.Row.ItemArray[5]));
                            RemplazaString("VCSL119",  renglon.Row.ItemArray[5].ToString());
                            //NUMESCRITURA
                            RemplazaString("VCSL198", renglon.Row.ItemArray[6].ToString());

                      
                            //==========================================================================
                            //COLINDANTE 1
                            RemplazaString("VCSL122", renglon.Row.ItemArray[13].ToString());

                            //COLINDADNTE 2
                            RemplazaString("VCSL125", renglon.Row.ItemArray[14].ToString());

                            //COLINDADNTE 3
                            RemplazaString("VCSL128", renglon.Row.ItemArray[15].ToString());
                            

                            //COLINDANTE 4
                            RemplazaString("VCSL131", renglon.Row.ItemArray[16].ToString());

                            ////OCUPACION DEL SOLICITANTE
                            //RemplazaString("VC11", renglon.Row.ItemArray[17].ToString());

                            //FOLIO
                            RemplazaString("VC02", renglon.Row.ItemArray[18].ToString());

                            //FECHA
                            //System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day
                            RemplazaString("VC05", Convertidor.ConvertirDia(DateTime.Today.Day));
                            RemplazaString("VC06", Convertidor.ConvertirMes(DateTime.Today.Month));
                            RemplazaString("VC07", Convertidor.ConvertirLetra(DateTime.Today.Year.ToString(), false));

                            /////////////////////////////////////////////
                            // HORA
                            //string variable = Convertidor.convertirHoraLetra();
                            //RemplazaString("VC04", variable);

                            RemplazaString("VCSL135", renglon.Row.ItemArray[20].ToString());

                            //precio
                            //OOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOJJJJJJJJJJJJJJJJJJJJJJJJOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
                            // si se vendio, precio de venta

                            // RemplazaString("VC27", String.Format("{0:C}", renglon.Row.ItemArray[21]));
                            // RemplazaString("VC28", Convertidor.ConvertirLetra(renglon.Row.ItemArray[21].ToString(), true));

                            //OOOOOOOOOOOOOOOOOOOOOOOJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJJOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
                            // si se regularizo o dono, precio catastral
                            //RemplazaString("VC27", String.Format("{0:C}", renglon.Row.ItemArray[21]));
                            // RemplazaString("VC28", Convertidor.ConvertirLetra(renglon.Row.ItemArray[21].ToString(), true));

                            //ORIGINARIO DE 
                            //RemplazaString("VCSL100", renglon.Row.ItemArray[7].ToString() + ", " + renglon.Row.ItemArray[8].ToString());
                            //txtLugarNac.Text = renglon.Row.ItemArray[7].ToString();
                           
                             ////NACIONALIDAD
                            //RemplazaString("VCSL163", renglon.Row.ItemArray[26].ToString());

                            //CONTRATO
                            RemplazaString("VC01", renglon.Row.ItemArray[24].ToString());
                            numeroContrato = renglon.Row.ItemArray[24].ToString();
                        
                            //FINCA
                            RemplazaString("VCSL151", renglon.Row.ItemArray[23].ToString());

                            //CLAVE CATASTRAL
                            RemplazaString("VCSL161", renglon.Row.ItemArray[25].ToString());

                            


                            // ========================GENERAR CODIGO QR======================================
                            EncriptarQR(Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true));
                            object oBarcodeBookmark = "CodigoQR";
                            try
                            {
                                Microsoft.Office.Interop.Word.Range range = document.Bookmarks.get_Item(ref oBarcodeBookmark).Range;

                                //Copy the barcode image into Clipboard
                                Clipboard.SetDataObject(bmp);

                                //Paste the barcode image
                                range.Paste();
                            }
                            catch { goto seguir; }
                        // =====================================================================================

                            // =====================================================================================
                        seguir:

                            //datos de escritura encriptados
                            RemplazaString("VCSL199", Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true));

         
                      

                            //oficio de autorizacion
                           // RemplazaString("VCSL169", renglon.Row.ItemArray[34].ToString());
                            //fecha de autorizacion
                            // RemplazaString("VCSL170", renglon.Row.ItemArray[35].ToString());
                            try
                            {
                                string diia = renglon.Row.ItemArray[35].ToString().Substring(0, 2);
                                string mees = renglon.Row.ItemArray[35].ToString().Substring(3, 2);
                                string añño = renglon.Row.ItemArray[35].ToString().Substring(6, 4);
                                RemplazaString("VCSL170", (diia + " DE " + Convertidor.ConvertirMes(Convert.ToInt16(mees)) + " DEL " + añño));
                            }
                            catch { RemplazaString("VCSL170", " "); }
                            
                           

                            if (Convert.ToDouble(renglon.Row.ItemArray[21].ToString()) <= Convert.ToDouble("0.00"))
                            {
                                RemplazaString("VC27", costofijo);
                                RemplazaString("VC28", Convertidor.ConvertirLetra(costofijo, true));
                            }
                            else
                            {
                                RemplazaString("VC27", String.Format("{0:C}", renglon.Row.ItemArray[21]));
                                RemplazaString("VC28", Convertidor.ConvertirLetra(renglon.Row.ItemArray[21].ToString(), true));
                            }

                            // =================================================================================


                            //REMPLAZA NOMBRE DEL SOLICITANTE
                            RemplazaString("VCSL173", renglon.Row.ItemArray[38].ToString());
                   
                            RemplazaString("VCSL175", renglon.Row.ItemArray[40].ToString()); //ADQUIRIENTE
                      

                            if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                            {

                                RemplazaString("VCSL176", strCuartaCalusula); //CUARTA
                            }
                            else {   RemplazaString("VCSL176", ""); //CUARTA 
                            }
                        

                            RemplazaString("VCSL178", renglon.Row.ItemArray[42].ToString()); //COL1
                            RemplazaString("VCSL179", renglon.Row.ItemArray[43].ToString()); //COL2
                            RemplazaString("VCSL180", renglon.Row.ItemArray[44].ToString()); //COL3
                            RemplazaString("VCSL181", renglon.Row.ItemArray[45].ToString()); //COL4

                            RemplazaString("VCSL182", renglon.Row.ItemArray[46].ToString()); //ACTA CONSTITITIVA

                         
                          
                        
                            ////ETIQUETA GESTOR ANTES, AHORA EL GESTOR SERA QUIEN DI VOBO
                            //if (intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3)
                            //{
                            //    RemplazaString("VCSL174", strGestor); //GESTOR_NOMBRE
                            //    if (strGestor.Length > 0 && strGestor != "")
                            //    {
                            //        RemplazaString("VCSL177", "GESTOR"); //GESTOR
                            //    }
                            //    else {RemplazaString("VCSL177", ""); //GESTOR
                            //    }
                           
                            //}
                            //else
                            //{
                            //    RemplazaString("VCSL174", renglon.Row.ItemArray[38].ToString()); //GESTOR_NOMBRE
                            //     RemplazaString("VCSL177", ""); //GESTOR
                            //}


                           //ETIQUETA GESTOR
                        if (intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3)
                        {

                            
                                if (renglon.Row.ItemArray[48].ToString().Length > 1)
                                {
                                    RemplazaString("VCSL174", renglon.Row.ItemArray[48].ToString()); //GESTOR_NOMBRE
                                    RemplazaString("VCSL177", "GESTOR"); //GESTOR
                                }
                                else
                                {
                                        RemplazaString("VCSL174", strGestor); //GESTOR_NOMBRE
                                        if (strGestor.Length > 0 && strGestor != "")
                                       {
                                           RemplazaString("VCSL177", "GESTOR"); //GESTOR
                                        }
                                       else {RemplazaString("VCSL177", ""); //GESTOR
                                        }
                                }
                            

                        }
                        else
                        {
                            RemplazaString("VCSL174", renglon.Row.ItemArray[38].ToString()); //GESTOR_NOMBRE
                             RemplazaString("VCSL177", ""); //GESTOR
                        }





      
                            RemplazaString("VCSL183" ,strDirectorJuridico); //DIRECTOR JURIDICO                     
                            RemplazaString("VCSL184", strTestigo1); //TESTIGO1
                            RemplazaString("VCSL185", strTestigo2); //TESTIGO2

                            if (strPerDirJuridico.Contains("APODERADO"))
                            {
                                RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE APODERADO GENERAL DEL ITAVU");
                            }//PERSONALIAD DIR JURIDICO}
                            else if (strPerDirJuridico.Contains("DIRECTORA"))
                            {
                                RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                            }
                            else
                            {
                                RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                            }

                            RemplazaString("VCSL186", strPerDirJuridico); //PERSONALIAD DIR JURIDICO

                            if (strPerDirJuridico.Contains("APODERADO"))
                            {
                                RemplazaString("VCSL187", "APODERADO GENERAL DEL ITAVU");
                            }//PERSONALIAD DIR JURIDICO}
                            else if (strPerDirJuridico.Contains("DIRECTORA"))
                            {
                                RemplazaString("VCSL187", "DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                            }
                            else
                            {
                                RemplazaString("VCSL187", "DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                            }
                            //mandar a impresora el documento resultante

                            if (MessageBox.Show("¿Esta seguro de realizar la impresion?", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes)
                            {




                                this.app.ActiveDocument.PrintOut(true, false, Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintAllDocument,
                                Item: Microsoft.Office.Interop.Word.WdPrintOutItem.wdPrintDocumentContent, Copies: "2", Pages: "",
                                PageType: Microsoft.Office.Interop.Word.WdPrintOutPages.wdPrintAllPages, PrintToFile: false, Collate: true,
                                ManualDuplexPrint: false);
                              
                           


                                ClsSeguimiento.idaccion = Tipo_Accion.Impresion_Escritura;
                                ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);
                            //  document.Close(ref missingValue, ref missingValue, ref missingValue);

                                // Make sure all of the documents are gone from the queue
                                while (app.BackgroundPrintingStatus > 0)
                                {
                                    System.Threading.Thread.Sleep(350);
                                }
                                ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue); 
                             //   app.Quit(ref missingValue, ref missingValue, ref missingValue);

                               

                                try
                                {
                                     //copia a ruta.
                                    string fileName2 = "I" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + "_"+numeroContrato;
                                    string destFile = System.IO.Path.Combine(targetPath, fileName2);
                                    File.Copy(fileName + (claveUsuario.ToString()), destFile, true);
                                
                                    File.Delete(fileName + (claveUsuario.ToString()));
                                }
                                            catch (Exception error)
                                          {
                                             MessageBox.Show(error.Message, "Error ",MessageBoxButton.OK,MessageBoxImage.Error);
                                             return;
                                          }

                                //actualizar el valor de la escritura y marcarla como impresa
                                        con = new SqlConnection();
                                cmd = new SqlCommand();

                                con.ConnectionString = cadenaConexion;

                                cmd.Connection = con;
                                cmd.CommandTimeout = 0;
                                //Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ??? 
                                if (renglon.Row.ItemArray[48].ToString().Length > 1)
                                {
                                    str = " update MovEscrituras set escimp = 1 ,FechaUltimaMod=getdate(),Enviar=1, fechaimpresion = '" + fechamodificacion + "',NomDirJuridico='" + strDirectorJuridico + "',PersonalidadJuridica='" + strPerDirJuridico + "',IdEmpModifica=" + claveUsuario + " where Cancelado=0 and  numescritura = '" + clave_escritura + "' ";

                                }
                                else 
                                {
                                    str = " update MovEscrituras set escimp = 1 ,FechaUltimaMod=getdate(),Enviar=1, fechaimpresion = '" + fechamodificacion + "', Gestor = '" + strGestor + "',NomDirJuridico='" + strDirectorJuridico + "',PersonalidadJuridica='" + strPerDirJuridico + "',IdEmpModifica=" + claveUsuario + " where Cancelado=0 and  numescritura = '" + clave_escritura + "' ";
                                }

                                cmd.CommandText = str;
                                con.Open();
                                if (cmd.ExecuteNonQuery() == 1)
                                {
                                    MessageBox.Show("Documento Impreso", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                                        // Registrarmos que la escritura fue impresa en logOperaciones
                                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','MovEscrituras','" + numeroContrato + "','Impresión de escritura', 'NumEsc:" + clave_escritura + "')";
                                        cmd.CommandText = str;
                                        cmd.ExecuteNonQuery();
                                        con.Close();
                                    }
                                    catch { }

                                    //registrar en seguimiento la operacion de impresion de la escritura

                                    ClsSeguimiento.idelemento = clave_escritura;
                                    ClsSeguimiento.idaccion = Tipo_Accion.Impresion_Escritura;
                                    ClsSeguimiento.idoperador = claveUsuario;
                                    ClsSeguimiento.fechaoperacion = DateTime.Now;
                                    ClsSeguimiento.fecharegistro = DateTime.Now;
                                    ClsSeguimiento.cantidadoperacion = 0;
                                    ClsSeguimiento.soporte_sustento = "";
                                    ClsSeguimiento.observaciones = "";
                                    ClsSeguimiento.estatus = "A";
                                    ClsSeguimiento.Guarda_Seguimiento();
                                    ClsSeguimiento.InsertarRegistro(clave_escritura);
                                }
                                ///
                            }
                            else
                            {
                               ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);
                               // document.Close(ref missingValue, ref missingValue, ref missingValue);

                                // Make sure all of the documents are gone from the queue
                                while (app.BackgroundPrintingStatus > 0)
                                {
                                    System.Threading.Thread.Sleep(250);
                                }
                                ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue);
                              //  app.Quit(ref missingValue, ref missingValue, ref missingValue);

                                try
                                {
                                    File.Delete(fileName + (claveUsuario.ToString()));
                                }
                               catch (Exception error)
                                         {
                                             MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                                             return;
                                          }
                                       
                                return;
                            }

                     }
                      catch(Exception error)
                     {
                         MessageBox.Show(error.Message, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

                        }


                    }
                   
                }
                 if (entro == false)
                {
                    MessageBox.Show("No se ha seleccionado ningun registro","Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }


                // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion
                Cargar_Grid("0");
            }
            else
            {
                ReimpresionEscritura ventana = new ReimpresionEscritura();
                ventana.Owner = this;
                ventana.ShowDialog();

            }
        }

        public void RemplazaString(string variable, string valor)
        {

            if (valor.Length > 201)
            {
                int j = 0;
                string caracteres = "";
                for (int i = 1; i <= (valor.Length / 200); i++)
                {
                    caracteres = valor.Substring((j), 200);

                    REMPLAZA(variable, caracteres + variable);
                    j = j + 200;

                }

                if (j < valor.Length)
                {
                    caracteres = valor.Substring((j), (valor.Length % 200 - 1) + 1);
                    REMPLAZA(variable, caracteres);
                }

                if (j == valor.Length)
                {
                    REMPLAZA(variable, "");
                }
                //REMPLAZA(variable, caracteres);

            }
            else
            {
                REMPLAZA(variable, valor);
            }


        }

        private void REMPLAZA(string variable, string valor)
        {
            // Loop through the StoryRanges (sections of the Word doc)
            foreach (Microsoft.Office.Interop.Word.Range tmpRange in document.StoryRanges)
            {

                // Set the text to find and replace
                tmpRange.Find.Text = variable;
                tmpRange.Find.Replacement.Text = valor;



                // Set the Find.Wrap property to continue (so it doesn't
                // prompt the user or stop when it hits the end of
                // the section)
                tmpRange.Find.Wrap = Microsoft.Office.Interop.Word.WdFindWrap.wdFindContinue;

                // Declare an object to pass as a parameter that sets
                // the Replace parameter to the "wdReplaceAll" enum
                object replaceAll = Microsoft.Office.Interop.Word.WdReplace.wdReplaceAll;

                // Execute the Find and Replace -- notice that the
                // 11th parameter is the "replaceAll" enum object
                tmpRange.Find.Execute(ref missingValue, ref missingValue, ref missingValue,
                    ref missingValue, ref missingValue, ref missingValue, ref missingValue,
                    ref missingValue, ref missingValue, ref missingValue, ref replaceAll,
                    ref missingValue, ref missingValue, ref missingValue, ref missingValue);
            }

        }

        private void cmd_Revisar_Click(object sender, RoutedEventArgs e)
        {
            // llamar a la pantalla para localizar los archivos de plantillas y asociarlos a las colonias y/o lotes
            AsociaPlantillas ventanaplantillas;
            ventanaplantillas = new AsociaPlantillas();
            ventanaplantillas.Owner = this;
            ventanaplantillas.claveUsuario = claveUsuario;
            ventanaplantillas.Show();

            this.Hide();

        }

        public void Cargar_GridReimpresion(string elegidos)
        {

            // en base al tipo de usuario cargar los datos en el grid 
            // solo los que estan pendientes de aprobar o rechazar


            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;
            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            str = "SELECT distinct " + elegidos + " as elegido, MovEscrituras.NumEscritura, DELEGACIONES.Delegacion, MUNICIPIOS.Municipio,CatColonia.Colonia, LOTES.Manzana, Lotes.Lote, ISNULL(solicitantes.Nombre,'') ";
            str = str + " + ' ' + ISNULL(solicitantes.Paterno,'') + ' ' + isnull(solicitantes.Materno,'') AS Persona, ";
          ///  str = str + " isnull(catcolonia.plantilladeescritura, '') as plantilladeescritura,";
    
            // str = str + ", (SELECT TOP (1)soporte_sustento  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as Oficio, ";
            // str = str + " (SELECT TOP (1) Convert(Varchar,fecharegistro,103)  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as FechaAutorizacion ";

            str = str + " CASE WHEN (Antecedentes.PlantilladeEscritura IS not NULL OR Antecedentes.PlantilladeEscritura!='') ";
            str = str + "THEN  Antecedentes.PlantilladeEscritura ELSE catcolonia.plantilladeescritura END AS plantilladeescritura, ";
            str = str + "isnull(catcolonia.nombre_oficial, '') as nom_oficial_col , FechaImpresion, Contratos.NumContrato,Lotes.Seccion, Lotes.Fila, Lotes.Finca  ";

            str = str + " FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion AND solicitudes.IdPrograma = contratos.IdPrograma AND  ";
            str = str + " solicitudes.Folio = contratos.Folio INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante ";
            str = str + " INNER JOIN   Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS ";
            str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion";
            str = str + " INNER JOIN MovEscrituras ON contratos.IdLote = MovEscrituras.idlote  and MovEscrituras.NumEscritura=Lotes.NumEscritura INNER JOIN CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio ";
            str = str + "  inner join Antecedentes on Antecedentes.idlote= lotes.idLote  ";
            if (permiso_imprimir == false && permiso_reimprimir == true)
                  {
                      str = str + " INNER JOIN seguimiento on seguimiento.idelemento =Movescrituras.numescritura";
                      str = str + " inner join PRIVILEGIOS on PRIVILEGIOS.IdPersonal=Seguimiento.IdOperador ";
                    
                      str = str + " WHERE CONTRATOS.Cancelado = 0  and  MovEscrituras.fechacaptura >= '20120514'  and MovEscrituras.aprobdel=1 and MovEscrituras.aprobtec=1 and MovEscrituras.aprobfin=1 and  MovEscrituras.aprobjur=1 and  (MovEscrituras.escimp is null or MovEscrituras.escimp=0) ";
                      str = str + " AND (MovEscrituras.FechaImpresion<>'' AND  MovEscrituras.escimp  IS not null) ";
                      str = str + " AND (Seguimiento.IdConsecutivo)=(select Max(seguimiento.IdConsecutivo) from Seguimiento  where  seguimiento.idelemento=MovEscrituras.NumEscritura) ";
                      str = str + " and ((PRIVILEGIOS.IdActividad=78 and PRIVILEGIOS.IdPersonal=" + claveUsuario + ") or PRIVILEGIOS.IdActividad=89  or PRIVILEGIOS.IdActividad=84)";
                      //str = str + " and (PRIVILEGIOS.IdActividad=78 or  PRIVILEGIOS.IdActividad=76) "; ;               
                      str = str + " ORDER BY DELEGACIONES.DELEGACION, MUNICIPIOS.MUNICIPIO, CATCOLONIA.COLONIA,LOTES.MANZANA, LOTES.LOTE ";


                   }
            else
            {
                str = str + " WHERE MovEscrituras.Cancelado = 0 and CONTRATOS.Cancelado = 0  and  MovEscrituras.fechacaptura >= '20120514'  and MovEscrituras.aprobdel=1 and MovEscrituras.aprobtec=1 and MovEscrituras.aprobfin=1 and  MovEscrituras.aprobjur=1 and  (MovEscrituras.escimp is null or MovEscrituras.escimp=0) ";
                str = str + " AND (MovEscrituras.FechaImpresion<>'' AND  MovEscrituras.escimp  IS not null) ORDER BY DELEGACIONES.DELEGACION, MUNICIPIOS.MUNICIPIO, CATCOLONIA.COLONIA,LOTES.MANZANA, LOTES.LOTE  ";
            }

           
          

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            DataSet ds = new DataSet();
            ad.Fill(ds);
            dgEscrituras.DataContext = ds.Tables[0].DefaultView;
            lblcantidad.Content = ds.Tables[0].Rows.Count.ToString();

            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();                
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','Varias','-','Visualizó lista de escrituras a reimprimir',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }



        }

        //public void Cargar_GridReimpresion(string elegidos)
        //{

        //    // en base al tipo de usuario cargar los datos en el grid 
        //    // solo los que estan pendientes de aprobar o rechazar


        //    SqlConnection con = new SqlConnection();

        //    SqlDataAdapter ad = new SqlDataAdapter();

        //    SqlCommand cmd = new SqlCommand();

        //    String str;
        //    con.ConnectionString = cadenaConexion;

        //    cmd.Connection = con;

        //    str = "SELECT      " + elegidos + " as elegido, MovEscrituras.NumEscritura, DELEGACIONES.Delegacion, MUNICIPIOS.Municipio,CatColonia.Colonia, contratos.Manzana, contratos.Lote, ISNULL(solicitantes.Nombre,'') ";
        //    str = str + " + ' ' + ISNULL(solicitantes.Paterno,'') + ' ' + isnull(solicitantes.Materno,'') AS Persona, ";
        //    //str = str + "isnull(catcolonia.plantilladeescritura, '') as plantilladeescritura," 
        //    str = str + " CASE WHEN (Catcolonia.plantilladeescritura IS NULL or catcolonia.plantilladeescritura='') THEN Antecedentes.plantilladeescritura ELSE catcolonia.plantilladeescritura end as plantilladeescritura,";
        //    str = str +"  isnull(catcolonia.nombre_oficial, '') as nom_oficial_col , FechaImpresion, Contratos.NumContrato,Lotes.Seccion, Lotes.Fila  ";
        //   // str = str + ", (SELECT TOP (1)soporte_sustento  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as Oficio, ";
        //   // str = str + " (SELECT TOP (1) Convert(Varchar,fecharegistro,103)  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as FechaAutorizacion ";
            
        //    str = str + " FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion AND solicitudes.IdPrograma = contratos.IdPrograma AND  ";
        //    str = str + " solicitudes.Folio = contratos.Folio INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante ";
        //    str = str + " INNER JOIN   Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS ";
        //    str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion";
        //    str = str + " INNER JOIN MovEscrituras ON contratos.IdLote = MovEscrituras.idlote INNER JOIN CatColonia ON contratos.IdMunicipioL = CatColonia.IdMunicipio AND contratos.IdColoniaL = CatColonia.IdColonia ";
        //    str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio  inner join Antecedentes on Antecedentes.idlote=Lotes.idlote";
        //    str = str + " INNER JOIN seguimiento on seguimiento.idelemento =Movescrituras.numescritura";
        //    str = str + " inner join PRIVILEGIOS on PRIVILEGIOS.IdPersonal=Seguimiento.IdOperador ";
        //    str = str + " WHERE CONTRATOS.Cancelado = 0  and  MovEscrituras.fechacaptura >= '20120514'  and MovEscrituras.aprobdel=1 and MovEscrituras.aprobtec=1 and MovEscrituras.aprobfin=1 and  MovEscrituras.aprobjur=1 and  (MovEscrituras.escimp is null or MovEscrituras.escimp=0) ";
        //    str = str + " AND (MovEscrituras.FechaImpresion<>'' AND  MovEscrituras.escimp  IS not null) ";
        //    str = str + " AND (Seguimiento.IdConsecutivo)=(select Max(seguimiento.IdConsecutivo) from Seguimiento  where  seguimiento.idelemento=MovEscrituras.NumEscritura) ";
        //    if (permiso_imprimir == false && permiso_reimprimir == true)
        //    {
        //        str = str + " and PRIVILEGIOS.IdActividad=78 and PRIVILEGIOS.IdPersonal=" + claveUsuario;


        //    }
        //    if (permiso_revisar==true)
        //    {
        //      //  str = str + " and PRIVILEGIOS.IdActividad=78 ";
        //      //  str = str + " and PRIVILEGIOS.IdActividad=87 ";

        //    }
        //    else
        //    {
        //        str = str + " and PRIVILEGIOS.IdActividad=87 ";
        //    }
        //         str = str + " ORDER BY DELEGACIONES.DELEGACION, MUNICIPIOS.MUNICIPIO, CATCOLONIA.COLONIA,LOTES.MANZANA, LOTES.LOTE ";
        //    cmd.CommandText = str;

        //    ad.SelectCommand = cmd;

        //    con.ConnectionString = cadenaConexion;

        //    cmd.Connection = con;

        //    DataSet ds = new DataSet();

        //    ad.Fill(ds);

        //    dgEscrituras.DataContext = ds.Tables[0].DefaultView;

        //    lblcantidad.Content = ds.Tables[0].Rows.Count.ToString();





        //}
      

        public void Cargar_Grid(string elegidos)
        {
            SqlConnection con = new SqlConnection();

            SqlDataAdapter ad = new SqlDataAdapter();

            SqlCommand cmd = new SqlCommand();

            String str;
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;

            str = "SELECT     " + elegidos + " as elegido, MovEscrituras.NumEscritura, DELEGACIONES.Delegacion, MUNICIPIOS.Municipio,CatColonia.Colonia, REPLACE(Lotes.manzana,'@','''') AS Manzana, lotes.Lote, ISNULL(solicitantes.Nombre,'') ";
            str = str + " + ' ' + ISNULL(solicitantes.Paterno,'') + ' ' + isnull(solicitantes.Materno,'') AS Persona,";
           // str = str + "isnull(catcolonia.plantilladeescritura, '') as plantilladeescritura,";            
           // str = str + " CASE WHEN (Catcolonia.plantilladeescritura IS NULL or catcolonia.plantilladeescritura='') THEN Antecedentes.plantilladeescritura ELSE catcolonia.plantilladeescritura end as plantilladeescritura,";
            str = str + " CASE WHEN (Antecedentes.PlantilladeEscritura IS not NULL OR Antecedentes.PlantilladeEscritura!='') ";
            str = str + "THEN  Antecedentes.PlantilladeEscritura ELSE catcolonia.plantilladeescritura END AS plantilladeescritura, ";
            str = str + "isnull(catcolonia.nombre_oficial, '') as nom_oficial_col , FechaImpresion, Contratos.NumContrato,Lotes.Seccion, Lotes.Fila, Lotes.Finca  ";
            // str = str +  ", (SELECT TOP(1) soporte_sustento  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as Oficio, ";
           //str = str + " (SELECT TOP(1)Convert(Varchar,fecharegistro,103)  from seguimiento where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91 AND seguimiento.IdConsecutivo=(SELECT MAX(IdConsecutivo) FROM SEGUIMIENTO where  seguimiento.idelemento=MovEscrituras.NumEscritura and seguimiento.IdAccion=91))as FechaAutorizacion ";
            str = str + " FROM  solicitudes INNER JOIN  contratos ON solicitudes.IdDelegacion = contratos.IdDelegacion AND solicitudes.IdPrograma = contratos.IdPrograma AND  ";
            str = str + " solicitudes.Folio = contratos.Folio INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante ";
            str = str + " INNER JOIN   Lotes ON  contratos.IdLote = Lotes.idLote  AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS ";
            str = str + " INNER JOIN DELEGACIONES ON solicitudes.IdDelegacion = DELEGACIONES.IdDelegacion AND contratos.IdDelegacion = DELEGACIONES.IdDelegacion";
            str = str + " INNER JOIN MovEscrituras ON contratos.IdLote = MovEscrituras.idlote and MovEscrituras.NumEscritura = Lotes.NumEscritura INNER JOIN CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";
            str = str + " INNER JOIN MUNICIPIOS ON CatColonia.IdMunicipio = MUNICIPIOS.IdMunicipio  inner join Antecedentes on Antecedentes.idlote=Lotes.idlote";

            str = str + " WHERE CONTRATOS.Cancelado = 0 and MovEscrituras.Cancelado = 0 and MovEscrituras.fechacaptura >= '20120514'  and MovEscrituras.aprobdel=1 and MovEscrituras.aprobtec=1 and MovEscrituras.aprobfin=1 and  MovEscrituras.aprobjur=1 and  (MovEscrituras.escimp is null or MovEscrituras.escimp=0) ";
            str = str + " AND (MovEscrituras.FechaImpresion='' OR MovEscrituras.FechaImpresion  IS  null) ORDER BY DELEGACIONES.DELEGACION, MUNICIPIOS.MUNICIPIO, CATCOLONIA.COLONIA,LOTES.MANZANA, LOTES.LOTE ";

            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            DataSet ds = new DataSet();

            ad.Fill(ds);

            dgEscrituras.DataContext = ds.Tables[0].DefaultView;
            lblcantidad.Content = ds.Tables[0].Rows.Count.ToString();


        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cmdRechazar.IsEnabled = false; 
            ObtenerFecha();

            int clave_permiso;

            //para determinar el grupo de privilegios que tiene el usuario

            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            SqlDataReader lectura;

            String str;
            str = "SELECT  idactividad from privilegios where idpersonal = " + claveUsuario+" and IdEstatus=0";

            cmd.CommandText = str;

            con.ConnectionString = cadenaConexion;

            cmd.Connection = con;

            con.Open();

            lectura = cmd.ExecuteReader();


            cmd_Imprimir.IsEnabled = false;
            cmd_Revisar.IsEnabled = false;
            cmd_PruebaImpresion.IsEnabled = false;



            bool continuar;


            continuar = lectura.HasRows;

            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);




                    switch (clave_permiso)
                    {
                        case 66:
                            //cmd_Imprimir.IsEnabled = true;
                            permiso_imprimir = true;
                            break;
                            case 73:
                            //cmd_Imprimir.IsEnabled = true;
                           cmdRechazar.IsEnabled=true;;
                            break;
                        case 77:
                           // cmd_Revisar.IsEnabled = true;
                            permiso_revisar = true;
                            break;
                        case 78:
                            //cmd_Imprimir.IsEnabled = true;
                            permiso_reimprimir=true;
                            break;
                      
                        case 83:
                            cmd_PruebaImpresion.IsEnabled = true;
                            
                            break;
                        default:
                            break;

                    }

                }
                else
                {
                    continuar = false;
                    break;
                }
            }

            con.Close();


            chk_todos_Unchecked(sender, e);

            if (permiso_imprimir == true && permiso_reimprimir == true)
            {
                cboxOpcion.SelectedIndex = 0;
                cboxOpcion.IsEnabled = true;
                cmd_Imprimir.IsEnabled = true;
                cmd_Revisar.IsEnabled = true;
                cmd_PruebaImpresion.IsEnabled = true;
            }
            else if (permiso_imprimir == false && permiso_reimprimir == true && permiso_revisar == true)
            {
                cboxOpcion.SelectedIndex = 0;
                cboxOpcion.IsEnabled = true;
               cmd_Imprimir.IsEnabled = false;
               cmd_Revisar.IsEnabled = true;
          
            }
            

            //else if (permiso_reimprimir == true)
            //{
            //    cboxOpcion.SelectedIndex = 1;
            //    cboxOpcion.IsEnabled = false;
            //    cmd_Imprimir.IsEnabled = true;

            //}
             if (permiso_revisar == true)
            {
                cboxOpcion.SelectedIndex = 0;                
                cmd_Revisar.IsEnabled = true;
                cmd_PruebaImpresion.IsEnabled = true;

            }
            //else
            //{
            //   cboxOpcion.SelectedIndex = 0;
            //    cboxOpcion.IsEnabled = true;
            //}


            try
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','Varias','','Accesó a la ventana de impresión ',NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }


            

        }

        private void cmd_Regresar_Click(object sender, RoutedEventArgs e)
        {
            this.Owner.Visibility = Visibility.Visible;
            this.Close();
        }

        private void chk_todos_Checked(object sender, RoutedEventArgs e)
        {

            if (cboxOpcion.SelectedIndex == 0)
            {
                Cargar_Grid("1");
            }

            else if (cboxOpcion.SelectedIndex == 1)
            {
                Cargar_GridReimpresion("1");
            }


        }

        private void chk_todos_Unchecked(object sender, RoutedEventArgs e)
        {
            if (cboxOpcion.SelectedIndex == 0)
            {
                Cargar_Grid("0");
            }

            else if (cboxOpcion.SelectedIndex == 1)
            {
                Cargar_GridReimpresion("0");
            }


        }

        public void Reimprimir()
        {
            if (validacion_previa())
            {
                // detener
                return;
            }


            int i;
            System.Data.DataRowView renglon=null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEscrituras.Items.Count-1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
                }
               catch (Exception error)
                {
                   MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                   return;
                }
                                       
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();

                if (estaseleccionado == "1")
                {
                    entro = true;
                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    con.ConnectionString = cadenaConexion;
                    cmd.Connection = con;
                    con.Open();
                    SqlDataAdapter ad = new SqlDataAdapter();
                   // cmd.CommandText = "SP_BuscaDatosEscrituras";
                    cmd.CommandText = "SP_BuscaDatosEscrituras";
                   // cmd.CommandText = "SP_DatosEscrituras";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@NumEscritura", clave_escritura));
                    cmd.CommandTimeout = 0;
                    ad.SelectCommand = cmd;


                    //cargarlos en un listview temporal


                    DataSet ds = new DataSet();

                    try
                    {

                        ad.Fill(ds);

                        listViewPuente.DataContext = ds.Tables[0].DefaultView;


                        con.Close();
                    }
                    catch (Exception ex)
                    {

                        //
                        MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;

                    }


                    //ubicar cual es la plantilla definida
                    cargarFirmas();

                    fileName = renglon.Row.ItemArray[8].ToString();


                    //borrar el archivo de copia antes de tratar de generar uno nuevo
                    try
                    {
                        TerminarProceso();
                        File.Delete(fileName + claveUsuario.ToString());

                    }
                   catch (Exception error)
                                         {
                                             MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                                              return;
                                        }
                                       


                    //abrir el archivo de la plantilla
                    try
                    {
                        File.Copy(fileName, fileName + claveUsuario.ToString());

                        filename = fileName + claveUsuario.ToString();

                    }catch (Exception error)
                     {
                         MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                         return;
                       }
                                       



                    ac = new Microsoft.Office.Interop.Word.ApplicationClass();
                    app = ac.Application;

                    document = app.Documents.OpenOld(ref filename, ref missingValue, ref missingValue,
                                            ref missingValue, ref missingValue, ref missingValue,
                                            ref missingValue, ref missingValue, ref missingValue, ref missingValue);

                    object myTrue = true; // Print in background
                    object myFalse = false;

                    // I'm setting all of the alerts to be off as I am trying to get
                    // this to print in the background
                    app.DisplayAlerts = Microsoft.Office.Interop.Word.WdAlertLevel.wdAlertsNone;





                    document.Activate();



                    //reemplazar los datos desde el listview hacia los VC del documento


                    try
                    {

                        renglon = (System.Data.DataRowView)listViewPuente.Items[0];


                        // =================ANTECEDENTES=====================================


                        intTipoEscritura = Convert.ToInt32(renglon.Row.ItemArray[47].ToString());

                        //=================ANTECEDENTES=====================================
                        //DECRETO1
                        RemplazaString("VCSL164", renglon.Row.ItemArray[27].ToString());

                        //DECRETO2
                        RemplazaString("VCSL165", renglon.Row.ItemArray[28].ToString());

                        //PLAN,PLANO
                        RemplazaString("VCSL166", renglon.Row.ItemArray[30].ToString());

                        //EV-CION
                        RemplazaString("VCSL168", renglon.Row.ItemArray[31].ToString());
                        //=========================PRECIO==================================

                        //PRECIO
                        RemplazaString("VCSL167", renglon.Row.ItemArray[29].ToString());
                        // si se vendio, precio de venta



                        // NOMBRE DEL SOLICITANTE EVALUA QUE TIPO DE ESCRITURA ES PARA CONCATENAR AL GESTOR 

                        if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                        {
                            string textoGestor = "";

                            if (renglon.Row.ItemArray[48].ToString().Length > 1)
                            {
                                cargarEdoCivilGestor(renglon.Row.ItemArray[48].ToString());
                                strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                textoGestor = renglon.Row.ItemArray[48].ToString() + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();

                            }
                            else
                            {
                                cargarEdoCivilGestor(strGestor);
                                strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                textoGestor = strGestor + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();
                                RemplazaString("VC08", textoGestor);
                            }
                            RemplazaString("VC08", textoGestor);
                        }
                        else { RemplazaString("VC08", renglon.Row.ItemArray[0].ToString()); }

                        //renglon = (System.Data.DataRowView)listViewPuente.Items[0];

                        ////===================ANTECEDENTES====================================
                        ////DECRETO1
                        //RemplazaString("VCSL164", renglon.Row.ItemArray[27].ToString());

                        ////DECRETO2
                        //RemplazaString("VCSL165", renglon.Row.ItemArray[28].ToString());
                        ////PLAN,PLANO
                        //RemplazaString("VCSL166", renglon.Row.ItemArray[30].ToString());

                        ////====================PRECIO======================================
                        //RemplazaString("VCSL167", renglon.Row.ItemArray[29].ToString());
                        //// si se vendio, precio de venta

                      

                    

                        ////NOMBRE DEL SOLICITANTE
                        //RemplazaString("VC08", renglon.Row.ItemArray[0].ToString());

                        ////DIRECCION
                        //RemplazaString("VC12", renglon.Row.ItemArray[1].ToString());

                        //MUNICIPIO
                        RemplazaString("VCSL108", renglon.Row.ItemArray[12].ToString());

                        // NOMBRE OFICIAL DE LA COLONIA
                        RemplazaString("VCSL110", renglon.Row.ItemArray[2].ToString());
                       
                        // SECCION
                        RemplazaString("VCSL171", renglon.Row.ItemArray[36].ToString());
                       
                        // FILA
                        RemplazaString("VCSL172", renglon.Row.ItemArray[37].ToString());
                       
                        //LOTE
                        RemplazaString("VCSL117", renglon.Row.ItemArray[3].ToString());

                        //MANZANA
                        RemplazaString("VCSL118", renglon.Row.ItemArray[4].ToString().Replace('@', Convert.ToChar(39)));

                        //RemplazaString("VCSL118", renglon.Row.ItemArray[4].ToString());

                        //SUPERFICIE
                        //RemplazaString("VCSL119", String.Format("{0:######0.00}", renglon.Row.ItemArray[5]));                        
                        RemplazaString("VCSL119", renglon.Row.ItemArray[5].ToString());

                        //NUMESCRITURA
                        RemplazaString("VCSL198", renglon.Row.ItemArray[6].ToString());

                       

                        //COLINDANCIA 1
                        RemplazaString("VCSL122", renglon.Row.ItemArray[13].ToString());

                        //COLINDANCIA 2
                        RemplazaString("VCSL125", renglon.Row.ItemArray[14].ToString());

                        //COLINDANCIA 3

                        RemplazaString("VCSL128", renglon.Row.ItemArray[15].ToString());

                        //COLINDANCIA 4
                        RemplazaString("VCSL131", renglon.Row.ItemArray[16].ToString());

                        //COLINDANCIA 5
                        RemplazaString("VC11", renglon.Row.ItemArray[17].ToString());

                        //FOLIO
                        RemplazaString("VC02", renglon.Row.ItemArray[18].ToString());


                        //hORA
                        ///Hora
                        //string variable = Convertidor.convertirHoraLetra();                       
                        //RemplazaString("VC04", variable);


                        //FECHA
                        string dia = renglon.Row.ItemArray[33].ToString().Substring(0, 2);
                        string mes = renglon.Row.ItemArray[33].ToString().Substring(3, 2);
                        string año = renglon.Row.ItemArray[33].ToString().Substring(6, 4);

                        //System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day
                        RemplazaString("VC05", Convertidor.ConvertirDia(Convert.ToInt16(dia)));
                        RemplazaString("VC06", Convertidor.ConvertirMes(Convert.ToInt16(mes)));
                        RemplazaString("VC07", Convertidor.ConvertirLetra(año, false));

                        //DATOS FACULTATIVOS
                        RemplazaString("VCSL135", renglon.Row.ItemArray[20].ToString());

                        //CONTRATO
                        RemplazaString("VC01", renglon.Row.ItemArray[24].ToString());
                        numeroContrato = renglon.Row.ItemArray[24].ToString();

                        //ORIGINARIO DE
                        RemplazaString("VCSL100", renglon.Row.ItemArray[7].ToString() + ", " + renglon.Row.ItemArray[8].ToString());
                        //txtLugarNac.Text = renglon.Row.ItemArray[7].ToString();

                        //FINCA
                        RemplazaString("VCSL151", renglon.Row.ItemArray[23].ToString());

                        //CLAVE CATSTRAL
                        RemplazaString("VCSL161", renglon.Row.ItemArray[25].ToString());

                        ////NACIONALIDAD
                        //RemplazaString("VCSL163", renglon.Row.ItemArray[26].ToString());



                        // ========================GENERAR CODIGO QR======================================
                        EncriptarQR((Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true)).ToUpper());

                       // EncriptarQR((DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString()).ToUpper());
                        object oBarcodeBookmark = "CodigoQR";
                        try
                        {
                            Microsoft.Office.Interop.Word.Range range = document.Bookmarks.get_Item(ref oBarcodeBookmark).Range;

                            //Copy the barcode image into Clipboard
                            Clipboard.SetDataObject(bmp);

                            //Paste the barcode image
                            range.Paste();
                        }
                        catch { goto seguir; }
                    // =====================================================================================
                    seguir:
                        // datos de escritura encriptados
                        RemplazaString("VCSL199", Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true));

                       

                        //EV-CION
                        RemplazaString("VCSL168", renglon.Row.ItemArray[31].ToString());
                        ////oficio de autorizacion
                        //RemplazaString("VCSL169", renglon.Row.ItemArray[34].ToString());
                        //fecha de autorizacion
                        try
                        {
                            string diia = renglon.Row.ItemArray[35].ToString().Substring(0, 2);
                            string mees = renglon.Row.ItemArray[35].ToString().Substring(3, 2);
                            string añño = renglon.Row.ItemArray[35].ToString().Substring(6, 4);
                            RemplazaString("VCSL170", (diia + " DE " + Convertidor.ConvertirMes(Convert.ToInt16(mees)) + " DEL " + añño));
                        }
                        catch { RemplazaString("VCSL170", " "); }

                        //System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day


                        if (Convert.ToDouble(renglon.Row.ItemArray[21].ToString()) <= Convert.ToDouble("0.00"))
                        {
                            RemplazaString("VC27", costofijo);
                            RemplazaString("VC28", Convertidor.ConvertirLetra(costofijo, true));
                        }
                        else
                        {
                            RemplazaString("VC27", String.Format("{0:C}", renglon.Row.ItemArray[21]));
                            RemplazaString("VC28", Convertidor.ConvertirLetra(renglon.Row.ItemArray[21].ToString(), true));
                        }

               


                        //REMPLAZA NOMBRE DEL SOLICITANTE
                        RemplazaString("VCSL173", renglon.Row.ItemArray[38].ToString());

                        RemplazaString("VCSL175", renglon.Row.ItemArray[40].ToString()); //ADQUIRIENTE


                        if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                        {

                            RemplazaString("VCSL176", strCuartaCalusula); //CUARTA
                        }
                        else
                        {
                            RemplazaString("VCSL176", ""); //CUARTA 
                        }


                        RemplazaString("VCSL178", renglon.Row.ItemArray[42].ToString()); //COL1
                        RemplazaString("VCSL179", renglon.Row.ItemArray[43].ToString()); //COL2
                        RemplazaString("VCSL180", renglon.Row.ItemArray[44].ToString()); //COL3
                        RemplazaString("VCSL181", renglon.Row.ItemArray[45].ToString()); //COL4

                        RemplazaString("VCSL182", renglon.Row.ItemArray[46].ToString()); //ACTA CONSTITITIVA




                        //ETIQUETA GESTOR
                        if (intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3)
                        {


                            if (renglon.Row.ItemArray[48].ToString().Length > 1)
                            {
                                RemplazaString("VCSL174", renglon.Row.ItemArray[48].ToString()); //GESTOR_NOMBRE
                                RemplazaString("VCSL177", "GESTOR"); //GESTOR
                            }
                            else
                            {
                                RemplazaString("VCSL174", strGestor); //GESTOR_NOMBRE
                                if (strGestor.Length > 0 && strGestor != "")
                                {
                                    RemplazaString("VCSL177", "GESTOR"); //GESTOR
                                }
                                else
                                {
                                    RemplazaString("VCSL177", ""); //GESTOR
                                }
                            }


                        }
                        else
                        {
                            RemplazaString("VCSL174", renglon.Row.ItemArray[38].ToString()); //GESTOR_NOMBRE
                            RemplazaString("VCSL177", ""); //GESTOR
                        }

                       


                        RemplazaString("VCSL183", renglon.Row.ItemArray[49].ToString()); //DIRECTOR JURIDICO                     
                        RemplazaString("VCSL184", strTestigo1); //TESTIGO1
                        RemplazaString("VCSL185", strTestigo2); //TESTIGO2
                        RemplazaString("VCSL186", renglon.Row.ItemArray[50].ToString()); // PERSONALIDAD JURIDICO

                        if (renglon.Row.ItemArray[50].ToString().Contains("APODERADO"))
                        {
                            RemplazaString("VCSL188", renglon.Row.ItemArray[49].ToString() + " EN CALIDAD DE APODERADO GENERAL DEL ITAVU");
                        }//PERSONALIAD DIR JURIDICO}
                        if (renglon.Row.ItemArray[50].ToString().Contains("DIRECTORA"))
                        {
                            RemplazaString("VCSL188", renglon.Row.ItemArray[49].ToString() + " EN CALIDAD DE DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL");
                        }//PERSONALIAD DIR JURIDICO}
                        else
                        {
                            RemplazaString("VCSL188", renglon.Row.ItemArray[49].ToString() + " EN CALIDAD DE DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }


                        if (renglon.Row.ItemArray[50].ToString().Contains("APODERADO"))
                        {
                            RemplazaString("VCSL187", "APODERADO GENERAL DEL ITAVU");
                        }//PERSONALIAD DIR JURIDICO}
                        else  if (renglon.Row.ItemArray[50].ToString().Contains("DIRECTORA"))
                        {

                            RemplazaString("VCSL187", "DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }

                        else
                        {
                            RemplazaString("VCSL187", "DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }
                        //mandar a impresora el documento resultante

                        if (MessageBox.Show("¿Esta seguro de realizar la impresion?", "Confirmación", MessageBoxButton.YesNo,  MessageBoxImage.Question) == MessageBoxResult.Yes)
                        {
                            

                               app.ActiveDocument.PrintOut(ref oTrue, ref oFalse, ref range, ref missingValue, ref from, ref to,
                               ref items, ref copies, ref pages, ref pageType, ref oFalse, ref oTrue,
                               ref missingValue, ref oFalse, ref missingValue, ref missingValue, ref missingValue, ref missingValue);
                          
                            ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue); 
                       

                            while (app.BackgroundPrintingStatus > 0)
                            {
                                System.Threading.Thread.Sleep(250);
                            }
                           
                            ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue);
                          //  app.Quit(ref missingValue, ref missingValue, ref missingValue);
                         

                            try
                            {
                                //copiar archivo a carpeta del servidor.
                                string fileName2 = "R" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + "_" + numeroContrato;
                                string destFile = System.IO.Path.Combine(targetPath, fileName2);
                                File.Copy(fileName + (claveUsuario.ToString()), destFile, true);

                                File.Delete(fileName + claveUsuario.ToString());
                            }
                            catch (Exception error)
                            {
                                MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }


                            i = dgEscrituras.Items.Count + 2;
                            //actualizar el valor de la escritura y marcarla como impresa
                            con = new SqlConnection();
                            cmd = new SqlCommand();
                            con.ConnectionString = cadenaConexion;
                            cmd.Connection = con;

    
                            string str = "";

                            //Registrar las escrituras como impresas ??? necesario guardar la fecha de la operacion ???             
                            str = " update MovEscrituras set escimp = 1,FechaUltimaMod=getdate(),Enviar=1,IdEmpModifica=" + claveUsuario + "  where  cancelado=0 and numescritura = '" + clave_escritura + "' ";
                            cmd.CommandText = str;
                            cmd.CommandTimeout = 0;
                            con.Open();
                            if (cmd.ExecuteNonQuery() == 1)
                            {
                                MessageBox.Show("Documento Impreso", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                                con.Close();
                                try
                                {
                                    ClsConfiguracion = new ClassConfiguracion();
                                    ClsConfiguracion.Cargar_Datos();
                                    con = new SqlConnection();
                                    cmd = new SqlCommand();
                                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                    cmd.Connection = con;
                                    cmd.CommandTimeout = 0;
                                    con.Open();
                                    // Registrar las escrituras como empaquetada paqenv = 1
                                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','MovEscrituras','" + numeroContrato + "','Reimpresión de escritura', 'NumEsc:" + clave_escritura + "')";
                                    cmd.CommandText = str;
                                    cmd.ExecuteNonQuery();
                                    con.Close();
                                }
                                catch { }

                                //registrar en seguimiento la operacion de impresion de la escritura

                                ClsSeguimiento.idelemento = clave_escritura;
                                ClsSeguimiento.idaccion = Tipo_Accion.Reimpresion_Escritura;
                                ClsSeguimiento.idoperador = claveUsuario;
                                ClsSeguimiento.fechaoperacion = DateTime.Now;
                                ClsSeguimiento.fecharegistro = DateTime.Now;
                                ClsSeguimiento.cantidadoperacion = 0;
                                ClsSeguimiento.soporte_sustento = "";
                                ClsSeguimiento.observaciones = "";
                                ClsSeguimiento.estatus = "A";
                                ClsSeguimiento.Guarda_Seguimiento();
                                ClsSeguimiento.InsertarRegistro(clave_escritura);
                              //  MessageBox.Show("Se imprimieron los documentos", "Exito");

                                // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion
                                Cargar_GridReimpresion("0");
                            }
                        }
                        else
                        {
                            //document.Close(ref missingValue, ref missingValue, ref missingValue);
                            ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);
                           
                            // Make sure all of the documents are gone from the queue
                            while (app.BackgroundPrintingStatus > 0)
                            {
                                System.Threading.Thread.Sleep(250);
                            }
                           
                            ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue);
                          //  app.Quit(ref missingValue, ref missingValue, ref missingValue);

                            File.Delete(fileName + claveUsuario);
                        }
                    }

                    catch (Exception error)
                    {
                        MessageBox.Show(error.Message,"Aviso" ,MessageBoxButton.OK, MessageBoxImage.Error);
                        return;

                    }
                }
                //else { MessageBox.Show("No se ha seleccioado ningun regitro!!");
                //return;
                //}
            }
            if (entro == false)
            {
                MessageBox.Show("No se ha seleccionado ningun registro","Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }



        }
  
        private void cmd_PruebaImpresion_Click(object sender, RoutedEventArgs e)
        {
            

            if (validacion_previa())
            {
                // detener
                return;
            }


            int i;
            System.Data.DataRowView renglon=null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEscrituras.Items.Count-1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
                }
                catch (Exception error)
                  {
                   MessageBox.Show(error.Message, "Error",MessageBoxButton.OK,MessageBoxImage.Error);
                  }
                                       
                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
             

                if (estaseleccionado == "1")
                {

                    entro = true;


                    SqlConnection con = new SqlConnection();
                    SqlCommand cmd = new SqlCommand();
                    con.ConnectionString = cadenaConexion;
                    cmd.Connection = con;
                    con.Open();
                    SqlDataAdapter ad = new SqlDataAdapter();
                    cmd.CommandText = "SP_BuscaDatosEscrituras";
                    //cmd.CommandText = "SP_DatosEscrituras";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@NumEscritura", clave_escritura));
                    ad.SelectCommand = cmd;
                    cmd.CommandTimeout = 0;
                    //cargarlos en un listview temporal
                    DataSet ds = new DataSet();

                    try
                    {

                        ad.Fill(ds);
                        listViewPuente.DataContext = ds.Tables[0].DefaultView;
                        con.Close();
                    }
                    catch (Exception ex)
                    {
                        //
                        MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error",MessageBoxButton.OK,MessageBoxImage.Error);
                        return;
                    }


                    //ubicar cual es la plantilla definida

                    fileName = renglon.Row.ItemArray[8].ToString();
                    cargarFirmas();


                    //borrar el archivo de copia antes de tratar de generar uno nuevo
                    try
                    {
                        TerminarProceso();
                        File.Delete(fileName + claveUsuario.ToString());
                    }
                  catch (Exception error)
                                    {
                                        MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                             return;
                                         }
                                       


                    //abrir el archivo de la plantilla
                    try
                    {
                        File.Copy(fileName, fileName + claveUsuario.ToString());

                        filename = fileName + claveUsuario.ToString();
                     

                    }
                        catch (Exception error)
                                      {
                                         MessageBox.Show(error.Message, "Error",MessageBoxButton.OK,MessageBoxImage.Error);
                                         return;
                                    }



                  //  object missingValue = System.Reflection.Missing.Value.


                    object myTrue = true; // Print in background
                    object myFalse = false;
                    ac = new Microsoft.Office.Interop.Word.ApplicationClass();
                    app = ac.Application;
                    app.Visible = false; ;
                    document = app.Documents.OpenOld(ref filename, ref missingValue, ref missingValue,
                                            ref missingValue, ref missingValue, ref missingValue,
                                            ref missingValue, ref missingValue, ref missingValue, ref missingValue);

           

                    // Using OpenOld so as to be compatible with other versions of Word
                    //document = app.Documents.OpenOld(ref filename, ref missingValue, ref missingValue,
                    //                               ref missingValue, ref missingValue, ref missingValue,
                    //                                 ref missingValue, ref missingValue, ref missingValue, ref missingValue);


                    


                    app.DisplayAlerts = Microsoft.Office.Interop.Word.WdAlertLevel.wdAlertsNone;
               
              
                    document.Activate();

                    //reemplazar los datos desde el listview hacia los VC del documento


                    try
                    {

                        renglon = (System.Data.DataRowView)listViewPuente.Items[0];
                        //========================ANTECEDENTES==================================

                       
                        // si se vendio, precio de venta


                        if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                        {
                            string textoGestor = "";

                            if (renglon.Row.ItemArray[48].ToString().Length > 1)
                            {
                                cargarEdoCivilGestor(renglon.Row.ItemArray[48].ToString());
                                strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                textoGestor = renglon.Row.ItemArray[48].ToString() + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();

                            }
                            else
                            {
                                cargarEdoCivilGestor(strGestor);
                                strDatosGestor = "MEXICANO(A), MAYOR DE EDAD, " + strEstadoCivil + ", FUNCIONARIO PUBLICO Y CON DOMICILIO IGUAL AL ANTERIOR COMPARECIENTE, QUIEN ACUDE COMO GESTOR  DE ";
                                textoGestor = strGestor + ", " + strDatosGestor + "“EL ADQUIRENTE”, EL(LA) " + renglon.Row.ItemArray[0].ToString();
                                RemplazaString("VC08", textoGestor);
                            }
                            RemplazaString("VC08", textoGestor);
                        }
                        else { RemplazaString("VC08", renglon.Row.ItemArray[0].ToString()); }






                       

                        //MUNICIPIO
                        RemplazaString("VCSL108", renglon.Row.ItemArray[12].ToString());

                        // NOMBRE OFICIAL DE LA COLONIA
                        RemplazaString("VCSL110", renglon.Row.ItemArray[2].ToString());

                        // SECCION
                        RemplazaString("VCSL171", renglon.Row.ItemArray[36].ToString());
                        // FILA
                        RemplazaString("VCSL172", renglon.Row.ItemArray[37].ToString());

                        //LOTE
                        RemplazaString("VCSL117", renglon.Row.ItemArray[3].ToString());

                     //MANZANA
                        RemplazaString("VCSL118", renglon.Row.ItemArray[4].ToString().Replace('@', Convert.ToChar(39)));
                   
                        //SUPERFICIE
                    //   RemplazaString("VCSL119", String.Format("{0:######0.00}", renglon.Row.ItemArray[5]));
                        RemplazaString("VCSL119", renglon.Row.ItemArray[5].ToString());

                        //NUMESCRITURA
                        RemplazaString("VCSL198", renglon.Row.ItemArray[6].ToString());

                        

                        //COLINDANCIA 1
                        RemplazaString("VCSL122", renglon.Row.ItemArray[13].ToString());

                        //COLINDANCIA 2
                        RemplazaString("VCSL125", renglon.Row.ItemArray[14].ToString());

                        //COLINDANCIA 3

                        RemplazaString("VCSL128", renglon.Row.ItemArray[15].ToString());

                        //COLINDANCIA 4
                        RemplazaString("VCSL131", renglon.Row.ItemArray[16].ToString());

                        //COLINDANCIA 5
                        RemplazaString("VC11", renglon.Row.ItemArray[17].ToString());

                        //FOLIO
                        RemplazaString("VC02", renglon.Row.ItemArray[18].ToString());


                        //hORA
                        ///Hora
                        //string variable = Convertidor.convertirHoraLetra();                       
                        //RemplazaString("VC04", variable);


                        ////FECHA
                        ////System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day
                        //RemplazaString("VC05", Convertidor.ConvertirDia(DateTime.Today.Day));
                        //RemplazaString("VC06", Convertidor.ConvertirMes(DateTime.Today.Month));
                        //RemplazaString("VC07", Convertidor.ConvertirLetra(DateTime.Today.Year.ToString(), false));

                       

                        if (renglon.Row.ItemArray[33].ToString() == "" || renglon.Row.ItemArray[33].ToString() == null)
                        {
                            //FECHA
                            //System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day
                            RemplazaString("VC05", Convertidor.ConvertirDia(DateTime.Today.Day));
                            RemplazaString("VC06", Convertidor.ConvertirMes(DateTime.Today.Month));
                            RemplazaString("VC07", Convertidor.ConvertirLetra(DateTime.Today.Year.ToString(), false));
                        }
                        else {
                            //System.Convert.ToDateTime(renglon.Row.ItemArray[19].ToString()).Day
                            //FECHA
                            string dia = renglon.Row.ItemArray[33].ToString().Substring(0, 2);
                            string mes = renglon.Row.ItemArray[33].ToString().Substring(3, 2);
                            string año = renglon.Row.ItemArray[33].ToString().Substring(6, 4);

                            RemplazaString("VC05", Convertidor.ConvertirDia(Convert.ToInt16(dia)));
                            RemplazaString("VC06", Convertidor.ConvertirMes(Convert.ToInt16(mes)));
                            RemplazaString("VC07", Convertidor.ConvertirLetra(año, false));
                        }

                        

                        //DATOS FACULTATIVOS
                        RemplazaString("VCSL135", renglon.Row.ItemArray[20].ToString());

                        //CONTRATO
                        numeroContrato = renglon.Row.ItemArray[24].ToString();
                        RemplazaString("VC01", renglon.Row.ItemArray[24].ToString());

                       

                        //FINCA
                        RemplazaString("VCSL151", renglon.Row.ItemArray[23].ToString());

                        //CLAVE CATSTRAL
                        RemplazaString("VCSL161", renglon.Row.ItemArray[25].ToString());

                        



                        // ========================GENERAR CODIGO QR======================================
                        EncriptarQR((Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true)).ToUpper());
                       // EncriptarQR((DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString()).ToUpper());
                        object oBarcodeBookmark = "CodigoQR";
                        try
                        {
                            Microsoft.Office.Interop.Word.Range range = document.Bookmarks.get_Item(ref oBarcodeBookmark).Range;

                            //Copy the barcode image into Clipboard
                            Clipboard.SetDataObject(bmp);

                            //Paste the barcode image
                            range.Paste();
                        }
                        catch { goto seguir; }
                    // =====================================================================================
                    seguir:
                        // datos de escritura encriptados

                       // RemplazaString("VCSL199", Encrypt(DateTime.Today.Date.ToString() + " " + renglon.Row.ItemArray[12].ToString() + " " + renglon.Row.ItemArray[2].ToString() + " " + renglon.Row.ItemArray[41].ToString() + " " + renglon.Row.ItemArray[4].ToString() + " " + renglon.Row.ItemArray[3].ToString(), "miseguridad", true));
                        RemplazaString("VCSL199", "I M P R E S I O N  D E  P R U E B A ---------- I M P R E S I O N  D E  P R U E B A --------- I M P R E S I O N  D E  P R U E B A --------- I M P R E S I O N  D E  P R U E B A");

                    
            

                        //DECRETO1
                        RemplazaString("VCSL164", renglon.Row.ItemArray[27].ToString());

                        //DECRETO2
                        RemplazaString("VCSL165", renglon.Row.ItemArray[28].ToString());

                        //PLAN,PLANO
                        RemplazaString("VCSL166", renglon.Row.ItemArray[30].ToString());

                        //EV-CION
                        RemplazaString("VCSL168", renglon.Row.ItemArray[31].ToString());
                        //=========================PRECIO==================================

                        //PRECIO
                        RemplazaString("VCSL167", renglon.Row.ItemArray[29].ToString());

                        cargarFirmas();
                        //REMPLAZA NOMBRE DEL SOLICITANTE SOLO
                        RemplazaString("VCSL173", renglon.Row.ItemArray[38].ToString());

                        RemplazaString("VCSL175", renglon.Row.ItemArray[40].ToString()); //ADQUIRIENTE


                        if ((intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3) && (strGestor.Trim().Length) > 1 && strGestor.Trim() != "")
                        {

                            RemplazaString("VCSL176", strCuartaCalusula); //CUARTA
                        }
                        else
                        {
                            RemplazaString("VCSL176", ""); //CUARTA 
                        }


                        if (Convert.ToDouble(renglon.Row.ItemArray[21].ToString()) <= Convert.ToDouble("0.00"))
                        {
                            RemplazaString("VC27", costofijo);
                            RemplazaString("VC28", Convertidor.ConvertirLetra(costofijo, true));
                        }
                        else
                        {
                            RemplazaString("VC27", String.Format("{0:C}", renglon.Row.ItemArray[21]));
                            RemplazaString("VC28", Convertidor.ConvertirLetra(renglon.Row.ItemArray[21].ToString(), true));
                        }

                        RemplazaString("VCSL178", renglon.Row.ItemArray[42].ToString()); //COL1
                        RemplazaString("VCSL179", renglon.Row.ItemArray[43].ToString()); //COL2
                        RemplazaString("VCSL180", renglon.Row.ItemArray[44].ToString()); //COL3
                        RemplazaString("VCSL181", renglon.Row.ItemArray[45].ToString()); //COL4

                        RemplazaString("VCSL182", renglon.Row.ItemArray[46].ToString()); //ACTA CONSTITITIVA





                        //ETIQUETA GESTOR
                        if (intTipoEscritura == 0 || intTipoEscritura == 1 || intTipoEscritura == 3)
                        {


                            if (renglon.Row.ItemArray[48].ToString().Length > 1)
                            {
                                RemplazaString("VCSL174", renglon.Row.ItemArray[48].ToString()); //GESTOR_NOMBRE
                                RemplazaString("VCSL177", "GESTOR"); //GESTOR
                            }
                            else
                            {
                                RemplazaString("VCSL174", strGestor); //GESTOR_NOMBRE
                                if (strGestor.Length > 0 && strGestor != "")
                                {
                                    RemplazaString("VCSL177", "GESTOR"); //GESTOR
                                }
                                else
                                {
                                    RemplazaString("VCSL177", ""); //GESTOR
                                }
                            }


                        }
                        else
                        {
                            RemplazaString("VCSL174", renglon.Row.ItemArray[38].ToString()); //GESTOR_NOMBRE
                            RemplazaString("VCSL177", ""); //GESTOR
                        }



                        RemplazaString("VCSL183", strDirectorJuridico); //DIRECTOR JURIDICO                     
                        RemplazaString("VCSL184", strTestigo1); //TESTIGO1
                        RemplazaString("VCSL185", strTestigo2); //TESTIGO2
                        RemplazaString("VCSL186", strPerDirJuridico); //PERSONALIAD DIR JURIDICO

                        if (strPerDirJuridico.Contains("APODERADO"))
                        {
                            RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE APODERADO GENERAL DEL ITAVU");
                        }//PERSONALIAD DIR JURIDICO}
                        else if (strPerDirJuridico.Contains("DIRECTORA"))
                        {
                            RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }
                        else
                        {
                            RemplazaString("VCSL188", strDirectorJuridico + " EN CALIDAD DE DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }

                        if (strPerDirJuridico.Contains("APODERADO"))
                        {
                            RemplazaString("VCSL187", "APODERADO GENERAL DEL ITAVU");
                        }//PERSONALIAD DIR JURIDICO}
                        else if (strPerDirJuridico.Contains("DIRECTORA"))
                        {
                            RemplazaString("VCSL187", "DIRECTORA JURÍDICA Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }
                        else
                        {
                            RemplazaString("VCSL187", "DIRECTOR JURÍDICO Y SEGURIDAD PATRIMONIAL"); //PERSONALIAD DIR JURIDICO }
                        }

                        //mandar a impresora el documento resultante

                        //if (MessageBox.Show("¿Esta seguro de realizar la impresion?", "Confirmación", MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes)
                        //{


                        
                            //this.app.ActiveDocument.PrintPreview();

                            //this.app.PrintPreview = true;
                              
                            //app.ActiveDocument.PrintOut(true, false, Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintAllDocument,
                            //Item: Microsoft.Office.Interop.Word.WdPrintOutItem.wdPrintDocumentContent, Copies: "1", Pages: "",
                            //PageType: Microsoft.Office.Interop.Word.WdPrintOutPages.wdPrintAllPages, PrintToFile: false, Collate: true,
                            // ManualDuplexPrint: false);

 

                            
                         //   ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);                          
                         ////   document.Close(ref missingValue, ref missingValue, ref missingValue);

                         //   // Make sure all of the documents are gone from the queue
                        //while (app.BackgroundPrintingStatus > 0)
                        //{
                        //    System.Threading.Thread.Sleep(250);
                        //}


                         
                            //     app.Quit(ref missingValue, ref missingValue, ref missingValue);

                         

                      // filepdf
                         object outputFileName = ((_Document)document).FullName.Replace(".rtf" + claveUsuario.ToString(), numeroContrato+".pdf");
                        
                     
                        object fileFormat = WdSaveFormat.wdFormatPDF;

                        // Save document into PDF Format
                        ((_Document)document).SaveAs(ref outputFileName,
                            ref fileFormat, ref missingValue, ref missingValue,
                            ref missingValue, ref missingValue, ref missingValue, ref missingValue,
                            ref missingValue, ref missingValue, ref missingValue, ref missingValue,
                            ref missingValue, ref missingValue, ref missingValue, ref missingValue);

                        object saveChanges = WdSaveOptions.wdDoNotSaveChanges;
                        ((_Document)document).Close(ref saveChanges, ref missingValue, ref missingValue);

                         ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue);
                        //   ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);   
                        
                            try
                            {
                                ClsConfiguracion = new ClassConfiguracion();
                                ClsConfiguracion.Cargar_Datos();
                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                cmd.Connection = con;
                                cmd.CommandTimeout = 0;
                                con.Open();
                                // Registrar las escrituras como empaquetada paqenv = 1
                                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','Varias','" + numeroContrato + "','Prueba de Impresion', 'NumEsc:" + clave_escritura + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();

                                filepdf = fileName.ToString();
                                filepdf = filepdf.ToString().Replace(".rtf", "");
                                MessageBox.Show("Proceso de visualizacion terminado: Archivo:" + filepdf + numeroContrato + ".pdf", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                               
                            }
                            catch { }
                            File.Delete(fileName + claveUsuario.ToString());  



                        //}
                        //else
                        //{
                        // //   document.Close(ref missingValue, ref missingValue, ref missingValue);                          
                        //    ((_Document)document).Close(ref missingValue, ref missingValue, ref missingValue);  
                        //    // Make sure all of the documents are gone from the queue
                        //    while (app.BackgroundPrintingStatus > 0)
                        //    {
                        //        System.Threading.Thread.Sleep(250);
                        //    }
                          
                        //    ((_Application)app).Quit(ref missingValue, ref missingValue, ref missingValue);
                        // //   app.Quit(ref missingValue, ref missingValue, ref missingValue);

                        //    File.Delete(fileName + claveUsuario.ToString());
                        //}
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show(error.Message, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                        //MessageBox.Show("Error al tratar de localizar los datos");
                        return;

                    }

                    i = dgEscrituras.Items.Count + 2;

                }
                ////else { MessageBox.Show("No se ha seleccioado ningun regitro!!");
                ////return;
                ////}
            }
            if (entro == false)
            {
                MessageBox.Show("No se ha seleccionado ningun registro","Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }





            // Recargar el grid con los registros restantes despues de procesar la solicitud de impresion
            //Cargar_Grid("0");


        }


        private void cmdImprimirLista_Click(object sender, RoutedEventArgs e)
        {


            string titulo;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            String str;
          // ReporteEscrituras_Imprimir objRpt = new ReporteEscrituras_Imprimir();
            ReporteEscrituras_ImprimirOficio objRpt = new ReporteEscrituras_ImprimirOficio();
            CrystalReportViewer crystalReportViewer2 = new CrystalReportViewer();

            Window2 window2 = new Window2();



            WindowsFormsHost host = new WindowsFormsHost();

            DataSet ds = new DataSet();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();
            if (cboxOpcion.SelectedIndex == 1)
            {
                str = "SP_EscriturasReimprimir";
                titulo = "SOLICITUDES PARA REIMPRESION DE ESCRITURA";
            }
            else
            {
                str = "SP_EscriturasImprimir";
                titulo = "SOLICITUDES PARA IMPRESION DE ESCRITURA";
            }
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@return_Total", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.CommandText = str;

            ad.SelectCommand = cmd;
            cmd.Connection = con;
            con.Open();
            ad.Fill(ds);
            objRpt.SetDataSource(ds.Tables[0]);
            ReportObject rptTotal = objRpt.Section1.ReportObjects["txtTotal"];
            TextObject Total = (TextObject)rptTotal;
            Total.Text = ds.Tables[0].Rows.Count.ToString();


            ReportObject rptEnvio = objRpt.Section1.ReportObjects["txtEnvio"];
            TextObject Envio = (TextObject)rptEnvio;
            Envio.Text = titulo;

            crystalReportViewer2.ReportSource = objRpt;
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
                // Registrar las escrituras como empaquetada paqenv = 1
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','Varias','-','Impresion de lista de " + titulo + "', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            window2.ShowDialog();

            con.Close();

       
        }

        public void EncriptarQR(string datos)
        {

            QRCodeEncoder qrCodeEncoder = new QRCodeEncoder();
            qrCodeEncoder.QRCodeEncodeMode = QRCodeEncoder.ENCODE_MODE.BYTE;
            //  qrCodeEncoder.QRCodeEncodeMode = Codec.QRCodeEncoder.ENCODE_MODE.BYTE;
            //qrCodeEncoder.QRCodeEncodeMode = Codec.QRCodeEncoder.ENCODE_MODE.ALPHA_NUMERIC
            qrCodeEncoder.QRCodeScale = Int32.Parse("1");
            string nivel_correccion = "Medium (15%)";
           
            switch (nivel_correccion)
            {
                case "Low (7%)":
                    qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.L;
                    break;
                case "Medium (15%)":
                    qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
                    break;
                case "Quality (25%)":
                    qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.Q;
                    break;
                case "High (30%)":
                    qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.H;
                    break;
                default:
                    //el case else no debería ser posible nunca
                    qrCodeEncoder.QRCodeErrorCorrect = QRCodeEncoder.ERROR_CORRECTION.M;
                    break;
            }
            qrCodeEncoder.QRCodeVersion = 0;




            qrCodeEncoder.QRCodeBackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255, 255);
            qrCodeEncoder.QRCodeForegroundColor = System.Drawing.Color.FromArgb(255, 0, 0, 0);


            //convert System.Drawing.Image to WPF image
            bmp = new System.Drawing.Bitmap(qrCodeEncoder.Encode(datos, System.Text.Encoding.UTF8));
            IntPtr hBitmap = bmp.GetHbitmap();
            System.Windows.Media.ImageSource WpfBitmap = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(hBitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());

            //img.Source = WpfBitmap;



        }

        public static string Encrypt(string toEncrypt, string securityKey, bool useHashing)
        {

            string retVal = string.Empty;



            try
            {

                byte[] keyArray;

                byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);



                // Validate inputs

                //ValidateInput(toEncrypt);

                //ValidateInput(securityKey);



                // If hashing use get hashcode regards to your key

                if (useHashing)
                {

                    MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                    keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(securityKey));



                    // Always release the resources and flush data

                    // of the Cryptographic service provide. Best Practice

                    hashmd5.Clear();

                }

                else
                {

                    keyArray = UTF8Encoding.UTF8.GetBytes(securityKey);

                }



                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();



                // Set the secret key for the tripleDES algorithm

                tdes.Key = keyArray;



                // Mode of operation. there are other 4 modes.

                // We choose ECB (Electronic code Book)

                tdes.Mode = CipherMode.ECB;



                // Padding mode (if any extra byte added)

                tdes.Padding = PaddingMode.PKCS7;



                ICryptoTransform cTransform = tdes.CreateEncryptor();



                // Transform the specified region of bytes array to resultArray

                byte[] resultArray =

                  cTransform.TransformFinalBlock(toEncryptArray, 0,

                  toEncryptArray.Length);



                // Release resources held by TripleDes Encryptor

                tdes.Clear();


                //retVal = UTF8Encoding.UTF8.GetString(resultArray);


                // Return the encrypted data into unreadable string format

                retVal = Convert.ToBase64String(resultArray, 0, resultArray.Length);

            }

            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);


            }



            return retVal;



        }

        public static string Decrypt(string cipherString, string securityKey, bool useHashing)
        {

            string retVal = string.Empty;



            try
            {

                byte[] keyArray;

                //byte[] toEncryptArray =  UTF8Encoding.UTF8.GetBytes(cipherString);

                byte[] toEncryptArray = Convert.FromBase64String(cipherString);



                // Validate inputs

                //ValidateInput(cipherString);

                //ValidateInput(securityKey);



                if (useHashing)
                {

                    // If hashing was used get the hash code with regards to your key

                    MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                    keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(securityKey));



                    // Release any resource held by the MD5CryptoServiceProvider

                    hashmd5.Clear();

                }

                else
                {

                    // If hashing was not implemented get the byte code of the key

                    keyArray = UTF8Encoding.UTF8.GetBytes(securityKey);

                }



                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();



                // Set the secret key for the tripleDES algorithm

                tdes.Key = keyArray;



                // Mode of operation. there are other 4 modes. 

                // We choose ECB(Electronic code Book)

                tdes.Mode = CipherMode.ECB;



                // Padding mode(if any extra byte added)

                tdes.Padding = PaddingMode.PKCS7;



                ICryptoTransform cTransform = tdes.CreateDecryptor();

                byte[] resultArray = cTransform.TransformFinalBlock(

                                     toEncryptArray, 0, toEncryptArray.Length);



                // Release resources held by TripleDes Encryptor

                tdes.Clear();



                // Return the Clear decrypted TEXT

                retVal = UTF8Encoding.UTF8.GetString(resultArray);

            }

            catch (Exception ex)
            {

                //
                MessageBox.Show("Ocurrio un error" + ex.ToString(), "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }



            return retVal;

        }

        private void cboxOpcion_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          // lblImpresion.Content = (string)((ComboBoxItem)cboxOpcion.SelectedValue).Content;
            if (cboxOpcion.SelectedIndex == 1)
            {
                Cargar_GridReimpresion("0");
                imprimir = false;
                if (permiso_imprimir == false && permiso_reimprimir == true && permiso_revisar == true)
            {
              
                cboxOpcion.IsEnabled = true;
               cmd_Imprimir.IsEnabled = true;
               cmd_Revisar.IsEnabled = true;
               cmd_PruebaImpresion.IsEnabled = true;

            }else if (permiso_imprimir == false && permiso_reimprimir == false && permiso_revisar == true)
                {

                    cboxOpcion.IsEnabled = true;
                    cmd_Imprimir.IsEnabled = false;
                    cmd_Revisar.IsEnabled = true;
                    cmd_PruebaImpresion.IsEnabled = true;

                }
            }
            else
            {
                imprimir = true;
                Cargar_Grid("0");
                if (permiso_imprimir == false && permiso_revisar == true)
                {

                    cboxOpcion.IsEnabled = true;
                    cmd_Imprimir.IsEnabled = false;
                    cmd_Revisar.IsEnabled = true;
                    cmd_PruebaImpresion.IsEnabled = true;

                }
                else if (permiso_imprimir == false && permiso_reimprimir == false && permiso_revisar == true)
                {

                    cboxOpcion.IsEnabled = true;
                    cmd_Imprimir.IsEnabled = false;
                    cmd_Revisar.IsEnabled = true;
                    cmd_PruebaImpresion.IsEnabled = true;

                }
            }

        }

        private void dgEscrituras_LoadingRow(object sender, Microsoft.Windows.Controls.DataGridRowEventArgs e)
        {
           
             e.Row.Header = (e.Row.GetIndex()+1).ToString();
        
          
        }
        public int contarSeleccionados()
        {
            int i;
            System.Data.DataRowView renglon = null;
           
            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEscrituras.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();



                if (estaseleccionado == "1")
                {

                    contador++;
                }
            }
            return contador;

        }

        private void cmdRechazar_Click(object sender, RoutedEventArgs e)
        {
            contarSeleccionados();
            if (contador > 1)
            {
                MessageBox.Show("Por favor seleccione solo un registro. La Detencion de un trámite es individual.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                contador = 0;
                return; 
            }

            int i;
            System.Data.DataRowView renglon = null;

            //recorrer todos los renglones verificar cuales estan seleccionados

            for (i = 0; i < dgEscrituras.Items.Count - 1; i++)
            {
                // buscar la clave de la escritura a modificar
                try
                {
                    renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
                }
                catch (Exception error)
                {
                    MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                estaseleccionado = renglon.Row.ItemArray[0].ToString();
                clave_escritura = renglon.Row.ItemArray[1].ToString();
                numcontratoRechazo = renglon.Row.ItemArray[11].ToString();


                if (estaseleccionado == "1")
                {

                    entro = true;



                    

                    if (MessageBox.Show("¿Esta seguro de detener la Escritura?", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {

                        CapturaDato ventanaauxiliar;
                        ventanaauxiliar = new CapturaDato();
                        ventanaauxiliar.Owner = this;
                        ventanaauxiliar.lblNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.cboxNotificar.Visibility = Visibility.Visible;
                        ventanaauxiliar.letrero = "Observaciones:";
                        ventanaauxiliar.titulo = "Comentarios sobre la detención del tramite";
                        ventanaauxiliar.operacion = "rechazo_impresion";
                        this.IsEnabled = false;
                        ventanaauxiliar.tipo_usuario = tipoUsuario;
                        ventanaauxiliar.Show();
                       



                    }
                  

                    i = dgEscrituras.Items.Count + 2;

                }
                
            }
            if (entro == false)
            {
                MessageBox.Show("No se ha seleccionado ningun registro", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }





        }

        //private void cmdRegistrarAprobacion_Click(object sender, RoutedEventArgs e)
        //{
        //    CapturaDato frmCapturaDato = new CapturaDato();
        //    frmCapturaDato.Owner = this;
        //    frmCapturaDato.grid1.Visibility = Visibility.Visible;
        //    frmCapturaDato.Show();
        //    frmCapturaDato.operacion = "aut_impresion";
        //    //RegistroAutorizacion();

           
        //}


        //public void RegistroAutorizacion()
        //{
           
        //    SqlConnection con = new SqlConnection();

        //    SqlCommand cmd = new SqlCommand();

        //    String str;


        //    int i;
        //    System.Data.DataRowView renglon;
        //   int clave_usuario=((Menu)this.Owner).clave_usuario;
        //    //recorrer todos los renglones verificar cuales estan seleccionados
        //   Boolean entro = false;
        //    for (i = 0; i < dgEscrituras.Items.Count-1; i++)
        //    {

        //        // buscar la clave de la escritura a modificar

        //        renglon = (System.Data.DataRowView)dgEscrituras.Items[i];
        //        estaseleccionado = renglon.Row.ItemArray[0].ToString();
        //        clave_escritura = renglon.Row.ItemArray[1].ToString();

        //        if (estaseleccionado == "1")
        //        {
        //            entro = true;

        //            ClsSeguimiento.idelemento = clave_escritura;
        //            ClsSeguimiento.idaccion = Tipo_Accion.Aprobacion_Impresion;
        //            ClsSeguimiento.idoperador = ((Menu)this.Owner).clave_usuario;
        //            ClsSeguimiento.fechaoperacion = DateTime.Now;
        //            ClsSeguimiento.fecharegistro = Convert.ToDateTime(FechaAutorizacion);
        //            ClsSeguimiento.cantidadoperacion = 0;
        //            ClsSeguimiento.soporte_sustento = OficioAutorizacion;
        //            ClsSeguimiento.observaciones = "Aprobacion de impresion de escritura mediante el oficio " + OficioAutorizacion +" con fecha "+FechaAutorizacion.ToString("dd/MM/yyyy");
        //            ClsSeguimiento.estatus = "A";
        //            if (ClsSeguimiento.Guarda_Seguimiento() == true)
        //            {
        //                ClsSeguimiento.InsertarRegistro(clave_usuario.ToString());
                       

        //            }
                   
                    
        //        }

              


        //    }
        //      if (entro==false)
        //        { 
        //            MessageBox.Show("No se ha seleccioado ningun regitro!!");
        //            return;
        //        }

        //    if (cboxOpcion.SelectedIndex == 0)
        //    {
        //        Cargar_Grid("0");
        //        MessageBox.Show("Se guardaron correctamente los datos!!");
        //    }
        //    else
        //    {
        //        Cargar_GridReimpresion("0");
        //        MessageBox.Show("Se guardaron correctamente los datos!!");
        //    }
        
        //    }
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
                { str = "update MovEscrituras set FechaUltimaMod=getdate(),  enviar=1, aprobtec = 2 , aprobdel=3 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "'  where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "TECNICA")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec=2 ,Doc_OK=0 ,IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "FINANZAS")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2 ,Doc_OK=0, aprobfin=3, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "JURIDICO")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobtec = 2  ,Doc_OK=0, aprobjur=3 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Tecnica;


            }
            else if (tipoUsuario == 60)
            {
                if (notificacion == "DELEGACION")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1, aprobfin = 2 , aprobdel=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "TECNICA")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobtec=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "FINANZAS")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "JURIDICO")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,  aprobfin = 2 , aprobjur=3 ,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }


                // se activa campo de finanzas

                ClsSeguimiento.idaccion = Tipo_Accion.Rechazado_Finanzas;

            }
            else
            {

                if (notificacion == "DELEGACION")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobdel=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "TECNICA")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2 , aprobtec=3,Doc_OK=0, IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "FINANZAS")
                { str = "update MovEscrituras set FechaUltimaMod=getdate(), enviar=1,aprobjur = 2  , aprobfin=3,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }
                else if (notificacion == "JURIDICO")
                { str = "update MovEscrituras set  FechaUltimaMod=getdate(), enviar=1,aprobjur=2 ,Doc_OK=0 , IdEmpModifica= '" + claveUsuario + "' where  NumEscritura= '" + clave_escritura + "' "; }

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
                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + claveUsuario + ",'Impresion','Varias','" + numcontratoRechazo + "','Detención de trámite','NumEsc:"+clave_escritura+"')";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
            Cargar_Grid("0");


        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            //To the top of my class file:
           

            //in a methode on the same class:
            PageSettings setting = new PageSettings();
            setting.Landscape = true;
            PrintDocument _document;
            _document = new PrintDocument();
            //_document.PrintPage += _document_PrintPage;
            _document.DefaultPageSettings = setting ;

            System.Windows.Forms.PrintPreviewDialog printDlg = new System.Windows.Forms.PrintPreviewDialog();
            printDlg.Document = _document;
            printDlg.Height = 500;
            printDlg.Width = 200;

            try
            {
                if (printDlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _document.Print();
                }
            }
            catch (InvalidPrinterException)
            {
                MessageBox.Show("No printers found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


    }


}





