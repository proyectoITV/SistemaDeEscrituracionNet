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
using System.Collections.ObjectModel;
using WpfApplication2.CLASES;
using System.Data.SqlClient;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para UserControl1.xaml
    /// </summary>
    public partial class UserControl1 : UserControl
    { 
        public int lintFolio;
        public int lintIdDelagacion;
        public int lintIdPrograma;
        public string lsNumContrato;
        public string lsNumEscritura;
        public int lintNumDependiente;
        public string fechamodificacion;
        public int lintClaveUsuario;
        public int lsnumCompropietario;
        public string IdConyuge;
        public string lstIdsolicitante;       
        string idRepresentante;
        public string strEtiqueta;
        public int tipoSolicitud = 0;
        public string strEtiquetaAnterior = "";
        
        ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
        private ObservableCollection<cSexo> sexos;
        private ObservableCollection<cParentesco> parentescos;


        public UserControl1()
        {
            InitializeComponent();
        }

        public void cargarRepresentante(cSolicitante solicitante)
        {
           
            ///CARGAR REPRESENTANTE DEL DEPENDIENTE
            textBox1.Text = solicitante.Nombres + " " + solicitante.ApellidoPaterno + " " + solicitante.ApellidoMaterno;
            txtFechaNac.Text = solicitante.FechaNac.ToShortDateString();
            txtLugarNac.Text = solicitante.LugarNac;
            txtNacionalidad.Text = solicitante.Nacionalidad;
            txtIdentificacion.Text = solicitante.Identificacion;
            txtOcupacion.Text = solicitante.Ocupacion;
            txtEstadoNac.Text = solicitante.EstadoNac;
            txtCurp.Text = solicitante.Curp;
            txtNumeroActa.Text = solicitante.NumActa.ToString();

            switch (solicitante.IdSexo.ToString())
            {

                case "0":
                    txtSexo.Text = "NO ESPECIFICADO";
                    break;
                case "1":
                    txtSexo.Text = "FEMENINO";
                    break;
                case "2":
                    txtSexo.Text = "MASCULINO";
                    break;
                default:
                    txtSexo.Text = "";
                    break;
            }


            switch (solicitante.IdEdoCivil.ToString())
            {
                case "0":
                    txtEdoCivil.Text = "NO ESPECIFICADO";
                    break;
                case "1":
                    txtEdoCivil.Text = "CASADO";
                    break;
                case "2":
                    txtEdoCivil.Text = "SOLTERO";
                    break;
                case "3":
                    txtEdoCivil.Text = "SOLTERO";
                    break;
                case "4":
                    txtEdoCivil.Text = "SOLTERO";
                    break;
                case "5":
                    txtEdoCivil.Text = "SOLTERO";
                    break;
                case "6":
                    txtEdoCivil.Text = "SOLTERO";
                    break;
                case "7":
                    txtEdoCivil.Text = "SOLTERO";
                    break;

                default:

                    txtEdoCivil.Text = "NO ESPECIFICADO";
                    break;
            }





            switch (solicitante.IdRegimenMat.ToString())
            {
                case "0":
                    txtRegimenMat.Text = "NO ESPECIFICADO";
                    break;
                case "1":
                    txtRegimenMat.Text = "SEPARACION DE BIENES";
                    break;
                case "2":
                    txtRegimenMat.Text = "SOCIEDAD CONYUGAL";
                    break;
                default:
                    txtRegimenMat.Text = "";
                    break;
            }

            if (solicitante.IdEdoCivil == 2)
                txtRegimenMat.Text = "NO APLICA";
        }
        public void cargarDependiente(int lintIdDelagacion, int lintIdPrograma, int lintFolio, int lintNumDependiente)
        {
            //CARGAR DEPENDIENTE
            gdDetalle.DataContext = App.DBDependiente.cargarDependiente(lintIdDelagacion, lintIdPrograma, lintFolio, lintNumDependiente);
            cDependiente dependiente = App.dbDependiente.cargarDependiente(lintIdDelagacion, lintIdPrograma, lintFolio, lintNumDependiente);
            cboxParentesco.SelectedValue = Convert.ToInt32(dependiente.IdParentesco);
            cboxSexo.SelectedIndex = dependiente.IdSexo;
            dtpFechaNac.Text = dependiente.FechaNac;
            chkDepCopropietario.IsChecked = dependiente.Copropietario;
            idRepresentante = dependiente.IdRepresentante;
            cSolicitante solicitante;
            if (idRepresentante == null || idRepresentante == "" || idRepresentante==lstIdsolicitante)
            {

                solicitante = App.BDSolicitante.CargaSoliciatante(lsNumContrato, lstIdsolicitante, "Solicitantes");
                cboxRepresentantes.SelectedValue = lstIdsolicitante;
                txbModificar.Visibility = Visibility.Hidden;
                

            }
            else
            {
             
                solicitante = App.BDSolicitante.CargaSoliciatante(lsNumContrato, idRepresentante, "Copropietarios");
                cboxRepresentantes.SelectedValue = idRepresentante;
                txbModificar.Visibility = Visibility.Visible;
   
            }

            cargarRepresentante(solicitante);
        }
       
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            
               sexos = App.BDSexo.consultaSexo();
              cboxSexo.ItemsSource = sexos;
              parentescos = App.BDParentesco.consultaParentescos(); ;
              cboxParentesco.ItemsSource = parentescos;
            
            //LinkModificarRepresenta esta invisible cuando el reprsentate es el solicitante
                      
              dtpFechaNac.Text = DateTime.Today.ToString("dd/MM/yyyy");
              if (strEtiqueta == "Modificar dependiente")
              {
                  cboxRepresentantes.ItemsSource = App.BDSolicitante.consultaRepresentantes(lintIdDelagacion, lintIdPrograma, lintFolio);
                  cargarDependiente(lintIdDelagacion, lintIdPrograma, lintFolio, lintNumDependiente);
                 
              }
              else
              { 
                  strEtiqueta = "Agregar dependiente";
                  cboxRepresentantes.ItemsSource = App.BDSolicitante.consultaRepresentantes(lintIdDelagacion, lintIdPrograma, lintFolio);
                  cboxRepresentantes.SelectedValue = lstIdsolicitante;
                  txtNombre.Focus();
              }

              validarPermisos();
        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            Solicitud datos = new Solicitud();
            datos.txtNumcontrato.Text = lsNumContrato;
            datos.txtNumescritura.Text = lsNumEscritura;
            datos.claveUsuario = lintClaveUsuario;
            datos.cmd_Buscar_Click(sender, e);
            datos.validarPermisos();
            datos.Show();
            datos.txtNumcontrato.Text = lsNumContrato;
            datos.claveUsuario = lintClaveUsuario;
        }

        private void cmdAceptar_Click(object sender, RoutedEventArgs e)
        {
            //    VERFICAMOS SI LA PEROSONA AGREGAR ES UN DEPENDIENTE
            if (ValidarDatos() == false)
            {
                return;
            }
                if (strEtiqueta == "Agregar dependiente")
                {

                    cDependiente oDependiente = (cDependiente)gdDetalle.DataContext;
                    oDependiente.IdDelegacion = lintIdDelagacion;
                    oDependiente.IdPrograma = lintIdPrograma;
                    oDependiente.Folio = lintFolio;
                    oDependiente.FechaNac = dtpFechaNac.Text;
                    oDependiente.IdSexo = int.Parse(cboxSexo.SelectedIndex.ToString());
                    oDependiente.IdParentesco = int.Parse(cboxParentesco.SelectedValue.ToString());
                    try
                    {   oDependiente.IdRepresentante = cboxRepresentantes.SelectedValue.ToString();
                    }
                    catch { }
                    if (chkDepCopropietario.IsChecked == true)
                        oDependiente.Copropietario = true;
                    else
                        oDependiente.Copropietario = false;

                    App.DBDependiente.AgregarDependiente(oDependiente, lintClaveUsuario);
                    Window.GetWindow(this).Close();
                     
                    
                  
                    Solicitud datos = new Solicitud();
                    datos.txtNumcontrato.Text = lsNumContrato;
                    datos.claveUsuario = lintClaveUsuario;
                    if (tipoSolicitud == 6)
                    {
                        datos.cboxTipoSolicitud.SelectedIndex = 6;
                    }
                    datos.cmd_Buscar_Click(sender, e);               
                    //datos.validarPermisos();
                    datos.Show();
                    MessageBox.Show("Registro Agregado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);

                }
                else if (strEtiqueta == "Modificar dependiente")
                {
                    cDependiente oDependiente = (cDependiente)gdDetalle.DataContext;
                    //oDependiente.IdParentesco = int.Parse(cboxParentesco.SelectedValue.ToString());
                    oDependiente.IdParentesco = int.Parse(cboxParentesco.SelectedValue.ToString());
                    oDependiente.IdSexo = int.Parse(cboxSexo.SelectedIndex.ToString());
                    try
                    {
                        oDependiente.IdRepresentante = cboxRepresentantes.SelectedValue.ToString();
                    }
                    catch { }

                    if (chkDepCopropietario.IsChecked == true)
                        oDependiente.Copropietario = true;
                    else
                        oDependiente.Copropietario = false;
                    App.DBDependiente.modificarDependiente(oDependiente, lintClaveUsuario);
                    Window.GetWindow(this).Close();
                     Solicitud datos = new Solicitud();
                    datos.txtNumcontrato.Text = lsNumContrato;
                    datos.claveUsuario = lintClaveUsuario;
                    datos.cmd_Buscar_Click(sender, e);                  
                    //datos.validarPermisos();
                    datos.Show();
                
                    gboxRepresentante.Visibility = Visibility.Visible;

                    MessageBox.Show("Registro Modificado", "Exito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            
        }
        
        public int Edad(DateTime fechaNacimiento)
{
 //Obtengo la diferencia en años.
 int edad = DateTime.Now.Year - Convert.ToDateTime(dtpFechaNac.Text).Year;

 //Obtengo la fecha de cumpleaños de este año.
 DateTime nacimientoAhora = Convert.ToDateTime(dtpFechaNac.Text).AddYears(edad);
 //Le resto un año si la fecha actual es anterior 
 //al día de nacimiento.
 if (nacimientoAhora.CompareTo(DateTime.Now) > 0)
 { 
  edad--; 
 }

 return edad;
}

        public Boolean ValidarDatos()
        {
            Boolean resultado = true;
          
            if (Edad(Convert.ToDateTime(dtpFechaNac.Text)) >= 18)
            {
                MessageBox.Show("Imposible agregar, El dependiente debe ser menor de edad.", "Error",  MessageBoxButton.OK, MessageBoxImage.Error);
                resultado = false;
                return false;
            }
                
                    if (txtNombre.Text == " " || txtNombre.Text=="")
                    {
                        MessageBox.Show("Especifique el Nombre", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (txtPaterno.Text == " ")
                    {
                        MessageBox.Show("Especifique el Apellido Paterno", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (txtMaterno.Text == " ")
                    {
                        MessageBox.Show("Especifique el Apellido Materno", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                    if (dtpFechaNac.Text == " ")
                    {
                        MessageBox.Show("Especifique la fecha de Nacimiento", "Advertencia",MessageBoxButton.OK, MessageBoxImage.Warning);
                        resultado = false;
                        return false;
                    }
                   
                    if (cboxSexo.SelectedIndex == -1 || cboxSexo.SelectedIndex == 0)
                    {
                        MessageBox.Show("Especifique el Sexo", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }


                    if (cboxParentesco.SelectedIndex == -1 || cboxParentesco.SelectedIndex == 0)
                    {
                        MessageBox.Show("Especifique el parentesco", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
                    if (cboxRepresentantes.SelectedIndex == -1 )
                    {
                        MessageBox.Show("Especifique  la persona que será el representante del menor, \n En caso de no estar en la lista por favor agregue los datos del representate", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);

                        resultado = false;
                        return false;
                    }
            

            return resultado;
        }

       

        private void cboxRepresentantes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                cSolicitante solicitante;
                if (cboxRepresentantes.SelectedValue.ToString() != lstIdsolicitante)
                {
                    solicitante = App.BDSolicitante.CargaSoliciatante(lsNumContrato, cboxRepresentantes.SelectedValue.ToString(), "Copropietarios");
                    txbModificar.Visibility = Visibility.Visible;
                }
                else
                {
                    solicitante = App.BDSolicitante.CargaSoliciatante(lsNumContrato, lstIdsolicitante, "Solicitantes");
                    txbModificar.Visibility = Visibility.Hidden;
                }
                cargarRepresentante(solicitante);
            }
            catch { }
        }

        private void hLinkModificar_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).Close();
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            auxiliar.lblTipoPersona.Visibility = Visibility.Visible;
            auxiliar.cboxTipoPersona.SelectedIndex = 0;
            auxiliar.cboxTipoPersona.Visibility = Visibility.Visible;
            auxiliar.lintClaveUsuario = lintClaveUsuario;
            auxiliar.lintIdDelagacion = lintIdDelagacion;
            auxiliar.lintIdPrograma = lintIdPrograma;
            auxiliar.lintFolio = lintFolio;
            auxiliar.lsNumContrato = lsNumContrato;
            auxiliar.lsNumEscritura = lsNumEscritura;
            auxiliar.lstIdsolicitante = lstIdsolicitante;
            auxiliar.strEtiquetaAnterior = strEtiqueta;
            auxiliar.lblEtiqueta.Content = "Modificar representante";            
            auxiliar.lintNumDependiente = lintNumDependiente;
            auxiliar.cboxTipoPersona.Visibility = Visibility.Hidden;
            auxiliar.lblTipoPersona.Visibility = Visibility.Hidden;
            try
            {
                auxiliar.lstIdCompropietario = cboxRepresentantes.SelectedValue.ToString();
            }
            catch { }
            auxiliar.Show(); 
            
        }

        private void cboxAgregar_Click(object sender, RoutedEventArgs e)
        {
            
            Window.GetWindow(this).Close();
            VentanaAuxiliar auxiliar = new VentanaAuxiliar();
            auxiliar.lblTipoPersona.Visibility = Visibility.Visible;
            auxiliar.cboxTipoPersona.SelectedIndex = 0;
            auxiliar.cboxTipoPersona.Visibility = Visibility.Visible;
            auxiliar.lintClaveUsuario = lintClaveUsuario;
            auxiliar.lintIdDelagacion = lintIdDelagacion;
            auxiliar.lintIdPrograma = lintIdPrograma;
            auxiliar.lintFolio = lintFolio;
            auxiliar.lsNumContrato = lsNumContrato;
            auxiliar.lsNumEscritura = lsNumEscritura;
            auxiliar.strEtiquetaAnterior = strEtiquetaAnterior;
           
            auxiliar.lblEtiqueta.Content = "Agregar persona";
            auxiliar.lblEtiquetaInformacion.Content = "Agregar persona";
            auxiliar.cboxTipoPersona.Items.Add("REPRESENTANTE");
            auxiliar.lintNumDependiente = lintNumDependiente;
            auxiliar.Show(); 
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
            str = "SELECT  idactividad from privilegios where idpersonal = " + lintClaveUsuario.ToString() + "order by idactividad asc";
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
                        cmdAceptar.IsEnabled = true;




                    }
                    else if (clave_permiso == 86)
                    {
                        cmdAceptar.IsEnabled = true;
                        EsDelegacion = true;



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
