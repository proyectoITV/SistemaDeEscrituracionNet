using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public  class cMunicipio
    {
       public int IdEstado
       {
           set;
           get;
       }
      public int IdMunicipio
        {
            set;
            get;
        }
        public string Municipio
        {
            set;
            get;
        }
        public cMunicipio()
        {
            IdMunicipio = 0;
            Municipio = "Seleccionar Municipio";
        }
        public override string ToString()
        {
            return IdMunicipio.ToString();
        }
        public cMunicipio(int idMunicipio, string desMunicipio)
        {
            IdMunicipio = idMunicipio;
           Municipio= desMunicipio;
        }
    }
    
}
