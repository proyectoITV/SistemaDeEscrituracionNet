using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
namespace WpfApplication2
{


    #region Enumeraciones

    //Para definir los diferentes calificadores de tipo de operacion
    
    public enum Tipo_Accion
    {
        Indefinido = 0,
        VoBo_Delegacion = 58,
        VoBo_Tecnica = 59,
        VoBo_Finanzas = 60,
        VoBo_Juridico = 61,

        Envio_Certificacion = 62,
        Envio_FirmasInternas = 63,
        Envio_Resguardo = 64,
        Envio_RPP = 65,
        Envio_SelloFirma = 79,
        Envio_FirmasDirectorGral = 80,
        Envio_FirmasDirecrorJur = 93,

        Impresion_Escritura = 66,
        Reimpresion_Escritura = 78,
        Editar_Cartografia = 84,

        Recepcion_Delegacion = 67,
        Recepcion_Certificacion = 68,
        Recepcion_FirmasInternas = 69,
        Rececpicon_RPP = 70,
        Recepcion_SelloFirma = 81,
        Recepcion_FirmasDirectorGral = 82,
        Recepcion_FirmasDirectorJur =94,
        Recepcion_Error = 88,

        Rechazado_Tecnica = 71,
        Rechazado_Finanzas = 72,
        Rechazado_Juridico = 73,
        Detenido_Delegacion = 74,

        Escritura_Entregada = 75,
        Definicion_de_Plantillas = 76,
        Asignacion_de_Plantillas = 77,

        Captura_de_Finca=85,
        //Deshcer_Ultima_Accion=89,
        Aprobacion_Impresion=91,
        Autorizacion_Especial=92,
        Escritura_Rechazada=99,
        Edicion_Datos_Solicicitud=103,
        Correccion_Juridico=89,
        CancelacionDeTramite_Escritura = 137,
        Recepcion_Expediente = 145,
        Envio_ResguardoDelegacion = 181,
    }

    public enum Resultado_ejecucion
    {
        OK,
        OK_con_registros,
        OK_sin_registros,
        error_conexion,
        error_consulta,
        error_spnoexiste,
        error_noidentificado
    }



    #endregion

    public class ClassSeguimiento
    {
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        #region Variables

        private Int32 i_cons;
        private Int32 i_consecutivo;
        private byte i_iddelegacion;
        private string i_idelemento;
        private Tipo_Accion i_idaccion;
        private Int32 i_idoperador;
        private DateTime i_fechaoperacion;
        private DateTime i_fecharegistro;
        private Single i_cantidadoperacion;
        private string i_soporte_sustento;
        private string i_observaciones;
        private string i_cadena_conexion;
        private string i_estatus;
        private char i_origen;
        public string query = "";
        #endregion

        #region Constructor

        public ClassSeguimiento()
        {
            i_cons = 0;
            //se inicializan las variables internas
            i_consecutivo = 0;
            //leer la configuracion para la delegacion
            i_iddelegacion = 0;
            i_idelemento = "";
            i_idaccion = Tipo_Accion.Indefinido;
            i_idoperador = 0;
            i_fechaoperacion = DateTime.Now;
            i_fecharegistro = DateTime.Now;
            i_cantidadoperacion = 0;
            i_soporte_sustento = "";
            i_observaciones = "";
            i_estatus = "A";
            i_origen = 'E';

        }


        #endregion

        #region Propiedades

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public Int32 consecutivo
        {
            get
            {
                return i_consecutivo;
            }
        }

