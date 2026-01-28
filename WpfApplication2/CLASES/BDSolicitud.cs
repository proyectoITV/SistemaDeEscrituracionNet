using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace WpfApplication2.CLASES
{
    public class BDSolicitud
    {
        public void updateEscritura(string numcontrato, string observaciones, int tipo, int ClaveUsuario)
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
        
            string str;
            ////actualizar movescrituras asociada al numero de contrato

            // update movescrituras para actualizar la informacion de observaciones 
            str = "update movescrituras set ";
            str = str + " enviar = 1, fechaultimamod = getdate(),IdEmpModifica=" + ClaveUsuario;
            str = str + " ,observaciones= '" + observaciones+ "' , TipoSolicitud="+tipo;
            str = str + " from movescrituras inner join contratos on ";
            str = str + " movescrituras.idlote = contratos.idlote ";
            str = str + " where contratos.numcontrato = '" + numcontrato + "' ";
            cmd.CommandText = str;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();


            
            
        }


       
    }
}
