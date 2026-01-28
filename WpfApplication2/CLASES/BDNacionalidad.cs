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
  public  class BDNacionalidad
    {
        public ObservableCollection<cNacionalidad> consultaNacionalidad()
        {
            ObservableCollection<cNacionalidad> nacionalidades = new ObservableCollection<cNacionalidad>()
               {
                new cNacionalidad(0,"NO ESPECIFICADO"),
                new cNacionalidad(1,"MEXICANO(A)"),
                new cNacionalidad(2,"EXTRANJERO(A)"),
               };
            return nacionalidades;
        }
    }
}
