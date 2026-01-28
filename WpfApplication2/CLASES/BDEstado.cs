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
    public class BDEstado
    {
        byte strIdEstado;
        string strDesEstado;

        //public List<cContacto> consultaContactos()
        public ObservableCollection<cEstado> consultaEstados()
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



            cmd.CommandText = "Select IdEstado, Estado from Estados ORDER BY IDESTADO";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cEstado> estados = new ObservableCollection<cEstado>();
            while (dr.Read())
            {
                strIdEstado = byte.Parse(dr["IdEstado"].ToString());
                strDesEstado = dr["Estado"].ToString();

                // Add to collection
                cEstado oEstado = new cEstado(strIdEstado, strDesEstado);
              estados.Add(oEstado);
            }
            return estados;
        }
    }
}
