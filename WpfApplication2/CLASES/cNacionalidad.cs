using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
 public   class cNacionalidad
    { 
     public int IdNacionalidad
        {
            set;
            get;
        }
        public string Nacionalidad
        {
            set;
            get;
        }
        public cNacionalidad()
        {
            IdNacionalidad = 0;
           Nacionalidad = "Seleccionar Ocupacion";
        }
        public override string ToString()
        {
            return IdNacionalidad.ToString();
        }
        public cNacionalidad(int idNacionalidad, string desNacionalidad)
        {
            IdNacionalidad = idNacionalidad;
          Nacionalidad = desNacionalidad;
        }
    }
}
