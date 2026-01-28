using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static BDDependiente dbDependiente = new BDDependiente();
        public static BDDependiente DBDependiente
        {
            get { return dbDependiente; }
        }

   
        public static BDParentesco dbparentesco = new BDParentesco();
        public static BDParentesco BDParentesco
        {
            get { return dbparentesco; }
        }

        public static BDEstado dbestado = new BDEstado();
        public static BDEstado BDEstado
        {
            get { return dbestado; }
        }

        public static BDColonia dbcolonia = new BDColonia();
        public static BDColonia BDColonia
        {
            get { return dbcolonia; }
        }

        public static BDMunicipio dbmunicipio = new BDMunicipio();
        public static BDMunicipio BDMunicipío
        {
            get { return dbmunicipio; }
        }

        public static BDEdoCivil dbedocivil = new BDEdoCivil();
        public static BDEdoCivil BDEdoCivil
        {
            get { return dbedocivil; }
        }

        public static BDSexo dbsexo = new BDSexo();
        public static BDSexo BDSexo
        {
            get { return dbsexo; }
        }

        public static BDNacionalidad dbnacionalidad = new BDNacionalidad();
        public static BDNacionalidad BDNacionalidad
        {
            get { return dbnacionalidad; }
        }
        public static BDOcupacion dbocupacion = new BDOcupacion();
        public static BDOcupacion BDOcupacion
        {
            get { return dbocupacion; }
        }
        public static BDSolicitud dbsolicitud = new BDSolicitud();
        public static BDSolicitud BDSolicitud
        {
            get { return dbsolicitud; }
        }
        public static BDSolicitante dbsolicitante= new BDSolicitante();
        public static BDSolicitante BDSolicitante
        {
            get { return dbsolicitante; }
        }
        
    }

}
