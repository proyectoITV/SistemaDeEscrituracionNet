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

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wEditarCartografia.xaml
    /// </summary>
    public partial class wEditarCartografia : Window
    {
        ClassFunciones clsFunciones = new ClassFunciones();
        public string numEscritura = "";
        Boolean realizo_modificacion = false;
        
        public int clave_empleado;
        public string cadenaConexion;
        public int tipoUsuario;
        public string Observaciones;
        string nombreoficialAntes;
        string orientacion1Antes;
        string colindante1Antes;
        string orientacion2Antes;
        string colindante2Antes;
        string orientacion3Antes;
        string colindante3Antes;
        string orientacion4Antes;
        string colindante4Antes;
        decimal metros1Antes;
        decimal metros2Antes;
        decimal metros3Antes;
        decimal metros4Antes;
        double superficieAntes;
        string seccionAntes;
     //   string modificaciones;
        string  filaAntes;
        long clavelote;
        int idMunicipio;
        int idColonia;
        int idDelegacion=0;
        Boolean actualizadsoloEstatal = false;

        
        public wEditarCartografia()
        {
            InitializeComponent();
        }
        
        private void wEditaCartografiaIndividual_Loaded(object sender, RoutedEventArgs e)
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
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wEditarCartografia','Lotes','','Accesó a la ventana de Editar cartografia', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch { }
             cmd_Aceptar.IsEnabled = false;
            cargarDatos();
            txtFila.Focus();
           
            
        }
        public void cargarDatos()
        {

            string str;
            // txtNUmEscritura.Text = num_escritura;
            ClassConfiguracion  ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = " SELECT     MovEscrituras.numescritura,contratos.NumContrato as NumContrato,SOLICITANTES.Nombre+' '+ solicitantes.Paterno+' '+solicitantes.Materno,datosdomicilio.Telefono, contratos.MontoCredito,  contratos.MontoPagoInicial, ";
            str = str + " Municipios.Municipio,	CatColonia.Colonia,REPLACE(Lotes.manzana,'@','''') AS manzana, Lotes.Lote,";
           str = str + "CASE WHEN (LEN(SUBSTRING(CONVERT(VARCHAR,Lotes.superficie,128),(CASE WHEN (CHARINDEX('.', Lotes.superficie)>0)THEN CHARINDEX('.', Lotes.superficie)+1 END ),LEN(Lotes.superficie)))=3) ";
            str = str + " THEN convert(varchar,convert(decimal(10,3),Lotes.superficie))ELSE convert(varchar,convert(decimal(10,2),Lotes.superficie))END AS superficie,";
           // str=str+" case when (Lotes.superfici2=0  OR ISNULL(lotes.superfici2,'')='' ) THEN convert(varchar,Lotes.superficie)ELSE convert(varchar,Lotes.superfici2)	END AS superficie,";

           str = str + "   (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,''))))='') or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros1,'')))) = '0') then '0' else convert(varchar,convert(decimal(10,2),Lotes.metros1))  end) as M1 ,lotes.colin1, Lotes.con_quien1 as col1,";
           str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros2,'')))) = '0')  then '0' else convert(varchar,convert(decimal(10,2),Lotes.metros2)) end)as M2,lotes.colin2,  Lotes.con_quien2 as col2,";
           str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros3,'')))) = '0') then '0' else convert(varchar,convert(decimal(10,2),Lotes.metros3))  end)as M3,lotes.colin3, Lotes.con_quien3 as col3, ";
           str = str + " (case when (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,''))))='')  or (rtrim(ltrim(convert(varchar,isnull(Lotes.metros4,'')))) = '0') then '0' else convert(varchar,convert(decimal(10,2),Lotes.metros4))  end)as M4 ,lotes.colin4, Lotes.con_quien4 as col4, ";

           str = str + " UPPER(CatColonia.Nombre_Oficial) as Nombre_Oficial, UPPER(Lotes.seccion) AS seccion, Lotes.fila, Lotes.Idlote,Lotes.IdMunicipio, loteS.IdColonia, Lotes.Version_Plano FROM  PROGRAMA INNER JOIN  contratos ";
            str = str + " INNER JOIN  Lotes ON contratos.IdLote = Lotes.idLote ";
            str = str + " INNER JOIN  MovEscrituras ON Lotes.idLote = MovEscrituras.idlote";
            str = str + " INNER JOIN solicitudes ON  contratos.IdDelegacion = solicitudes.IdDelegacion ";
            str = str + " AND contratos.IdPrograma = solicitudes.IdPrograma ";
            str = str + " AND contratos.Folio = solicitudes.Folio ON  PROGRAMA.IdPrograma = solicitudes.IdPrograma";
            str = str + " INNER JOIN datosdomicilio ON ";
            str = str + " solicitudes.IdDelegacion = datosdomicilio.IdDelegacion AND solicitudes.IdPrograma = datosdomicilio.IdPrograma ";
            str = str + " AND solicitudes.Folio = datosdomicilio.Folio ";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante= solicitantes.IdSolicitante ";
            str = str + " INNER JOIN MUNICIPIOS ON Lotes.IdMunicipio = MUNICIPIOS.IdMunicipio INNER JOIN CatColonia ";
            str = str + " ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia ";            
            str = str + " where contratos.cancelado =0   and MovEscrituras.numescritura='" + numEscritura + "'";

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
               
                txtMunicipio.Text = renglon.Row.ItemArray[6].ToString();
                txtColonia.Text = renglon.Row.ItemArray[7].ToString();
                txtManzana.Text = renglon.Row.ItemArray[8].ToString();
                txtLote.Text = renglon.Row.ItemArray[9].ToString();                
                
                superficieAntes = Convert.ToDouble(renglon.Row.ItemArray[10].ToString().Trim());
                txtSuperficie.Text = superficieAntes.ToString().Trim(); 
               
                metros1Antes = Convert.ToDecimal(renglon.Row.ItemArray[11].ToString().Trim());
                orientacion1Antes = renglon.Row.ItemArray[12].ToString().Trim();
                colindante1Antes = renglon.Row.ItemArray[13].ToString().Trim();

                txtMetros1.Text = metros1Antes.ToString();
                txtCol1.Text = orientacion1Antes;
                txtColindancia1.Text = colindante1Antes;

                metros2Antes = Convert.ToDecimal(renglon.Row.ItemArray[14].ToString().Trim());
                orientacion2Antes = renglon.Row.ItemArray[15].ToString().Trim();
                colindante2Antes = renglon.Row.ItemArray[16].ToString().Trim();

                txtMetros2.Text = metros2Antes.ToString();
                txtCol2.Text = orientacion2Antes;
                txtColindancia2.Text = colindante2Antes;
              
                metros3Antes = Convert.ToDecimal(renglon.Row.ItemArray[17].ToString().Trim());
                orientacion3Antes = renglon.Row.ItemArray[18].ToString().Trim();
                colindante3Antes = renglon.Row.ItemArray[19].ToString().Trim();

                txtMetros3.Text = metros3Antes.ToString();
                txtCol3.Text = orientacion3Antes;
                txtColindancia3.Text = colindante3Antes;

                metros4Antes = Convert.ToDecimal(renglon.Row.ItemArray[20].ToString().Trim());
                orientacion4Antes = renglon.Row.ItemArray[21].ToString().Trim();
                colindante4Antes = renglon.Row.ItemArray[22].ToString().Trim();

                txtMetros4.Text = metros4Antes.ToString();
                txtCol4.Text = orientacion4Antes;
                txtColindancia4.Text = colindante4Antes;
                             
                nombreoficialAntes = renglon.Row.ItemArray[23].ToString().Trim();
                txtNombreOficial.Text = nombreoficialAntes;
                seccionAntes = renglon.Row.ItemArray[24].ToString().Trim();
                txtSeccion.Text = seccionAntes;
                filaAntes = renglon.Row.ItemArray[25].ToString();
                clavelote=Convert.ToInt32(renglon.Row.ItemArray[26].ToString());
                idMunicipio= Convert.ToInt32(renglon.Row.ItemArray[27].ToString());
                idColonia = Convert.ToInt32(renglon.Row.ItemArray[28].ToString());
                txtVersionPlano.Text = renglon.Row.ItemArray[29].ToString().Trim();
            }
            catch { }



            //verificamos si se puede actualizar la información

            if (clavelote!=0)
            {
                ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                con = new SqlConnection();
                cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                string strVersion;
                string servidor = servidorvinculado(convertirMpioADel(idMunicipio));
                if (servidor == "" || servidor == "Error")
                {
                    MessageBox.Show("Ocurrio un error, no es posible actualizar la informacion cartografica del lote en la base de datos. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                try
                {
                    string strServer = "Select Version from ";
                    strServer = strServer + " " + servidorvinculado(convertirMpioADel(idMunicipio));
                    cmd.Connection = con;

                    strVersion = ".dbo.Version ";
                    cmd.CommandText = strServer + " " + strVersion;
                    con.Open();
                    // string res = cmd.ExecuteScalar().ToString();
                    if (cmd.ExecuteScalar().ToString() != null)
                    {
                        lblconexion.Content = "Conexion Exitosa";
                        cmd_Aceptar.IsEnabled = true;
                    }
                    else
                    {

                    }
                }
                catch(Exception error)
                {
                    if (convertirMpioADel(idMunicipio) == 69 || convertirMpioADel(idMunicipio) == 66)
                    {
                        lblconexion.Content = "Conexion-Estatal";
                        cmd_Aceptar.IsEnabled = true;
                        actualizadsoloEstatal = true;
                    }
                    else
                    {
                        lblconexion.Content = "Conexion Fallida";
                        MessageBox.Show("Ocurrio un error, No es posible actualizar la informacion cartografica del lote en este momento.\n\nError:  " + error.Message, "Advertencia", MessageBoxButton.OK, MessageBoxImage.Error);
                        cmd_Aceptar.IsEnabled = false;
                    }
                }


            }
        }

        private void cmd_Cancelar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        
       

        public string servidorvinculado(int iddel)
        {
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            cmd.Connection = con;
            //// se verifica la fecha de nacimiento del solicitante, si es correcto el dato
           string nombreServidorDel="";
           string str = "SELECT'[' +CAST(NombreDelServer as varchar)+'\\'+CAST(NomInstancia as varchar)+ISNULL( CASE when NumPuerto>0 then  ','+CAST(NumPuerto as varchar) end,'')+'].'+CAST(NombreBD as varchar) from CatalogoDeVPN where IdDelegacion= '" + iddel + "' ";
           cmd.CommandText = str;
           con.Open();
           try
           {
               nombreServidorDel = System.Convert.ToString(cmd.ExecuteScalar());
           }
           catch
           {
              nombreServidorDel = "Error";
           }
           con.Close();
           return nombreServidorDel;
 
        }


        public int convertirMpioADel(int idmunicipio)
        {
            int idDelMun = 0;
            switch (idmunicipio)
            {
                case 1: idDelMun = 12; break;
                case 2: idDelMun = 11; break;
                case 3: idDelMun = 7; break;
                case 4: idDelMun = 13; break;
                case 5: idDelMun = 4; break;
                case 6: idDelMun = 66; break;
                case 7: idDelMun = 19; break;
                case 8: idDelMun = 67; break;
                case 9: idDelMun = 20; break;
                case 10: idDelMun = 4; break;
                case 11: idDelMun = 65; break;
                case 12: idDelMun = 17; break;
                case 13: idDelMun = 6; break;
                case 14: idDelMun = 8; break;
                case 15: idDelMun = 68; break;
                case 16: idDelMun = 6; break;
                case 17: idDelMun = 69; break;
                case 18: idDelMun = 14; break;
                case 19: idDelMun = 18; break;
                case 20: idDelMun = 6; break;
                case 21: idDelMun = 13; break;
                case 22: idDelMun = 1; break;
                case 23: idDelMun = 4; break;
                case 24: idDelMun = 8; break;
                case 25: idDelMun = 8; break;
                case 26: idDelMun = 66; break;
                case 27: idDelMun = 2; break;
                case 28: idDelMun = 13; break;
                case 29: idDelMun = 13; break;
                case 30: idDelMun = 6; break;
                case 31: idDelMun = 66; break;
                case 32: idDelMun = 3; break;
                case 33: idDelMun = 9; break;
                case 34: idDelMun = 6; break;
                case 35: idDelMun = 4; break;
                case 36: idDelMun = 6; break;
                case 37: idDelMun = 15; break;
                case 38: idDelMun = 5; break;
                case 39: idDelMun = 66; break;
                case 40: idDelMun = 10; break;
                case 41: idDelMun = 6; break;
                case 42: idDelMun = 6; break;
                case 43: idDelMun = 65; break;
                case 44: idDelMun = 9; break;
            }
            return idDelMun;
        }
        //EDITANDO INFORMACIÓN SOLO EN LA ESTATAL. 
        /*       
        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;

            string seccion;
            string nombreoficial;
            string orientacion1;
            string colindante1;
            string orientacion2;
            string colindante2;
            string orientacion3;
            string colindante3;
            string orientacion4;
            string colindante4;
            decimal metros1;
            decimal metros2;
            decimal metros3;
            decimal metros4;
            double superficie;


            nombreoficial = txtNombreOficial.Text.ToString().Trim();



            try
            {
                superficie = Convert.ToDouble(txtSuperficie.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                superficie = 0;
            }


            seccion = txtSeccion.Text.Trim();


            try
            {
                metros1 = Convert.ToDecimal(txtMetros1.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros1 = 0;
            }

            colindante1 = txtColindancia1.Text.Trim();
            orientacion1 = txtCol1.Text.Trim();


            try
            {
                metros2 = Convert.ToDecimal(txtMetros2.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros2 = 0;
            }

            colindante2 = txtColindancia2.Text.Trim();
            orientacion2 = txtCol2.Text.Trim();

            try
            {
                metros3 = Convert.ToDecimal(txtMetros3.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros3 = 0;
            }

            colindante3 = txtColindancia3.Text.Trim();
            orientacion3 = txtCol3.Text.Trim();

            try
            {
                metros4 = Convert.ToDecimal(txtMetros4.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros4 = 0;
            }
            colindante4 = txtColindancia4.Text.Trim();
            orientacion4 = txtCol4.Text.Trim();





            string str;
            cmd.Connection = con;
            string modificaciones = "";
            // update catcolonia para actualizar el nombre oficial del asentamiento 
            if (nombreoficialAntes != nombreoficial)
            {
                str = "update catcolonia  set ";
                str = str + " enviar = 1, fechaultimamod = getdate(),IdEmpModifica= '" + clave_empleado + "', ";
                str = str + " NOMBRE_OFICIAL = '" + nombreoficial + "' where idcolonia = " + idColonia + " and idmunicipio = " + idMunicipio;
                cmd.CommandText = str;
                //if (nombreoficial != "SIN_NOMBRE_OFICIAL")
                if (nombreoficial != nombreoficialAntes)
                {
                    try
                    {

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();

                        modificaciones = modificaciones + "NOC: " + nombreoficialAntes + ">" + nombreoficial.Trim() + "; "; ;
                        realizo_modificacion = true;
                    }
                    catch
                    {
                        MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia en la base de datos...", "Advertencia - Accion no completada");
                        return;
                    }
                }
            }


            cmd.Connection = con;
            str = "update lotes set ";
            str = str + " enviar = 1, fechaultimamod = getdate(), ";
            str = str + " IdEmpModifica= '" + clave_empleado + "' ";
            cmd.Connection = con;
            string indice = "";
            int punto = superficie.ToString().IndexOf('.');

            if (superficie.ToString().Substring(punto + 1, superficie.ToString().Length - (punto + 1)).Length <= 2)
            {
                indice = superficie.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {

                indice = superficie.ToString("0.000", CultureInfo.InvariantCulture);
            }

            // update lotes para actualizar la informacion de medidas y colindancias del lote 

            if (seccionAntes != seccion)
            {
                modificaciones = modificaciones + "SE:" + seccionAntes + ">" + seccion.Trim() + "; ";
                str = str + " ,seccion= '" + seccion + "'";
                realizo_modificacion = true;
            }
            if (superficieAntes != superficie)
            {
                modificaciones = modificaciones + "SU:" + superficieAntes + ">" + superficie + "; ";
                str = str + " ,superficie= '" + indice + "'";
                realizo_modificacion = true;
            }
            if (orientacion1Antes != orientacion1)
            {
                modificaciones = modificaciones + "O1:" + orientacion1Antes + ">" + orientacion1.Trim() + "; ";
                str = str + " ,colin1= '" + orientacion1 + "'";
                realizo_modificacion = true;
            }
            if (metros1Antes != metros1)
            {
                modificaciones = modificaciones + "M1:" + metros1Antes + ">" + metros1 + "; ";
                str = str + " ,metros1= '" + metros1 + "'";
                realizo_modificacion = true;
            }

            if (colindante1Antes != colindante1)
            {
                modificaciones = modificaciones + "C1:" + colindante1Antes + ">" + colindante1.Trim() + "; ";
                str = str + " ,con_quien1= '" + colindante1 + "'";
                realizo_modificacion = true;
            }


            if (orientacion2Antes != orientacion2)
            {
                modificaciones = modificaciones + "O2:" + orientacion2Antes + ">" + orientacion2.Trim() + "; ";
                str = str + " ,colin2= '" + orientacion2 + "'";
                realizo_modificacion = true;
            }
            if (metros2Antes != metros2)
            {
                modificaciones = modificaciones + "M2:" + metros2Antes + ">" + metros2 + "; ";
                str = str + " ,metros2= '" + metros2 + "'";
                realizo_modificacion = true;
            }

            if (colindante2Antes != colindante2)
            {
                modificaciones = modificaciones + "C2:" + colindante2Antes + ">" + colindante2.Trim() + "; ";
                str = str + " ,con_quien2= '" + colindante2 + "'";
                realizo_modificacion = true;
            }


            if (orientacion3Antes != orientacion3)
            {
                modificaciones = modificaciones + "O3:" + orientacion3Antes + ">" + orientacion3.Trim() + "; ";
                str = str + " ,colin3= '" + orientacion3 + "'";
                realizo_modificacion = true;
            }
            if (metros3Antes != metros3)
            {
                modificaciones = modificaciones + "M3:" + metros3Antes + ">" + metros3 + "; ";
                str = str + " ,metros3= '" + metros3 + "'";
                realizo_modificacion = true;
            }

            if (colindante3Antes != colindante3)
            {
                modificaciones = modificaciones + "C3:" + colindante3Antes + ">" + colindante3.Trim() + "; ";
                str = str + " ,con_quien3= '" + colindante3 + "'";
                realizo_modificacion = true;
            }

            if (orientacion4Antes != orientacion4)
            {
                modificaciones = modificaciones + "O4:" + orientacion4Antes + ">" + orientacion4.Trim() + "; ";
                str = str + " ,colin4= '" + orientacion4 + "'";
                realizo_modificacion = true;
            }
            if (metros4Antes != metros4)
            {
                modificaciones = modificaciones + "M4:" + metros4Antes + ">" + metros4 + "; ";
                str = str + " ,metros4= '" + metros4 + "'";
                realizo_modificacion = true;
            }

            if (colindante4Antes.Trim() != colindante4.Trim())
            {
                modificaciones = modificaciones + "C4:" + colindante4Antes + ">" + colindante4.Trim() + "; ";
                str = str + " ,con_quien4= '" + colindante4 + "'";
                realizo_modificacion = true;
            }


            str = str + " where idlote = " + clavelote;
            cmd.CommandText = str;
            if (realizo_modificacion == true)
            {
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                    con.Open();
                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        con.Close();
                        ClsSeguimiento.idelemento = numEscritura;
                        ClsSeguimiento.idaccion = Tipo_Accion.Editar_Cartografia;
                        ClsSeguimiento.idoperador = clave_empleado;
                        ClsSeguimiento.fechaoperacion = DateTime.Now;
                        ClsSeguimiento.fecharegistro = DateTime.Now;
                        ClsSeguimiento.cantidadoperacion = 0;
                        ClsSeguimiento.soporte_sustento = "";
                        ClsSeguimiento.observaciones = modificaciones;
                        ClsSeguimiento.estatus = "A";
                        if (ClsSeguimiento.Guarda_Seguimiento() == true)
                        {
                            ClsSeguimiento.InsertarRegistro("");
                            System.Windows.RoutedEventArgs argumento;
                            object vacio = null;
                            argumento = (System.Windows.RoutedEventArgs)vacio;
                            MessageBox.Show("Modificación Registrada", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                            this.Close();
                            try
                            {
                                // ClsConfiguracion = new ClassConfiguracion();
                                /// ClsConfiguracion.Cargar_Datos();
                                con = new SqlConnection();
                                cmd = new SqlCommand();
                                con.ConnectionString = con.ConnectionString;
                                cmd.Connection = con;
                                con.Open();
                                // Registrar las escrituras como empaquetada paqenv = 1
                                str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wEditarCartografia','Lotes','" + clavelote + "','Editó información referente al lote', 'IdLote:" + clavelote + "')";
                                cmd.CommandText = str;
                                cmd.ExecuteNonQuery();
                                con.Close();
                            }
                            catch { }

                        }

                    }
                }
                catch
                {
                    MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la base de datos...", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            { //MessageBox.Show("No se detectó ninguna modificación..", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }

        }*/

        // ACEPTAR EDITNADO INFORMACION EN LA DELEGACIÓN
        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            con.ConnectionString = cadenaConexion;
            
            string seccion;
            string nombreoficial;
            string orientacion1;
            string colindante1;
            string orientacion2;
            string colindante2;
            string orientacion3;
            string colindante3;
            string orientacion4;
            string colindante4;
            decimal metros1;
            decimal metros2;
            decimal metros3;
            decimal metros4;
            double superficie;
           

            nombreoficial = txtNombreOficial.Text.ToString().Trim();

           

            try
            {
                superficie = Convert.ToDouble(txtSuperficie.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                superficie = 0;
            }
          

            seccion = txtSeccion.Text.Trim();


            try
            {
                metros1 = Convert.ToDecimal(txtMetros1.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros1 = 0;
            }
          
            colindante1 = txtColindancia1.Text.Trim();
            orientacion1 = txtCol1.Text.Trim();


            try
            {
                metros2 = Convert.ToDecimal(txtMetros2.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros2 = 0;
            }
           
            colindante2 = txtColindancia2.Text.Trim();
            orientacion2 = txtCol2.Text.Trim();

            try
            {
                metros3 = Convert.ToDecimal(txtMetros3.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros3 = 0;
            }
           
            colindante3 = txtColindancia3.Text.Trim();
            orientacion3 = txtCol3.Text.Trim();

            try
            {
                metros4 = Convert.ToDecimal(txtMetros4.Text.Trim());

            }
            catch
            {
                // MessageBox.Show("Mestros 1 tiene valor 0, favor de verificar si esta informacion es correcta");
                //return; 
                metros4 = 0;
            }
            colindante4 = txtColindancia4.Text.Trim();
            orientacion4 = txtCol4.Text.Trim();
            string str = "";

            string servidor = servidorvinculado(convertirMpioADel(idMunicipio));
            if (servidor=="" || servidor=="Error")
            {
                MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la base de datos. \n\nError: No existe el servidor en la BD.", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (actualizadsoloEstatal == true)
            {
                //***********************************************************************  
                //LA MODIFICACION SE HACE SOLO EN LA ESTATAL SI NO HAY CONEXION, OJO SOLO PARA LAS DELEGACIONES DE TULA Y JAUMAVE 
                //***********************************************************************

                string strServer = "Update";
               // strServer = strServer + " " + servidorvinculado(convertirMpioADel(idMunicipio));
                cmd.Connection = con;
                string modificaciones = "";

                if (nombreoficialAntes != nombreoficial)
                {
                    //   //ACTUALIZA EL NOMBRE OFICIAL DE LA COLONIA EN LA BASE DE LA  DELEGACION
                    str = ".dbo.CatColonia set ";
                    str = str + " enviar = 1, fechaultimamod = getdate(),IdEmpModifica= '" + clave_empleado + "', ";
                    str = str + " NOMBRE_OFICIAL = '" + nombreoficial + "' where idcolonia = " + idColonia + " and idmunicipio = " + idMunicipio;
                   
  
                        try
                        {

                            con.Open();
                           
                                //ACTUALIZA EL NOMBRE OFICIAL DE LA COLONIA EN LA BASE DE DATOS ESTATAL
                                strServer = "Update";
                                strServer = strServer + " " + servidorvinculado(0);
                                cmd.CommandTimeout = 0;
                                cmd.CommandText = strServer + " " + str; ;
                                if (cmd.ExecuteNonQuery() == 1)
                                {
                                    con.Close();
                                    modificaciones = modificaciones + "NOC: " + nombreoficialAntes + ">" + nombreoficial.Trim() + "; "; ;
                                    realizo_modificacion = true;

                                }
                                else
                                {

                                    MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia en la estatal.", "Advertencia - Accion no completada");
                                    return;

                                }


                            

                        }
                        catch (Exception error)
                        {
                            MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia.\n\nError: " + error.Message, "Advertencia - Accion no completada");
                            return;
                       }
                    
                }

                //ACTUALIZA TABLA LOTES EN LA DELEGACION
                strServer = "Update";              
                str = ".dbo.Lotes set ";

                str = str + " enviar = 1, fechaultimamod = getdate(), ";
                str = str + " IdEmpModifica= '" + clave_empleado + "' ";
                cmd.Connection = con;
                string indice = "";
                int punto = superficie.ToString().IndexOf('.');

                if (superficie.ToString().Substring(punto + 1, superficie.ToString().Length - (punto + 1)).Length <= 2)
                {
                    indice = superficie.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else
                {

                    indice = superficie.ToString("0.000", CultureInfo.InvariantCulture);
                }

                // update lotes para actualizar la informacion de medidas y colindancias del lote 

                if (seccionAntes != seccion)
                {
                    modificaciones = modificaciones + "SE:" + seccionAntes + ">" + seccion.Trim() + "; ";
                    str = str + " ,seccion= '" + seccion + "'";
                    realizo_modificacion = true;
                }
                if (superficieAntes.ToString() != indice)
                {
                    modificaciones = modificaciones + "SU:" + superficieAntes + ">" + superficie + "; ";
                    str = str + " ,superficie= '" + indice + "', superfici2='" + indice + "'";
                    realizo_modificacion = true;
                }
                if (orientacion1Antes != orientacion1)
                {
                    modificaciones = modificaciones + "O1:" + orientacion1Antes + ">" + orientacion1.Trim() + "; ";
                    str = str + " ,colin1= '" + orientacion1 + "'";
                    realizo_modificacion = true;
                }
                if (metros1Antes != metros1)
                {
                    modificaciones = modificaciones + "M1:" + metros1Antes + ">" + metros1 + "; ";
                    str = str + " ,metros1= '" + metros1 + "'";
                    realizo_modificacion = true;
                }

                if (colindante1Antes != colindante1)
                {
                    modificaciones = modificaciones + "C1:" + colindante1Antes + ">" + colindante1.Trim() + "; ";
                    str = str + " ,con_quien1= '" + colindante1 + "'";
                    realizo_modificacion = true;
                }


                if (orientacion2Antes != orientacion2)
                {
                    modificaciones = modificaciones + "O2:" + orientacion2Antes + ">" + orientacion2.Trim() + "; ";
                    str = str + " ,colin2= '" + orientacion2 + "'";
                    realizo_modificacion = true;
                }
                if (metros2Antes != metros2)
                {
                    modificaciones = modificaciones + "M2:" + metros2Antes + ">" + metros2 + "; ";
                    str = str + " ,metros2= '" + metros2 + "'";
                    realizo_modificacion = true;
                }

                if (colindante2Antes != colindante2)
                {
                    modificaciones = modificaciones + "C2:" + colindante2Antes + ">" + colindante2.Trim() + "; ";
                    str = str + " ,con_quien2= '" + colindante2 + "'";
                    realizo_modificacion = true;
                }


                if (orientacion3Antes != orientacion3)
                {
                    modificaciones = modificaciones + "O3:" + orientacion3Antes + ">" + orientacion3.Trim() + "; ";
                    str = str + " ,colin3= '" + orientacion3 + "'";
                    realizo_modificacion = true;
                }
                if (metros3Antes != metros3)
                {
                    modificaciones = modificaciones + "M3:" + metros3Antes + ">" + metros3 + "; ";
                    str = str + " ,metros3= '" + metros3 + "'";
                    realizo_modificacion = true;
                }

                if (colindante3Antes != colindante3)
                {
                    modificaciones = modificaciones + "C3:" + colindante3Antes + ">" + colindante3.Trim() + "; ";
                    str = str + " ,con_quien3= '" + colindante3 + "'";
                    realizo_modificacion = true;
                }

                if (orientacion4Antes != orientacion4)
                {
                    modificaciones = modificaciones + "O4:" + orientacion4Antes + ">" + orientacion4.Trim() + "; ";
                    str = str + " ,colin4= '" + orientacion4 + "'";
                    realizo_modificacion = true;
                }
                if (metros4Antes != metros4)
                {
                    modificaciones = modificaciones + "M4:" + metros4Antes + ">" + metros4 + "; ";
                    str = str + " ,metros4= '" + metros4 + "'";
                    realizo_modificacion = true;
                }

                if (colindante4Antes.Trim() != colindante4.Trim())
                {
                    modificaciones = modificaciones + "C4:" + colindante4Antes + ">" + colindante4.Trim() + "; ";
                    str = str + " ,con_quien4= '" + colindante4 + "'";
                    realizo_modificacion = true;
                }


                str = str + " where idlote = " + clavelote;
               

                if (realizo_modificacion == true)
                {
                    try
                    {
                        con.Open();



                        
                            //ACTUALIZA TABLA LOTES EN LA BASE DE DATOS ESTATAL
                            strServer = "Update";
                            strServer = strServer + " " + servidorvinculado(0);
                            cmd.CommandTimeout = 0;
                            cmd.CommandText = strServer + " " + str;
                            if (cmd.ExecuteNonQuery() == 1)
                            {

                                con.Close();
                                ClsSeguimiento.idelemento = numEscritura;
                                ClsSeguimiento.idaccion = Tipo_Accion.Editar_Cartografia;
                                ClsSeguimiento.idoperador = clave_empleado;
                                ClsSeguimiento.fechaoperacion = DateTime.Now;
                                ClsSeguimiento.fecharegistro = DateTime.Now;
                                ClsSeguimiento.cantidadoperacion = 0;
                                ClsSeguimiento.soporte_sustento = "";
                                ClsSeguimiento.observaciones = modificaciones;
                                ClsSeguimiento.estatus = "A";
                                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                                {
                                    ClsSeguimiento.InsertarRegistro("");
                                    System.Windows.RoutedEventArgs argumento;
                                    object vacio = null;
                                    argumento = (System.Windows.RoutedEventArgs)vacio;
                                    MessageBox.Show("Modificación Registrada", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                                    this.Close();
                                    try
                                    {

                                        con = new SqlConnection();
                                        cmd = new SqlCommand();
                                        con.ConnectionString = cadenaConexion;
                                        //con.ConnectionString = con.ConnectionString;
                                        cmd.Connection = con;
                                        con.Open();
                                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wEditarCartografia','Lotes','" + clavelote + "','Editó información referente al lote', 'IdLote:" + clavelote + " " + modificaciones + "')";
                                        cmd.CommandText = str;
                                        cmd.CommandTimeout = 0;
                                        cmd.ExecuteNonQuery();
                                        con.Close();
                                    }
                                    catch { }

                                }
                            }
                            else
                            {
                                MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la estatal", "Advertencia - Accion no completada");
                                return;
                            }
                       
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote.\n\nError:  " + error.Message, "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                { //MessageBox.Show("No se detectó ninguna modificación..", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            else 
            {
                
                //***********************************************************************  
                 //LA MODIFICACION SE HACE TANTO EN DELEGACION COMO ESTATAL 
                //***********************************************************************
            
                string strServer = "Update";
                strServer = strServer + " " + servidorvinculado(convertirMpioADel(idMunicipio));
                cmd.Connection = con;
                string modificaciones = "";

                if (nombreoficialAntes != nombreoficial)
                {
                    //   //ACTUALIZA EL NOMBRE OFICIAL DE LA COLONIA EN LA BASE DE LA  DELEGACION
                    str = ".dbo.CatColonia set ";
                    str = str + " enviar = 1, fechaultimamod = getdate(),IdEmpModifica= '" + clave_empleado + "', ";
                    str = str + " NOMBRE_OFICIAL = '" + nombreoficial + "' where idcolonia = " + idColonia + " and idmunicipio = " + idMunicipio;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = strServer + " " + str;



                    if (nombreoficial != nombreoficialAntes)
                    {
                        try
                        {

                            con.Open();
                            if (cmd.ExecuteNonQuery() == 1)
                            {
                                //ACTUALIZA EL NOMBRE OFICIAL DE LA COLONIA EN LA BASE DE DATOS ESTATAL
                                strServer = "Update";
                                strServer = strServer + " " + servidorvinculado(0);
                                cmd.CommandTimeout = 0;
                                cmd.CommandText = strServer + " " + str; ;
                                if (cmd.ExecuteNonQuery() == 1)
                                {
                                    con.Close();
                                    modificaciones = modificaciones + "NOC: " + nombreoficialAntes + ">" + nombreoficial.Trim() + "; "; ;
                                    realizo_modificacion = true;

                                }
                                else
                                {

                                    MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia en la estatal.", "Advertencia - Accion no completada");
                                    return;

                                }


                            }
                            else
                            {

                                MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia en la delegación.", "Advertencia - Accion no completada");
                                return;

                            }

                        }
                        catch (Exception error)
                        {
                            MessageBox.Show("Ocurrio un error, no fue posible actualizar el nombre oficial de la colonia.\n\nError: " + error.Message, "Advertencia - Accion no completada");
                            return;
                        }
                    }
                }

                //ACTUALIZA TABLA LOTES EN LA DELEGACION
                strServer = "Update";
                strServer = strServer + " " + servidorvinculado(convertirMpioADel(idMunicipio));
                str = ".dbo.Lotes set ";

                str = str + " enviar = 1, fechaultimamod = getdate(), ";
                str = str + " IdEmpModifica= '" + clave_empleado + "' ";
                cmd.Connection = con;
                string indice = "";
                int punto = superficie.ToString().IndexOf('.');

                if (superficie.ToString().Substring(punto + 1, superficie.ToString().Length - (punto + 1)).Length <= 2)
                {
                    indice = superficie.ToString("0.00", CultureInfo.InvariantCulture);
                }
                else
                {

                    indice = superficie.ToString("0.000", CultureInfo.InvariantCulture);
                }

                // update lotes para actualizar la informacion de medidas y colindancias del lote 

                if (seccionAntes != seccion)
                {
                    modificaciones = modificaciones + "SE:" + seccionAntes + ">" + seccion.Trim() + "; ";
                    str = str + " ,seccion= '" + seccion + "'";
                    realizo_modificacion = true;
                }
                if (superficieAntes.ToString() != indice)
                {
                    modificaciones = modificaciones + "SU:" + superficieAntes + ">" + superficie + "; ";
                    str = str + " ,superficie= '" + indice + "', superfici2='" + indice + "'";
                    realizo_modificacion = true;
                }
                if (orientacion1Antes != orientacion1)
                {
                    modificaciones = modificaciones + "O1:" + orientacion1Antes + ">" + orientacion1.Trim() + "; ";
                    str = str + " ,colin1= '" + orientacion1 + "'";
                    realizo_modificacion = true;
                }
                if (metros1Antes != metros1)
                {
                    modificaciones = modificaciones + "M1:" + metros1Antes + ">" + metros1 + "; ";
                    str = str + " ,metros1= '" + metros1 + "'";
                    realizo_modificacion = true;
                }

                if (colindante1Antes != colindante1)
                {
                    modificaciones = modificaciones + "C1:" + colindante1Antes + ">" + colindante1.Trim() + "; ";
                    str = str + " ,con_quien1= '" + colindante1 + "'";
                    realizo_modificacion = true;
                }


                if (orientacion2Antes != orientacion2)
                {
                    modificaciones = modificaciones + "O2:" + orientacion2Antes + ">" + orientacion2.Trim() + "; ";
                    str = str + " ,colin2= '" + orientacion2 + "'";
                    realizo_modificacion = true;
                }
                if (metros2Antes != metros2)
                {
                    modificaciones = modificaciones + "M2:" + metros2Antes + ">" + metros2 + "; ";
                    str = str + " ,metros2= '" + metros2 + "'";
                    realizo_modificacion = true;
                }

                if (colindante2Antes != colindante2)
                {
                    modificaciones = modificaciones + "C2:" + colindante2Antes + ">" + colindante2.Trim() + "; ";
                    str = str + " ,con_quien2= '" + colindante2 + "'";
                    realizo_modificacion = true;
                }


                if (orientacion3Antes != orientacion3)
                {
                    modificaciones = modificaciones + "O3:" + orientacion3Antes + ">" + orientacion3.Trim() + "; ";
                    str = str + " ,colin3= '" + orientacion3 + "'";
                    realizo_modificacion = true;
                }
                if (metros3Antes != metros3)
                {
                    modificaciones = modificaciones + "M3:" + metros3Antes + ">" + metros3 + "; ";
                    str = str + " ,metros3= '" + metros3 + "'";
                    realizo_modificacion = true;
                }

                if (colindante3Antes != colindante3)
                {
                    modificaciones = modificaciones + "C3:" + colindante3Antes + ">" + colindante3.Trim() + "; ";
                    str = str + " ,con_quien3= '" + colindante3 + "'";
                    realizo_modificacion = true;
                }

                if (orientacion4Antes != orientacion4)
                {
                    modificaciones = modificaciones + "O4:" + orientacion4Antes + ">" + orientacion4.Trim() + "; ";
                    str = str + " ,colin4= '" + orientacion4 + "'";
                    realizo_modificacion = true;
                }
                if (metros4Antes != metros4)
                {
                    modificaciones = modificaciones + "M4:" + metros4Antes + ">" + metros4 + "; ";
                    str = str + " ,metros4= '" + metros4 + "'";
                    realizo_modificacion = true;
                }

                if (colindante4Antes.Trim() != colindante4.Trim())
                {
                    modificaciones = modificaciones + "C4:" + colindante4Antes + ">" + colindante4.Trim() + "; ";
                    str = str + " ,con_quien4= '" + colindante4 + "'";
                    realizo_modificacion = true;
                }


                str = str + " where idlote = " + clavelote;
                cmd.CommandTimeout = 0;
                cmd.CommandText = strServer + " " + str;

                if (realizo_modificacion == true)
                {
                    try
                    {
                        con.Open();



                        if (cmd.ExecuteNonQuery() == 1)
                        {
                            //ACTUALIZA TABLA LOTES EN LA BASE DE DATOS ESTATAL
                            strServer = "Update";
                            strServer = strServer + " " + servidorvinculado(0);
                            cmd.CommandTimeout = 0;
                            cmd.CommandText = strServer + " " + str;
                            if (cmd.ExecuteNonQuery() == 1)
                            {

                                con.Close();
                                ClsSeguimiento.idelemento = numEscritura;
                                ClsSeguimiento.idaccion = Tipo_Accion.Editar_Cartografia;
                                ClsSeguimiento.idoperador = clave_empleado;
                                ClsSeguimiento.fechaoperacion = DateTime.Now;
                                ClsSeguimiento.fecharegistro = DateTime.Now;
                                ClsSeguimiento.cantidadoperacion = 0;
                                ClsSeguimiento.soporte_sustento = "";
                                ClsSeguimiento.observaciones = modificaciones;
                                ClsSeguimiento.estatus = "A";
                                if (ClsSeguimiento.Guarda_Seguimiento() == true)
                                {
                                    ClsSeguimiento.InsertarRegistro("");
                                    System.Windows.RoutedEventArgs argumento;
                                    object vacio = null;
                                    argumento = (System.Windows.RoutedEventArgs)vacio;
                                    MessageBox.Show("Modificación Registrada", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                                    this.Close();
                                    try
                                    {

                                        con = new SqlConnection();
                                        cmd = new SqlCommand();
                                        con.ConnectionString = cadenaConexion;
                                        //con.ConnectionString = con.ConnectionString;
                                        cmd.Connection = con;
                                        con.Open();
                                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wEditarCartografia','Lotes','" + clavelote + "','Editó información referente al lote', 'IdLote:" + clavelote + " " + modificaciones + "')";
                                        cmd.CommandText = str;
                                        cmd.CommandTimeout = 0;
                                        cmd.ExecuteNonQuery();
                                        con.Close();
                                    }
                                    catch { }

                                }
                            }
                            else
                            {
                                MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la estatal", "Advertencia - Accion no completada");
                                return;
                            }
                        }
                        else
                        {

                            MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote en la Delegacion, Porfavor intentelo más tarde...", "Advertencia - Accion no completada");
                            return;

                        }
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show("Ocurrio un error, no fue posible actualizar la informacion cartografica del lote.\n\nError:  " + error.Message, "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                { //MessageBox.Show("No se detectó ninguna modificación..", "Advertencia - Accion no completada", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }



        }

        private void txtFila_KeyDown(object sender, KeyEventArgs e)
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
                txtNombreOficial.Focus();
            }
        }

        private void txtNombreOficial_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtSuperficie.Focus();
            }
        }

        private void txtSuperficie_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMetros1.Focus();
            }
        }

        private void txtMetros1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCol1.Focus();
            }
        }

        private void txtCol1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtColindancia1.Focus();
            }
        }

        private void txtColindancia1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMetros2.Focus();
            }
        }

        private void txtMetros2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCol2.Focus();
            }


        }
        
        private void txtCol2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtColindancia2.Focus();
            }
        }

        private void txtColindancia2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMetros3.Focus();
            }
        }

        private void txtMetros3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCol3.Focus();
            }
        }
        
        private void txtCol3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtColindancia3.Focus();
            }
        }

        private void txtColindancia3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMetros4.Focus();
            }
        }

        private void txtMetros4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCol4.Focus();
            }
        }

        private void txtCol4_KeyDown(object sender, KeyEventArgs e)
        {
         if (e.Key == Key.Return)
            {
                txtColindancia4.Focus();
            }
        }
        
        private void txtColindancia4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmd_Aceptar.Focus();
            }
        }

        private void txtMetros1_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
           int ascci = Convert.ToInt32(Convert.ToChar(e.Text));
     
        if ((ascci >= 48 && ascci <= 57 ) || ascci==46)
              e.Handled = false;
         else e.Handled = true;
     
        }
        
        private void txtMetros2_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int ascci = Convert.ToInt32(Convert.ToChar(e.Text));

            if ((ascci >= 48 && ascci <= 57) || ascci == 46)
                e.Handled = false;
            else e.Handled = true;

        }
        
        private void txtMetros3_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int ascci = Convert.ToInt32(Convert.ToChar(e.Text));

            if ((ascci >= 48 && ascci <= 57) || ascci == 46)
                e.Handled = false;
            else e.Handled = true;
        }
        
        private void txtMetros4PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
           int ascci = Convert.ToInt32(Convert.ToChar(e.Text));
        
       if ((ascci >= 48 && ascci <= 57 ) || ascci==46)
             e.Handled = false;
         else e.Handled = true;
     

        }
        
        private void txtSuperficie_PreviewTextInput(object sender, TextCompositionEventArgs e)
             {
                 int ascci = Convert.ToInt32(Convert.ToChar(e.Text));

                 if ((ascci >= 48 && ascci <= 57) || ascci == 46)
                     e.Handled = false;
                 else e.Handled = true;
             }
        

       

       

        

       

       

       

        
       
    }
}
