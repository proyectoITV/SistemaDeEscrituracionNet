using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
 
  public   class cParentesco
    {
      /// byte parentesco;    
  
      public int IdParentesco
      {
          get;
          set;
      }
        public string Parentesco
        {
            set;
            get;
        }


         public cParentesco()
        {
            IdParentesco = 0;
           Parentesco= "Seleccionar Parentesco ";
        }

         public override string ToString()
         {
             return IdParentesco.ToString();
         }



         public cParentesco(int idParentesco, string desParentesco)
        {
           IdParentesco = idParentesco;
         Parentesco= desParentesco;

        }
    }
}