        public Int32 cons
        {
            get
            {
                return i_cons;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public byte iddelegacion
        {
            get
            {
                return i_iddelegacion;
            }
            set
            {
                i_iddelegacion = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 


        public string idelemento
        {
            get
            {
                return i_idelemento;
            }
            set
            {
                i_idelemento = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public Tipo_Accion idaccion
        {
            get
            {
                return i_idaccion;
            }
            set
            {
                i_idaccion = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public Int32 idoperador
        {
            get
            {
                return i_idoperador;
            }
            set
            {
                i_idoperador = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public DateTime fechaoperacion
        {
            get
            {
                return i_fechaoperacion;
            }
            set
            {
                i_fechaoperacion = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public DateTime fecharegistro
        {
            get
            {
                return i_fecharegistro;
            }
            set
            {
                i_fecharegistro = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public Single cantidadoperacion
        {
            get
            {
                return i_cantidadoperacion;
            }
            set
            {
                i_cantidadoperacion = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public string soporte_sustento
        {
            get
            {
                return i_soporte_sustento;
            }
            set
            {
                i_soporte_sustento = value;
            }
        }


        public string estatus
        {
            get
            {
                return i_estatus;
            }
            set
            {
                i_estatus = value;
            }
        }
        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public string observaciones
        {
            get
            {
                return i_observaciones;
            }
            set
            {
                i_observaciones = value;
            }
        }



        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public string cadena_conexion
        {
            set
            {
                i_cadena_conexion = value;
            }
        }

        #endregion

        #region Metodos



        public Boolean Guarda_Seguimiento2(string server)
        {
            i_origen = 'E';
            string str;
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            if (ClsConfiguracion.nombaseEsc.ToUpper() != ("DCESTATAL").ToUpper())
            {
                if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137 || (Int32)i_idaccion == 75))
                {
                    i_origen = 'D';
                }

            }
            else if (ClsConfiguracion.nombaseEsc.ToUpper() == ("DCESTATAL").ToUpper())
            {
                i_origen = 'E';
                if ((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74)
                {
                    i_origen = 'D';
                }
            }


            //if (i_iddelegacion != 0)
            //    if (((ClsConfiguracion.nombase.ToUpper() != "BD_ESTATAL" || ClsConfiguracion.nombase.ToUpper() != "DCESTATAL") || ClsConfiguracion.nombase.ToUpper() == "PRUEBA") &&( (Int32)i_idaccion == 58 || (Int32)i_idaccion == 74))
            //    { i_origen = 'D'; }
            //    else if ((ClsConfiguracion.nombase.ToUpper() == "BD_ESTATAL" || ClsConfiguracion.nombase.ToUpper() == "DCESTATAL") && ((Int32)i_idaccion != 58 || (Int32)i_idaccion != 74))
            //    { i_origen = 'E'; }

            //if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137) && ClsConfiguracion.nombase.ToUpper().IndexOf("ESTATAL") < 0)

            //{ i_origen = 'D'; }
            //else if (((Int32)i_idaccion != 58 || (Int32)i_idaccion != 740) && ClsConfiguracion.nombase.ToUpper().Contains("ESTATAL") == true)
            //{ i_origen = 'E'; }

            //se intenta una conexion

            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            obtener_nuevo_id();
            obtener_idConsecutivo();
            //i_iddelegacion = Convert.ToByte(idelemento.Substring(0, 2));
            str=".dbo."+ "seguimiento (Consecutivo,Idconsecutivo ,Origen, iddelegacion, idelemento, idaccion, idoperador, fechaoperacion, fecharegistro, cantidadoperacion,soporte_sustento, observaciones,Enviar,FechaUltimaMod,Estatus) values (";
            str = str + i_cons + "," + i_consecutivo + ", '" + i_origen + "'," + Convert.ToByte(idelemento.Substring(0, 2)) + ", '" + i_idelemento.Trim() + "', " + (Int32)i_idaccion + ", " + i_idoperador + ", '" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fechaoperacion) + "', '" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fecharegistro) + "', " + i_cantidadoperacion + ", '" + i_soporte_sustento + "', UPPER('" + i_observaciones + "'),1,'" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fecharegistro) + "','A') ";
             
            
            query = str;
            cmd.CommandText = "insert into "+server.Trim()+" "+str;
          

            cmd.CommandTimeout = 0;
            con.Open();

            

            int resul = cmd.ExecuteNonQuery();
            if (resul >= 1)
            {
                query = str;
                return true;
                
            }
            else
            {
                return false;
            }


            con.Close();


        }





        public Boolean Guarda_Seguimiento()
        {
            i_origen = 'E';
            string str;
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
         
            //if (i_iddelegacion != 0)
            if (ClsConfiguracion.nombaseEsc.ToUpper() != ("DCESTATAL").ToUpper())
                {
                    if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137 || (Int32)i_idaccion == 75 || (Int32)i_idaccion == 0))
                    {
                        i_origen = 'D';
                    }
                
                }
            else if (ClsConfiguracion.nombaseEsc.ToUpper() == ("DCESTATAL").ToUpper()) 
                {
                    i_origen = 'E';

                    if ((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 )
                    {
                        i_origen = 'D';
                    }
                
              }

            //if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137) && ClsConfiguracion.nombase.ToUpper().IndexOf("ESTATAL") < 0)

            //{ i_origen = 'D'; }
            //else if (((Int32)i_idaccion != 58 || (Int32)i_idaccion != 740) && ClsConfiguracion.nombase.ToUpper().Contains("ESTATAL") == true)
            //{ i_origen = 'E'; }


            //se intenta una conexion
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            obtener_nuevo_id();
            obtener_idConsecutivo();
            //i_iddelegacion = Convert.ToByte(idelemento.Substring(0, 2));
            str = "insert into seguimiento (Consecutivo,Idconsecutivo ,Origen, iddelegacion, idelemento, idaccion, idoperador, fechaoperacion, fecharegistro, cantidadoperacion,soporte_sustento, observaciones,Enviar,FechaUltimaMod) values (";
            str = str + i_cons + "," + i_consecutivo + ", '" + i_origen + "'," + Convert.ToByte(idelemento.Substring(0, 2)) + ", '" + i_idelemento.Trim() + "', " + (Int32)i_idaccion + ", " + i_idoperador + ", '" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fechaoperacion) + "', '" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fecharegistro) + "', " + i_cantidadoperacion + ", '" + i_soporte_sustento + "', UPPER('" + i_observaciones + "'),1,'" + String.Format("{0:yyyyMMdd HH:mm:ss}", i_fecharegistro) + "') ";
            
            cmd.CommandText = str;
            cmd.CommandTimeout = 0;
            con.Open();

            int resul = cmd.ExecuteNonQuery();
            if (resul >= 1)
            {
                return true;
            }
            else
            {
                return false;
            }


            con.Close();


        }



        public void InsertarRegistro(string numEscritura)
        {
            string str;
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
            str = "SP_InsertarHistroialMovEscrituras";

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@numEscritura", numEscritura));


            con.Open();
            cmd.CommandText = str;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch { }

            con.Close();
        }







        private void obtener_nuevo_id()
        {

            //buscar el numero consecutivo siguiente en funcion del iddelegacion
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion

            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
           
            str = "select isnull(max(consecutivo),0) + 1 from seguimiento where  iddelegacion = " + Convert.ToByte(idelemento.Substring(0, 2)) + " ";
            
            cmd.CommandText = str;
            con.Open();
            i_cons = System.Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();


        }

        private void obtener_idConsecutivo()
        {

            //buscar el numero consecutivo siguiente en funcion del iddelegacion
            SqlConnection con = new SqlConnection();

            SqlCommand cmd = new SqlCommand();

            String str;

            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            //if (((ClsConfiguracion.nombase.ToUpper() != "BD_ESTATAL" && ClsConfiguracion.nombase.ToUpper() != "DCESTATAL") && ClsConfiguracion.nombase.ToUpper() != "PRUEBA") || (Int32)i_idaccion == 58)
            //{ i_origen = 'D'; }
            //else if ((ClsConfiguracion.nombase.ToUpper() == "BD_ESTATAL" && ClsConfiguracion.nombase.ToUpper() == "DCESTATAL") || (Int32)i_idaccion != 58)
            //{ i_origen = 'E'; }
            //if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137) && ClsConfiguracion.nombase.ToUpper().IndexOf("ESTATAL") < 0)

            //{ i_origen = 'D'; }
            //else if (((Int32)i_idaccion != 58 || (Int32)i_idaccion != 740) && ClsConfiguracion.nombase.ToUpper().Contains("ESTATAL") == true)
            //{ i_origen = 'E'; }

            if (ClsConfiguracion.nombaseEsc.ToUpper() != ("DCESTATAL").ToUpper())
            {
                if (((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74 || (Int32)i_idaccion == 137 || (Int32)i_idaccion == 75 || (Int32)i_idaccion == 0))
                {
                    i_origen = 'D';
                }

            }
            else if (ClsConfiguracion.nombaseEsc.ToUpper() == ("DCESTATAL").ToUpper())
            {
                i_origen = 'E';
                if ((Int32)i_idaccion == 58 || (Int32)i_idaccion == 74)
                {
                    i_origen = 'D';
                }
            }


            //se intenta una conexion
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            str = "select isnull(max(Idconsecutivo),0) + 1 from seguimiento where  idelemento = '" + i_idelemento + "' and Origen='" + i_origen + "'";
            cmd.CommandText = str;
            con.Open();
          
            i_consecutivo = System.Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();


        }

        #endregion

    }
}

 