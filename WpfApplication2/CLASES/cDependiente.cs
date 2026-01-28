using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2
{

    public class cDependiente
    {

        public int NumDependiente
        {
            get;
            set;
        }
        public string ApellidoPaterno
           {
            get;
            set;    
         }

        public string ApellidoMaterno
              {
                    get;
                    set;    
                }

        public string Nombres
               {
                    get;
                    set;    
                 }

  public int IdSexo
{
set;
get;
}
public string FechaNac
{
set;
get;
}


 public Boolean Trabaja
{
set;
get;
}
 public Boolean Vive
{
set;
get;
}
 public Boolean Estudia
 {
     set;
     get;
 }

 public int IdParentesco
             {
set;
get;
}
 public int IdEdoCivil
 {
     set;
     get;
 }
 public double Ingreso
             {
set;
get;
}


 public string CalleyNum
 {
     set;
     get;
 }
 public string CPDom
 {
     set;
     get;
 }
 public string Telefono
 {
     set;
     get;
 }
 public string Curp
 {
     set;
     get;
 }
 public string Colonia
 {
     set;
     get;
 }
 public string Ciudad
 {
     set;
     get;
 }
 
 public int TipoPersona
 {
     set;
     get;
 }
 public Boolean Cancelado
 {
     set;
     get;
 }
 public int IdDelegacion
 {
     set;
     get;
 }
 public int IdPrograma
 {
     set;
     get;
 }
 public byte Edad
 {
     set;
     get;
 }
 public int Folio
 {
     set;
     get;
 }
 public int IdEstado
 {
     set;
     get;
 }
 public Boolean Copropietario
 {
     set;
     get;
 }


 public string IdRepresentante
 {
     set;
     get;
 }
       //constructor por defecto
 public cDependiente()
        {

            ApellidoPaterno = " ";
            ApellidoMaterno = " ";
            Nombres = " ";
            NumDependiente=0;
            FechaNac = "";
            IdSexo=0;
            Trabaja=false;
            Vive=false;
            IdParentesco=0;
            IdEdoCivil = 0;
            Ingreso = 0.0;

        }

 public cDependiente(int NumDependiente, string ApellidoPaterno, string ApellidoMaterno, string Nombres, int IdSexo, 
     string FechaNac,Boolean Trabaja, Boolean Vive, int idParentesco, int IdEdoCivil, double Ingreso,
     String CalleDomicilio, String CPDomicilio, String TelefonoDom, string Curp, string Ciudad, string Colonia,
     int TipoPersona, Boolean Cancelado, Boolean Estudia,Byte Edad, int IdEstado, int IdDelegacion, int IdPrograma, int Folio, Boolean Copropietario,string IdRepresentante)
 {
     this.NumDependiente = NumDependiente;
     this.ApellidoPaterno = ApellidoPaterno;
     this.ApellidoMaterno = ApellidoMaterno;
     this.Nombres = Nombres;     
     this.FechaNac = FechaNac;
     this.IdSexo = IdSexo;
     this.Trabaja = Trabaja;
     this.Vive = Vive;
     this.IdParentesco = idParentesco;
     this.IdEdoCivil = IdEdoCivil;
     this.Ingreso = Ingreso;
     this.CalleyNum = CalleDomicilio;
     this.CPDom= CPDomicilio;
     this.Telefono = TelefonoDom;
     this.Curp = Curp;
     this.Ciudad = Ciudad;
     this.Colonia = Colonia;
     this.TipoPersona = TipoPersona;
     this.Cancelado = Cancelado;
     this.Estudia = Estudia;
     this.Edad = Edad;
     this.IdEstado = IdEstado;
     this.IdDelegacion = IdDelegacion;
     this.IdPrograma = IdPrograma;
     this.Folio = Folio;
     this.Copropietario = Copropietario;
     this.IdRepresentante = IdRepresentante;
   
 }
        //constructor con parametros
        
    }
}
