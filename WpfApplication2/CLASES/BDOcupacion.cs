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
  public class BDOcupacion
    {     
      
      int strIdOcupacion;
          string strDesOcupacion;

          public ObservableCollection<cOcupacion> consultaOcupaciones()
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



              cmd.CommandText = "Select IdOcupacion, Ocupacion from Ocupaciones  ORDER BY IdOcupacion";
              SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

              //List<cContacto> contactos = new List<cContacto>();
              ObservableCollection<cOcupacion> ocupaciones = new ObservableCollection<cOcupacion>();
              while (dr.Read())
              {
                  strIdOcupacion = int.Parse(dr["IdOcupacion"].ToString());
                  strDesOcupacion = dr["Ocupacion"].ToString();

                  // Add to collection
                  cOcupacion oOcupacion = new cOcupacion(strIdOcupacion, strDesOcupacion);
                 ocupaciones.Add(oOcupacion);
              }
              return ocupaciones;
          }

         
    }
}
