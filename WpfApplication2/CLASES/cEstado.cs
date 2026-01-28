using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
  public  class cEstado
    {
        public int IdEstado
        {
            set;
            get;
        }
        public string Estado
        {
            set;
            get;
        }
        public cEstado()
        {
            IdEstado = 0;
            Estado = "Seleccionar Estado";
        }
        public override string ToString()
        {
            return IdEstado.ToString();
        }
        public cEstado(int idEstado, string desEstado)
        {
            IdEstado = idEstado;
          Estado = desEstado;
        }
    }
}
