using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
   public class cSexo
    {
         public int IdSexo
        {
            set;
            get;
        }
        public string Sexo
        {
            set;
            get;
        }
        public cSexo()
        {
            IdSexo = 0;
            Sexo = "Seleccionar Sexo";
        }
        public override string ToString()
        {
            return IdSexo.ToString();
        }
        public cSexo(int idSexo, string desSexo)
        {
            IdSexo = idSexo;
             Sexo = desSexo;
        }
    }
}
