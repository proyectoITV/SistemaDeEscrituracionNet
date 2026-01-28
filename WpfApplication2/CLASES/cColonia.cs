using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public  class cColonia
    {
    
      public int IdColonia
        {
            set;
            get;
        }
        public string Colonia
        {
            set;
            get;
        }
        public cColonia()
        {
            IdColonia = 0;
            Colonia = "Seleccionar Colonia";
        }
        public override string ToString()
        {
            return IdColonia.ToString();
        }
        public cColonia(int idColonia, string desColonia)
        {
            IdColonia = idColonia;
           Colonia = desColonia;
        }
    }
}
