using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public  class cOcupacion
    {
       public int IdOcupacion
        {
            set;
            get;
        }
        public string Ocupacion
        {
            set;
            get;
        }
        public cOcupacion()
        {
            IdOcupacion = 0;
           Ocupacion = "Seleccionar Ocupacion";
        }
        public override string ToString()
        {
            return IdOcupacion.ToString();
        }
        public cOcupacion(int idNacionalidad, string desNacionalidad)
        {
            IdOcupacion = idNacionalidad;
          Ocupacion = desNacionalidad;
        }
    }
}
