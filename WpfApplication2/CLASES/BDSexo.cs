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
  public  class BDSexo
    {
        public ObservableCollection<cSexo> consultaSexo()
        {
            ObservableCollection<cSexo> sexos = new ObservableCollection<cSexo>()
   {
    new cSexo(0,"NO ESPECIFICADO"),  
    new cSexo(1,"FEMENINO"),
    new cSexo(2,"MASCULINO"),
   };
            return sexos;
        }
    }
}
