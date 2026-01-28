using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public  class cEdoCivil
    {
         public int IdEdoCivil
        {
            set;
            get;
        }
        public string EdoCivil
        {
            set;
            get;
        }


         public cEdoCivil()
        {
            IdEdoCivil = 0;
            EdoCivil = "Seleccionar Estado Civil ";
        }

         public override string ToString()
         {
             return IdEdoCivil.ToString();
         }



         public cEdoCivil(int idEdocivil, string desEdoCivil)
        {
           IdEdoCivil = idEdocivil;
           EdoCivil = desEdoCivil;

        }
    }
}
