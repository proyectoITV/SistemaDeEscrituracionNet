using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public class cRegimenMarital
    {
       public int IdRegimen
        {
            set;
            get;
        }
        public string Regimen
        {
            set;
            get;
        }
        public cRegimenMarital()
        {
            IdRegimen = 0;
           Regimen = "Seleccionar Regimen";
        }
        public override string ToString()
        {
            return IdRegimen.ToString();
        }
        public cRegimenMarital(int idRegimen, string desRegimen)
        {
            IdRegimen = idRegimen;
            Regimen = desRegimen;
        }
    }
}
