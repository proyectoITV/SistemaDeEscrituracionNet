using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace WpfApplication2.CLASES
{
  public  class ClassFunciones
    {
        public string servidorvinculado(int iddel)
        {
            ClassConfiguracion clsConfiguracion=new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            //// se verifica la fecha de nacimiento del solicitante, si es correcto el dato
            string nombreServidorDel = "";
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
        public string ValidarTramiteCancelado(string numContrato)
        {
            DateTime fecha = DateTime.Today ;
            int idempcancela = 0;
            ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;            
            SqlDataAdapter ad = new SqlDataAdapter();          
            cmd.Connection = con;
            string str;
            str = "SP_DatosTramiteDevueltoADelegacion";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@CONTRATO", numContrato));
            cmd.Parameters.Add("@NUMESCRITURA", SqlDbType.VarChar, 15).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@MOTIVO", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@FECHA_CANCELACION", SqlDbType.DateTime).Direction = ParameterDirection.Output;
            cmd.Parameters.Add("@IDEMPCANCELA", SqlDbType.Int).Direction = ParameterDirection.Output;

            cmd.CommandText = str;
            ad.SelectCommand = cmd;
            con.Open();
            cmd.CommandTimeout = 0;
            cmd.ExecuteNonQuery();
            string numescritura = cmd.Parameters["@NUMESCRITURA"].Value.ToString();
            string motivo = cmd.Parameters["@MOTIVO"].Value.ToString();
            if (cmd.Parameters["@FECHA_CANCELACION"].Value.ToString() != "") { fecha = (DateTime)cmd.Parameters["@FECHA_CANCELACION"].Value; }
            if (cmd.Parameters["@IDEMPCANCELA"].Value.ToString() != "") { idempcancela = (int)cmd.Parameters["@IDEMPCANCELA"].Value; }

            return "NumEscritura: " + numescritura + "\nMotivo de cancelación: " + motivo + "\nFecha cancelación: " + fecha + "\nIdEmpleado: " + idempcancela;

        }


        public string NombreUsuario(string idusuario)
        {
        
            ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.Connection = con;
            string str;
           string nombreUsuario;
           con.Open();
            str = "SELECT isnull(NOMBRE,'') +' '+ isnull(PATERNO,'')+' '+ isnull(MATERNO,'') FROM PERSONAL WHERE  idempleado = " + idusuario.ToString();
            cmd.CommandText = str;
            nombreUsuario = cmd.ExecuteScalar().ToString();
            con.Close();
            return nombreUsuario;

        }



        public string NombreDelegado(int iddel)
        {

            ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.Connection = con;
            string str;
            string nombreDelegado;
            str = "SELECT isnull(NombreDel,'') +' '+ isnull(PaternoDel,'')+' '+ isnull(MaternoDel,'') FROM Delegaciones WHERE  iddelegacion = " + iddel;
            con.Open();
            cmd.CommandText = str;
            nombreDelegado = cmd.ExecuteScalar().ToString();
            con.Close();
            return nombreDelegado;

        }

        public string NombresCopropietarios(int delegacion,int programa, int folio, string NumEscritura)
        {

            ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.Connection = con;
            string str;
            string nombresCop;
           // str = "DECLARE @nombres1 VARCHAR(1000) SELECT @nombres1= COALESCE(@nombres1+ '; ', ' ') + Nombre_Solo FROM SF_COPROPIETARIOS2(" + delegacion + "," + programa + "," + folio + ",'" + NumEscritura + "') select @nombres1";
            str = str = "DECLARE @nombres1 VARCHAR(1000) SELECT @nombres1= COALESCE(@nombres1+ '; ', ' ') + Nombre_Solo FROM SF_COPROPIETARIOS_PRUEBA(" + delegacion + "," + programa + "," + folio + ",'" + NumEscritura + "') select @nombres1";
            con.Open();
            cmd.CommandText = str;
            nombresCop = cmd.ExecuteScalar().ToString();
            con.Close();
            return nombresCop;



        }

        public string NombresRepresentante(int delegacion, int programa, int folio, string NumEscritura)
        {

            ClassConfiguracion clsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            clsConfiguracion.Cargar_Datos();
            con.ConnectionString = clsConfiguracion.Cadena_conexion;
            SqlDataAdapter ad = new SqlDataAdapter();
            cmd.Connection = con;
            string str;
            string nombresCop;
            //str = "DECLARE @nombres1 VARCHAR(1000) SELECT @nombres1= COALESCE(@nombres1+ '; ', ' ') + Nombre_Solo FROM SF_DEPENDIENTES2(" + delegacion + "," + programa + "," + folio + ",'" + NumEscritura + "') SELECT SUBSTRING(@nombres1, 0, CHARINDEX(',', @nombres1,0));";
            str = "DECLARE @nombres1 VARCHAR(1000) SELECT @nombres1= COALESCE(@nombres1+ '; ', ' ') + Nombre_Solo FROM SF_DEPENDIENTES2_PRUEBA(" + delegacion + "," + programa + "," + folio + ",'" + NumEscritura + "') SELECT SUBSTRING(@nombres1, 0, CHARINDEX(',', @nombres1,0));";
            con.Open();
            cmd.CommandText = str;
            nombresCop = cmd.ExecuteScalar().ToString();
            con.Close();
            return nombresCop;

        }
  }
}
