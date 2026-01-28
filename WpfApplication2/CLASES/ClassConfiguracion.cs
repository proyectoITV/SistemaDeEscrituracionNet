using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;


namespace WpfApplication2
{
    /// <summary>
    /// Clase que manipula la informacion del registro de windows respecto a las caracteristicas de la instalacion.
    /// </summary>
    /// 

    public class ClassConfiguracion
    {
        #region Variables
        
        private string i_nomserver;
        private string i_nombase;
        private string i_nomserverEsc;
        private string i_nombaseEsc;
        private string i_rutaplantillas;
        private byte i_iddelegacion;
        private string strValor;
        private string strPath;
        private RegistryKey regKeyAppRoot;


        #endregion

        #region Constructor

        public ClassConfiguracion()
        {
            //se inicializan las variables internas
            i_nomserver = "";
            i_nombase = "";
            i_rutaplantillas = "";
            i_iddelegacion = 0;
        }

        #endregion

        #region Propiedades 

        /// <summary>
        /// Establece o devuelve el nombre del servidor SQL registrado para las operaciones.
        /// </summary>
        /// 

        public string nomserver
        {
            get
            {
                return i_nomserver;
            }
            set
            {
                i_nomserver = value;
            }
        }


        /// <summary>
        /// Establece o devuelve el nombre de la base de datos registrada para las operaciones.
        /// </summary>
        /// 

        public string nombase
        {
            get
            {
                return i_nombase;
            }
            set
            {
                i_nombase = value;
            }
        }




        public string nomserverEsc
        {
            get
            {
                return i_nomserverEsc;
            }
            set
            {
                i_nomserverEsc = value;
            }
        }


        /// <summary>
        /// Establece o devuelve el nombre de la base de datos registrada para las operaciones.
        /// </summary>
        /// 

        public string nombaseEsc
        {
            get
            {
                return i_nombaseEsc;
            }
            set
            {
                i_nombaseEsc = value;
            }
        }

        /// <summary>
        /// Establece o devuelve la ruta de la carpeta operativa donde se almacenan las plantillas a utilizar.
        /// </summary>
        /// 

        public string rutaplantillas
        {
            get
            {
                return i_rutaplantillas;
            }
            set
            {
                i_rutaplantillas = value;
            }
        }

        /// <summary>
        /// Establece o devuelve el valor de la clave que identifica a la delegacion donde esta operando la aplicacion.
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
        /// Devuelve el string de conexion valido para conectarse a la base de datos de la aplicacion.
        /// </summary>
        /// 

        public string Cadena_conexion
        {
            get
            {
                return "Data Source=" + i_nomserverEsc + "; Initial Catalog=" + i_nombaseEsc + "; User ID=sa;Password=818t3m41t4vu;Trusted_Connection=False;Integrated Security=false";
            }
        }


        #endregion

        #region Metodos

        /// <summary>
        /// Se lee la informacion de las claves dentro del registro de windows relativas a la aplicacion.
        /// </summary>
        public void Cargar_Datos()
        {
            
            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\NomServer";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("NomServer");
            i_nomserver = strValor;

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\NomBase";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("NomBase");
            i_nombase = strValor;

            
            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Conexion";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("NomServer");
            i_nomserverEsc = strValor;

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Conexion";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("NomBase");
            i_nombaseEsc= strValor;



            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\path";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            strValor = (string)regKeyAppRoot.GetValue("Ruta_Plantillas");
            i_rutaplantillas = strValor;

            //try
            //{
                strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Delegacion";
                regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
                i_iddelegacion = System.Convert.ToByte( regKeyAppRoot.GetValue("Delegacion"));
            //}
            //catch
            //{
            //}

        }


        /// <summary>
        /// Se lee la informacion de una clave especifica dentro del registro de windows relativas a la aplicacion.
        /// </summary>
        /// <param name="NombreGrupo">El nombre del grupo padre de la clave que se desea leer</param>
        /// <param name="NombreClave">El nombre de la clave que se desea leer</param>
        /// <returns>Devuelve el valor string de la clave leida del registro de windows</returns>
        public string Cargar_Datos(string NombreGrupo, string NombreClave)
        {

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath + NombreGrupo);
            strValor = (string)regKeyAppRoot.GetValue(NombreClave);
            return strValor;

        }

        /// <summary>
        /// Se escriben hacia el registro de windows todos los valores relativos a la aplicacion.
        /// </summary>
        /// 
        public void Guardar_Datos()
        {

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\NomServer";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("NomServer", i_nomserver);

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\NomBase";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("NomBase", i_nombase);


            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Conexion";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("NomServer", i_nomserverEsc);

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Mod_Esc\\Conexion";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("NomBase", i_nombaseEsc);


            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\path";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("Ruta_Plantillas", i_rutaplantillas);

            strPath = "Software\\VB and VBA Program Settings\\ITAVU\\Delegacion";
            regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath);
            regKeyAppRoot.SetValue("Delegacion", i_iddelegacion);

        }

        /// <summary>
        /// Se escribe hacia el registro de windows el valor de una clave especifica.
        /// </summary>
        /// <param name="NombreGrupo">El nombre del grupo padre de la clave que se desea escribir</param>
        /// <param name="NombreClave">El nombre de la clave que se desea registrar</param>
        /// <param name="ValorClave">El valor de la clave a guardar</param>
        /// <returns>Devuelve un valor booleano para reportar el exito de la operacion</returns>
        public bool Guardar_Datos(string NombreGrupo, string NombreClave, object ValorClave)
        {
            try
            {
                strPath = "Software\\VB and VBA Program Settings\\ITAVU\\";
                regKeyAppRoot = Registry.CurrentUser.CreateSubKey(strPath + NombreGrupo);
                regKeyAppRoot.SetValue(NombreClave, ValorClave);

                return true;
            }
            catch
            {
                return false;
            }



        }

        #endregion
    }
}
