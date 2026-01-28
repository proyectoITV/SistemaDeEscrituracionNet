using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2.CLASES
{
    public class cSolicitante
    {
        // string  strIdSolicitante;
        //string strApellidoPaterno;
        //string strApellidoMaterno;
        //string strNombres;
        //string strNacionalidad;
        
       //propiedades
        public string IdSolicitante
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

public int IdEdoCivil
{
set;
get;
}

public int IdRegimenMat
{
set;
get;
}
 
public DateTime FechaNac
{
set;
get;
}
 public string LugarNac
{
set;
get;
}
 public int  EdoNac
{
set;
get;
}
 public int  NumActa
{
set;
get;
}
 public int IdOcupacion
{
set;
get;
}
 public string Curp
             {
set;
get;
}
 public string Telefono
             {
set;
get;
}
 public string Identificacion
             {
set;
get;
}

        public string Nacionalidad
             {
set;
get;
}

public string Ocupacion
{
set;
get;
}
public string EstadoNac
{
    set;
    get;
}
public string EstadoCivil
{
    set;
    get;
}
public int IdSexo
{
    set;
    get;
}

       //constructor por defecto
 public cSolicitante()
        {
            IdSolicitante = "";
            ApellidoPaterno = " ";
            ApellidoMaterno = " ";
            Nombres = " ";
            IdEdoCivil = 0;
            IdRegimenMat=0;
            FechaNac=DateTime.Today;
            LugarNac="";
            EdoNac=0;
            NumActa=0;
            IdOcupacion=0;
            Curp="";   
            Nacionalidad="";   
            Identificacion="";
            Nacionalidad = "";
            Ocupacion="";
            EstadoCivil = "";
            IdSexo = 0;
        }
       
        //constructor con parametros
        public cSolicitante            (  string  IdSolicitante,    string     ApellidoPaterno ,    string    ApellidoMaterno , string     Nombres ,  
                                                            int  IdEdoCivil , int     IdRegimenMat,   DateTime  FechaNac,   string LugarNac,  int intEdoNac,     int NumActa,
                                                              int    IdOcupacion,   string       Curp,       string  Identificacion , string Nacionalidad,string Ocupacion,string Estado, string EstadoCivil,int IdSexo )
        {
       this.IdSolicitante=IdSolicitante;
         this. ApellidoPaterno =ApellidoPaterno ;
       this.  ApellidoMaterno =ApellidoMaterno ;
       this.Nombres=Nombres;
       this.IdEdoCivil =IdEdoCivil;
        this.IdRegimenMat=IdRegimenMat;
       this.FechaNac=FechaNac;
       this. LugarNac=LugarNac;
       this. EdoNac=EdoNac;
       this. NumActa=NumActa;
       this. IdOcupacion=IdOcupacion;
        this.Curp=Curp;      
        this. Identificacion=Identificacion;
        this.Nacionalidad = Nacionalidad;
        this.Ocupacion = Ocupacion;
        this.EstadoNac = Estado;
        this.EstadoCivil = EstadoCivil;
        this.IdSexo = IdSexo;
      
        }
    }
}
