using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
    public class cVariablesGlobales
    {
        private string sNumContrato;
        private string sNumEscritura;
        private int iTpoSolcitud;
        public cVariablesGlobales()
        {
            sNumContrato = "";
            sNumEscritura = "";         
            iTpoSolcitud = 0;
        }

        public string strNumContrato
        {
            
            get
            {
                return sNumContrato;
            }
            set
            {
                sNumContrato = value;
            }
        }
        

        public string strNumEscritura
        {
           get
            {
                return sNumEscritura;
            }
            set
            {
                sNumEscritura = value;
            }
        }
        

        public int  intTipoSolcitud
        {
            get { return iTpoSolcitud; }
            set {  iTpoSolcitud=value; }
        }
        public int  intIdClaveUsuario
        {
            get;
            set;
        }
    }
}
