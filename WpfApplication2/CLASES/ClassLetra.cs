using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WpfApplication2
{
    public class ClassLetra
    {

        string t, p, u, m;
        string temporal;
        string palabra;
        double valor;
        int longitud;

        string conversion;

        string unidad;
        string decena;
        string centena;
        string parte;

        string h;
        string minutos;
        string hora;
        string HoraLetra;
        Boolean noesfecha = false;



        public string ConvertirMes(int numeromes)
        {
            string resultado;
            resultado = "";
            switch (numeromes)
            {
                case 1:
                    resultado = "ENERO";
                    break;
                case 2:
                    resultado = "FEBRERO";
                    break;
                case 3:
                    resultado = "MARZO";
                    break;
                case 4:
                    resultado = "ABRIL";
                    break;
                case 5:
                    resultado = "MAYO";
                    break;
                case 6:
                    resultado = "JUNIO";
                    break;
                case 7:
                    resultado = "JULIO";
                    break;
                case 8:
                    resultado = "AGOSTO";
                    break;
                case 9:
                    resultado = "SEPTIEMBRE";
                    break;
                case 10:
                    resultado = "OCTUBRE";
                    break;
                case 11:
                    resultado = "NOVIEMBRE";
                    break;
                case 12:
                    resultado = "DICIEMBRE";
                    break;
            }
            return resultado;
        }


        public string ConvertirDia(int numerodia)
        {
            string resultado;
            resultado = "";
            switch (numerodia)
            {
                case 1:
                    resultado = "PRIMERO";
                    break;
                case 2:
                    resultado = "DOS";
                    break;
                case 3:
                    resultado = "TRES";
                    break;
                case 4:
                    resultado = "CUATRO";
                    break;
                case 5:
                    resultado = "CINCO";
                    break;
                case 6:
                    resultado = "SEIS";
                    break;
                case 7:
                    resultado = "SIETE";
                    break;
                case 8:
                    resultado = "OCHO";
                    break;
                case 9:
                    resultado = "NUEVE";
                    break;
                case 10:
                    resultado = "DIEZ";
                    break;
                case 11:
                    resultado = "ONCE";
                    break;
                case 12:
                    resultado = "DOCE";
                    break;
                case 13:
                    resultado = "TRECE";
                    break;
                case 14:
                    resultado = "CATORCE";
                    break;
                case 15:
                    resultado = "QUINCE";
                    break;
                case 16:
                    resultado = "DIECISEIS";
                    break;
                case 17:
                    resultado = "DIECISIETE";
                    break;
                case 18:
                    resultado = "DIECIOCHO";
                    break;
                case 19:
                    resultado = "DIECINUEVE";
                    break;
                case 20:
                    resultado = "VIENTE";
                    break;
                case 21:
                    resultado = "VEINTIUNO";
                    break;
                case 22:
                    resultado = "VEINTIDOS";
                    break;
                case 23:
                    resultado = "VEINTITRES";
                    break;
                case 24:
                    resultado = "VEINTICUATRO";
                    break;
                case 25:
                    resultado = "VEINTICINCO";
                    break;
                case 26:
                    resultado = "VEINTISEIS";
                    break;
                case 27:
                    resultado = "VEINTISIETE";
                    break;
                case 28:
                    resultado = "VEINTIOCHO";
                    break;
                case 29:
                    resultado = "VEINTINUEVE";
                    break;
                case 30:
                    resultado = "TREINTA";
                    break;
                case 31:
                    resultado = "TREINTA Y UNO";
                    break;
            }
            return resultado;
        }





        public string ConvertirLetra(string cantidad, Boolean esmoneda)
        {
            string resultado;
            noesfecha = esmoneda;

            temporal = String.Format("{0:######0.00}", cantidad);
            valor = double.Parse(temporal, System.Globalization.NumberStyles.Currency);

            //palabra = valor.ToString("{0:000000000.00}");
            palabra = String.Format("{0:000000000.00}", valor);

            conversion = "";

            if (System.Convert.ToDecimal(palabra) > 0)
            {
                temporal = "";
                longitud = 2;
                convertir_unidad();
                convertir_decena();
                convertir_centena();
                conversion = conversion + temporal;
                if (System.Convert.ToInt16(palabra.Substring(0,3))== 1 )
                {
                    conversion = conversion + " MILLON ";
                }
                if (System.Convert.ToInt16(palabra.Substring(0, 3)) > 1)
                {
                    conversion = conversion + " MILLONES ";
                }
                temporal = "";
                longitud = 5;
                convertir_unidad();
                convertir_decena();
                convertir_centena();
                conversion = conversion + temporal;
                if (System.Convert.ToInt16(palabra.Substring(3, 3)) != 0)
                {
                    conversion = conversion + " MIL ";
                }
                temporal = "";
                longitud = 8;
                convertir_unidad();
                convertir_decena();
                convertir_centena();
              
              

                conversion = conversion + temporal;

            }
            else
            {

                conversion = "CERO";

            }

            if (esmoneda)
            {
                resultado = conversion + " PESOS " + palabra.Substring(palabra.Length - 2, 2) + "/100 M. N.";
            }
            else
            {
              
                resultado = conversion;
            }
            return resultado;
        }


        private void convertir_unidad()
        {
            unidad = palabra.Substring(longitud, 1);
            switch (unidad)
            {
                case "0":
                    parte = "";
                    break;
                case "1":
                    parte = "UN";
                    break;
                case "2":
                    parte = "DOS";
                    break;
                case "3":
                    parte = "TRES";
                    break;
                case "4":
                    parte = "CUATRO";
                    break;
                case "5":
                    parte = "CINCO";
                    break;
                case "6":
                    parte = "SEIS";
                    break;
                case "7":
                    parte = "SIETE";
                    break;
                case "8":
                    parte = "OCHO";
                    break;
                case "9":
                    parte = "NUEVE";
                    break;
            }
            temporal = parte + temporal;

        }

        private void convertir_decena()
        {
            decena = palabra.Substring(longitud - 1, 1);
            switch (decena)
            {
                case "0":
                    parte = "";
                    break;
                case "1":
                    parte = "";
                    switch (unidad)
                    {
                        case "0":
                            temporal = "DIEZ";
                            break;
                        case "1":
                            temporal = "ONCE";
                            break;
                        case "2":
                            temporal = "DOCE";
                            break;
                        case "3":
                            temporal = "TRECE";
                            break;
                        case "4":
                            temporal = "CATORCE";
                            break;
                        case "5":
                            temporal = "QUINCE";
                            break;
                        case "6":
                            temporal = "DIECISEIS";
                            break;
                        case "7":
                            temporal = "DIECISIETE";
                            break;
                        case "8":
                            temporal = "DIECIOCHO";
                            break;
                        case "9":
                            temporal = "DIECINUEVE";
                            break;
                    }
                    break;
                case "2":
                    if (unidad == "0")
                    {
                        parte = "VEINTE ";
                    }
                    else
                    {                    
                        parte = "VEINTI";                     
                    }
                    break;
                case "3":
                    if (unidad == "0")
                    {
                        parte = "TREINTA";
                    }
                    else
                    {
                        parte = "TREINTA Y ";
                    }
                    break;
                case "4":
                    if (unidad == "0")
                    {
                        parte = "CUARENTA";
                    }
                    else
                    {
                        parte = "CUARENTA Y ";
                    }
                    break;
                case "5":
                    if (unidad == "0")
                    {
                        parte = "CINCUENTA";
                    }
                    else
                    {
                        parte = "CINCUENTA Y ";
                    }
                    break;
                case "6":
                    if (unidad == "0")
                    {
                        parte = "SESENTA";
                    }
                    else
                    {
                        parte = "SESENTA Y ";
                    }
                    break;
                case "7":
                    if (unidad == "0")
                    {
                        parte = "SETENTA";
                    }
                    else
                    {
                        parte = "SETENTA Y ";
                    }
                    break;
                case "8":
                    if (unidad == "0")
                    {
                        parte = "OCHENTA";
                    }
                    else
                    {
                        parte = "OCHENTA Y ";
                    }
                    break;
                case "9":
                    if (unidad == "0")
                    {
                        parte = "NOVENTA";
                    }
                    else
                    {
                        parte = "NOVENTA Y ";
                    }
                    break;
            }

         
               
           
            if (parte == "VEINTI" && temporal == "UN" && noesfecha == false)
            {
                temporal = parte + temporal +"O";
            }
            else
            {
                temporal = parte + temporal;
            }

        }

        private void convertir_centena()
        {
            centena = palabra.Substring(longitud-2, 1);
            switch (centena)
            {
                case "0":
                    parte = "";
                    break;
                case "1":
                    if (unidad == "0" && decena == "0" )
                    {
                        parte = "CIEN";
                    }
                    else
                    {
                        parte = "CIENTO ";
                    }
                    break;
                case "2":
                    parte = "DOSCIENTOS ";
                    break;
                case "3":
                    parte = "TRESCIENTOS ";
                    break;
                case "4":
                    parte = "CUATROCIENTOS ";
                    break;
                case "5":
                    parte = "QUINIENTOS ";
                    break;
                case "6":
                    parte = "SEISCIENTOS ";
                    break;
                case "7":
                    parte = "SETECIENTOS ";
                    break;
                case "8":
                    parte = "OCHOCIENTOS ";
                    break;
                case "9":
                    parte = "NOVECIENTOS ";
                    break;
            }
            temporal = parte + temporal;

        }


        void convertir_u()
        {
            hora = "";
            minutos = DateTime.Now.TimeOfDay.ToString().Substring(3, 2);
            u = minutos.Substring(1, 1);

            switch (u)
            {
                case "0":
                    p = "";
                    break;
                case "1":
                    p = "UN";
                    break;
                case "2":
                    p = "DOS";
                    break;
                case "3":
                    p = "TRES";
                    break;
                case "4":
                    p = "CUATRO";
                    break;
                case "5":
                    p = "CINCO";
                    break;
                case "6":
                    p = "SEIS";
                    break;
                case "7":
                    p = "SIETE";
                    break;
                case "8":
                    p = "OCHO";
                    break;
                case "9":
                    p = "NUEVE";
                    break;
            }
            t = t + p;

        }
        void convertir_minutos()
        {
            hora = "";
            minutos = DateTime.Now.TimeOfDay.ToString().Substring(3, 2);

            m = minutos.Substring(0, 1);
            u = minutos.Substring(1, 1);

            switch (m)
            {
                case "0":
                    p = "";

                    break;
                case "1":

                    switch (u)
                    {  
                        case "0":
                            t = "DIEZ";
                            break;
                        case "1":
                            t = "ONCE";
                            break;
                        case "2":
                            t = "DOCE";
                            break;
                        case "3":
                            t = "TRECE";
                            break;
                        case "4":
                            t = "CATORCE";
                            break;
                        case "5":
                            t = "QUINCE";
                            break;
                        case "6":
                            t = "DIECISEIS";
                            break;
                        case "7":
                            t = "DIECISIETE";
                            break;
                        case "8":
                            t = "DIECIOCHO";
                            break;
                        case "9":
                            t = "DIECINUEVE";
                            break;
                            //p = "";
                          
                    }
                    break;
                case "2":
                    if (u == "0")
                    {
                        p = "VEINTE ";
                    }
                    else
                    {
                        p = "VEINTI";
                    }
                    break;
                case "3":
                    if (u == "0")
                    {
                        p = "TREINTA";
                    }
                    else
                    {
                        p = "TREINTA Y ";
                    }
                    break;
                case "4":
                    if (u == "0")
                    {
                        p = "CUARENTA";
                    }
                    else
                    {
                        p = "CUARENTA Y ";
                    }
                    break;
                case "5":
                    if (u == "0")
                    {
                        p = "CINCUENTA";
                    }
                    else
                    {
                        p = "CINCUENTA Y ";
                    }
                    break;
                case "6":
                    if (u == "0")
                    {
                        p = "SESENTA";
                    }
                    else
                    {
                        p = "SESENTA Y ";
                    }
                    break;

            }


            t = t + p;
        }

        public string convertirHoraLetra()
        {
            t = "";
            p = "";
            hora = DateTime.Now.TimeOfDay.ToString().Substring(0, 2);
            switch (hora)
            {
                case "01":
                    h = "UNA";
                    break;
                case "02":
                    h = "DOS";
                    break;
                case "03":
                    h = "TRES";
                    break;
                case "04":
                    h = "CUATRO";
                    break;
                case "05":
                    h = "CINCO";
                    break;
                case "06":
                    h = "SEIS";
                    break;
                case "07":
                    h = "SIETE";
                    break;
                case "08":
                    h = "OCHO";
                    break;
                case "09":
                    h = "NUEVE";
                    break;
                case "10":
                    h = "DIEZ";
                    break;
                case "11":
                    h = "ONCE";
                    break;
                case "12":
                    h = "DOCE";
                    break;
                case "13":
                    h = "TRECE";
                    break;
                case "14":
                    h = "CATORCE";
                    break;
                case "15":
                    h = "QUINCE";
                    break;
                case "16":
                    h = "DIECISEIS";
                    break;
                case "17":
                    h = "DIECISIETE";
                    break;
                case "18":
                    h = "DIECIOCHO";
                    break;
                case "19":
                    h = "DIECINUEVE";
                    break;
                case "20":
                    h = "VEINTE";
                    break;
                case "21":
                    h = "VEINTE Y UNO";
                    break;
                case "22":
                    h = "VEINTE Y DOS";
                    break;
                case "23":
                    h = "VEINTE Y TRES";
                    break;
                case "24":
                    h = "VEINTE Y CUATRO";
                    break;



            }


            convertir_minutos();
            if (m == "1")
                p = "";
            else
                convertir_u();

            if (hora == "01")
            {
                if (u == "0" && m == "0")
                    HoraLetra = "LAS " + h + " HORAS";
                else if (u == "1")
                    HoraLetra = "LA " + h + "  CON " + t + " MINUTO ";
                else
                    HoraLetra = "LA " + h + "  CON " + t + " MINUTOS ";
            }
            else if (hora != "1")
            {
                if (u == "0" && m == "0")
                    HoraLetra = "LAS " + h + " HORAS";
                else if (u == "1")
                    HoraLetra = "LAS " + h + " HORAS CON " + t + " MINUTO ";
                else
                    HoraLetra = "LAS " + h + " HORAS CON " + t + " MINUTOS ";
            }

            return HoraLetra;
        }

    }


}
