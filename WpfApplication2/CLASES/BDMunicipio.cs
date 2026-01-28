using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
namespace WpfApplication2.CLASES
{
  public  class BDMunicipio
    {
        byte strIdMunicipio;
        string strDesMunicipio;

        //public List<cContacto> consultaContactos()
        public ObservableCollection<cMunicipio> consultaMunicipios()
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



            cmd.CommandText = "Select idmunicipio, Municipio from Municipios ORDER BY idMunicipio";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cMunicipio>  municipios = new ObservableCollection<cMunicipio>();
            while (dr.Read())
            {
                strIdMunicipio = byte.Parse(dr["IdMunicipio"].ToString());
                strDesMunicipio = dr["Municipio"].ToString();

                // Add to collection
                cMunicipio oMunicipio = new cMunicipio(strIdMunicipio, strDesMunicipio);
                municipios.Add(oMunicipio);
            }
            return municipios;
        }
    }
}
