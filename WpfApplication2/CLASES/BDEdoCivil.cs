using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections.ObjectModel;
using WpfApplication2;
namespace WpfApplication2.CLASES
{
    public class BDEdoCivil
    {

        public ObservableCollection<cEdoCivil> consultaEdoCiviles()
        {
            ObservableCollection<cEdoCivil> estadosCiviles = new ObservableCollection<cEdoCivil>()
   {
    new cEdoCivil(0,"NO ESPECIFICADO"),
    new cEdoCivil(1,"CASADO"),
    new cEdoCivil(4,"SOLTERO"),
   };
    return estadosCiviles;
  }


        public ObservableCollection<cRegimenMarital> consultaRegimen()
        {
            ObservableCollection<cRegimenMarital> regimenMaritales = new ObservableCollection<cRegimenMarital>()
   {
    new cRegimenMarital(0,"NO ESPECIFICADO"),
    new cRegimenMarital(1,"SOCIEDAD CONYUGAL"),
    new cRegimenMarital(2,"SEPARACION DE BIENES"),
   };
            return regimenMaritales;
        }

    }
}
