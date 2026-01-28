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
     public  class BDColonia
    {
        int strIdColonia;
        string strDesColonia;

        //public List<cContacto> consultaContactos()

        public ObservableCollection<cColonia> consultaColoniasMunicipio(int clave_municipio)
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



            cmd.CommandText = "select Colonia, IdColonia from Colonias where idmunicipio = " + clave_municipio + " and (colonia!= null  or colonia!='') order by Colonia";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cColonia> colonias = new ObservableCollection<cColonia>();
            while (dr.Read())
            {
                strIdColonia = int.Parse(dr["IdColonia"].ToString());
                strDesColonia = dr["Colonia"].ToString();

                // Add to collection
                cColonia oColonia = new cColonia(strIdColonia, strDesColonia);
                colonias.Add(oColonia);
            }
            return colonias;
        }
         
         public ObservableCollection<cColonia> consultaColonias()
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



            cmd.CommandText = "Select IdColonia, Colonia from Colonias  where (Colonia  is not null and Colonia!='') ORDER BY Colonia";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cColonia> colonias = new ObservableCollection<cColonia>();
            while (dr.Read())
            {
                strIdColonia =int.Parse(dr["IdColonia"].ToString());
                strDesColonia = dr["Colonia"].ToString();

                // Add to collection
                cColonia oColonia = new cColonia(strIdColonia, strDesColonia);
                colonias.Add(oColonia);
            }
            return colonias;
        }

        public ObservableCollection<cColonia> consultaCatColonias()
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



            cmd.CommandText = "Select IdColonia, Colonia from CatColonias   ORDER BY Colonia";
            SqlDataReader dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);

            //List<cContacto> contactos = new List<cContacto>();
            ObservableCollection<cColonia> colonias = new ObservableCollection<cColonia>();
            while (dr.Read())
            {
                strIdColonia = byte.Parse(dr["IdColonia"].ToString());
                strDesColonia = dr["Colonia"].ToString();

                // Add to collection
                cColonia oColonia = new cColonia(strIdColonia, strDesColonia);
                colonias.Add(oColonia);
            }
            return colonias;
        }
    }
}
