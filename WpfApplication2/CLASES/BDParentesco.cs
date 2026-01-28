using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
using WpfApplication2;
namespace WpfApplication2.CLASES
{
   public  class BDParentesco
    {
        byte strIdParentesco;
        string strDesParentesco;

        //public List<cContacto> consultaContactos()
        public ObservableCollection<cParentesco> consultaParentescos()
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

            
            
            cmd.CommandText = "Select IdParentesco,UPPER(Parentesco)AS Parentesco from Parentesco ORDER BY IdParentesco";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cParentesco> parentescos = new ObservableCollection<cParentesco>();
            while (dr.Read())
            {
                strIdParentesco = byte.Parse(dr["IdParentesco"].ToString());
                strDesParentesco = dr["Parentesco"].ToString();

                // Add to collection
                cParentesco oParentesco = new cParentesco(strIdParentesco, strDesParentesco);
                parentescos.Add(oParentesco);
            }
            return parentescos;
        }
    }
}
