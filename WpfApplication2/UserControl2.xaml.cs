using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
using WpfApplication2.CLASES;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para UserControl2.xaml
    /// </summary>
    public partial class UserControl2 : UserControl
    {
        public int tipoSolicitud;
        public int lintFolio;
        public int lintIdDelagacion;
        public int lintIdPrograma;
        public string lsNumContrato;
        public string lsNumEscritura="";
        public int lintNumDependiente;
        public string fechamodificacion;
        public int lintClaveUsuario;
        public string lstIdCompropietario;
        public string IdConyuge;
        public string lstIdsolicitante;
        int idcolonia = 0;
        public string strEtiqueta;
        string strMensaje = "";
        string modificacion = "";
        public string strEtiquetaAnterior = "";
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();

        private ObservableCollection<cParentesco> parentescos;
        private ObservableCollection<cEstado> estados;
        private ObservableCollection<cMunicipio> municipios;

        private ObservableCollection<cColonia> coloniasmunicipio;
        private ObservableCollection<cEdoCivil> estadociviles;
        private ObservableCollection<cSexo> sexos;
        private ObservableCollection<cNacionalidad> nacionalidades;
        private ObservableCollection<cOcupacion> ocupaciones;
        private ObservableCollection<cRegimenMarital> regimenMaritales;
        string paternoAntes = "";
        string maternoAntes = "";
        string nombreAntes = "";
        string fechaAntes = "";
        string lugarNacAntes = "";
       
        string sexoAntes = "";
       
        string regimenAntes = "";
        int ocupacionAntes = 0;
        string identificacionAntes = "";
        string telefonoAntes = "";
        string numActaAntes = "";
        int municipioAntes = 0;
        string numExteriorAntes = "";
        string numInteriorAntes = "";
        string curpAntes = "";
        string nacionalidadAntes = "";
        string permisoAntes = "";
        string calleAntes = "";
        string razonSocialAntes = "";
        int edoNacAntes = 0;
        string edoCivilAntes = "";
        public UserControl2()
        {
            InitializeComponent();
        }

        //METODOS NECESARIOS PARA OBTENER EL IDSOLICITANTE.. O IDCONYUGE
        private Boolean Proposicion(string Palabra)
        {
            if (((Palabra == "DA")
                        || ((Palabra == "DAS")
                        || ((Palabra == "DE")
                        || ((Palabra == "DEL")
                        || ((Palabra == "DER")
                        || ((Palabra == "DI")
                        || ((Palabra == "DIE")
                        || ((Palabra == "DD")
                        || ((Palabra == "EL")
                        || ((Palabra == "LA")
                        || ((Palabra == "LOS")
                        || ((Palabra == "LAS")
                        || ((Palabra == "LE")
                        || ((Palabra == "LES")
                        || ((Palabra == "MAC")
                        || ((Palabra == "MC")
                        || ((Palabra == "VAN")
                        || ((Palabra == "VON")
                        || (Palabra == "Y"))))))))))))))))))))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private Boolean Vocal(string Letra)
        {
            if (((Letra == "A")
                        || ((Letra == "E")
                        || ((Letra == "I")
                        || ((Letra == "O")
                        || (Letra == "U"))))))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private Boolean NombrePila_1(string Palabra)
        {
            if (((Palabra == "JOSE")
                        || (Palabra == "MARIA")))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //METODOS NECESARIOS PARA OBTENER EL IDSOLICITANTE.. O IDCONYUGE

        public string curp(string apaterno, string amaterno, string nombres, DateTime Fecha, int Sexo, int entidad)
        {
            string cadenacurp;
            string pos1 = "";
            string pos2 = "";
            string pos3 = ""; ;
            string pos4 = ""; ;
            string pos1a4 = ""; ;
            string pos5y6 = ""; ;
            string pos7y8 = ""; ;
            string pos9y10 = ""; ;
            string pos11 = ""; ;
            string pos12y13 = ""; ;
            string pos14 = ""; ;
            string pos15 = ""; ;
            string pos16 = ""; ;
            string pos14a16 = ""; ;
            string pos17 = ""; ;
            string Rfc17 = ""; ;
            apaterno = apaterno.ToUpper().Trim();
            amaterno = amaterno.ToUpper().Trim();
            nombres = nombres.ToUpper().Trim();
            int factor;
            int ACUMULA;
            object Digito_verificador;
            int Long_Apaterno = 0;
            int Long_Amaterno = 0;
            int Long_Nombre = 0;
            string ApaternoValido = "";
            string AmaternoValido;
            string NombreValido = "";
            bool bandera_posicion14 = false;
            bool bandera_posicion15;
            bool bandera_posicion16;
            //  Este es el inicio de declaraci?n de las variables
            string CadenaP;
            int LonguitudCadena;
            int ContadorDePalabras;
            int LetraInicial = 0;
            int i;
            int AvanceDePalabras;
            string PrimeraPalabra;
            string SegundaPalabra;
            string TerceraPalabra;
            string CuartaPalabra;
            string QuintaPalabra;
            bool VocaldePos2;

            ///   Inicio del proceso para Apellido Paterno
            //  Inicializaci?n de Variables
            CadenaP = "";
            LonguitudCadena = 0;
            ContadorDePalabras = 0;
            LetraInicial = 0;
            i = 0;
            AvanceDePalabras = 0;
            PrimeraPalabra = "";
            SegundaPalabra = "";
            TerceraPalabra = "";
            CuartaPalabra = "";
            QuintaPalabra = "";
            ContadorDePalabras = 0;
            CadenaP = apaterno.Trim();
            LonguitudCadena = CadenaP.Length;





            // SE ANALIZA EL APELLIDO PATERNO
            if ((LonguitudCadena == 0))
            {
                pos1 = "XX";
            }
            else
            {
                // Determino el numero exacto de Palabras
                ContadorDePalabras = 1;
                LetraInicial = 1;
                for (i = 1; (i <= LonguitudCadena); i++)
                {
                    if ((CadenaP.Substring((i - 1), 1) == " "))
                    {
                        ContadorDePalabras = (ContadorDePalabras + 1);
                    }
                }

                if (ContadorDePalabras == 1)
                {

                    PrimeraPalabra = CadenaP;
                }
                else
                {
                    //  Asigna la(s) primera(s) Palabra(s), exceptuando la Ultima
                    AvanceDePalabras = 1;
                    for (i = 1; (i <= LonguitudCadena); i++)
                    {
                        if ((CadenaP.Substring((i - 1), 1) == " "))
                        {
                            switch (AvanceDePalabras)
                            {

                                case 1:
                                    PrimeraPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 2:
                                    SegundaPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 3:
                                    TerceraPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 4:
                                    CuartaPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                            }


                            AvanceDePalabras = (AvanceDePalabras + 1);
                        }
                    }
                    switch (ContadorDePalabras)
                    {

                        //case 1:
                        //    SegundaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                        //                    - (LetraInicial - 1)));
                        //    break;
                        //case 2:
                        //    TerceraPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                        //                    - (LetraInicial - 1)));
                        //    break;
                        //case 3:
                        //    CuartaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                        //                    - (LetraInicial - 1)));
                        //    break;
                        //case 4:
                        //    QuintaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                        //                    - (LetraInicial - 1)));
                        //    break;


                            ////////////////////////////
                        case 2:
                            SegundaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                                            - (LetraInicial - 1)));
                            break;
                        case 3:
                            TerceraPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                                            - (LetraInicial - 1)));
                            break;
                        case 4:
                            CuartaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                                            - (LetraInicial - 1)));
                            break;
                        case 5:
                            QuintaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena
                                            - (LetraInicial - 1)));
                            break;
                        //     MsgBox (QuintaPalabra)
                    }
                }
            }

            //  PRIMERA PALABRA
            if (ContadorDePalabras == 1)
            {
                //  Longuitud del apellido
                Long_Apaterno = PrimeraPalabra.Length;
                ApaternoValido = PrimeraPalabra;
                pos1 = PrimeraPalabra.Substring(0, 1);
                if (((PrimeraPalabra.Substring(1, 1) == "\'")
                            || (PrimeraPalabra.Substring(1, 1) == "/")))
                {
                    pos2 = "X";
                }
                else
                {
                    VocaldePos2 = false;
                    for (i = 2; (i <= Long_Apaterno); i++)
                    {
                        if ((VocaldePos2 == false))
                        {
                            if ((Vocal(PrimeraPalabra.Substring((i - 1), 1)) == true))
                            {
                                VocaldePos2 = true;
                                pos2 = PrimeraPalabra.Substring((i - 1), 1);
                            }
                        }
                    }
                    if ((VocaldePos2 == false))
                    {
                        pos2 = "X";
                    }
                }
            }
            //  SEGUNDA PALABRA
            if (ContadorDePalabras == 2)
            {
                if ((Proposicion(PrimeraPalabra) == false))
                {
                    Long_Apaterno = PrimeraPalabra.Trim().Length;
                    pos1 = PrimeraPalabra.Substring(0, 1);
                    ApaternoValido = PrimeraPalabra;
                    if (((PrimeraPalabra.Substring(1, 1) == "\'")
                                || (PrimeraPalabra.Substring(1, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        Long_Apaterno = PrimeraPalabra.Trim().Length;
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(PrimeraPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = PrimeraPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
                else
                {
                    pos1 = SegundaPalabra.Substring(0, 1);
                    Long_Apaterno = SegundaPalabra.Trim().Length;
                    ApaternoValido = SegundaPalabra;
                    if (((SegundaPalabra.Substring(1, 1) == "\'")
                                || (SegundaPalabra.Substring(1, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(SegundaPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = SegundaPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
            }
            // TERCERA PALABRA
            if (ContadorDePalabras == 3)
            {
                if ((Proposicion(PrimeraPalabra) == false))
                {
                    //  Primera Palabra
                    pos1 = PrimeraPalabra.Substring(0, 1);
                    ApaternoValido = PrimeraPalabra;
                    Long_Apaterno = PrimeraPalabra.Trim().Length;
                    if (((PrimeraPalabra.Substring(1, 1) == "\'")
                                || (PrimeraPalabra.Substring(1, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(PrimeraPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = PrimeraPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
                else if ((Proposicion(SegundaPalabra) == false))
                {
                    //Segunda Palabra
                    pos1 = SegundaPalabra.Substring(0, 1);
                    Long_Apaterno = SegundaPalabra.Trim().Length;
                    ApaternoValido = SegundaPalabra;
                    if (((SegundaPalabra.Substring(1, 1) == "\'")
                                || (SegundaPalabra.Substring(1, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(SegundaPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = SegundaPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
                else
                {
                    // Tercera Palabra
                    pos1 = TerceraPalabra.Substring(0, 1);
                    Long_Apaterno = TerceraPalabra.Trim().Length;
                    ApaternoValido = TerceraPalabra;
                    if (((TerceraPalabra.Substring(1, 1) == "\'")
                                || (TerceraPalabra.Substring(1, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(TerceraPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = TerceraPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }

                }
            }
            //CUARTA PALABRA
            if (ContadorDePalabras == 4)
            {
                if ((Proposicion(PrimeraPalabra) == false))
                {
                    //  Primera Palabra
                    pos1 = PrimeraPalabra.Substring(1, 1);
                    Long_Apaterno = PrimeraPalabra.Trim().Length;
                    ApaternoValido = PrimeraPalabra;
                    if (((PrimeraPalabra.Substring(2, 1) == "\'")
                                || (PrimeraPalabra.Substring(2, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(PrimeraPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = PrimeraPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
                else if ((Proposicion(SegundaPalabra) == false))
                {
                    // Segunda Palabra
                    pos1 = SegundaPalabra.Substring(1, 1);
                    Long_Apaterno = SegundaPalabra.Trim().Length;
                    ApaternoValido = SegundaPalabra;
                    if (((SegundaPalabra.Substring(2, 1) == "\'")
                                || (SegundaPalabra.Substring(2, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(SegundaPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = SegundaPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                    //  
                }
                else if ((Proposicion(TerceraPalabra) == false))
                {
                    //  Tercera Palabra
                    pos1 = TerceraPalabra.Substring(1, 1);
                    Long_Apaterno = TerceraPalabra.Trim().Length;
                    ApaternoValido = TerceraPalabra;
                    if (((TerceraPalabra.Substring(2, 1) == "\'")
                                || (TerceraPalabra.Substring(2, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(TerceraPalabra.Substring((i - 1), 1)) == true))
                                {
                                    VocaldePos2 = true;
                                    pos2 = TerceraPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                    // }
                }
                else
                {
                    //  Cuarta Palabra
                    pos1 = CuartaPalabra.Substring(1, 1);
                    Long_Apaterno = CuartaPalabra.Trim().Length;
                    ApaternoValido = CuartaPalabra;
                    if (((CuartaPalabra.Substring(2, 1) == "\'")
                                || (CuartaPalabra.Substring(2, 1) == "/")))
                    {
                        pos2 = "X";
                    }
                    else
                    {
                        VocaldePos2 = false;
                        for (i = 2; (i <= Long_Apaterno); i++)
                        {
                            if ((VocaldePos2 == false))
                            {
                                if ((Vocal(CuartaPalabra.Substring((i - 1), 1)) == true))
                                {
                                    pos2 = CuartaPalabra.Substring((i - 1), 1);
                                }
                            }
                        }
                        if ((VocaldePos2 == false))
                        {
                            pos2 = "X";
                        }
                    }
                }
            }

            // Tercera posición
            // SE ANALIZA EL APELLIDO MATERNO
            ContadorDePalabras = 0;

            LetraInicial = 0;
            i = 0;
            AvanceDePalabras = 0;
            PrimeraPalabra = "";
            SegundaPalabra = "";
            TerceraPalabra = "";
            CuartaPalabra = "";
            QuintaPalabra = "";
            Long_Amaterno = amaterno.Trim().Length;
            CadenaP = amaterno.Trim();
            LonguitudCadena = CadenaP.Length;
            AmaternoValido = amaterno.Trim();
            Long_Amaterno = AmaternoValido.Length;
            if ((Long_Amaterno == 0))
            {
                pos3 = "X";
            }
            else
            {
                pos3 = AmaternoValido.Substring(0, 1);
            }
            // Cuarta posici?n
            // Inicio del proceso para El nombre
            //   Inicializaci?n de Variables
            CadenaP = "";
            LonguitudCadena = 0;
            ContadorDePalabras = 0;
            LetraInicial = 0;
            i = 0;
            AvanceDePalabras = 0;
            PrimeraPalabra = "";
            SegundaPalabra = "";
            TerceraPalabra = "";
            CuartaPalabra = "";
            QuintaPalabra = "";
            CadenaP = nombres.Trim();
            LonguitudCadena = CadenaP.Length;
            if ((LonguitudCadena == 0))
            {
                pos4 = "X";
            }
            else
            {
                // Determino el numero exacto de Palabras
                ContadorDePalabras = 1;
                LetraInicial = 1;
                for (i = 1; (i <= LonguitudCadena); i++)
                {
                    if ((CadenaP.Substring((i - 1), 1) == " "))
                    {
                        ContadorDePalabras = (ContadorDePalabras + 1);
                    }
                }

                if ((ContadorDePalabras == 1))
                {
                    PrimeraPalabra = CadenaP;
                    pos4 = PrimeraPalabra.Trim().Substring(0, 1);
                    NombreValido = PrimeraPalabra;
                }
                else
                {
                    //   Asigna la(s) primera(s) Palabra(s), exceptuando la Ultima
                    AvanceDePalabras = 1;
                    for (i = 1; (i <= LonguitudCadena); i++)
                    {
                        if ((CadenaP.Substring((i - 1), 1) == " "))
                        {
                            switch (AvanceDePalabras)
                            {

                                case 1:
                                    PrimeraPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 2:
                                    SegundaPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 3:
                                    TerceraPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                                case 4:
                                    CuartaPalabra = CadenaP.Substring((LetraInicial - 1), (i - LetraInicial));
                                    LetraInicial = (i + 1);
                                    break;
                            }
                            AvanceDePalabras = (AvanceDePalabras + 1);
                        }


                        switch (ContadorDePalabras)
                        {

                            case 2:
                                SegundaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena - (LetraInicial - 1)));
                                break;
                            case 3:
                                TerceraPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena - (LetraInicial - 1)));
                                break;
                            case 4:
                                CuartaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena - (LetraInicial - 1)));
                                break;
                            case 5:
                                QuintaPalabra = CadenaP.Substring((LetraInicial - 1), (LonguitudCadena - (LetraInicial - 1)));
                                // MsgBox (QuintaPalabra) 
                                break;
                        }
                    }
                }
            }
            ContadorDePalabras = 2;

            //SEGUNDA PALABRA
            if (ContadorDePalabras == 2)
            {
                if ((NombrePila_1(PrimeraPalabra) == false))
                {
                    pos4 = PrimeraPalabra.Substring(0, 1);
                    NombreValido = PrimeraPalabra;
                }
                else
                {
                    if (SegundaPalabra.Length > 1)
                    {
                        pos4 = SegundaPalabra.Substring(0, 1);
                        NombreValido = SegundaPalabra;
                    }
                }
            }
            //TERCERA PALABRA
            if (ContadorDePalabras == 3)
            {
                if ((NombrePila_1(PrimeraPalabra) == false))
                {
                    //Primera Palabra
                    pos4 = PrimeraPalabra.Substring(0, 1);
                    NombreValido = PrimeraPalabra;
                }
                else if ((Proposicion(SegundaPalabra) == false))
                {
                    // Segunda Palabra
                    pos4 = SegundaPalabra.Substring(0, 1);
                    NombreValido = SegundaPalabra;
                }
                else
                {
                    // Tercera Palabra
                    pos4 = TerceraPalabra.Substring(0, 1);
                    NombreValido = TerceraPalabra;
                }
            }

            if (ContadorDePalabras == 4)
            {
                if ((NombrePila_1(PrimeraPalabra) == false))
                {
                    // Primera Palabra
                    pos4 = PrimeraPalabra.Substring(0, 1);
                    NombreValido = PrimeraPalabra;
                }
                else if ((Proposicion(SegundaPalabra) == false))
                {
                    //Segunda Palabra
                    pos4 = SegundaPalabra.Substring(0, 1);
                    NombreValido = SegundaPalabra;
                }
                else if ((Proposicion(TerceraPalabra) == false))
                {
                    //   Tercera Palabra
                    pos4 = TerceraPalabra.Substring(0, 1);
                    NombreValido = TerceraPalabra;
                }

                else
                {
                    // Cuarta Palabra
                    pos4 = CuartaPalabra.Substring(0, 1);
                    NombreValido = CuartaPalabra;
                }
            }
            //QUINTA PALABRA
            if (ContadorDePalabras == 5)
            {
                pos4 = QuintaPalabra.Substring(0, 1);
                NombreValido = QuintaPalabra;
            }
            pos1a4 = (pos1 + pos2 + pos3 + pos4);

            //Debug.Print pos4
            //Debug.Print NombreValido
            switch (pos1a4)
            {
                case "BUEI":
                    pos1a4 = "BXEI";
                    break;
                case "BUEY":
                    pos1a4 = "BXEY";
                    break;
                case "CACA":
                    pos1a4 = "CXCA";
                    break;
                case "CACO":
                    pos1a4 = "CXCO";
                    break;
                case "CAGA":
                    pos1a4 = "CXGA";
                    break;
                case "CAGO":
                    pos1a4 = "CXGO";
                    break;
                case "CAKA":
                    pos1a4 = "CXKA";
                    break;
                case "CAKO":
                    pos1a4 = "CXKO";
                    break;
                case "COGE":
                    pos1a4 = "CXGE";
                    break;
                case "COJA":
                    pos1a4 = "CXJA";
                    break;
                case "COJE":
                    pos1a4 = "CXJE";
                    break;
                case "COJI":
                    pos1a4 = "CXJI";
                    break;
                case "COJO":
                    pos1a4 = "CXJO";
                    break;
                case "CULO":
                    pos1a4 = "CXLO";
                    break;
                case "FETO":
                    pos1a4 = "FXTO";
                    break;
                case "GUEY":
                    pos1a4 = "GXEY";
                    break;
                case "JOTO":
                    pos1a4 = "JXTO";
                    break;
                case "KACA":
                    pos1a4 = "KXCA";
                    break;
                case "KACO":
                    pos1a4 = "KXCO";
                    break;
                case "KAGA":
                    pos1a4 = "KXGA";
                    break;
                case "KAGO":
                    pos1a4 = "KXGO";
                    break;
                case "KOGE":
                    pos1a4 = "KXGE";
                    break;
                case "KOJO":
                    pos1a4 = "KXJO";
                    break;
                case "KAKA":
                    pos1a4 = "KXKA";
                    break;
                case "KULO":
                    pos1a4 = "KXLO";
                    break;
                case "MAME":
                    pos1a4 = "MXME";
                    break;
                case "MAMO":
                    pos1a4 = "MXMO";
                    break;
                case "MEAR":
                    pos1a4 = "MXAR";
                    break;
                case "MEAS":
                    pos1a4 = "MXAS";
                    break;
                case "MEON":
                    pos1a4 = "MXON";
                    break;
                case "MION":
                    pos1a4 = "MXON";
                    break;
                case "MOCO":
                    pos1a4 = "MXCO";
                    break;
                case "MULA":
                    pos1a4 = "MXLA";
                    break;
                case "PEDA":
                    pos1a4 = "PXDA";
                    break;
                case "PEDO":
                    pos1a4 = "PXDO";
                    break;
                case "PENE":
                    pos1a4 = "PXNE";
                    break;
                case "PUTA":
                    pos1a4 = "PXTA";
                    break;
                case "PUTO":
                    pos1a4 = "PXTO";
                    break;
                case "QULO":
                    pos1a4 = "QXLO";
                    break;
                case "RATA":
                    pos1a4 = "RXTA";
                    break;
                case "RUIN":
                    pos1a4 = "RXIN";
                    break;
                case "?ARA":
                    pos1a4 = "XARA";
                    break;
                default:
                    pos1a4 = pos1a4;
                    break;
            }
            if ((pos1a4.Substring(2, 1) == "Ñ"))
            {
                pos1a4 = (pos1a4.Substring(0, 2) + ("X" + pos1a4.Substring(3, 1)));
            }
            if ((pos1a4.Substring(3, 1) == "Ñ"))
            {
                pos1a4 = (pos1a4.Substring(0, 3) + "X");
            }
            //Quinta y sexta posici?n
            pos5y6 = Fecha.Year.ToString().Substring(2, 2);
            //  Septima y octava posici?n
            pos7y8 = Fecha.Month.ToString();
            if ((pos7y8.Length == 1))
            {
                pos7y8 = ("0" + pos7y8);
            }
            //Novena y decima posici?n
            pos9y10 = Fecha.Day.ToString();
            if ((pos9y10.Length == 1))
            {
                pos9y10 = ("0" + pos9y10);
            }
            //Onceava posici?n
            switch (Sexo)
            {

                case 1:
                    pos11 = "M";
                    break;
                case 2:
                    pos11 = "H";
                    break;
            }

            // Doceava posici?n y treceava posici?n
            switch (entidad)
            {
                case 1:
                    pos12y13 = "AS"; break;
                case 2:
                    pos12y13 = "BC"; break;
                case 3:
                    pos12y13 = "BS"; break;
                case 4:
                    pos12y13 = "CC"; break;
                case 5:
                    pos12y13 = "CS"; break;
                case 6:
                    pos12y13 = "CH"; break;
                case 7:
                    pos12y13 = "CL"; break;
                case 8:
                    pos12y13 = "CM"; break;
                case 9:
                    pos12y13 = "DF"; break;
                case 10:
                    pos12y13 = "DG"; break;
                case 11:
                    pos12y13 = "GT"; break;
                case 12:
                    pos12y13 = "GR"; break;
                case 13:
                    pos12y13 = "HG"; break;
                case 14:
                    pos12y13 = "JC"; break;
                case 15:
                    pos12y13 = "MC"; break;
                case 16:
                    pos12y13 = "MN"; break;
                case 17:
                    pos12y13 = "MS"; break;
                case 18:
                    pos12y13 = "NT"; break;
                case 19:
                    pos12y13 = "NL"; break;
                case 20:
                    pos12y13 = "OC"; break;
                case 21:
                    pos12y13 = "PL"; break;
                case 22:
                    pos12y13 = "QT"; break;
                case 23:
                    pos12y13 = "QR"; break;
                case 24:
                    pos12y13 = "SP"; break;
                case 25:
                    pos12y13 = "SL"; break;
                case 26:
                    pos12y13 = "SR"; break;
                case 27:
                    pos12y13 = "TC"; break;
                case 28:
                    pos12y13 = "TS"; break;
                case 29:
                    pos12y13 = "TL"; break;
                case 30:
                    pos12y13 = "VZ"; break;
                case 31:
                    pos12y13 = "YN"; break;
                case 32:
                    pos12y13 = "ZS"; break;
                case 33:
                    pos12y13 = "NE"; break;
            }
            if (Long_Apaterno > 1)
            {
                bandera_posicion14 = false;
                if (((ApaternoValido.Substring(1, 1) == "\'")
                            || (ApaternoValido.Substring(1, 1) == "/")))
                {
                    pos15 = "X";
                    bandera_posicion14 = true;
                }
                for (i = 2; (i <= Long_Apaterno); i = (i + 1))
                {
                    if ((((ApaternoValido.Trim().Substring((i - 1), 1) != "A")
                                && ((ApaternoValido.Trim().Substring((i - 1), 1) != "E")
                                && ((ApaternoValido.Trim().Substring((i - 1), 1) != "I")
                                && ((ApaternoValido.Trim().Substring((i - 1), 1) != "O")
                                && (ApaternoValido.Trim().Substring((i - 1), 1) != "U")))))
                                && (bandera_posicion14 == false)))
                    {
                        bandera_posicion14 = true;

                        pos14 = ApaternoValido.Trim().Substring((i - 1), 1);
                    }
                }
                if ((bandera_posicion14 == false))
                {
                    pos14 = "X";
                }
            }
            else
            {
                pos14 = "X";
            }
            //15ava posición 
            if (Long_Amaterno > 1)
            {
                bandera_posicion15 = false;

                if (((AmaternoValido.Substring(1, 1) == "\'")
                            || (AmaternoValido.Substring(2, 1) == "/")))
                {
                    pos15 = "X";
                    bandera_posicion15 = true;
                }
                for (i = 2; (i <= Long_Amaterno); i = (i + 1))
                {
                    if ((((AmaternoValido.Trim().Substring((i - 1), 1) != "A")
                                && ((AmaternoValido.Trim().Substring((i - 1), 1) != "E")
                                && ((AmaternoValido.Trim().Substring((i - 1), 1) != "I")
                                && ((AmaternoValido.Trim().Substring((i - 1), 1) != "O")
                                && (AmaternoValido.Trim().Substring((i - 1), 1) != "U")))))
                                && (bandera_posicion15 == false)))
                    {
                        bandera_posicion15 = true;
                        pos15 = AmaternoValido.Trim().Substring((i - 1), 1);
                    }
                }
                if ((bandera_posicion15 == false))
                {
                    pos15 = "X";
                }
            }
            else
            {
                pos15 = "X";
            }

            // 16ava posición
            Long_Nombre = NombreValido.Length;

            bandera_posicion16 = false;
            if ((Long_Nombre > 1))
            {
                for (i = 2; (i <= Long_Nombre); i = (i + 1))
                {
                    if ((((NombreValido.Trim().Substring((i - 1), 1) != "A")
                                && ((NombreValido.Trim().Substring((i - 1), 1) != "E")
                                && ((NombreValido.Trim().Substring((i - 1), 1) != "I")
                                && ((NombreValido.Trim().Substring((i - 1), 1) != "O")
                                && (NombreValido.Trim().Substring((i - 1), 1) != "U")))))
                                && (bandera_posicion16 == false)))
                    {
                        bandera_posicion16 = true;
                        pos16 = NombreValido.Trim().Substring((i - 1), 1);
                    }
                }
                if ((bandera_posicion16 == false))
                {
                    pos16 = "X";
                }
            }
            else
            {
                pos16 = "X";
            }
            pos14a16 = (pos14 + pos15 + pos16);
            if ((pos14a16.Substring(0, 1) == "Ñ"))
            {
                pos14a16 = ("X" + pos14a16.Substring(2, 2));
            }
            if ((pos14a16.Substring(1, 1) == "Ñ"))
            {
                if (pos14a16.Length < 3)
                {
                    pos14a16 = (pos14a16.Substring(1, 1) + ("X" + pos14a16.Substring(3, 1)));
                }
                else { pos14a16 = (pos14a16.Substring(0, 1) + ("X" + pos14a16.Substring(2, 1))); }
            }
            if ((pos14a16.Substring(2, 1) == "Ñ"))
            {
                pos14a16 = (pos14a16.Substring(1, 2) + "X");
            }
            // 17ava posici?n
            pos17 = "0";
            Rfc17 = (pos1a4
                        + pos5y6
                        + pos7y8
                        + pos9y10
                        + pos11
                        + pos12y13
                        + pos14a16 + pos17);
            // 18ava posici?n
            //   Calculo del Digito verificador
            ACUMULA = 0;
            factor = 18;
            // Posici?n del caracter mas 1; es decir posicion 17 + 1
            for (i = 1; (i < 17); i++)
            {
                switch (Rfc17.Trim().Substring(i, 1))
                {
                    case "0":
                        ACUMULA = (ACUMULA + (0 * factor));
                        break;
                    case "1":
                        ACUMULA = (ACUMULA + (1 * factor));
                        break;
                    case "2":
                        ACUMULA = (ACUMULA + (2 * factor));
                        break;
                    case "3":
                        ACUMULA = (ACUMULA + (3 * factor));
                        break;
                    case "4":
                        ACUMULA = (ACUMULA + (4 * factor));
                        break;
                    case "5":
                        ACUMULA = (ACUMULA + (5 * factor));
                        break;
                    case "6":
                        ACUMULA = (ACUMULA + (6 * factor));
                        break;
                    case "7":
                        ACUMULA = (ACUMULA + (7 * factor));
                        break;
                    case "8":
                        ACUMULA = (ACUMULA + (8 * factor));
                        break;
                    case "9":
                        ACUMULA = (ACUMULA + (9 * factor));
                        break;
                    case "A":
                        ACUMULA = (ACUMULA + (10 * factor));
                        break;
                    case "B":
                        ACUMULA = (ACUMULA + (11 * factor));
                        break;
                    case "C":
                        ACUMULA = (ACUMULA + (12 * factor));
                        break;
                    case "D":
                        ACUMULA = (ACUMULA + (13 * factor));
                        break;
                    case "E":
                        ACUMULA = (ACUMULA + (14 * factor));
                        break;
                    case "F":
                        ACUMULA = (ACUMULA + (15 * factor));
                        break;
                    case "G":
                        ACUMULA = (ACUMULA + (16 * factor));
                        break;
                    case "H":
                        ACUMULA = (ACUMULA + (17 * factor));
                        break;
                    case "I":
                        ACUMULA = (ACUMULA + (18 * factor));
                        break;
                    case "J":
                        ACUMULA = (ACUMULA + (19 * factor));
                        break;
                    case "K":
                        ACUMULA = (ACUMULA + (20 * factor));
                        break;
                    case "L":
                        ACUMULA = (ACUMULA + (21 * factor));
                        break;
                    case "M":
                        ACUMULA = (ACUMULA + (22 * factor));
                        break;
                    case "N":
                        ACUMULA = (ACUMULA + (23 * factor));
                        break;
                    case "?":
                        ACUMULA = (ACUMULA + (24 * factor));
                        break;
                    case "O":
                        ACUMULA = (ACUMULA + (25 * factor));
                        break;
                    case "P":
                        ACUMULA = (ACUMULA + (26 * factor));
                        break;
                    case "Q":
                        ACUMULA = (ACUMULA + (27 * factor));
                        break;
                    case "R":
                        ACUMULA = (ACUMULA + (28 * factor));
                        break;
                    case "S":
                        ACUMULA = (ACUMULA + (29 * factor));
                        break;
                    case "T":
                        ACUMULA = (ACUMULA + (30 * factor));
                        break;
                    case "U":
                        ACUMULA = (ACUMULA + (31 * factor));
                        break;
                    case "V":
                        ACUMULA = (ACUMULA + (32 * factor));
                        break;
                    case "W":
                        ACUMULA = (ACUMULA + (33 * factor));
                        break;
                    case "X":
                        ACUMULA = (ACUMULA + (34 * factor));
                        break;
                    case "Y":
                        ACUMULA = (ACUMULA + (35 * factor));
                        break;
                    case "Z":
                        ACUMULA = (ACUMULA + (36 * factor));
                        break;
                }
                factor = (factor - 1);
            }
            Digito_verificador = ((10 - (ACUMULA % 10))).ToString();
            cadenacurp = (Rfc17 + Digito_verificador);
            lstIdsolicitante = (pos1a4 + pos5y6
                          + pos7y8
                          + pos9y10
                          + pos11
                          + pos12y13 + pos14a16);


            return lstIdsolicitante;
        }

        public Boolean Existe(string id, string tabla)
        {
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            string str;

            if (tabla == "datosconyuge")
                str = "SELECT COUNT( idconyuge) FROM datosconyuge WHERE datosconyuge.idconyuge='" + id + "'";
            else
                str = "SELECT COUNT( idcopropietario) FROM datosconyugecop  WHERE datosconyugecop.IDCOPROPIETARIO='" + id + "' AND NUMESCRITURA='" + lsNumEscritura + "'";

            cmd.CommandText = str;
            con.Open();

            if (System.Convert.ToDecimal(cmd.ExecuteScalar()) > 0)
            {

                return true;
            }
            else
            {
                return false;
            }
        }

        //METODOS PARA MOSTRAR INFORMACION EN LA VENTANA AL ENTRAR
        public void CargarSolicitante(string lsNumContrato)
        {

            cboxEdoCivil.IsEnabled = false;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            con.Open();


            cmd = new SqlCommand("SP_BuscaDatosTramiteSolicitante", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("NumeroContrato", lsNumContrato));
            cmd.Parameters.Add(new SqlParameter("NumeroTramite ", ""));

            sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            cmd.ExecuteNonQuery();
            //try
            //{
            sqlDa.Fill(ds);
            System.Data.DataRowView registro;
            con.Close();
            listViewDatos.ItemsSource = ds.Tables[0].DefaultView;
            try
            {
                registro = (System.Data.DataRowView)listViewDatos.Items[0];

            paternoAntes = registro.Row.ItemArray[1].ToString().Trim();
            txtApellidoPaterno.Text = paternoAntes;
           
            maternoAntes = registro.Row.ItemArray[2].ToString().Trim();;
            txtApellidoMaterno.Text = maternoAntes;
           

            nombreAntes = registro.Row.ItemArray[3].ToString().Trim();;
            txtNombre.Text = nombreAntes;

            calleAntes = registro.Row.ItemArray[4].ToString();
            txtCalle.Text = calleAntes;

            fechaAntes = registro.Row.ItemArray[5].ToString();
            dtpFechaNac.Text = fechaAntes;

            lugarNacAntes = registro.Row.ItemArray[6].ToString();
            txtLugarNac.Text = lugarNacAntes;

            edoNacAntes = Convert.ToInt32(registro.Row.ItemArray[7].ToString());
            cboxEstadoNac.SelectedValue = edoNacAntes;



            sexoAntes = registro.Row.ItemArray[8].ToString();
            switch (sexoAntes)
            {

                case "0":
                    cboxSexo.SelectedIndex = 0;
                    break;
                case "1":
                    cboxSexo.SelectedIndex = 1;
                    break;
                case "2":
                    cboxSexo.SelectedIndex = 2;
                    break;
                default:
                    cboxSexo.SelectedIndex = 0;
                    break;
            }


            edoCivilAntes = registro.Row.ItemArray[9].ToString();
            switch (edoCivilAntes)
            {
                case "0":
                    cboxEdoCivil.SelectedIndex = 0;
                    break;
                case "1":
                    cboxEdoCivil.SelectedIndex = 1;
                    break;
                case "2":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;
                case "3":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;
                case "4":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;
                case "5":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;
                case "6":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;
                case "7":
                    cboxEdoCivil.SelectedIndex = 2;
                    break;

                default:

                    cboxEdoCivil.SelectedIndex = 0;
                    break;

            }

            try
            {
                nacionalidadAntes = registro.Row.ItemArray[10].ToString().Substring(0, 3);
                switch (nacionalidadAntes)
                {
                    case "0":
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                    case "MEX":
                        cboxNacionalidad.SelectedIndex = 1;
                        break;
                    case "EXT":
                        cboxNacionalidad.SelectedIndex = 2;
                        cboxNacionalidad.SelectedValue = 2;
                        break;

                    default:
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                }
            }
            catch { cboxNacionalidad.SelectedIndex = 1; }

            regimenAntes = registro.Row.ItemArray[11].ToString();
            switch (regimenAntes)
            {
                case "0":
                    cboxRegimen.SelectedIndex = 0;
                    chkCopropietario.Visibility = Visibility.Hidden;
                    break;
                case "1":
                    cboxRegimen.SelectedIndex = 1;
                    chkCopropietario.Visibility = Visibility.Hidden;
                    break;
                case "2":
                    cboxRegimen.SelectedIndex = 2;
                    chkCopropietario.Visibility = Visibility.Hidden;
                    break;
                default:
                    cboxRegimen.SelectedIndex = 0;
                    chkCopropietario.Visibility = Visibility.Hidden;
                    break;
            }

            if (cboxEdoCivil.SelectedIndex == 2)
            {
                cboxRegimen.SelectedIndex = 0;
                cboxRegimen.IsEnabled = false;
            }

            ocupacionAntes = Convert.ToInt32(registro.Row.ItemArray[12].ToString());
            cboxOcupacion.SelectedValue = ocupacionAntes;

            identificacionAntes = registro.Row.ItemArray[13].ToString();
            txt_identificacion.Text = identificacionAntes;

            telefonoAntes = registro.Row.ItemArray[16].ToString();
            txt_telefono.Text = telefonoAntes;

            numActaAntes = registro.Row.ItemArray[17].ToString();
            txt_numeroActa.Text = numActaAntes;

            idcolonia = Convert.ToInt32(registro.Row.ItemArray[18].ToString());
            municipioAntes = Convert.ToInt32(registro.Row.ItemArray[19].ToString());
            cboxMunicipioDom.SelectedValue = municipioAntes;




            numExteriorAntes = registro.Row.ItemArray[20].ToString();
            txtNExterior.Text = numExteriorAntes;


            numInteriorAntes = registro.Row.ItemArray[21].ToString();
            txtNinterior.Text = numInteriorAntes;

            curpAntes = registro.Row.ItemArray[22].ToString();
            txtCurp.Text = curpAntes;


            lstIdsolicitante = registro.Row.ItemArray[0].ToString();
            lintIdDelagacion = Convert.ToInt32(registro.Row.ItemArray[24].ToString());
            lintIdPrograma = Convert.ToInt32(registro.Row.ItemArray[25].ToString());
            lintFolio = Convert.ToInt32(registro.Row.ItemArray[26].ToString());
            lsNumEscritura = registro.Row.ItemArray[14].ToString();
            lsNumContrato = registro.Row.ItemArray[15].ToString();

            razonSocialAntes = registro.Row.ItemArray[30].ToString();
            txtRazonSocial.Text = razonSocialAntes;

            permisoAntes = registro.Row.ItemArray[31].ToString();
            txtNPermiso.Text = permisoAntes;



                //conyuge
            txtNombreCon.Text = registro.Row.ItemArray[32].ToString();
            txtPaternoCon.Text = registro.Row.ItemArray[33].ToString();
            txtMaternoCon.Text = registro.Row.ItemArray[34].ToString();

            dtpFechaNacCon.Text = registro.Row.ItemArray[35].ToString();
               
            try
            {
                cboxEstadoNacCon.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[36].ToString());
            }
            catch { }

            cboxOcupacionConCop.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[39].ToString());
            txtLugarNacCon.Text = registro.Row.ItemArray[40].ToString();
            try
            {
                switch (registro.Row.ItemArray[38].ToString().Substring(0, 3))
                {
                    case "0":
                        cboxNacionalidadConCop.SelectedIndex = 0;
                        break;
                    case "MEX":
                        cboxNacionalidadConCop.SelectedIndex = 1;
                        break;
                    case "EXT":
                        cboxNacionalidadConCop.SelectedIndex = 2;
                        break;

                    default:
                        cboxNacionalidadConCop.SelectedIndex = 0;
                        break;
                }
            }
            catch { cboxNacionalidadConCop.SelectedIndex = 1; }


            switch (registro.Row.ItemArray[37].ToString())
            {

                case "0":
                    cboxSexoCon.SelectedIndex = 0;
                    break;
                case "1":
                    cboxSexoCon.SelectedIndex = 1;
                    break;
                case "2":
                    cboxSexoCon.SelectedIndex = 2;
                    break;
                default:
                    cboxSexoCon.SelectedIndex = 0;
                    break;
            }
            }
            catch { }
            cboxRegimen.IsEnabled = true;

           


            if ((tipoSolicitud == 4 || tipoSolicitud == 3 || tipoSolicitud == 6) && cboxEdoCivil.SelectedIndex == 1)
            {

                gboxConyuge.Visibility = Visibility.Visible;
            }
         
        }

        public void CargarConyuge()
        {
            gboxConyuge.Visibility = Visibility.Hidden;
            cboxEdoCivil.IsEnabled = false;
            // cboxParentesco.Visibility = Visibility.Hidden;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();



            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            con.Open();


            cmd = new SqlCommand("SP_BuscaDatosTramiteConyuge", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("NumeroContrato", lsNumContrato));
            cmd.Parameters.Add(new SqlParameter("NumeroTramite ", ""));
            sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            cmd.ExecuteNonQuery();
            try
            {
                sqlDa.Fill(ds);
                System.Data.DataRowView registro;
                con.Close();
                listViewDatos.ItemsSource = ds.Tables[0].DefaultView;
                registro = (System.Data.DataRowView)listViewDatos.Items[0];


                txtNombre.Text = registro.Row.ItemArray[3].ToString();
                txtApellidoPaterno.Text = registro.Row.ItemArray[4].ToString();
                txtApellidoMaterno.Text = registro.Row.ItemArray[5].ToString();
                txtCalle.Text = registro.Row.ItemArray[20].ToString();
                // lstDomicilio = registro.Row.ItemArray[4].ToString();
                dtpFechaNac.Text = registro.Row.ItemArray[6].ToString();
                txtLugarNac.Text = registro.Row.ItemArray[7].ToString();

                cboxEstadoNac.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[18].ToString());

                switch (registro.Row.ItemArray[9].ToString())
                {

                    case "0":
                        cboxSexo.SelectedIndex = 0;
                        break;
                    case "1":
                        cboxSexo.SelectedIndex = 1;
                        break;
                    case "2":
                        cboxSexo.SelectedIndex = 2;
                        break;
                    default:
                        cboxSexo.SelectedIndex = 0;
                        break;
                }

                cboxEdoCivil.SelectedIndex = 1;
                switch (registro.Row.ItemArray[11].ToString().Substring(0, 3))
                {
                    case "0":
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                    case "MEX":
                        cboxNacionalidad.SelectedIndex = 1;
                        break;
                    case "EXT":
                        cboxNacionalidad.SelectedIndex = 2;
                      
                        break;

                    default:
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                }


                switch (registro.Row.ItemArray[12].ToString())
                {
                    case "0":
                        cboxRegimen.SelectedIndex = 0;
                        break;
                    case "1":
                        cboxRegimen.SelectedIndex = 1;
                        chkCopropietario.Visibility = Visibility.Hidden;
                        break;
                    case "2":
                        cboxRegimen.SelectedIndex = 2;
                        chkCopropietario.Visibility = Visibility.Visible;
                        break;
                    default:
                        cboxRegimen.SelectedIndex = 0;
                        chkCopropietario.Visibility = Visibility.Hidden;
                        break;
                }

                if (cboxEdoCivil.SelectedIndex == 2)
                {
                    cboxRegimen.SelectedIndex = 0;
                    chkCopropietario.Visibility = Visibility.Hidden;
                }

                cboxOcupacion.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[19].ToString());
                txt_identificacion.Text = registro.Row.ItemArray[14].ToString();

                txt_telefono.Text = registro.Row.ItemArray[17].ToString();
                // registro.Row.ItemArray[16].ToString();
                 txt_numeroActa.Text = registro.Row.ItemArray[16].ToString();
                cboxMunicipioDom.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[22].ToString());
                idcolonia = Convert.ToInt32(registro.Row.ItemArray[21].ToString());
                cboxColoniaDom.SelectedValue = idcolonia;


                txtNExterior.Text = registro.Row.ItemArray[23].ToString();
                txtNinterior.Text = registro.Row.ItemArray[24].ToString();
                txtCurp.Text = registro.Row.ItemArray[16].ToString();


                txt_numeroActa.Text = registro.Row.ItemArray[25].ToString();
                gboxDomicilio.IsEnabled = false;
                cboxEdoCivil.IsEnabled = false;
                cboxRegimen.IsEnabled = false;
                txt_telefono.IsEnabled = false;
                cboxRegimen.IsEnabled = false;

                if (Convert.ToBoolean(registro.Row.ItemArray[15].ToString()) == false)
                {
                    chkCopropietario.IsChecked = false;
                }
                else { chkCopropietario.IsChecked = true; }

            }
            catch { }

        }

        public void CargarCopropietario()
        {
            cboxEdoCivil.IsEnabled = true;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            SqlDataAdapter sqlDa = new SqlDataAdapter();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            con.Open();


            cmd = new SqlCommand("SP_BuscaDatosTramiteCopropietario", con);
            cmd.CommandType = CommandType.StoredProcedure;
            ///cmd.Parameters.Add(new SqlParameter("@NumeroTramite", lsNumEscritura));
            cmd.Parameters.Add(new SqlParameter("@IdCopropietario", lstIdCompropietario));
            sqlDa = new SqlDataAdapter();
            sqlDa.SelectCommand = cmd;
            cmd.ExecuteNonQuery();
            try
            {
                sqlDa.Fill(ds);
                System.Data.DataRowView registro;
                con.Close();
                listViewDatos.ItemsSource = ds.Tables[0].DefaultView;
                registro = (System.Data.DataRowView)listViewDatos.Items[0];
                txtNombre.Text = registro.Row.ItemArray[0].ToString();
                txtApellidoPaterno.Text = registro.Row.ItemArray[1].ToString();
                txtApellidoMaterno.Text = registro.Row.ItemArray[2].ToString();
                dtpFechaNac.Text = registro.Row.ItemArray[3].ToString();
                txtCalle.Text = registro.Row.ItemArray[4].ToString();
                //lstDomicilio = registro.Row.ItemArray[4].ToString();

                txtLugarNac.Text = registro.Row.ItemArray[5].ToString();
                cboxEstadoNac.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[6].ToString());



                switch (registro.Row.ItemArray[7].ToString())
                {

                    case "0":
                        cboxSexo.SelectedIndex = 0;
                        break;
                    case "1":
                        cboxSexo.SelectedIndex = 1;
                        break;
                    case "2":
                        cboxSexo.SelectedIndex = 2;
                        break;
                    default:
                        cboxSexo.SelectedIndex = 0;
                        break;
                }



                switch (registro.Row.ItemArray[8].ToString())
                {
                    case "0":
                        cboxEdoCivil.SelectedIndex = 0;
                        break;
                    case "1":
                        cboxEdoCivil.SelectedIndex = 1;
                        break;
                    case "2":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;
                    case "3":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;
                    case "4":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;
                    case "5":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;
                    case "6":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;
                    case "7":
                        cboxEdoCivil.SelectedIndex = 2;
                        break;

                    default:

                        cboxEdoCivil.SelectedIndex = 0;
                        chkCopropietarioCop.Visibility = Visibility.Hidden;
                        break;
                }


                switch (registro.Row.ItemArray[9].ToString().Substring(0, 3))
                {
                    case "0":
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                    case "MEX":
                        cboxNacionalidad.SelectedIndex = 1;
                        break;
                    case "EXT":
                        cboxNacionalidad.SelectedIndex = 2;
                        break;

                    default:
                        cboxNacionalidad.SelectedIndex = 0;
                        break;
                }

              
                switch (registro.Row.ItemArray[10].ToString())
                {
                    case "0":
                        cboxRegimen.SelectedIndex = 0;
                        chkCopropietario.Visibility = Visibility.Hidden;
                        break;
                    case "1":
                        cboxRegimen.SelectedIndex = 1;
                        chkCopropietario.Visibility = Visibility.Hidden;
                        break;
                    case "2":
                        cboxRegimen.SelectedIndex = 2;
                        chkCopropietarioCop.Visibility = Visibility.Visible;
                        break;
                    default:
                        cboxRegimen.SelectedIndex = 0;
                        chkCopropietario.Visibility = Visibility.Visible;
                        break;
                }

                if (cboxEdoCivil.SelectedIndex == 2)
                {
                    cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = false;

                }


                cboxOcupacion.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[11].ToString());
                txt_identificacion.Text = registro.Row.ItemArray[12].ToString();
                txt_telefono.Text = registro.Row.ItemArray[13].ToString();


                cboxMunicipioDom.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[15].ToString());
                idcolonia = Convert.ToInt32(registro.Row.ItemArray[14].ToString());

                cboxColoniaDom.SelectedValue = idcolonia;
                //txtCurp.Text = registro.Row.ItemArray[22].ToString();
                txtNombreCon.Text = registro.Row.ItemArray[17].ToString();
                txtPaternoCon.Text = registro.Row.ItemArray[18].ToString();
                txtMaternoCon.Text = registro.Row.ItemArray[19].ToString();

                dtpFechaNacCon.Text = registro.Row.ItemArray[20].ToString();
                try
                {
                    cboxEstadoNacCon.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[21].ToString());
                }
                catch { }




                switch (registro.Row.ItemArray[22].ToString())
                {

                    case "0":
                        cboxSexoCon.SelectedIndex = 0;
                        break;
                    case "1":
                        cboxSexoCon.SelectedIndex = 1;
                        break;
                    case "2":
                        cboxSexoCon.SelectedIndex = 2;
                        break;
                    default:
                        cboxSexoCon.SelectedIndex = 0;
                        break;
                }
                switch (registro.Row.ItemArray[31].ToString().Substring(0, 3))
                {
                    case "0":
                        cboxNacionalidadConCop.SelectedIndex = 0;
                        break;
                    case "MEX":
                        cboxNacionalidadConCop.SelectedIndex = 1;
                        break;
                    case "EXT":
                        cboxNacionalidadConCop.SelectedIndex = 2;
                        break;

                    default:
                        cboxNacionalidadConCop.SelectedIndex = 0;
                        break;
                }
                txtLugarNacCon.Text = registro.Row.ItemArray[32].ToString();
                cboxOcupacionConCop.SelectedValue = Convert.ToInt32(registro.Row.ItemArray[30].ToString());
                txtNExterior.Text = registro.Row.ItemArray[23].ToString();
                txtNinterior.Text = registro.Row.ItemArray[24].ToString();
                txt_numeroActa.Text = registro.Row.ItemArray[25].ToString();
                txtCurp.Text = registro.Row.ItemArray[26].ToString();
                if (Convert.ToBoolean(registro.Row.ItemArray[30].ToString()) == false)
                {
                    chkCopropietarioCop.IsChecked = false;
                }
                else { chkCopropietarioCop.IsChecked = true; }

            }
            catch { }
           

        }

        //METODOS PARA INSERTAR INFORMACION DE UN COPRIPIETARIO EN LA BASE DE DATOS
        public Boolean InsertarCopropietario(char persona)
        {

            int intCancelado = 1;
            string fechaNac = dtpFechaNac.Text.Substring(6, 4) + dtpFechaNac.Text.Substring(3, 2) + dtpFechaNac.Text.Substring(0, 2);
            string idcopropietario = curp(txtApellidoPaterno.Text, txtApellidoMaterno.Text, txtNombre.Text, Convert.ToDateTime(dtpFechaNac.Text), Convert.ToInt16(cboxSexo.SelectedIndex), Convert.ToInt16(cboxEstadoNac.SelectedValue));
            SqlConnection con = new SqlConnection();
            SqlDataAdapter ad = new SqlDataAdapter();
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            con.Open();

            cmd.CommandText = "SP_InsertIdCopropietario";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@VVP_IDCOPROPIETARIO ", idcopropietario));
            cmd.Parameters.Add(new SqlParameter("@VVP_NUMESCRITURA ", lsNumEscritura));
            cmd.Parameters.Add(new SqlParameter("@VVP_ENVIAR ", 1));
            cmd.Parameters.Add(new SqlParameter("@VVP_FECHACAPTURA ", fechamodificacion));
            cmd.Parameters.Add(new SqlParameter("@VVP_FECHAENVIO ", fechamodificacion));
            cmd.Parameters.Add(new SqlParameter("@VVP_FECHAULTIMAMOD ", fechamodificacion));
            cmd.Parameters.Add(new SqlParameter("@VVP_IDEMPCREA ", lintClaveUsuario));
            cmd.Parameters.Add(new SqlParameter("@VVP_IDEMPMODIFICA ", lintClaveUsuario));
            cmd.Parameters.Add(new SqlParameter("@VVP_NOMBRE ", txtNombre.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_PATERNO ", txtApellidoPaterno.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_MATERNO  ", txtApellidoMaterno.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_FNACIMIENTO ", fechaNac));
            cmd.Parameters.Add(new SqlParameter("@VVP_IDSEXO ", cboxSexo.SelectedIndex));
            if (cboxEdoCivil.SelectedIndex == 1)
            {
                cmd.Parameters.Add(new SqlParameter("@VVP_IDEDOCIVIL ", 1));
                cmd.Parameters.Add(new SqlParameter("@VVP_IDREGIMENSOC ", cboxRegimen.SelectedIndex));
            }
            else
            {
                cmd.Parameters.Add(new SqlParameter("@VVP_IDEDOCIVIL ", 4));
                cmd.Parameters.Add(new SqlParameter("@VVP_IDREGIMENSOC", "0"));


            }

            cmd.Parameters.Add(new SqlParameter("@VVP_IDORIGEN ", cboxEstadoNac.SelectedValue.ToString()));
            cmd.Parameters.Add(new SqlParameter("@VVP_LUAGARNAC ", txtLugarNac.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_NACIONALIDAD  ", cboxNacionalidad.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_RFC ", txt_identificacion.Text));
            if (persona == 'R')
            { cmd.Parameters.Add(new SqlParameter("@TIPO_PERSONA ", 'R')); }
            else { cmd.Parameters.Add(new SqlParameter("@TIPO_PERSONA ", 'C')); }
            cmd.Parameters.Add(new SqlParameter("@VVP_NCELECTOR ", txt_identificacion.Text));

            if (chkCopropietario.IsChecked == true)
            {
                intCancelado = 1;
            }
            else
            {
                intCancelado = 0;
            }
            cmd.Parameters.Add(new SqlParameter("@VVP_CANCELADO", intCancelado));
            cmd.Parameters.Add(new SqlParameter("@VVP_CURP", txtCurp.Text));
            cmd.Parameters.Add(new SqlParameter("@VVP_ACTA", txt_numeroActa.Text));
            cmd.Connection = con;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;

            cmd.Connection = con;
            cmd.CommandTimeout = 0;
            ad.SelectCommand = cmd;

           
            int resultado=0;
            try
            {
                if (cmd.ExecuteNonQuery() == 1)
                     resultado = 1;
            }
            catch 
            {  
                resultado = 0;
                strMensaje = "Copropietario";
            }
             //VERIFICAMOS SI SE HA INSERTADO EL REGISTRO DEL NUEVO COMPROPIETARIO
            if (resultado == 1)
           {
                resultado = 0;
                SqlCommand ccmd = new SqlCommand();
                SqlCommand cmdd = new SqlCommand();
                string UPOcupacion = UPOcupacion = "INSERT INTO datosempleocop (IdCopropietario,NumEscritura,FechaCaptura,FechaUltimaMod,IdEmpCrea,IdEmpModifica,IdOcupacion)";
                UPOcupacion = UPOcupacion + " values('" + idcopropietario + "','" + lsNumEscritura + "'" + ", GETDATE(), NULL,"+  lintClaveUsuario + ",NULL, " + cboxOcupacion.SelectedValue.ToString() + ")";
                ccmd = new SqlCommand(UPOcupacion, con);
               
                try
                {
                    if (ccmd.ExecuteNonQuery() == 1)
                        resultado = 1;
                }
                catch
                {    resultado = 0;
                strMensaje = "Datosemplocop";
                }
                 //VERIFICAMOS SI SE HAN GUARDADO LOS DATOS EMPLEO DEL NUEVO COPROPIETARIO
                if (resultado == 1)
                {
                    resultado = 0;
                    string UPDomicilio = UPDomicilio = " insert into  datosdomiciliocop ( IdCopropietario,NumEscritura,CalleyNum, Telefono,IdColonia, IdMunicipio,NumExterior, NumInterior,enviar , FechaCaptura,IdEmpCrea) ";
                    UPDomicilio = UPDomicilio + " values('" + idcopropietario + "','" + lsNumEscritura + "','" + txtCalle.Text + "','" + txt_telefono.Text + "', " + cboxColoniaDom.SelectedValue.ToString() + ", " + cboxMunicipioDom.SelectedValue.ToString();
                    UPDomicilio = UPDomicilio + ", '" + txtNExterior.Text + "'  , '" + txtNinterior.Text + "', 1,  GETDATE()  ," + lintClaveUsuario + ")";
                    cmdd = new SqlCommand(UPDomicilio, con);

                    try
                    {
                        if (cmdd.ExecuteNonQuery() == 1)
                            resultado = 1;
                    }
                    catch
                    {
                        resultado = 0;
                        strMensaje = "Datosdomiciliocop";
                    }
                 //   VERIFICAMOS SI SE HAN GUARDADO LOS DATOS DOMICILIO DEL NUEVO COPROPIETARIO
                    if (resultado == 1)
                    {
                        if (cboxEdoCivil.SelectedIndex == 1)
                        {
                        
                            if (InsertarConyugeCop() == true)
                            { 
                                return true; 
                            }
                            else
                            {

                                con = new SqlConnection();
                                SqlCommand comand;
                                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                                con.Open();
                                string delete = "Delete  from datosempleocop where idcopropietario='" + idcopropietario + "'  and NumEscritura='" + lsNumEscritura + "'";
                                comand = new SqlCommand(delete, con);
                                comand.Connection = con;
                                comand.ExecuteNonQuery();

                                delete = "Delete  from datosdomiciliocop where idcopropietario='" + idcopropietario + "'  and NumEscritura='" + lsNumEscritura + "'";
                                comand = new SqlCommand(delete, con);
                                comand.Connection = con;
                                comand.ExecuteNonQuery();

                                delete = "Delete  from Copropietarios where idcopropietario='" + idcopropietario + "' and NumEscritura='" + lsNumEscritura + "'";
                                comand = new SqlCommand(delete, con);
                                comand.ExecuteNonQuery();
                                return false;
                            }


                        }
                        try
                        {
                            ClsConfiguracion = new ClassConfiguracion();
                            ClsConfiguracion.Cargar_Datos();
                            con = new SqlConnection();
                            cmd = new SqlCommand();
                            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                            cmd.Connection = con;
                            con.Open();
                            // Registrar las escrituras como empaquetada paqenv = 1
                            string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Agregó información de un copropietario', 'Id:" + idcopropietario + "')";
                            cmd.CommandText = str;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }
                        return true;
                    }
                    // EN CASO DE NO HABERSE GUARDO CORRECTAMENTE EL REGISTRO DE LOS DATOS DOMICILIO DEL COPROPIETARIO 
                    // SE BORRARÁ LOS DATOS INSERTADOS
                   else
                    {
                           con = new SqlConnection();
                        SqlCommand comand;
                        con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        con.Open();
                        string delete = "Delete  from datosempleocop where idcopropietario='" + idcopropietario + "'  and NumEscritura='" + lsNumEscritura + "'";
                        comand = new SqlCommand(delete, con);
                        comand.Connection = con;
                        comand.ExecuteNonQuery();

                        delete = "Delete  from datosdomiciliocop where idcopropietario='" + idcopropietario + "'  and NumEscritura='" + lsNumEscritura + "'";
                        comand = new SqlCommand(delete, con);
                        comand.Connection = con;
                        comand.ExecuteNonQuery();

                        delete = "Delete  from Copropietarios where idcopropietario='" + idcopropietario + "' and NumEscritura='" + lsNumEscritura + "'";
                        comand = new SqlCommand(delete, con);
                        comand.ExecuteNonQuery();
                        return false;
                    
                    }
                   
               
            }
            else
            {
                    // EN CASO DE NO HABERSE GUARDO CORRECTAMENTE EL REGISTRO DE LOS DATOS EMPLEO DEL COPROPIETARIO 
                    // SE BORRARÁ LOS DATOS EL COPRPOIETARIO GUARDADOS EN LA TABLA COPROPIETARIOS
                    con = new SqlConnection();
                    SqlCommand comand;
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    con.Open();


                    string delete = "Delete  from Copropietarios where idcopropietario=('" + idcopropietario + "')";
                    comand = new SqlCommand(delete, con);
                    comand.Connection = con;
                    comand.ExecuteNonQuery();
                    con.Close();
                    return false;
                 
            }
           }
            else
            {
                return false;
             }

            }

            

        

        //METODO PARA INSERTAR EL CONYUGE DE UN COPROPIETARIO 
        public Boolean InsertarConyugeCop()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            string fechaNacCon = dtpFechaNacCon.Text.Substring(6, 4) + dtpFechaNacCon.Text.Substring(3, 2) + dtpFechaNacCon.Text.Substring(0, 2);
            string idcopropietario = curp(txtApellidoPaterno.Text, txtApellidoMaterno.Text, txtNombre.Text, Convert.ToDateTime(dtpFechaNac.Text), Convert.ToInt16(cboxSexo.SelectedIndex), Convert.ToInt16(cboxEstadoNac.SelectedValue));
            //string idconyuge = curp(txtPaternoCon.Text, txtMaternoCon.Text, txtNombreCon.Text, Convert.ToDateTime(dtpFechaNacCon.Text), Convert.ToInt16(cboxSexoCon.SelectedIndex), Convert.ToInt16(cboxSexoCon.SelectedValue));
            string strInsertar = "INSERT INTO DATOSCONYUGECOP(Idcopropietario,NumEscritura,IdEmpCrea,FechaCaptura,Enviar,FechaUltimaMod,";
            strInsertar = strInsertar + " IdEmpModifica,Nombre,Paterno,Materno,fNacimiento,IdSexo,IdOrigen, Copropietario, Nacionalidad, IdOcupacion, LugarNac)";
            strInsertar = strInsertar + " values('" + idcopropietario + "','" + lsNumEscritura + "'," + lintClaveUsuario + ",GETDATE(), 1 ,NULL,";

            strInsertar = strInsertar + lintClaveUsuario + ", '" + txtNombreCon.Text + "','" + txtPaternoCon.Text + "','" + txtMaternoCon.Text + "','" + fechaNacCon + "'," + cboxSexoCon.SelectedIndex.ToString() + "," + cboxEstadoNacCon.SelectedValue.ToString();
            if (chkCopropietarioCop.IsChecked == true)
            { strInsertar = strInsertar + ",1 ,"; }
            else { strInsertar = strInsertar + ", 0, "; }
            strInsertar = strInsertar +"'" +cboxNacionalidadConCop.Text +"'" + ',' + cboxOcupacionConCop.SelectedIndex.ToString()+", '"+txtLugarNacCon.Text+"')";


            cmd = new SqlCommand(strInsertar, con);
            if (cmd.ExecuteNonQuery() == 1)
            {
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Agregó información de conyuge a un copropietario', 'Id:" + idcopropietario + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                return true;
            }
            else
            {
                return false;
            }

        }

        public Boolean InsertarConyuge()
        {


            try
            {
                SqlConnection con = new SqlConnection();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                con.Open();
                string fechaNac = dtpFechaNac.Text.Substring(6, 4) + dtpFechaNac.Text.Substring(3, 2) + dtpFechaNac.Text.Substring(0, 2);
                string idconyuge = curp(txtApellidoPaterno.Text, txtApellidoMaterno.Text, txtNombre.Text, Convert.ToDateTime(dtpFechaNac.Text), Convert.ToInt16(cboxSexo.SelectedIndex), Convert.ToInt16(cboxEstadoNac.SelectedValue));

                string strInsertar = "INSERT INTO DATOSCONYUGE(IdDelegacion,IdPrograma,Folio,Enviar,FechaCaptura,FechaUltimaMod,FNacimiento,";
                strInsertar = strInsertar + "IdConyuge ,IdEmpCrea ,IdEmpModifica,Idorigen,IdSexo,Materno,NCElector,Nombre,Paterno,";
                strInsertar = strInsertar + "NacionalidadCon ,Copropietario,LugarNacCon)";
                strInsertar = strInsertar + " values(" + lintIdDelagacion + "," + lintIdPrograma + "," + lintFolio + ", 1 ,GETDATE(),NULL,'" + fechaNac + "','" + idconyuge;
                strInsertar = strInsertar + "', " + lintClaveUsuario + ",NULL," + cboxEstadoNac.SelectedValue.ToString() + ", " + cboxSexo.SelectedIndex.ToString();
                strInsertar = strInsertar + ", '" + txtApellidoMaterno.Text + "','" + txt_identificacion.Text + "','" + txtNombre.Text + "', '" + txtApellidoPaterno.Text;
                strInsertar = strInsertar + "', '" + cboxNacionalidad.Text + "', '" + chkCopropietario.IsChecked + "','" + txtLugarNac.Text + "')";
                cmd = new SqlCommand(strInsertar, con);
                if (cmd.ExecuteNonQuery() == 1)
                {
                    string UPOcupacion = UPOcupacion = "INSERT INTO datosempleocon (  IdDelegacion,IdPrograma,Folio,FechaCaptura,FechaUltimaMod,IdEmpCrea,IdEmpModifica,IdOcupacion,Enviar)";
                    UPOcupacion = UPOcupacion + "VALUES(" + lintIdDelagacion + ", " + lintIdPrograma + ", " + lintFolio + ", GETDATE(), NULL, " + lintClaveUsuario + ", NULL, " + cboxOcupacion.SelectedIndex.ToString() + ",1)";
                    cmd = new SqlCommand(UPOcupacion, con);

                    if (cmd.ExecuteNonQuery() == 1)
                    {
                        SqlCommand cmmd = new SqlCommand();
                        cmmd.Connection = con;
                        string updateSolicitudes;
                        updateSolicitudes = "update SOLICITUDES set ";
                        updateSolicitudes = updateSolicitudes + " enviar = 1, fechaultimamod = GETDATE()";
                        if (cboxEdoCivil.SelectedIndex == 1)
                        {
                            updateSolicitudes = updateSolicitudes + ",idestadocivil= 1 ";
                            updateSolicitudes = updateSolicitudes + " ,idregimensoc= " + cboxRegimen.SelectedIndex + " ";
                        }
                        else
                        {

                            updateSolicitudes = updateSolicitudes + " ,idestadocivil= 4 ";
                            updateSolicitudes = updateSolicitudes + " ,idregimensoc= 0 ";

                            cmmd = new SqlCommand(updateSolicitudes, con);
                        }
                        updateSolicitudes = updateSolicitudes + " from solicitudes where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " and  Folio=" + lintFolio;
                        cmmd.CommandText = updateSolicitudes;
                        cmmd.ExecuteNonQuery();
                    }
                    else
                    {
                        SqlCommand sqlc = new SqlCommand();
                        string STRDELETE = "DELETE * FROM DATOSCONYUGE WHERE  IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " and  Folio=" + lintFolio;
                        sqlc = new SqlCommand(STRDELETE, con);
                        sqlc.ExecuteNonQuery();
                    }

                }


                con.Close();
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Agregó información de conyuge', 'Id:" + idconyuge + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                return true;


            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error ", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

   
        //METODOS PARA MODIFICAR INFORMACION EN LA BASE DE DATOS
        public void ModificarConyugeCop()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();

            string strInsertar = "update DATOSCONYUGECOP";

            strInsertar = strInsertar + " set  enviar=1 ,FechaUltimaMod=getdate(),IdEmpModifica=" + lintClaveUsuario + ",Nombre= '" + txtNombreCon.Text + "',Paterno='" + txtPaternoCon.Text + "',Materno='" + txtMaternoCon.Text + "'";
            strInsertar = strInsertar + "  ,FNacimiento='" + dtpFechaNacCon.Text + "',IdSexo=" + cboxSexoCon.SelectedIndex.ToString() + ",IdOrigen= " + cboxEstadoNacCon.SelectedValue.ToString();
            strInsertar=  strInsertar + ", IdOcupacion=" +cboxOcupacionConCop.SelectedIndex.ToString();
            strInsertar = strInsertar + ", Nacionalidad ='" + cboxNacionalidadConCop.Text + "', LugarNac='" + txtLugarNacCon.Text + "' ";
            if (chkCopropietarioCop.IsChecked == true)
            { strInsertar = strInsertar + ",Copropietario=" + 1; }
            else { strInsertar = strInsertar + ",Copropietario=" + 0; }

            strInsertar = strInsertar + " where IdCopropietario='" + lstIdCompropietario + "' and NumEscritura='" + lsNumEscritura + "'";
            cmd = new SqlCommand(strInsertar, con);
            cmd.ExecuteNonQuery();
            

        }
        public void ModificarConyugeSol()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            string fechaNacCon = dtpFechaNacCon.Text.Substring(6, 4) + dtpFechaNacCon.Text.Substring(3, 2) + dtpFechaNacCon.Text.Substring(0, 2);
            string strInsertar = "update DATOSCONYUGE";

            strInsertar = strInsertar + " set  enviar=1 ,FechaUltimaMod=GETDATE(),IdEmpModifica=" + lintClaveUsuario + ",Nombre= '" + txtNombreCon.Text + "',Paterno='" + txtPaternoCon.Text + "',Materno='" + txtMaternoCon.Text + "'";
            strInsertar = strInsertar + "  ,FNacimiento='" + fechaNacCon + "',IdSexo=" + cboxSexoCon.SelectedIndex.ToString() + ",IdOrigen= " + cboxEstadoNacCon.SelectedValue.ToString();
            strInsertar = strInsertar + ", Nacionalidadcon ='" + cboxNacionalidadConCop.Text + "', LugarNacCon='"+txtLugarNacCon.Text+"' ";
            if (chkCopropietarioCop.IsChecked == true)
            { strInsertar = strInsertar + ",Copropietario=" + 1; }
            else { strInsertar = strInsertar + ",Copropietario=" + 0; }
            strInsertar = strInsertar + " where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " AND  Folio=" + lintFolio;
           
            cmd = new SqlCommand(strInsertar, con);
            if (cmd.ExecuteNonQuery() == 1)
            {
                /* UPDATE A LA TABLA DATOSEMPLEOCON*/
                string UPOcupacion = UPOcupacion = "UPDATE datosempleocon SET IdOcupacion=" + cboxOcupacionConCop.SelectedValue.ToString() + " ,enviar = 1, fechaultimamod = GETDATE() " + " where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " AND  Folio=" + lintFolio;

                SqlCommand ccmd = new SqlCommand();
                ccmd.Connection = con;
                ccmd.CommandText = UPOcupacion;
                ccmd.ExecuteNonQuery();
            }
        }

        public Boolean ModificarSolicitante()
        {
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //  se intenta una conexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;
            
            con.Open();
            try
            {
                ///UPDATE A TABLA SOLICITANTES
                string fechaNac = dtpFechaNac.Text.Substring(6, 4) + dtpFechaNac.Text.Substring(3, 2) + dtpFechaNac.Text.Substring(0, 2);
                string str = str = " UPDATE SOLICITANTES SET SOLICITANTES.CURP ='" + txtCurp.Text + "',SOLICITANTES.FechaUltimaMod =GETDATE() ";
                str = str + ",SOLICITANTES.FNACIMIENTO='" + fechaNac + "' ,SOLICITANTES.IDEMPMODIFICA = " + lintClaveUsuario;
                str = str + ",SOLICITANTES.IDORIGEN=" + cboxEstadoNac.SelectedValue.ToString() + ",SOLICITANTES.IDSEXO= " + cboxSexo.SelectedIndex.ToString();
                //str = str + " ,SOLICITANTES.RFC='NULL'";
                str = str + ",SOLICITANTES.NCELECTOR='" + txt_identificacion.Text + "' ";
                str = str + ",SOLICITANTES.NumeroActa='" + txt_numeroActa.Text + "' ";
                str = str + ",SOLICITANTES.NacionalidadSol ='" + cboxNacionalidad.Text + "' ,LugarNacSol ='" + txtLugarNac.Text + "'";
                str = str + ",SOLICITANTES.ENVIAR=1 ";
                str = str + ",SOLICITANTES.RazonSocial ='" + txtRazonSocial.Text +"'";
                str = str + ",SOLICITANTES.NumPermiso='" + txtNPermiso.Text + "'";
               
                str = str + " WHERE SOLICITANTES.IDSOLICITANTE='" + lstIdsolicitante + "'";

                cmd.CommandText = str;
                cmd.ExecuteNonQuery();



                

                //  UPDATE TABLA SOLICITUDES
                SqlCommand cmmd = new SqlCommand();
                cmmd.Connection = con;
                // if (esCopropietario == false)
                //  {
                string updateSolicitudes;
                updateSolicitudes = "update SOLICITUDES set ";
                updateSolicitudes = updateSolicitudes + " enviar = 1, fechaultimamod = GETDATE() ";
                if (cboxEdoCivil.SelectedIndex == 1)
                {
                    updateSolicitudes = updateSolicitudes + ",idestadocivil= 1 ";
                    updateSolicitudes = updateSolicitudes + " ,idregimensoc= " + cboxRegimen.SelectedIndex + " ";
                }
                else
                {

                    updateSolicitudes = updateSolicitudes + " ,idestadocivil= 4 ";
                    updateSolicitudes = updateSolicitudes + " ,idregimensoc= 0 ";

                    cmmd = new SqlCommand(updateSolicitudes, con);
                }
                updateSolicitudes = updateSolicitudes + " ,IdEmpModifica= " + lintClaveUsuario;
                updateSolicitudes = updateSolicitudes + " from solicitudes where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " and  Folio=" + lintFolio;
                cmmd.CommandText = updateSolicitudes;
                cmmd.ExecuteNonQuery();

              

                string UPDomicilio = "UPDATE datosdomicilio SET CalleyNum='" + txtCalle.Text + "',Telefono='" + txt_telefono.Text + "'" + ", IdColonia=" + cboxColoniaDom.SelectedValue.ToString() + ", IdMunicipio= " + cboxMunicipioDom.SelectedValue.ToString();
                UPDomicilio = UPDomicilio + ", NumExterior='" + txtNExterior.Text + "' , NumInterior='" + txtNinterior.Text + "', enviar = 1, fechaultimamod = GETDATE()" +", IdEmpModifica=" +lintClaveUsuario+" where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " and  Folio=" + lintFolio;
                SqlCommand cmdd = new SqlCommand();
                cmdd.Connection = con;
                cmdd.CommandText = UPDomicilio;
                cmdd.ExecuteNonQuery();


                /* UPDATE A LA TABLA DATOSEMPLEOSOL*/
                string UPOcupacion = UPOcupacion = "UPDATE datosempleosol SET enviar = 1, fechaultimamod = GETDATE()" + ", IdEmpModifica=" + lintClaveUsuario;
                 
                if(ocupacionAntes!=Convert.ToInt32(cboxOcupacion.SelectedValue))
                {
                    UPOcupacion = UPOcupacion + ", IdOcupacion=" + cboxOcupacion.SelectedValue.ToString();
                    modificacion = modificacion + "O:" + ocupacionAntes + ">" + cboxOcupacion.SelectedValue + "; ";
                }

                UPOcupacion = UPOcupacion+" where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " AND  Folio=" + lintFolio;

                SqlCommand ccmd = new SqlCommand();
                ccmd.Connection = con;
                ccmd.CommandText = UPOcupacion;
                ccmd.ExecuteNonQuery();

                if (tipoSolicitud == 4 || tipoSolicitud == 3 && cboxEdoCivil.SelectedIndex == 1)
                {
                   
                        ModificarConyugeSol();
                    
                }


                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Editó información del solicitante', 'Id:"+ lstIdsolicitante+"')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                return true;
                             
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

        }

        public Boolean ModificarConyuge()
        {
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //  se intenta una conexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            con.Open();
            try
            {
                string UPOcupacion = "";
                string fechaNac = dtpFechaNac.Text.Substring(6, 4) + dtpFechaNac.Text.Substring(3, 2) + dtpFechaNac.Text.Substring(0, 2);
                string str = str = " UPDATE DATOSCONYUGE SET";
                str = str + " DATOSCONYUGE.FNACIMIENTO='" + fechaNac + "',DATOSCONYUGE.IDEMPMODIFICA = " + lintClaveUsuario;
                str = str + ",DATOSCONYUGE.IDORIGEN=" + cboxEstadoNac.SelectedValue.ToString() + ", DATOSCONYUGE.IDSEXO= " + cboxSexo.SelectedIndex.ToString();
                str = str + ",DATOSCONYUGE.MATERNO='" + txtApellidoMaterno.Text + "' , DATOSCONYUGE.NOMBRE='" + txtNombre.Text + "'";
                str = str + ",DATOSCONYUGE.PATERNO='" + txtApellidoPaterno.Text + "' , DATOSCONYUGE.CURP='" + txtCurp.Text + "'";
                str = str + ",datosconyuge.NCElector='" + txt_identificacion.Text + "'";
                str = str + ",datosconyuge.NumeroActa='" + txt_numeroActa.Text + "'";
                if (chkCopropietario.IsChecked == true)
                { str = str + ",Copropietario=" + 1; }
                else { str = str + ",Copropietario=" + 0; }

                str = str + ",DATOSCONYUGE.NacionalidadCon='" + cboxNacionalidad.Text + "' , LugarNacCon='" + txtLugarNac.Text + "'";
                str = str + ", enviar = 1, fechaultimamod = GETDATE() ";
                str = str + " where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " AND  Folio=" + lintFolio;

                cmd = new SqlCommand(str, con);

                if (cmd.ExecuteNonQuery() == 1)
                {


                    UPOcupacion = UPOcupacion = "UPDATE datosempleocon SET IdOcupacion=" + cboxOcupacion.SelectedIndex.ToString() + ", enviar = 1, fechaultimamod = GETDATE() " + " where IdDelegacion=" + lintIdDelagacion + " and IdPrograma=" + lintIdPrograma + " AND  Folio=" + lintFolio;
                    cmd = new SqlCommand(UPOcupacion, con);
                    cmd.ExecuteNonQuery();
                }
                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Editó información del conyuge','" + lintIdDelagacion + "-" + lintIdPrograma + "-" +lintFolio + "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                return true;
            }
            catch { return false; }

        }

        public Boolean ModificarCopropietario()
        {
            SqlCommand cmd = new SqlCommand();
            ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //  se intenta una conexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;

            cmd.Connection = con;

            con.Open();
            try
            {
                ///UPDATE A TABLA COPROPIETARIOS
                string fechaNac = dtpFechaNac.Text.Substring(6, 4) + dtpFechaNac.Text.Substring(3, 2) + dtpFechaNac.Text.Substring(0, 2);
                string str = str = " UPDATE COPROPIETARIOS SET COPROPIETARIOS.CURP ='" + txtCurp.Text + "',COPROPIETARIOS.FechaUltimaMod = GETDATE() ";
                str = str + ",COPROPIETARIOS.FNACIMIENTO='" + fechaNac + "' ,COPROPIETARIOS.IDEMPMODIFICA = " + lintClaveUsuario;
                str = str + ",COPROPIETARIOS.IDORIGEN=" + cboxEstadoNac.SelectedValue.ToString() + ",COPROPIETARIOS.IDSEXO= " + cboxSexo.SelectedIndex.ToString();
                str = str + " ,COPROPIETARIOS.NOMBRE='" + txtNombre.Text + "', COPROPIETARIOS.PATERNO='" + txtApellidoPaterno.Text + "',COPROPIETARIOS.MATERNO='" + txtApellidoMaterno.Text + "'";
                str = str + ",COPROPIETARIOS.NCELECTOR='" + txt_identificacion.Text + "' ";
                str = str + ",COPROPIETARIOS.NumeroActa='" + txt_numeroActa.Text + "' ";
                str = str + ",COPROPIETARIOS.Nacionalidad ='" + cboxNacionalidad.Text + "' ,LugarNacSol ='" + txtLugarNac.Text + "'";
                str = str + ",COPROPIETARIOS.ENVIAR=1";
                if (cboxEdoCivil.SelectedIndex == 1)
                {
                    str = str + ",idestadocivil= 1 ";
                    str = str + " ,idregimensoc= " + cboxRegimen.SelectedIndex + " ";
                    IdConyuge = curp(txtPaternoCon.Text, txtMaternoCon.Text, txtNombreCon.Text, Convert.ToDateTime(dtpFechaNacCon.Text), Convert.ToInt16(cboxSexoCon.SelectedIndex.ToString()), Convert.ToInt16(cboxEstadoNacCon.SelectedValue.ToString()));
                    if (Existe(lstIdCompropietario, "datosconyugecop") == false)
                    {
                        InsertarConyugeCop();
                    }
                    else if (Existe(lstIdCompropietario, "datosconyugecop") == true)
                    {
                        ModificarConyugeCop();
                    }
                }
                else
                {

                    str = str + " ,idestadocivil= 4 ";
                    str = str + " ,idregimensoc= 0 ";
                }
                str = str + " WHERE COPROPIETARIOS.IDCOPROPIETARIO='" + lstIdCompropietario + "' AND NUMESCRITURA='" + lsNumEscritura + "'";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();




                //  /* UPDATE A LA TABLA DATOSDOMICILIO*/
                //   string updateSolicitudes;


                string UPDomicilio = "UPDATE datosdomiciliocop SET CalleyNum='" + txtCalle.Text + "',Telefono='" + txt_telefono.Text + "'" + ", IdColonia=" + cboxColoniaDom.SelectedValue.ToString() + ", IdMunicipio= " + cboxMunicipioDom.SelectedValue.ToString();
                UPDomicilio = UPDomicilio + ", NumExterior='" + txtNExterior.Text + "' , NumInterior='" + txtNinterior.Text + "', enviar = 1, fechaultimamod = GETDATE() " + " where idcopropietario='" + lstIdCompropietario + "' and numEscritura='" + lsNumEscritura + "'";
                SqlCommand cmdd = new SqlCommand();
                cmdd.Connection = con;
                cmdd.CommandText = UPDomicilio;
                cmdd.ExecuteNonQuery();


                /* UPDATE A LA TABLA DATOSEMPLEOSOL*/
                string UPOcupacion = UPOcupacion = "UPDATE datosempleocop SET IdOcupacion=" + cboxOcupacion.SelectedValue.ToString() + " ,enviar = 1, fechaultimamod =GETDATE() " + "  where idcopropietario='" + lstIdCompropietario + "' and numEscritura='" + lsNumEscritura + "'";

                SqlCommand ccmd = new SqlCommand();
                ccmd.Connection = con;
                ccmd.CommandText = UPOcupacion;
                ccmd.ExecuteNonQuery();

                try
                {
                    ClsConfiguracion = new ClassConfiguracion();
                    ClsConfiguracion.Cargar_Datos();
                    con = new SqlConnection();
                    cmd = new SqlCommand();
                    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                    cmd.Connection = con;
                    con.Open();
                    // Registrar las escrituras como empaquetada paqenv = 1
                   
                    str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Editó información de copropietario','" +lstIdCompropietario+ "')";
                    cmd.CommandText = str;
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch { }
                return true;
            }
            catch { return false; }


        }

        //DIFERENTES EVENTOS DE LA VENTANA
        private void cboxMunicipioDom_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            coloniasmunicipio = App.BDColonia.consultaColoniasMunicipio(Convert.ToInt32(cboxMunicipioDom.SelectedValue));
            cboxColoniaDom.ItemsSource = coloniasmunicipio;
            cboxColoniaDom.DisplayMemberPath = "Colonia";
            cboxColoniaDom.SelectedValuePath = "IdColonia";
            cboxColoniaDom.SelectedValue = idcolonia;

        }

        public void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            cmdAceptar.IsEnabled = false;
            dtpFechaNac.Text = DateTime.Today.ToString("dd/MM/yyyy");
            dtpFechaNacCon.Text = DateTime.Today.ToString("dd/MM/yyyy");
            parentescos = App.BDParentesco.consultaParentescos(); ;
            // cboxParentesco.ItemsSource = parentescos;
            estados = App.BDEstado.consultaEstados();
            cboxEstadoNac.ItemsSource = estados;
            cboxEstadoDom.ItemsSource = estados;
            cboxEstadoNacCon.ItemsSource = estados;

            municipios = App.BDMunicipío.consultaMunicipios();
            cboxMunicipioDom.ItemsSource = municipios;
            cboxMunicipioDom.DisplayMemberPath = "Municipio";
            cboxMunicipioDom.SelectedValuePath = "IdMunicipio";

            estadociviles = App.BDEdoCivil.consultaEdoCiviles();
            cboxEdoCivil.ItemsSource = estadociviles;

            sexos = App.BDSexo.consultaSexo();
            cboxSexo.ItemsSource = sexos;
            cboxSexoCon.ItemsSource = sexos;

            nacionalidades = App.BDNacionalidad.consultaNacionalidad();
            cboxNacionalidad.ItemsSource = nacionalidades;
            cboxNacionalidadConCop.ItemsSource = nacionalidades;
            ocupaciones = App.BDOcupacion.consultaOcupaciones();
            cboxOcupacion.ItemsSource = ocupaciones;
            cboxOcupacionConCop.ItemsSource = ocupaciones;
            

            
          
            regimenMaritales = App.BDEdoCivil.consultaRegimen();
            cboxRegimen.ItemsSource = regimenMaritales;


            fechamodificacion = DateTime.Today.Year.ToString();
            if (DateTime.Today.Month < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Month.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Month.ToString();
            }

            if (DateTime.Today.Day < 10)
            {
                fechamodificacion = fechamodificacion + "0" + DateTime.Today.Day.ToString();
            }
            else
            {
                fechamodificacion = fechamodificacion + DateTime.Today.Day.ToString();
            }

            if (strEtiqueta == "Modificar solicitante")
            {
                txtApellidoMaterno.IsEnabled = false;
                txtApellidoPaterno.IsEnabled = false;
                txtNombre.IsEnabled = false;
                CargarSolicitante(lsNumContrato);
                txtNombre.Focus();
            }
            else if (strEtiqueta == "Modificar conyuge")
            {
                CargarConyuge();
                txtApellidoMaterno.IsEnabled = true;
                txtApellidoPaterno.IsEnabled = true;
                txtNombre.IsEnabled = true;
                //txt_numeroActa.IsEnabled = false;
            }
            else if (strEtiqueta == "Modificar copropietario")
            {
                CargarCopropietario();
                txtNombre.Focus();


            }
            else if (strEtiqueta == "Modificar representante")
            {
                CargarCopropietario();
                txtNombre.Focus();
            }
            validarPermisos();

        }

        private void cboxEdoCivil_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (strEtiqueta == "Agregar persona" || strEtiqueta == "Agregar copropietario" || strEtiqueta == "Agregar conyuge" || strEtiqueta == "Agregar representante")
            {
                if (cboxEdoCivil.SelectedIndex == 2 || cboxEdoCivil.SelectedIndex == 0)
                {
                    cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = false;
                    gboxConyuge.Visibility = Visibility.Hidden;
                }
                else if (cboxEdoCivil.SelectedIndex == 1 && strEtiqueta == "Agregar conyuge")
                {
                    cboxEdoCivil.SelectedIndex = 1;
                    cboxEdoCivil.IsEnabled = false;
                    cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = true;
                    gboxConyuge.Visibility = Visibility.Hidden;
                }
                else if (cboxEdoCivil.SelectedIndex == 1)
                {
                    cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = true;
                    gboxConyuge.Visibility = Visibility.Visible;
                    dtpFechaNacCon.Text = DateTime.Today.ToString("dd/MM/yyyy");
                }
            }



            else if (strEtiqueta == "Modificar solicitante" || strEtiqueta == "Modificar copropietario" || strEtiqueta == "Modificar representante")
            {
                if (cboxEdoCivil.SelectedIndex == 2 && strEtiqueta == "Modificar solicitante")
                {
                    cboxRegimen.SelectedIndex = 0;
                    
                    //cboxRegimen.IsEnabled = false;
                    gboxConyuge.Visibility = Visibility.Hidden;
                }
                else if (cboxEdoCivil.SelectedIndex == 1 && (strEtiqueta == "Modificar copropietario" || strEtiqueta == "Modificar representante"))
                {
                    cboxRegimen.IsEnabled = true;
                    gboxConyuge.Visibility = Visibility.Visible;
                    dtpFechaNacCon.Text = DateTime.Today.ToString("dd/MM/yyyy");
                }
                else
                {
                    cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = true;
                    gboxConyuge.Visibility = Visibility.Hidden;
                }

            }


        }

        private void cmdAceptar_Click(object sender, RoutedEventArgs e)
        {
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            if (ValidarDatos() == false)
            {
                return;
            }
            //try
            //{
                //Console.WriteLine(strEtiqueta);
                if (strEtiqueta == "Modificar solicitante")
                {

                    if (ModificarSolicitante() == true)
                    {
                        //try
                        //{
                        //    ClsConfiguracion = new ClassConfiguracion();
                        //    ClsConfiguracion.Cargar_Datos();
                        //    SqlConnection con = new SqlConnection();
                        //    SqlCommand cmd = new SqlCommand();
                        //    con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                        //    cmd.Connection = con;
                        //    con.Open();
                        //    // Registrar las escrituras como empaquetada paqenv = 1
                        //    string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + lintClaveUsuario + ",'Solicitud,UserControl2','Varias','" + lsNumContrato + "','Edito información del solicitante',NULL)";
                        //    cmd.CommandText = str;
                        //    cmd.ExecuteNonQuery();
                        //    con.Close();
                        //}
                        //catch { }

                        Window.GetWindow(this).Close();
                        Solicitud datos = new Solicitud();
                        datos.txtNumcontrato.Text = lsNumContrato;
                        datos.claveUsuario = lintClaveUsuario;
                        datos.cmd_Buscar_Click(sender, e);
                        datos.Modificacion = true;
                       //datos.validarPermisos();
                        datos.Show();
                      
                           
                        }
                      
                       
                    

                }
                else if (strEtiqueta == "Modificar conyuge")
                {
                    if (ModificarConyuge() == true)
                    {

                        Window.GetWindow(this).Close();
                        //Solicitud datos = new Solicitud();
                        //datos.txtNumcontrato.Text = lsNumContrato;
                        //datos.txtNumescritura.Text = lsNumEscritura;
                        //datos.Modificacion = true;
                        //datos.claveUsuario = lintClaveUsuario;
                        //datos.validarPermisos();
                        //datos.cmd_Buscar_Click(sender, e);                        
                        //datos.Show();
                        //datos.txtNumcontrato.Text = lsNumContrato;
                        //datos.txtNumescritura.Text = lsNumEscritura;
                        //datos.claveUsuario = lintClaveUsuario;
                        Solicitud datos = new Solicitud();
                        datos.txtNumcontrato.Text = lsNumContrato;
                        datos.claveUsuario = lintClaveUsuario;
                        datos.cmd_Buscar_Click(sender, e);
                        datos.Modificacion = true;
                        //datos.validarPermisos();                        
                        datos.Show();
                        MessageBox.Show("Datos modificados con exito", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                    else { MessageBox.Show("No se actualizó la información correctamente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error); }
                }
                else if (strEtiqueta == "Modificar copropietario" || strEtiqueta == "Modificar representante")
                {
                    if (ModificarCopropietario() == true)
                    {
                        if (strEtiqueta == "Modificar representante")
                        {
                            Window.GetWindow(this).Close();
                            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
                            auxiliar.lstIdsolicitante = lstIdsolicitante;
                            auxiliar.lintClaveUsuario = lintClaveUsuario;
                            auxiliar.lintIdDelagacion = lintIdDelagacion;
                            auxiliar.lintIdPrograma = lintIdPrograma;
                            auxiliar.lintFolio = lintFolio;
                            auxiliar.lsNumContrato = lsNumContrato;
                            auxiliar.lsNumEscritura = lsNumEscritura;
                            auxiliar.cboxTipoPersona.SelectedIndex = 3;
                            auxiliar.lintNumDependiente = lintNumDependiente;
                            auxiliar.lblEtiqueta.Content = "Modificar dependiente";
                            auxiliar.Show();
                            MessageBox.Show("Datos modificados con exito", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            Window.GetWindow(this).Close();
                            Solicitud datos = new Solicitud();
                            datos.txtNumcontrato.Text = lsNumContrato;
                            datos.claveUsuario = lintClaveUsuario;                           
                          
                            datos.cmd_Buscar_Click(sender, e);                         
                            datos.Modificacion = true;
                            //datos.validarPermisos();                           
                            datos.Show();
                            MessageBox.Show("Datos modificados con exito", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        }

                    }
                    else { MessageBox.Show("No se actualizó la información correctamente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error); }
                }

                    // VERFICAMOS SI LA PEROSONA AGREGAR ES UN CONYUGE
                else if (strEtiqueta == "Agregar conyuge")
                {


                    IdConyuge = curp(txtApellidoPaterno.Text, txtApellidoMaterno.Text, txtNombre.Text, Convert.ToDateTime(dtpFechaNac.Text), Convert.ToInt16(cboxSexo.SelectedIndex.ToString()), Convert.ToInt16(cboxEstadoNac.SelectedValue.ToString()));
                    if (Existe(IdConyuge, "datosconyuge") == false)
                    {
                        if (InsertarConyuge() == true)
                        {

                            Window.GetWindow(this).Close();
                            Solicitud datos = new Solicitud();                            
                            datos.txtNumcontrato.Text = lsNumContrato;
                            datos.claveUsuario = lintClaveUsuario;
                            datos.cmd_Buscar_Click(sender, e);
                            datos.Modificacion = true;
                            //datos.validarPermisos();
                            datos.Show(); 
                            MessageBox.Show("Persona Agregada","Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("No se ha agregado la información correctamente", "Aviso",MessageBoxButton.OK,MessageBoxImage.Error);
                        }
                    }
                    else if (Existe(IdConyuge, "datosconyuge") == true)
                    {
                        if (ModificarConyuge() == true)
                        {
                            Window.GetWindow(this).Close();

                            Solicitud datos = new Solicitud();
                            datos.txtNumcontrato.Text = lsNumContrato;
                            datos.claveUsuario = lintClaveUsuario;
                            datos.cmd_Buscar_Click(sender, e);
                            datos.Modificacion = true;
                            //datos.validarPermisos();
                            datos.Show();
                            MessageBox.Show("Datos modificados con exito", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);

                        }
                        else
                        {
                            MessageBox.Show("No se actualizó la información correctamente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);

                        }

                       

                    }

                }

                       ////VERFICAMOS SI LA PEROSONA AGREGAR ES UN COPROPIETARIO
                else if (strEtiqueta == "Agregar copropietario")
                {


                    if (InsertarCopropietario('C') == true)
                    {


                        Window.GetWindow(this).Close();
                        Solicitud datos = new Solicitud();
                        //datos.txtNumcontrato.Text = lsNumContrato;
                        //datos.txtNumescritura.Text = lsNumEscritura;
                        //datos.Modificacion = true;
                        //datos.claveUsuario = lintClaveUsuario;
                        //datos.validarPermisos();
                        //datos.cmd_Buscar_Click(sender, e);                        
                        //datos.Show();
                        //datos.txtNumcontrato.Text = lsNumContrato;
                        //datos.txtNumescritura.Text = lsNumEscritura;
                        //datos.claveUsuario = lintClaveUsuario;
                        datos.txtNumcontrato.Text = lsNumContrato;
                        datos.claveUsuario = lintClaveUsuario;
                        datos.cmd_Buscar_Click(sender, e);
                        datos.Modificacion = true;
                        //datos.validarPermisos();
                        datos.Show(); 

                        MessageBox.Show("Persona Agregada","Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se agregar la información correctamente \nError: "+strMensaje, "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else if (strEtiqueta == "Agregar representante")
                {


                    if (InsertarCopropietario('R') == true)
                    {
                       
                        Window.GetWindow(this).Close();
                        VentanaAuxiliar auxiliar = new VentanaAuxiliar();
                        
                        auxiliar.lintClaveUsuario = lintClaveUsuario;
                        auxiliar.lintIdDelagacion = lintIdDelagacion;
                        auxiliar.lintIdPrograma = lintIdPrograma;
                        auxiliar.lintFolio = lintFolio;
                        auxiliar.lsNumContrato = lsNumContrato;
                        auxiliar.lsNumEscritura = lsNumEscritura;
                        auxiliar.cboxTipoPersona.SelectedIndex = 3;
                        auxiliar.lintNumDependiente = lintNumDependiente;
                        if (strEtiquetaAnterior == "Agregar dependiente")
                        {
                            auxiliar.lblEtiqueta.Content = "Agregar dependiente";
                        }
                        else
                        {


                            auxiliar.lblEtiqueta.Content = "Modificar dependiente";
                        }
                        auxiliar.Show();
                        MessageBox.Show("Persona agregada con exito", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se agregar la información correctamente", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }

          //  }
           // catch (Exception er) { MessageBox.Show(er.Message); }

                
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            if (strEtiqueta == "Modificar representante" || strEtiqueta == "Agregar representante")
            {


                Window.GetWindow(this).Close();


                // Window.GetWindow(this).Close();
                VentanaAuxiliar auxiliar = new VentanaAuxiliar();
                auxiliar.lstIdsolicitante = lstIdsolicitante;
                auxiliar.lintClaveUsuario = lintClaveUsuario;
                auxiliar.lintIdDelagacion = lintIdDelagacion;
                auxiliar.lintIdPrograma = lintIdPrograma;
                auxiliar.lintFolio = lintFolio;
                auxiliar.lsNumContrato = lsNumContrato;
                auxiliar.lsNumEscritura = lsNumEscritura;
                auxiliar.cboxTipoPersona.SelectedIndex = 3;
                auxiliar.lintNumDependiente = lintNumDependiente;
                auxiliar.lblEtiqueta.Content = strEtiquetaAnterior;
                auxiliar.strEtiquetaAnterior = strEtiquetaAnterior;
                auxiliar.cboxTipoPersona.SelectedValue = "DEPENDIENTE";
                auxiliar.Show();


            }
            else
            {
                Window.GetWindow(this).Close();
                Solicitud datos = new Solicitud();
                datos.txtNumcontrato.Text = lsNumContrato;
                datos.claveUsuario = lintClaveUsuario;
                datos.Modificacion = true;
                datos.cmd_Buscar_Click(sender, e);           
               
                datos.Show();

            }
        }

        private void cboxColoniaDom_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // string valor = cboxColoniaDom.SelectedIndex.ToString();
        }

        public Boolean ValidarDatos()
        {
            Boolean resultado = true;

            if (strEtiqueta == "Agregar persona")
            {

                MessageBox.Show("Selecciona el tipo de persona a agregar", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;

            }
            if (txtNombre.Text == " ")
            {
                MessageBox.Show("Especifique el Nombre de la persona", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }

            if (txtApellidoPaterno.Text == " ")
            {
                MessageBox.Show("Especifique el Apellido Paterno de la persona", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }
            if (txtApellidoMaterno.Text == " ")
            {
                MessageBox.Show("Especifique el Apellido Materno de la persona", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }
            if (dtpFechaNac.Text == "")
            {
                MessageBox.Show("Especifique la Fecha de Nacimiento", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }

            if (cboxSexo.SelectedIndex == -1 || cboxSexo.SelectedIndex == 0)
            {
                MessageBox.Show("Especifique el Sexo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;

            }

            if (cboxEdoCivil.SelectedIndex == -1 || cboxEdoCivil.SelectedIndex == 0)
            {
                MessageBox.Show("Especifique el Estado Civil", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }



           
                if (cboxEdoCivil.SelectedIndex == 1)
                {
                    if (strEtiqueta != "Modificar conyuge")
                    {
                        if (cboxRegimen.SelectedIndex == 0)
                        {
                            MessageBox.Show("Especifique el Regimen de Matrimonio", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                            resultado = false;
                            return false;
                        }
                    }

                }
            

            if (cboxNacionalidad.SelectedIndex == -1 || cboxNacionalidad.SelectedIndex == 0)
            {
                MessageBox.Show("Especifique la Nacionalidad", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }
            //if (txtLugarNac.Text == "")
            //{
            //    MessageBox.Show("Especifique el Lugar de Nacimiento", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    resultado = false;
            //    return false;

            //}

            if (cboxEstadoNac.SelectedIndex == -1)//|| cboxEstadoNac.SelectedIndex == 0
            {
                MessageBox.Show("Especifique el Estado de Nacimiento", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }

            if (cboxOcupacion.SelectedIndex == -1)
            {
                MessageBox.Show("Especifique la Ocupacion", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                resultado = false;
                return false;
            }

            //if (txt_identificacion.Text == "")
            //{
            //    MessageBox.Show("Especifique el Número de Identificacion Oficial", "Advertencia");

            //    resultado = false;
            //    return false;
            //}

            //if (txt_numeroActa.Text == "")
            //{
            //    MessageBox.Show("Especifique el Número de Acta", "Advertencia");

            //    resultado = false;
            //    return false;
            //}

            if (strEtiqueta == "Modificar solicitante" || strEtiqueta == "Agregar copropietario" || strEtiqueta == "Modifcar copropietario")
            {
                if (cboxColoniaDom.SelectedIndex == -1)
                {
                    MessageBox.Show("Especifique la Colonia del Domicilio", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                    resultado = false;
                    return false;
                }
                if (cboxMunicipioDom.SelectedIndex == -1)
                {
                    MessageBox.Show("Especifique el Municipio del Domicilio", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                    resultado = false;
                    return false;
                }
                if (txtCalle.Text == "")
                {
                    MessageBox.Show("Especifique la Calle del Domicilio", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                    resultado = false;
                    return false;
                }
                if (tipoSolicitud == 6)
                {
                    if (txtRazonSocial.Text == "")
                    {
                        MessageBox.Show("Especifique el nombre de la empresa o asociacion", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
                    if (txtNPermiso.Text == "")
                    {
                        MessageBox.Show("Especifique el número de permiso con la que fue regitrada", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
                }
            }
           

            //  }
            if (strEtiqueta == "Agregar copropietario" || strEtiqueta == "Modifcar copropietario")
            {
                if (cboxEdoCivil.SelectedIndex == 1)
                {
                    if (txtNombreCon.Text == "")
                    {
                        MessageBox.Show("Especifique el Nombre del conyuge", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (txtPaternoCon.Text == "")
                    {
                        MessageBox.Show("Especifique el Apellido Paterno del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (txtMaternoCon.Text == "")
                    {
                        MessageBox.Show("Especifique el Apellido Paterno del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (dtpFechaNacCon.Text == "")
                    {
                        MessageBox.Show("Especifique la fecha de Nacimiento del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (cboxEstadoNacCon.SelectedIndex == -1 || cboxEstadoNacCon.SelectedIndex == 0)
                    {
                        MessageBox.Show("Especifique el Estado de Nacimiento del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (cboxSexoCon.SelectedIndex == -1 || cboxSexoCon.SelectedIndex == 0)
                    {
                        MessageBox.Show("Especifique el Sexo del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    } if (cboxNacionalidadConCop.SelectedIndex == -1 || cboxNacionalidadConCop.SelectedIndex == 0)
                    {
                        MessageBox.Show("Especifique la Nacionalidad del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
                    if (cboxOcupacionConCop.SelectedIndex == -1)
                    {
                        MessageBox.Show("Especifique la Ocupacion del conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
                    if (txtLugarNacCon.Text == "")
                    {
                        MessageBox.Show("Especifique el Lugar de Nacimiento del Conyuge", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;

                    }

                }
            }





            return resultado;
        }

        private void cboxRegimen_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (strEtiqueta == "Agregar persona" || strEtiqueta == "Agregar copropietario" || strEtiqueta == "Agregar representante" || strEtiqueta == "Modificar copropietario")
            {

                if (cboxEdoCivil.SelectedIndex == 1 && cboxRegimen.SelectedIndex == 2)
                {
                    /// cboxRegimen.SelectedIndex = 0;
                    cboxRegimen.IsEnabled = true;
                    gboxConyuge.Visibility = Visibility.Visible;
                    chkCopropietarioCop.Visibility = Visibility.Visible;
                }
                else if
                    (cboxEdoCivil.SelectedIndex == 1 && cboxRegimen.SelectedIndex != 2)
                {
                    gboxConyuge.Visibility = Visibility.Visible;
                    chkCopropietarioCop.Visibility = Visibility.Hidden;
                }

            }


        }

        private void txtNombre_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtApellidoPaterno.Focus();
            }
        }

        private void txtApellidoPaterno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtApellidoMaterno.Focus();
            }

        }

        private void txtApellidoMaterno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                dtpFechaNac.Focus();
            }
        }

        private void dtpFechaNac_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtLugarNac.Focus();
            }
        }
        private void txtLugarNac_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxEstadoNac.Focus();
            }
        }

        private void cboxEstadoNac_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxSexo.Focus();
            }
        }

        private void cboxSexo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxNacionalidad.Focus();
            }
        }

        private void cboxNacionalidad_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxOcupacion.Focus();
            }
        }

        private void cboxOcupacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxEdoCivil.Focus();
            }
        }
       

        private void cboxEdoCivil_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxRegimen.Focus();
            }
        }

        private void cboxRegimen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_telefono.Focus();
            }
        }

        private void txt_telefono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_numeroActa.Focus();
            }
        }

        private void txt_numeroActa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txt_identificacion.Focus();
            }
        }

        private void txt_identificacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCurp.Focus();
            }
        }

        private void txtCurp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxMunicipioDom.Focus();
            }
        }

        private void cboxMunicipioDom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxColoniaDom.Focus();
            }

        }

        private void cboxColoniaDom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtCalle.Focus();
            }
        }

        private void txtCalle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtNExterior.Focus();
            }
        }

        private void txtNExterior_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtNinterior.Focus();
            }
        }

        private void txtNinterior_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmdAceptar.Focus();
            }
        }

        private void txtNombreCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtPaternoCon.Focus();
            }
        }

        private void txtPaternoCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                txtMaternoCon.Focus();
            }
        }

        private void txtMaternoCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                dtpFechaNacCon.Focus();
            }
        }

        private void dtpFechaNacCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxSexoCon.Focus();
            }
        }

        private void cboxSexoCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxEstadoNacCon.Focus();
            }
        }

        private void cboxEstadoNacCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxNacionalidadConCop.Focus();
            }
        }

        private void cboxNacionalidadConCop_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cboxOcupacionConCop.Focus();
            }
        }

        private void cboxOcupacionConCop_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                cmdAceptar.Focus();
            }
        }

        public void validarPermisos()
        {
            Boolean EsDelegacion = false;
            int clave_permiso;
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader lectura;
            string str;
            ClsConfiguracion.Cargar_Datos();
            str = "SELECT  idactividad from privilegios where idpersonal = " + lintClaveUsuario.ToString() + " and IdEstatus=0 order by idactividad asc";
            cmd.CommandText = str;
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            lectura = cmd.ExecuteReader();
            bool continuar;
            continuar = lectura.HasRows;
            while (continuar)
            {
                if (lectura.Read())
                {
                    clave_permiso = lectura.GetInt16(0);

                    if (clave_permiso == 58)
                    {
                        EsDelegacion = true;
                        cmdAceptar.IsEnabled = false;
                    }
                    else if (clave_permiso == 86)
                    {

                        EsDelegacion = true;
                        cmdAceptar.IsEnabled = true;

                    }
                    
                    
                    



                }
                else
                {
                    continuar = false;
                    break;
                }

            }

        }

       

       


    }

          
    }



