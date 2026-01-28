using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace WpfApplication2
{
    public class BDDependiente
    {
       
        string strApellidoPaterno;
        string strApellidoMaterno;
        string strNombres;
        string dtpFechaNac;
        string strCalleDom="";
        string strCPDom="";
        string strTelefono="";
        float fltIngreso=0;
        int intIdSexo;
        int intIdParentesco;
        int intIdEdoCivil;
    /// <summary>
   
    /// </summary>
 Boolean bTrabaja;
       Boolean bVive;
       string strCurp="";
       string strCiudad="";
       string strColonia="";
       Boolean bCancelado=false;
       int intTipoPersona=0;
        int intIdEdoDom;
        int intIdDelegacion;
        int intIdPrograma;
        int intFolio;
        Boolean bEstudia;
       /// <summary>
       /// 
       /// </summary>
       byte bEdad;
       string idRepresentante;
       Boolean bCopropietario;
 


        public cDependiente cargarDependiente(int lintIdDelagacion, int lintIdPrograma, int lintFolio, int intNumDependiente)
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "spBuscaIdDatosDependientes";
            cmd.Parameters.Add("@VVP_IDDELEGACION", SqlDbType.VarChar).Value = lintIdDelagacion;
            cmd.Parameters.Add("@VVP_IDPROGRAMA", SqlDbType.VarChar).Value = lintIdPrograma;
            cmd.Parameters.Add("@VVP_FOLIO", SqlDbType.VarChar).Value = lintFolio;
            cmd.Parameters.Add("@VVP_NUMDEPENDIENTE", SqlDbType.VarChar).Value = intNumDependiente;
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
               
                strApellidoPaterno = dr["DepPaterno"].ToString();
                strApellidoMaterno = dr["DepMaterno"].ToString();
                strNombres = dr["DepNombre"].ToString();
                intIdSexo = int.Parse(dr["DepIdSexo"].ToString());             
                intIdParentesco = int.Parse(dr["DepIdParentesco"].ToString());
                intIdEdoCivil = int.Parse(dr["IdEstadoCivil"].ToString());             
                dtpFechaNac = dr["DepFechaNac"].ToString();
                bVive =Boolean.Parse(dr["vive"].ToString());             
                intIdDelegacion=int.Parse(dr["IdDelegacion"].ToString());               
                intIdPrograma = int.Parse(dr["IdPrograma"].ToString());
                intFolio = int.Parse(dr["Folio"].ToString());              
              // bCancelado  =Boolean.Parse(dr["Cancelado"].ToString());
                intIdEdoDom = int.Parse(dr["IdEstadoDom"].ToString());
                bEstudia = Boolean.Parse(dr["DepEstudio"].ToString());
                idRepresentante = dr["IdCopropietario"].ToString();
               try
               {
                   bCopropietario = Boolean.Parse(dr["Copropietario"].ToString());
               }
               catch
               { 
                   bCopropietario = false; 
               }
                  
            }
            con.Close();
            cDependiente oDependiente = new cDependiente(intNumDependiente, strApellidoPaterno, strApellidoMaterno, strNombres, intIdSexo,
            dtpFechaNac, bTrabaja, bVive, intIdParentesco, intIdEdoCivil, fltIngreso,strCalleDom,strCPDom,strTelefono,strCurp,strCiudad,strColonia,
            intTipoPersona, bCancelado, bEstudia, bEdad, intIdEdoDom, intIdDelegacion, intIdPrograma, intFolio, bCopropietario, idRepresentante);
            return  oDependiente;
        }


        public int NumDependiente(cDependiente oDependiente)
        {
            int resul;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            string str = "select isnull(max(numdependiente),0)+1 from datosdependientes  WHERE IDDELEGACION=" + oDependiente.IdDelegacion + " AND IDPROGRAMA=" + oDependiente.IdPrograma + " AND FOLIO=" + oDependiente.Folio;
            cmd.CommandText = str;
            resul = Convert.ToInt32(cmd.ExecuteScalar());
            if (resul == 0)
            {
                resul=resul + 1;
            }
            return resul;
        }



        public void modificarDependiente(cDependiente oDependiente,   int idUsuario)
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.CommandText = "SP_UpdateIdDatosDependientes";

            cmd.Parameters.Add("@VVP_IDDELEGACION ", SqlDbType.TinyInt).Value = oDependiente.IdDelegacion;
            cmd.Parameters.Add("@VVP_IDPROGRAMA", SqlDbType.TinyInt).Value = oDependiente.IdPrograma;
            cmd.Parameters.Add("@VVP_FOLIO", SqlDbType.Int).Value = oDependiente.Folio;
            cmd.Parameters.Add("@VVP_NUMDEPENDIENTE ", SqlDbType.TinyInt).Value = oDependiente.NumDependiente;
            
            cmd.Parameters.Add("@VVP_DEPPATERNO", SqlDbType.VarChar, 20).Value = oDependiente.ApellidoPaterno;
            cmd.Parameters.Add("@VVP_DEPMATERNO", SqlDbType.VarChar, 20).Value = oDependiente.ApellidoMaterno;
            cmd.Parameters.Add("@VVP_DEPNOMBRE", SqlDbType.VarChar, 25).Value = oDependiente.Nombres;
           
            cmd.Parameters.Add("@VVP_DEPIDPARENTESCO", SqlDbType.TinyInt).Value = oDependiente.IdParentesco;
            cmd.Parameters.Add("@VVP_DEPFECHANAC", SqlDbType.DateTime).Value = oDependiente.FechaNac;

            cmd.Parameters.Add("@VVP_DEPIDSEXO", SqlDbType.TinyInt).Value = oDependiente.IdSexo;
            //cmd.Parameters.Add("@VVP_DEPINGRESO", SqlDbType.Money).Value = oDependiente.Ingreso; ;
          cmd.Parameters.Add("@VVP_CANCELADO", SqlDbType.Bit).Value = oDependiente.Cancelado;
            cmd.Parameters.Add("@VVP_IDREPRESENTANTE", SqlDbType.VarChar,20).Value = oDependiente.IdRepresentante;
            cmd.Parameters.Add("@VVP_IdTipoPersona", SqlDbType.TinyInt).Value = oDependiente.TipoPersona;
            cmd.Parameters.Add("@VVP_COPROPIETARIO", SqlDbType.Bit).Value = oDependiente.Copropietario;
            cmd.Parameters.Add("@VVP_ENVIAR", SqlDbType.TinyInt).Value = 1;
            cmd.Parameters.Add("@VVP_FECHAULTIMAMOD", SqlDbType.DateTime).Value = DateTime.Now.ToString();                       
            cmd.Parameters.Add("@VVP_IDEMPMODIFICA", SqlDbType.Int).Value = idUsuario;

            if (cmd.ExecuteNonQuery() == 1)
            {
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
                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + idUsuario + ",'UserControl1','datosdependientes','" + oDependiente.IdDelegacion + "-" + oDependiente.IdPrograma + "-" + oDependiente.Folio + "','Modificó información de un dependiente',NULL)";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
            }

        }
        public void AgregarDependiente(cDependiente oDependiente,   int idUsuario)
        {
               oDependiente.IdDelegacion.ToString();
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandText = "SP_InsertIdDatosDependientes";
                cmd.Parameters.Add("@VVP_IDDELEGACION ", SqlDbType.TinyInt).Value = oDependiente.IdDelegacion;
                cmd.Parameters.Add("@VVP_IDPROGRAMA", SqlDbType.TinyInt).Value = oDependiente.IdPrograma;
                cmd.Parameters.Add("@VVP_FOLIO", SqlDbType.Int).Value =  oDependiente.Folio;
                cmd.Parameters.Add("@VVP_NUMDEPENDIENTE ", SqlDbType.Int).Value = NumDependiente(oDependiente);               
                cmd.Parameters.Add("@VVP_DEPIDSEXO", SqlDbType.TinyInt).Value = oDependiente.IdSexo;                
                cmd.Parameters.Add("@VVP_DEPMATERNO", SqlDbType.VarChar, 20).Value = oDependiente.ApellidoMaterno;
                cmd.Parameters.Add("@VVP_DEPNOMBRE", SqlDbType.VarChar, 25).Value =  oDependiente.Nombres;           
                cmd.Parameters.Add("@VVP_DEPPATERNO", SqlDbType.VarChar, 20).Value = oDependiente.ApellidoPaterno;               
                cmd.Parameters.Add("@VVP_ENVIAR", SqlDbType.TinyInt).Value = 1;
                cmd.Parameters.Add("@VVP_FECHACAPTURA", SqlDbType.DateTime).Value = DateTime.Today.ToString("dd/MM/yyyy");
                cmd.Parameters.Add("@VVP_FECHAENVIO", SqlDbType.DateTime).Value = DateTime.Today.ToString("dd/MM/yyyy");
                cmd.Parameters.Add("@VVP_FECHAULTIMAMOD", SqlDbType.DateTime).Value = DateTime.Today.ToString("dd/MM/yyyy");
                cmd.Parameters.Add("@VVP_DEPFECHANAC", SqlDbType.DateTime).Value = oDependiente.FechaNac;
                cmd.Parameters.Add("@VVP_IDEMPCREA", SqlDbType.Int).Value = idUsuario;
                cmd.Parameters.Add("@VVP_IDEMPMODIFICA", SqlDbType.Int).Value = idUsuario;
                cmd.Parameters.Add("@VVP_DEPIDPARENTESCO", SqlDbType.TinyInt).Value = oDependiente.IdParentesco;
                cmd.Parameters.Add("@VVP_CANCELADO", SqlDbType.Bit).Value = oDependiente.Cancelado;
                cmd.Parameters.Add("@VVP_IDREPRESENTANTE", SqlDbType.VarChar, 20).Value = oDependiente.IdRepresentante;
                cmd.Parameters.Add("@VVP_COPROPIETARIO", SqlDbType.VarChar, 20).Value = oDependiente.Copropietario;

                if (cmd.ExecuteNonQuery() == 1)
                {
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
                        string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + idUsuario + ",'UserControl1','datosdependientes','" + oDependiente.IdDelegacion + "-" + oDependiente.IdPrograma + "-" + oDependiente.Folio + "','Agregó información de un dependiente',NULL)";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                }
        }
        
    }
}
