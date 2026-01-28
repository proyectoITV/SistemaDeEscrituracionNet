using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace WpfApplication2.CLASES
{
    public class BDSolicitante
    {
        string strIdSolicitante;
        string strApellidoPaterno;
        string strApellidoMaterno;
        string strNombres;
        int intEdoCivil;
        string EdoCivil;
        int intIdSexo;
        DateTime dFechaNac;
        string strLugarNac;
        int intEdoNac ;
        int intNumActa;
        int intIdOcupacion=0;
        int intRegMat;
        string strCurp ;
        string strIdentificacon;
        string strNacionalidad;
        string strOcupacion; 
        string strEstado;
        

      
       

        public cSolicitante CargaSoliciatante(string lsNumContrato, string lsIdCopropietario, string tabla)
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
            if (tabla == "Solicitantes")
            {
                cmd.CommandText = "SP_BuscaDatosTramiteSolicitante";
                cmd.Parameters.Add("@NumeroContrato", SqlDbType.VarChar).Value = lsNumContrato;
                cmd.Parameters.Add("@NumeroTramite", SqlDbType.VarChar).Value = "";
            }
            else
            {
                cmd.CommandText = "SP_BuscaDatosTramiteCopropietario";
                cmd.Parameters.Add("@IdCopropietario", SqlDbType.VarChar).Value = lsIdCopropietario;
            }
            
   
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                //   strIdContacto = byte.Parse(dr["IdContacto"].ToString());
                ///strIdSolicitante = dr["IdSolicitante"].ToString();
                strApellidoPaterno = dr["Paterno"].ToString();
                strApellidoMaterno = dr["Materno"].ToString();
                strNombres = dr["Nombre"].ToString();
                EdoCivil = dr["EstadoCivil"].ToString();
                intEdoCivil = int.Parse(dr["EdoCivil"].ToString());
                intRegMat = int.Parse(dr["regimen_marital"].ToString());
                dFechaNac = DateTime.Parse(dr["FechaNac"].ToString());
                strLugarNac=dr["LugarNac"].ToString();
                intEdoNac = int.Parse(dr["IdEstado"].ToString());
                try
                {
                    intNumActa = int.Parse(dr["NumeroActa"].ToString());
                }
                catch { }
                strCurp = dr["curp"].ToString();             
                strIdentificacon = dr["NCElector"].ToString();
                strNacionalidad = dr["Nacionalidad"].ToString();
                strOcupacion = dr["Ocupacion"].ToString();
                strEstado = dr["Estado"].ToString();
                intIdSexo = int.Parse(dr["Sexo"].ToString());
                
              
            }
            cSolicitante osolicitante = new cSolicitante(strIdSolicitante, strApellidoPaterno, strApellidoMaterno, strNombres,  intEdoCivil,intRegMat,dFechaNac,strLugarNac,intEdoNac,intNumActa,intIdOcupacion,strCurp,strIdentificacon,strNacionalidad,strOcupacion,strEstado, EdoCivil, intIdSexo);
            return  osolicitante;
        }



        public ObservableCollection<cSolicitante> consultaRepresentantes(int lintIdDelegacion, int lintIdPrograma, int lintFolio)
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
            cmd.CommandText = "SP_PERSONAS_DEP";
            cmd.Parameters.Add("@VVP_IDDELEGACION", SqlDbType.VarChar).Value = lintIdDelegacion;
            cmd.Parameters.Add("@VVP_IDPROGRAMA", SqlDbType.VarChar).Value = lintIdPrograma;
            cmd.Parameters.Add("@VVP_FOLIO", SqlDbType.VarChar).Value = lintFolio;
           // SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
           
            
            ObservableCollection<cSolicitante> representantes = new ObservableCollection<cSolicitante>();
           
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.HasRows)
            {
                while (dr.Read())
                {
                        strIdSolicitante = dr["IdSolicitante"].ToString();
                         strNombres = dr["Nombre"].ToString() + " " + dr["Paterno"].ToString() + " " + dr["Materno"].ToString();
                         cSolicitante osolicitante = new cSolicitante(strIdSolicitante, strApellidoPaterno, strApellidoMaterno, strNombres, intEdoCivil, intRegMat, dFechaNac, strLugarNac, intEdoNac, intNumActa, intIdOcupacion, strCurp, strIdentificacon, strNacionalidad, strOcupacion, strEstado, EdoCivil, intIdSexo);
                         representantes.Add(osolicitante);
                }
            }
            else
            {
                Console.WriteLine("No rows found.");
            }
            dr.Close();

           
            return representantes;
            
        }


        }

    }
