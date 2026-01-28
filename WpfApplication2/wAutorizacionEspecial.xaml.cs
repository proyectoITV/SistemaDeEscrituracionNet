 using System;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using System.Data.SqlClient;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wAutorizacionEspecial.xaml
    /// </summary>
    public partial class wAutorizacionEspecial : Window
    {
        int opcion = 0;
        public int clave_empleado = 0;
        string numEscritura = "";
        string strEnvio= "";
        Boolean revertir = true;
        Boolean completar = false;
        Boolean firmas = false;
        Boolean reimpresion = false;
        DateTime fechaActual = DateTime.Today;
        string gestorActual = "";
        string DirJuridicoActual = "";
        string PerDirJuridicoActual="";
        int impresa=0;
        string idDirector = "";
        string fechaImpresa = "";        
        public string cadenaConexion;
        Boolean permiso_imprimir = false;
        Boolean permiso_reimprimir = false;

        public int tipoUsuario;

        public wAutorizacionEspecial()
        {
            InitializeComponent();
        }

        private void cmdBuscar_Click(object sender, RoutedEventArgs e)
        {
            wBusquedas ventanaBusqueda = new wBusquedas();
            ventanaBusqueda.frm_padre = "Autorizacion";
            ventanaBusqueda.Owner=this;
            ventanaBusqueda.Show();
        }
        private void HandleKeyDownEvent(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.B && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
            {
                wBusquedas ventanaBusqueda = new wBusquedas();
                ventanaBusqueda.frm_padre = "Autorizacion";
                ventanaBusqueda.Owner = this;
                ventanaBusqueda.Show();
                
            }
        }

        public void DesactivarControles()
        {
            chkReimpresion.IsChecked = false;
            gboxFecha.Visibility = Visibility.Hidden;
            chkReimpresion.IsEnabled = false;
            rbEnvioCertificacion.IsEnabled = false;
            rbEnvioFirmasInternas.IsEnabled = false;
            rbEnvioFirmasDirJur.IsEnabled = false;
            rbEnvioFirmasDG.IsEnabled = false;
            rbEnvioSelloFirma.IsEnabled = false;
            rbEnvioRegistro.IsEnabled = false;
            rbMarcarComoImpresa.Visibility = Visibility.Hidden;

            rbVoBoJuridico.Visibility = Visibility.Hidden;
            rbVoBoJuridico.IsEnabled = false;
            rbEnvioCertificacion.IsChecked = false;
            rbEnvioFirmasInternas.IsChecked = false;
            rbEnvioFirmasDirJur.IsChecked = false;
            rbEnvioFirmasDG.IsChecked = false;
            rbEnvioSelloFirma.IsChecked = false;
            rbEnvioRegistro.IsChecked = false;
            txtObservaciones.Text = "";
            lblRNombre.Content = "";
            lblRLote.Content = "";
            lblRManzana.Content = "";
            lblRColonia.Content = "";

        }
        //private void InsertarSeguimineto()
        //{
        //    ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
        //    ClsSeguimiento.idelemento = numEscritura;
        //    ClsSeguimiento.idaccion = Tipo_Accion.Autorizacion_Especial;
        //    ClsSeguimiento.idoperador = clave_empleado;
        //    ClsSeguimiento.fechaoperacion = DateTime.Now;
        //    ClsSeguimiento.fecharegistro = DateTime.Now;
        //    ClsSeguimiento.cantidadoperacion = 0;
        //    ClsSeguimiento.soporte_sustento = "";
        //    if (completar == true)
        //    {
        //        ClsSeguimiento.observaciones = "SE COMPLETO EL PROCESO DE ESCRITURA, MOTIVO: " + txtObservaciones.Text;
        //    }
        //    else
        //    {


        //        if (reimpresion == true)
        //        {
        //            if (chkReimpresion.Content.ToString() == "Reimpresion")
        //            {

        //                if (fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text))
        //                {
        //                    ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON LA OPCIÓN DE REIMPPRIMIR Y NUEVA FECHA DE IMPRESIÓN: " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
        //                }
        //                else
        //                {
        //                    ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " Y SE HABILITÓ LA OPCIÓN DE REIMPPRESIÓN" + ", MOTIVO: " + txtObservaciones.Text;
        //                }
        //            }

        //            else
        //            {
        //                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
        //            }


        //        }
        //        else
        //        {
        //            if (reimpresion == false && opcion == 0)
        //            {
        //                if (chkReimpresion.Content.ToString() == "Reimpresion")
        //                {
        //                    ClsSeguimiento.observaciones = "SE HABILITO LA OPCION DE REIMPIMIR CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
        //                }
        //                else
        //                {
        //                    ClsSeguimiento.observaciones = "MODIFICACIÓN DE FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
        //                }


        //            }



        //            else
        //            {
        //                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", MOTIVO: " + txtObservaciones.Text;
        //            }
        //        }
        //    }
        //    ClsSeguimiento.estatus = "A";
        //    ClsSeguimiento.Guarda_Seguimiento();
        //    ClsSeguimiento.InsertarRegistro(numEscritura);

        //}

        private void InsertarSeguimineto()
        {
            ClassSeguimiento ClsSeguimiento = new ClassSeguimiento();
            ClsSeguimiento.idelemento = numEscritura;
            ClsSeguimiento.idaccion = Tipo_Accion.Autorizacion_Especial;
            ClsSeguimiento.idoperador = clave_empleado;
            ClsSeguimiento.fechaoperacion = DateTime.Now;
            ClsSeguimiento.fecharegistro = DateTime.Now;
            ClsSeguimiento.cantidadoperacion = 0;
            ClsSeguimiento.soporte_sustento = "";
            if (completar == true)
            {
                ClsSeguimiento.observaciones = "SE COMPLETÓ EL PROCESO DE ESCRITURA HASTA "+strEnvio+", MOTIVO: " + txtObservaciones.Text;
            }
            else
            {

                if(chkReimpresion.IsChecked==true)
                {
                  if (chkReimpresion.Content.ToString() == "Reimpresion")
                    {
                        if (opcion != 0)
                        {       //SE REVIRITIÓ EL PROCESO CON NUEVA FECHA, GESTOR Y DIRECTOR JURIDICO
                            if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR, NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A "+ dtpFechaImpresion.Text+ ", MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A "+ txtGestorReimpresion.Text+ " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A "+ txtDirJuridicoReimpresion.Text+ ", MOTIVO: " + txtObservaciones.Text;
                            }//SE REVIRITIÓ EL PROCESO CON NUEVO GESTOR Y DIRECTOR JURIDICO
                           else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR, MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            } 
                                //SE REVIRITIÓ EL PROCESO CON NUEVA FECHA, GESTOR 
                           else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON LA OPCIÓN DE REIMPPRIMIR, NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + " Y MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text+ ", MOTIVO: " + txtObservaciones.Text;
                            }

                            //SE REVIRITIÓ EL PROCESO CON NUEVA FECHA, DIRECTOR JURIDICO 
                            else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR, NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + " Y  MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }
                            //SE REVIRITIÓ EL PROCESO CON NUEVO GESTOR 
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR Y MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }
                            //SE REVIRITIÓ EL PROCESO CON NUEVO DIRECTOR JURIDICO
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR Y  MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }
                            //SE REVIRITIÓ EL PROCESO CON NUEVA FECHA
                            else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", CON LA OPCIÓN DE REIMPPRIMIR Y CON  NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }
                            //SE REVIRITIÓ EL PROCESO 
                            else// ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " Y SE HABILITÓ LA OPCIÓN DE REIMPPRESIÓN" + ", MOTIVO: " + txtObservaciones.Text;
                            }
                        }
                        else 
                        {
                            //REIMPRESION CON NUEVA FECHA, GESTOR Y DIRECTOR JURIDICO
                            if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A "+ txtDirJuridicoReimpresion.Text+ ", MOTIVO: " + txtObservaciones.Text;
                            }//REIMPRESION CON NUEVO GESTOR Y DIRECTOR JURIDICO
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }   
                                //REIMPRESION CON NUEVA FECHA, GESTOR 
                            else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text  + ", MOTIVO: " + txtObservaciones.Text;
                            }//REIMPRESION CON NUEVA FECHA,DIRECTOR JURIDICO 
                            else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }//REIMPRESION CON NUEVO GESTOR
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }//REIMPRESION CON NUEVO DIRECTOR JURIDICO
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCION DE REIMPIMIR PARA ESTA ESCRITURA, CON MODIFICACIÓN  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }

                                
                                //REIMPRESION CON NUEVA FECHA 
                            else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCIÓN DE REIMPIMIR PARA ESTA ESCRITURA CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                            }

                            //REIMPRESION 
                            else
                            {
                                ClsSeguimiento.observaciones = "SE HABILITÓ LA OPCIÓN DE REIMPIMIR PARA ESTA ESCRITURA" + ", MOTIVO: " + txtObservaciones.Text; 
                            }
                        }
                  }
                  else
                  {
                      if (opcion == 0)
                      {
                          //MODIFICACION EN FECHA, GESTOR Y DIRECTOR JURIDICO
                          if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MOFIFICACIÓN EN LA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A "+ txtGestorReimpresion.Text+ " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A "+ txtDirJuridicoReimpresion.Text+", MOTIVO: " + txtObservaciones.Text;

                          } 
                          //MODIFICACION EN GESTOR Y DIRECTOR JURIDICO
                          else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MOFIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;

                          }
                              //MODIFICACION EN FECHA, GESTOR 
                           else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MOFIFICACIÓN EN LA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + " Y EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A "+ txtGestorReimpresion.Text+", MOTIVO: " + txtObservaciones.Text;

                          }
                              //MODIFICACION EN FECHA, DIR JURIDICO                         
                           else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MOFIFICACIÓN EN LA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text+ ", Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A "+ txtDirJuridicoReimpresion.Text+", MOTIVO: " + txtObservaciones.Text;

                          }
                              //MODIFICACION EN FECHA
                          else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim())&& (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MOFIFICACIÓN DE LA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                          }
                        
                          //MODIFICACION EN GESTOR
                            else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                              
                          }  //MODIFICACION EN DIR JURIDICO
                          else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                                
                          }
       

                          }
                      else 
                      {
                          //SE REVIRTIO EL PROCESO CON MODIFICACION EN FECHA, GESTOR Y DIRECTOR JURIDICO
                          if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A "+ txtGestorReimpresion.Text+ " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A "+ txtDirJuridicoReimpresion.Text+", MOTIVO: " + txtObservaciones.Text;
                          }
                          else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON  MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + " Y  EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                          }
                          //SE REVIRTIO EL PROCESO CON MODIFICACION EN FECHA, GESTOR 
                         else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                          }
                          //SE REVIRTIO EL PROCESO CON MODIFICACION EN FECHA, DIR JURIDICO  
                          else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                          }
                          //SE REVIRTIO EL PROCESO CON MODIFICACION EN FECHA
                          else if ((fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + " CON NUEVA FECHA DE IMPRESIÓN DE: " + fechaActual.ToString("dd/MM/yyyy") + " A " + dtpFechaImpresion.Text + ", MOTIVO: " + txtObservaciones.Text;
                          }
                          //SE REVIRTIO EL PROCESO CON MODIFICACION EN GESTOR
                          else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio +" CON MODIFICACIÓN EN EL NOMBRE DEL GESTOR DE " + gestorActual + " A " + txtGestorReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;

                          }//SE REVIRTIO EL PROCESO CON MODIFICACION EN DIRECTOR JURIDICO
                          else if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim()))
                          {
                              ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + "CON MODIFICACIÓN EN EL NOMBRE DEL DIRECTOR JURIDICO DE " + DirJuridicoActual + " A " + txtDirJuridicoReimpresion.Text + ", MOTIVO: " + txtObservaciones.Text;

                          }
                        
                      }
                    }
              }           
            
            else
            {
                ClsSeguimiento.observaciones = "SE REVIRTIÓ  EL PROCESO DE ESCRITURA A " + strEnvio + ", MOTIVO: " + txtObservaciones.Text;
            }
                  
                
            }
            ClsSeguimiento.estatus = "A";
            ClsSeguimiento.Guarda_Seguimiento();
            ClsSeguimiento.InsertarRegistro(numEscritura);

        }


        public void OpcionesCompletar(string numContrato)
        {
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            string str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            con.Open();

           
            str = "Select MovEscrituras.CerNot,MovEscrituras.FirmasInt,MovEscrituras.FirmasDirJur, MovEscrituras.FirmasDirGral,MovEscrituras.SelloNot, MovEscrituras.IRPP, solicitantes.nombre, solicitantes.paterno, solicitantes.materno,";
            str = str + " Lotes.manzana,lotes.Lote, CatColonia.Colonia,  isnull(MovEscrituras.EscImp,0), MovEscrituras.FechaImpresion  from  contratos INNER JOIN solicitudes ON contratos.IdDelegacion = solicitudes.IdDelegacion AND contratos.IdPrograma = solicitudes.IdPrograma AND  Contratos.Folio = solicitudes.Folio ";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN Lotes ON contratos.IdLote = Lotes.idLote AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS";
            str = str + " INNER JOIN  MovEscrituras on MovEscrituras.idlote=Lotes.idlote and MovEscrituras.NumEscritura=Lotes.NumEscritura  inner join CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia where MovEscrituras.Cancelado=0 and  contratos.numcontrato = '" + numContrato + "'";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;

            ad.Fill(ds);

            dgOpciones.ItemsSource = ds.Tables[0].DefaultView;
            string CerNot = "", FirInt = "", FirDG = "", Sello = "", IRRP = "", FirJur = "";
            for (int i = 0; i < dgOpciones.Items.Count - 1; i++)
            {
                System.Data.DataRowView renglon = (DataRowView)dgOpciones.Items[i];
                CerNot = renglon.Row.ItemArray[0].ToString();
                FirInt = renglon.Row.ItemArray[1].ToString();
                FirJur = renglon.Row.ItemArray[2].ToString();
                FirDG = renglon.Row.ItemArray[3].ToString();
                Sello = renglon.Row.ItemArray[4].ToString();
                IRRP = renglon.Row.ItemArray[5].ToString();
                lblRNombre.Content = renglon.Row.ItemArray[6].ToString() + " " + renglon.Row.ItemArray[7].ToString() + " " + renglon.Row.ItemArray[8].ToString();
                lblRColonia.Content = renglon.Row.ItemArray[11].ToString();
                lblRManzana.Content = renglon.Row.ItemArray[9].ToString();
                lblRLote.Content = renglon.Row.ItemArray[10].ToString();
                impresa = Convert.ToInt16(renglon.Row.ItemArray[12].ToString());
                fechaImpresa = renglon.Row.ItemArray[13].ToString().ToString();
            }



            chkReimpresion.Visibility = Visibility.Hidden;
            
            if (impresa == 0 && (fechaImpresa.Trim() == null || fechaImpresa.Trim() == ""))
            {
                rbMarcarComoImpresa.Visibility = Visibility.Hidden;
                
                MessageBox.Show("No es posible completar el proceso, la escritura debe estar impresa por es sistema", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
             else if (impresa == 0 && (fechaImpresa.Trim() != null || fechaImpresa.Trim() != ""))
            {
                //if (permiso_imprimir == true)
                //{
                    rbMarcarComoImpresa.Visibility = Visibility.Visible;
                    rbMarcarComoImpresa.IsEnabled = true;

                //}
            }
            else{

                rbMarcarComoImpresa.Visibility = Visibility.Hidden;
            if (CerNot != "1")
                rbEnvioCertificacion.IsEnabled = true;

            if (FirInt != "1")
                rbEnvioFirmasInternas.IsEnabled = true;
            if (FirJur != "1")
                rbEnvioFirmasDirJur.IsEnabled = true;

            if (FirDG != "1")
                rbEnvioFirmasDG.IsEnabled = true;

            if (Sello != "1")
                rbEnvioSelloFirma.IsEnabled = true;

            if (IRRP != "1")
                rbEnvioRegistro.IsEnabled = true;
            }

        }
        public void OpcionesRevertir(string numContrato)
        {
            
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            string str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            string fechactualImpresion = "";
            con.Open();

            str = "Select MovEscrituras.CerNot,MovEscrituras.FirmasInt,MovEscrituras.FirmasDirJur, MovEscrituras.FirmasDirGral,MovEscrituras.SelloNot, MovEscrituras.IRPP, solicitantes.nombre, solicitantes.paterno, solicitantes.materno " ;
            str = str + " ,Lotes.manzana,lotes.Lote, CatColonia.Colonia, MovEscrituras.EscImp, MovEscrituras.FechaImpresion, MovEscrituras.Gestor, MovEscrituras.NomDirJuridico, MovEscrituras.PersonalidadJuridica ";
            str = str + " ,isnull(MovEscrituras.aprobdel,0) as aprobdel,isnull(MovEscrituras.aprobtec,0) as aprobtec, isnull(MovEscrituras.aprobfin,0) as aprobfin,  isnull(MovEscrituras.aprobjur,0) as aprobjur ";
            str = str + " from  contratos INNER JOIN solicitudes ON contratos.IdDelegacion = solicitudes.IdDelegacion AND contratos.IdPrograma = solicitudes.IdPrograma AND  Contratos.Folio = solicitudes.Folio ";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN Lotes ON contratos.IdLote = Lotes.idLote AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS";
            str = str + " INNER JOIN  MovEscrituras on MovEscrituras.idlote=Lotes.idlote and MovEscrituras.NumEscritura=Lotes.NumEscritura inner join CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia where MovEscrituras.Cancelado=0 and  contratos.numcontrato = '" + numContrato + "'";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;

            ad.Fill(ds);

            dgOpciones.ItemsSource = ds.Tables[0].DefaultView;
            string CerNot = "", FirInt = "", FirDG = "", Sello = "", IRRP = "", FirJur = "", EscImp = "";
            string AprobDel = "", AprobFin = "", AprobTec = "", AprobJur = "";
            for (int i = 0; i < dgOpciones.Items.Count - 1; i++)
            {
                System.Data.DataRowView renglon = (DataRowView)dgOpciones.Items[i];
                CerNot = renglon.Row.ItemArray[0].ToString();
                FirInt = renglon.Row.ItemArray[1].ToString();
                FirJur = renglon.Row.ItemArray[2].ToString();
                FirDG = renglon.Row.ItemArray[3].ToString();
                Sello = renglon.Row.ItemArray[4].ToString();
                IRRP = renglon.Row.ItemArray[5].ToString();
                lblRNombre.Content = renglon.Row.ItemArray[6].ToString() + " " + renglon.Row.ItemArray[7].ToString() + " " + renglon.Row.ItemArray[8].ToString();            
                lblRManzana.Content = renglon.Row.ItemArray[9].ToString();
                lblRLote.Content = renglon.Row.ItemArray[10].ToString();
                lblRColonia.Content = renglon.Row.ItemArray[11].ToString();
               EscImp = renglon.Row.ItemArray[12].ToString();
               AprobDel = renglon.Row.ItemArray[17].ToString();
               AprobFin = renglon.Row.ItemArray[18].ToString();
               AprobTec = renglon.Row.ItemArray[19].ToString();
               AprobJur = renglon.Row.ItemArray[20].ToString();
               fechactualImpresion = renglon.Row.ItemArray[13].ToString();
               //if (AprobDel != "0" || AprobFin != "0" || AprobTec != "0" || AprobJur != "0")
               //{
               //    MessageBox.Show("No se puede revertir el proceso,falta el VoBo de una o más áreas, favor de revisar el seguimiento");
               //    cmd_Aceptar.IsEnabled = false;
               //    return;
               //}
               if (AprobDel != "1" || AprobFin != "1" || AprobTec != "1" || AprobJur != "1")
               {
                   MessageBox.Show("No se puede revertir el proceso,falta el VoBo de una o más áreas, favor de revisar el seguimiento");
                   cmd_Aceptar.IsEnabled = false;
                   return;
               }
               try
               {
                  
                   dtpFechaActual.SelectedDate = Convert.ToDateTime(renglon.Row.ItemArray[13].ToString());
                   dtpFechaImpresion.SelectedDate = Convert.ToDateTime(renglon.Row.ItemArray[13].ToString());
                    gestorActual = renglon.Row.ItemArray[14].ToString();
                     txtGestorReimpresion.Text = gestorActual;
                     cboxDirector.SelectedValue = renglon.Row.ItemArray[15].ToString();
                     DirJuridicoActual = renglon.Row.ItemArray[15].ToString(); 
                     object senderr =null;
                     SelectionChangedEventArgs er=null;
                     cboxDirector_SelectionChanged(senderr ,er);

                     
                     //txtDirJuridicoReimpresion.Text = DirJuridicoActual;
                     //PerDirJuridicoActual = renglon.Row.ItemArray[16].ToString();
                    // txtPerDirJuridicoReimpresion.Text = PerDirJuridicoActual;
               }
               catch 
               {
                   dtpFechaActual.DisplayDate = DateTime.Now;
                   dtpFechaImpresion.DisplayDate = DateTime.Now; 
               }
              
            }

            chkReimpresion.Visibility = Visibility.Visible;
            if (EscImp == "1")
            {
                chkReimpresion.IsEnabled = true;
                chkReimpresion.Content = "Reimpresion";
            }
            if (EscImp == "0")
            {
                chkReimpresion.IsEnabled = true;
                chkReimpresion.Content = "Modificar fecha";
            }
            if ((EscImp == "" && fechactualImpresion == "") || (EscImp == "0" && fechactualImpresion == ""))
            {
                chkReimpresion.IsEnabled = true;
                chkReimpresion.Content = "Editar Firmas";
                cambiarFirmas(numContrato);
                dtpFechaActual.IsEnabled = false;
                dtpFechaImpresion.IsEnabled = false;
            }

            if (AprobJur == "1")
                rbVoBoJuridico.IsEnabled = true;
            rbVoBoJuridico.Visibility = Visibility.Visible;

            if (CerNot == "1")
                rbEnvioCertificacion.IsEnabled = true;

            if (FirInt == "1")
                rbEnvioFirmasInternas.IsEnabled = true;

            if (FirJur == "1")
                rbEnvioFirmasDirJur.IsEnabled = true;

            if (FirDG == "1")
                rbEnvioFirmasDG.IsEnabled = true;

            if (Sello == "1")
                rbEnvioSelloFirma.IsEnabled = true;

            if (IRRP == "1")
                rbEnvioRegistro.IsEnabled = true;


            try
            {
                fechaActual = Convert.ToDateTime(dtpFechaActual.Text);
            }
            catch(Exception er) { MessageBox.Show(er.Message,"Error fecha actual"); }


        }



        public void cambiarFirmas(string numContrato)
        {

            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter ad = new SqlDataAdapter();
            DataSet ds = new DataSet();
            string str;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;


            con.Open();

            str = "Select MovEscrituras.CerNot,MovEscrituras.FirmasInt,MovEscrituras.FirmasDirJur, MovEscrituras.FirmasDirGral,MovEscrituras.SelloNot, MovEscrituras.IRPP, solicitantes.nombre, solicitantes.paterno, solicitantes.materno ";
            str = str + " ,Lotes.manzana,lotes.Lote, CatColonia.Colonia, MovEscrituras.EscImp, MovEscrituras.FechaImpresion, MovEscrituras.Gestor, MovEscrituras.NomDirJuridico, MovEscrituras.PersonalidadJuridica ";
            str = str + " ,isnull(MovEscrituras.aprobdel,0) as aprobdel,isnull(MovEscrituras.aprobtec,0) as aprobtec, isnull(MovEscrituras.aprobfin,0) as aprobfin,  isnull(MovEscrituras.aprobjur,0) as aprobjur ";
            str = str + " from  contratos INNER JOIN solicitudes ON contratos.IdDelegacion = solicitudes.IdDelegacion AND contratos.IdPrograma = solicitudes.IdPrograma AND  Contratos.Folio = solicitudes.Folio ";
            str = str + " INNER JOIN solicitantes ON solicitudes.IdSolicitante = solicitantes.IdSolicitante INNER JOIN Lotes ON contratos.IdLote = Lotes.idLote AND contratos.NumContrato = Lotes.NumContrato COLLATE Latin1_General_CI_AS";
            str = str + " INNER JOIN  MovEscrituras on MovEscrituras.idlote=Lotes.idlote and MovEscrituras.NumEscritura=Lotes.NumEscritura inner join CatColonia ON Lotes.IdMunicipio = CatColonia.IdMunicipio AND Lotes.IdColonia = CatColonia.IdColonia where MovEscrituras.Cancelado=0 and  contratos.numcontrato = '" + numContrato + "'";
            cmd.CommandText = str;
            ad.SelectCommand = cmd;

            ad.Fill(ds);

            dgOpciones.ItemsSource = ds.Tables[0].DefaultView;
            string CerNot = "", FirInt = "", FirDG = "", Sello = "", IRRP = "", FirJur = "", EscImp = "";
            string AprobDel = "", AprobFin = "", AprobTec = "", AprobJur = "";
           
            for (int i = 0; i < dgOpciones.Items.Count - 1; i++)
            {
                System.Data.DataRowView renglon = (DataRowView)dgOpciones.Items[i];
                CerNot = renglon.Row.ItemArray[0].ToString();
                FirInt = renglon.Row.ItemArray[1].ToString();
                FirJur = renglon.Row.ItemArray[2].ToString();
                FirDG = renglon.Row.ItemArray[3].ToString();
                Sello = renglon.Row.ItemArray[4].ToString();
                IRRP = renglon.Row.ItemArray[5].ToString();
                lblRNombre.Content = renglon.Row.ItemArray[6].ToString() + " " + renglon.Row.ItemArray[7].ToString() + " " + renglon.Row.ItemArray[8].ToString();
                lblRManzana.Content = renglon.Row.ItemArray[9].ToString();
                lblRLote.Content = renglon.Row.ItemArray[10].ToString();
                lblRColonia.Content = renglon.Row.ItemArray[11].ToString();
                EscImp = renglon.Row.ItemArray[12].ToString();
                AprobDel = renglon.Row.ItemArray[17].ToString();
                AprobFin = renglon.Row.ItemArray[18].ToString();
                AprobTec = renglon.Row.ItemArray[19].ToString();
                AprobJur = renglon.Row.ItemArray[20].ToString();
                //if (AprobDel != "0" || AprobFin != "0" || AprobTec != "0" || AprobJur != "0")
                //{
                //    MessageBox.Show("No se puede revertir el proceso,falta el VoBo de una o más áreas, favor de revisar el seguimiento");
                //    cmd_Aceptar.IsEnabled = false;
                //    return;
                //}
                if (AprobDel != "1" || AprobFin != "1" || AprobTec != "1" || AprobJur != "1")
                {
                    MessageBox.Show("No se puede revertir el proceso,falta el VoBo de una o más áreas, favor de revisar el seguimiento");
                    cmd_Aceptar.IsEnabled = false;
                    return;
                }
                try
                {

                   
                    gestorActual = renglon.Row.ItemArray[14].ToString();
                    txtGestorReimpresion.Text = gestorActual;
                    cboxDirector.SelectedValue = renglon.Row.ItemArray[15].ToString();
                    DirJuridicoActual = renglon.Row.ItemArray[15].ToString();
                    object senderr = null;
                    SelectionChangedEventArgs er = null;
                    cboxDirector_SelectionChanged(senderr, er);


                    //txtDirJuridicoReimpresion.Text = DirJuridicoActual;
                    //PerDirJuridicoActual = renglon.Row.ItemArray[16].ToString();
                    // txtPerDirJuridicoReimpresion.Text = PerDirJuridicoActual;
                }
                catch { }
                

            }

            //chkReimpresion.Visibility = Visibility.Visible;
            //if (EscImp == "1")
            //{
            //    chkReimpresion.IsEnabled = true;
            //    chkReimpresion.Content = "Reimpresion";
            //}
            //if (EscImp == "0")
            //{
            //    chkReimpresion.IsEnabled = true;
            //    chkReimpresion.Content = "Modificar fecha";
            //}
            //if (EscImp == "" )
            //{
            //    chkReimpresion.IsEnabled = true;
            //    chkReimpresion.Content = "Editar Firmas";
            //}


          


        }

        public void revertirProceso(string numContrato)
        {
            DateTime fechaNueva = DateTime.Today;
            try
            {
                fechaNueva = Convert.ToDateTime(dtpFechaImpresion.Text);
            }
            catch { MessageBox.Show("Introduzca un fechaValida"); }
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str, strUpdate;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = "select Movescrituras.NumEscritura from movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote inner join contratos on lotes.idlote = Contratos.idlote where MovEscrituras.Cancelado=0 and contratos.numcontrato = '" + numContrato + "' ";
            con.Open();
            cmd.CommandText = str;

            numEscritura = cmd.ExecuteScalar().ToString();

            if (numEscritura == null || numEscritura == "")
            {
                MessageBox.Show("Número de contrato no válido", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            else
            {
                if (fechaNueva > DateTime.Today)
                {
                    MessageBox.Show("Fecha no valida, La fecha no debe ser mayor a la fecha del dia de hoy");
                    return;
                }
                if (chkReimpresion.IsChecked == true)
                {
                    if ((fechaActual == Convert.ToDateTime(dtpFechaImpresion.Text)) && (gestorActual.Trim() == txtGestorReimpresion.Text.ToString().Trim()) && (chkReimpresion.Content.ToString() == "Modificar fecha") && (DirJuridicoActual.Trim() == txtDirJuridicoReimpresion.Text.ToString().Trim()))
                    {


                        MessageBox.Show("No se ha especificado ningun cambio, Por favor verifique la información", "Aviso");
                        return;
                    }
                }



                str = "select isnull(Movescrituras.EscImp,0) from movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote and Lotes.NumEscritura= Movescrituras.NumEscritura inner join contratos on lotes.idlote = Contratos.idlote where Movescrituras.Cancelado=0 and  contratos.numcontrato = '" + numContrato + "' ";
                cmd.CommandText = str;
                int impresa = Convert.ToInt32(cmd.ExecuteScalar());
                strUpdate = "Update Movescrituras set  ";

                //if (impresa == 1)
                //{
                switch (opcion)
                {
                    case 1:
                        strUpdate = strUpdate + " MovEscrituras.CerNot=0,MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0";
                        strEnvio = "CERTIFICACION";
                        break;
                    case 2:
                        strUpdate = strUpdate + " MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0, MovEscrituras.FirmasDirGral=0,	MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0 ";
                        strEnvio = "FIRMAS INTERNAS";
                        break;
                    case 3:
                        strUpdate = strUpdate + " MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0,MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0 ";
                        strEnvio = "FIRMAS DIRECTOR JURIDICO";
                        break;
                    case 4:
                        strEnvio = "FIRMAS DIRECTOR GENERAL";
                        strUpdate = strUpdate + " MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0";
                        break;
                    case 5:
                        strEnvio = "SELLO Y FIRMA";
                        strUpdate = strUpdate + " MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0";
                        break;
                    case 6:
                        strUpdate = strUpdate + "MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0";
                        strEnvio = "REGISTRO PUBLICO";
                        break;
                    case 9:
                        strUpdate = strUpdate + "MovEscrituras.aprobJur=0, MovEscrituras.CerNot=0,MovEscrituras.FirmasInt=0,MovEscrituras.FirmasDirJur=0,MovEscrituras.FirmasDirGral=0, MovEscrituras.SelloNot=0,MovEscrituras.IRPP=0, MovEscrituras.EscEnt=0";
                        strEnvio = "VoBo Juridico";
                        break;


                }
                if (chkReimpresion.IsChecked == true && opcion == 0)
                {
                    if(fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text))
                    {
                         strUpdate = strUpdate + "  EscImp=0, FechaImpresion='" + fechaNueva.ToString("yyyyMMdd") + "'";
                    }
                    else
                    {
                         strUpdate = strUpdate + "  EscImp=0 ";
                    }

                    if (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,Gestor='" + txtGestorReimpresion.Text + "'";
                    }

                    if (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,NomDirJuridico='" + txtDirJuridicoReimpresion.Text + "'";
                    }
                    if (PerDirJuridicoActual.Trim() != txtPerDirJuridicoReimpresion.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,PersonalidadJuridica	='" + txtPerDirJuridicoReimpresion.Text + "'";
                    }

                }

                else if (chkReimpresion.IsChecked == true && opcion != 0)
                {
                    if (fechaActual != Convert.ToDateTime(dtpFechaImpresion.Text))
                    {
                          // strUpdate = strUpdate + " , EscImp=0, FechaImpresion=" +string.Format("'{yyyy-MM-ddTHH:mm:ss}'", dtpFechaImpresion.Text)+ "";
                    strUpdate = strUpdate + ",  EscImp=0, FechaImpresion='" + fechaNueva.ToString("yyyyMMdd") + "'";
                    reimpresion = true;
                    }
                    else
                    {
                        // strUpdate = strUpdate + " , EscImp=0, FechaImpresion=" +string.Format("'{yyyy-MM-ddTHH:mm:ss}'", dtpFechaImpresion.Text)+ "";
                        strUpdate = strUpdate + ",  EscImp=0";
                        reimpresion = true;
                    }
                    if (gestorActual.Trim() != txtGestorReimpresion.Text.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,Gestor='" + txtGestorReimpresion.Text + "'";
                    }

                    if (DirJuridicoActual.Trim() != txtDirJuridicoReimpresion.Text.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,NomDirJuridico='" + txtDirJuridicoReimpresion.Text + "'";
                    }
                    if (PerDirJuridicoActual.Trim() != txtPerDirJuridicoReimpresion.ToString().Trim())
                    {
                        strUpdate = strUpdate + "  ,PersonalidadJuridica	='" + txtPerDirJuridicoReimpresion.Text + "'";
                    }


                }


                strUpdate = strUpdate + " ,MovEscrituras.paqEnv=0, MovEscrituras.Enviar=1, MovEscrituras.FechaUltimaMod=getDate(),IdEmpModifica=" + clave_empleado + " from  MovEscrituras inner join lotes on  Lotes.idlote= Movescrituras.idlote and Lotes.NumEscritura= Movescrituras.NumEscritura  inner join contratos on lotes.idlote = Contratos.idlote where MovEscrituras.Cancelado=0 and contratos.numcontrato = '" + numContrato + "'";

                cmd.CommandText = strUpdate;
                try
                {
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
                            str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wAutorizaciónEspecial','Varias','" + numContrato + "','Se revirtió el proceso de escritura', '"+txtDirJuridicoReimpresion.Text+","+txtGestorReimpresion.Text+","+txtPerDirJuridicoReimpresion.Text+"')";
                            cmd.CommandText = str;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch { }
                        InsertarSeguimineto();
                        MessageBox.Show("Proceso revertido con exito!!", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);


                        // DesactivarControles();
                        revertir = false;
                        completar = false;
                        cmdRevertir.IsEnabled = true;
                        cmdCompletar.IsEnabled = true;
                        txtContrato.Text = "";
                        txtContrato.IsEnabled = false;
                        DesactivarControles();
                        txbAutorizacion.Text = "Autorizacion especial";
                    }
                    else
                    {
                        MessageBox.Show("No fue posible revertir el proceso de escritura", "Aviso", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception error) { MessageBox.Show(error.Message, "Error"); }
               
            }
        }

    
        public void CompletarProceso(string numContrato)
        {
            //int impresa = 0;


            //if (impresa == 0)
            //{
            //    MessageBox.Show("No es posible completar el proceso, la escritura debe estar impresa por es sistema", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            SqlConnection con = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            string str, strUpdate;
            ClsConfiguracion.Cargar_Datos();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;

            str = "select Movescrituras.NumEscritura from movescrituras inner join lotes  on  Lotes.idlote= Movescrituras.idlote and  Lotes.NumEscritura= Movescrituras.NumEscritura  inner join contratos on lotes.idlote = Contratos.idlote where MovEscrituras.Cancelado=0 and  contratos.numcontrato = '" + numContrato + "' ";
            con.Open();
            cmd.CommandText = str;
            try
            {
                numEscritura = cmd.ExecuteScalar().ToString();
            }
            catch
            {
                MessageBox.Show("Número de contrato no válido","Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
                return;
            }


            strUpdate = "Update Movescrituras set Movescrituras.AprobDel=1, AprobFin=1,AprobTec=1,Movescrituras.EscImp=1";
            //Console.WriteLine(impresa);

            //if (impresa == 1)
            //{
                switch (opcion)
                {
                    case 1:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1";
                        strEnvio = "CERTIFICACION";
                        break;
                    case 2:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1";
                        strEnvio = "FIRMAS INTERNAS";
                        break;
                    case 3:
                        strUpdate = strUpdate + ",MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1,MovEscrituras.FirmasDirJur=1";
                        strEnvio = "FIRMAS DIRECTOR JURIDICO";
                        break;
                    case 4:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1,MovEscrituras.FirmasDirJur=1,MovEscrituras.FirmasDirGral=1";
                        strEnvio = "FIRMAS DIRECTOR GENERAL";
                        break;
                    case 5:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1,MovEscrituras.FirmasDirJur=1, MovEscrituras.FirmasDirGral=1, MovEscrituras.SelloNot=1";
                        strEnvio = "SELLO Y FIRMA";
                        break;
                    case 6:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1, MovEscrituras.CerNot=1,MovEscrituras.FirmasInt=1,MovEscrituras.FirmasDirJur=1,MovEscrituras.FirmasDirGral=1, MovEscrituras.SelloNot=1,MovEscrituras.IRPP=1";
                        strEnvio = "REGISTRO PUBLICO";
                        break;
                    case 8:
                        strUpdate = strUpdate + ", MovEscrituras.aprobjur=1";
                        strEnvio = "IMPRESION";
                        break;
                    default:
                        MessageBox.Show("No se ha seleccionado ninguna opcion","Aviso",MessageBoxButton.OK,MessageBoxImage.Warning);
                       
                        return;
                }
                strUpdate = strUpdate + " ,MovEscrituras.paqEnv=0,  MovEscrituras.Enviar=1, MovEscrituras.FechaUltimaMod=getDate(),IdEmpModifica=" + clave_empleado + " from  MovEscrituras inner join lotes on  Lotes.idlote= Movescrituras.idlote and Lotes.NumEscritura= Movescrituras.NumEscritura  inner join contratos on lotes.idlote = Contratos.idlote  where MovEscrituras.Cancelado=0 and contratos.numcontrato = '" + numContrato + "'";

                cmd.CommandText = strUpdate;


                if (cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("Proceso completado con exito!!","Aviso",MessageBoxButton.OK,MessageBoxImage.Information);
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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wAutorizaciónEspecial','Varias','" + numContrato + "','Se completó el proceso de escritura', 'NumEsc: " + numEscritura + "')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                    InsertarSeguimineto();

                   // DesactivarControles();
                    revertir = false;
                    completar = false;
                    cmdRevertir.IsEnabled = true;
                    cmdCompletar.IsEnabled = true;
                    txtContrato.Text = "";
                    txtContrato.IsEnabled = false;
                    DesactivarControles();
                    txbAutorizacion.Text = "Autorizacion especial";
                }

           // }
            else
            {
             MessageBox.Show(" No fue posible completar el proceso de escritura");
            }


        }

        private void txtContrato_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                if (revertir == true)
                {
                    
                    DesactivarControles();
                    OpcionesRevertir(txtContrato.Text);
                    gboxPuntos.IsEnabled = true;
                }
                else
                {
                

                   DesactivarControles();
                    OpcionesCompletar(txtContrato.Text);
                    gboxPuntos.IsEnabled = true;
                   
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            revertir = false;
            completar = false;
            firmas = false;
            txbAutorizacion.Text = "Autorización especial";
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
                ClsConfiguracion.Cargar_Datos();
                SqlConnection con = new SqlConnection();
                SqlCommand cmd = new SqlCommand();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                cmd.Connection = con;
                con.Open();
                // Registrar las escrituras como empaquetada paqenv = 1
                string str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wAutorizacionEspecial','Varias','','Accesó a la ventana de Autorización especial', NULL)";
                cmd.CommandText = str;
                cmd.ExecuteNonQuery();
                con.Close();
                llenacboxDirector();
            }
            catch { }
        }

        private void cmd_Aceptar_Click(object sender, RoutedEventArgs e)
        {
            if (revertir == false && completar == false && firmas == false)
            {
                MessageBox.Show("No ha seleccionado ninguna opción", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
            }


            else
            {
                if (revertir == true || completar == true)
                {
                    if (txtContrato.Text == "")
                    {
                        MessageBox.Show("No se ha introducido ningun número de contrato", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;

                    }
                    if (txtObservaciones.Text == "")
                    {
                        MessageBox.Show("Especifique las observaciones de el por que de esta acción.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;

                    }
                    else
                    {
                        if (revertir == true)
                        {
                            if (chkReimpresion.IsChecked == false)
                            {
                                if (MessageBox.Show("No se ha seleccionado la opcion de reimpresion de escritura, ¿Para la siguiente fase es necesario realizar una reimpresion?\nEn caso de si ser necesario, porfavor seleccione la opcion SI y elija Reimprimir.", "Confirmación", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                                {
                                    return;
                                }
                            }

                            revertirProceso(txtContrato.Text);
                        }
                        else
                        {
                            CompletarProceso(txtContrato.Text);
                        }
                    }
                }
                else 
                {
                    if (txtDirectorJuridico.Text == "")
                    {
                        MessageBox.Show("Por favor, especifique el Nombre del Director Juridico", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;

                    }
                    if (txtTestigo1.Text == "")
                    {
                        MessageBox.Show("Por favor, especifique el Nombre del Testigo 1", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;

                    } if (txtTestigo2.Text == "")
                    {
                        MessageBox.Show("Por favor, especifique el Nombre del Testigo 2", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;

                    }
                    ActualizarFirmas();
                }
            }
        }

        private void cmdRevertir_Click(object sender, RoutedEventArgs e)
        {
            DesactivarControles();
            opcion = 0;
            txbAutorizacion.Text = "Revertir proceso de escritura";
            rbEnvioCertificacion.Content = "Envio a Certificación";
            rbEnvioFirmasInternas.Content = "Envio a Firmas Internas";
            rbEnvioFirmasDirJur.Content = "Envio a Firmas Dirección Juridico";
            rbEnvioFirmasDG.Content = "Envio a Firmas Dirección General";
            rbEnvioSelloFirma.Content = "Envio a Sello y Firma";
            rbEnvioRegistro.Content = "Envio a Registro Público";
            
            revertir = true;
            completar = false;
            firmas = false;
            cmdRevertir.IsEnabled = false;
            cmdCompletar.IsEnabled = true;
            gboxPuntos.IsEnabled = false;            
            txtContrato.IsEnabled = true;
            txtContrato.Focus();
            gridRevertirCompletar.Visibility = Visibility.Visible;
            gridFirmasEscritura.Visibility = Visibility.Hidden;
            rbVoBoJuridico.Visibility = Visibility.Visible;
        }

        private void cmdCompletar_Click(object sender, RoutedEventArgs e)
        {
            DesactivarControles();
            opcion = 0;
            rbVoBoJuridico.Visibility = Visibility.Hidden;
            txbAutorizacion.Text = "Completar proceso de escritura";
            rbEnvioCertificacion.Content = "Recepcion de Certificación";
            rbEnvioFirmasInternas.Content = "Recepcion de Firmas Internas";
            rbEnvioFirmasDirJur.Content = "Recepcion a Firmas Dirección Juridico";
            rbEnvioFirmasDG.Content = "Recepcion de Firmas Dirección General";
            rbEnvioSelloFirma.Content = "Recepcion de Sello y Firma";
            rbEnvioRegistro.Content = "Recepcion de Registro Público";            
            cmdRevertir.IsEnabled = true;
            cmdCompletar.IsEnabled = false;
            revertir = false;
            completar = true;
            firmas = false;
            gboxPuntos.IsEnabled = false;            
            txtContrato.IsEnabled = true;
            txtContrato.Focus();
            gridRevertirCompletar.Visibility = Visibility.Visible;
             gridFirmasEscritura.Visibility = Visibility.Hidden;
            
        }

        private void cmdSalir_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
    
        }

        private void cmd_Cancelar_Click(object sender, RoutedEventArgs e)
        {
            
            revertir = false;
            completar = false;
            firmas = false;
            cmdRevertir.IsEnabled = true;
            cmdCompletar.IsEnabled = true;
            txtContrato.Text = "";
            txtContrato.IsEnabled = false;
            DesactivarControles();
            txbAutorizacion.Text = "Autorizacion especial";


        }

        private void rbEnvioCertificacion_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 1;
        }

        private void rbEnvioFirmasInternas_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 2;
        }

        private void rbEnvioFirmasDirJur_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 3;
        }

        private void rbEnvioFirmasDG_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 4;
        }

        private void rbEnvioSelloFirma_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 5;
        }

        private void rbEnvioRegistro_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 6;
        }

        private void rbEnvioReimpresion_Checked(object sender, RoutedEventArgs e)
        {
            opcion = 7;
            gboxFecha.Visibility = Visibility.Visible;
        }

        private void chkReimpresion_Checked(object sender, RoutedEventArgs e)
        {
            gboxFecha.Visibility = Visibility.Visible;
            
        }

        private void chkReimpresion_Unchecked(object sender, RoutedEventArgs e)
        {
            gboxFecha.Visibility = Visibility.Hidden;
        }

        private void cmdFirmas_Click(object sender, RoutedEventArgs e)
        {   
            gridFirmasEscritura.Visibility = Visibility.Visible;
            gridRevertirCompletar.Visibility = Visibility.Hidden;
            txbAutorizacion.Text = "Firmas Escritura";
            cargarFirmas();
            revertir = false;
            completar = false;
            firmas = true;
        }

        //public void cargarDirector()
        //{
        //    DataSet ds = new DataSet();
        //    SqlConnection con = new SqlConnection();
        //    SqlCommand cmd = new SqlCommand();
        //    SqlDataAdapter ad = new SqlDataAdapter();
        //    con.ConnectionString = cadenaConexion;
        //    cmd = new SqlCommand("SELECT  NomDirJuridico,IdIdPersonalidadJuridica FROM CatalogoPersonalidadJuridica ORDER BY OrdenVisual ASC", con);
        //    SqlDataAdapter sqlDa = new SqlDataAdapter();
        //    sqlDa.SelectCommand = cmd;
        //    sqlDa.Fill(ds);
        //    cboxDirector.ItemsSource = ds.Tables[0].DefaultView;
            
        //    cboxDirector.DisplayMemberPath = "NomDirJuridico";
        //    cboxDirector.SelectedValuePath = "IdPersonalidadJuridica";
           

        //}
        public void llenacboxDirector()
        {
            /*objeto de conexión*/
            SqlConnection conexion = new SqlConnection();
            /*establecemos la cadena de conexión*/
            conexion.ConnectionString = cadenaConexion;
            /*creamos un objeto de dataset*/
            DataSet ds = new DataSet();
            /*creamos un objeto adaptador indicando la consulta en transact sql y el objeto de conexión*/
            SqlDataAdapter da = new SqlDataAdapter("SELECT  NomDirJuridico,IdPersonalidadJuridica FROM CatalogoPersonalidadJuridica ORDER BY OrdenVisual ASC", conexion);
            /*indicamos al adaptador que se llene usando el dataset con la tabla Alumno*/
            da.Fill(ds, "Alumno");
            /*indicamos al combobox que como fuente de  sus elementos tome al dataset especificando la tabla Alumno*/
            cboxDirector.ItemsSource = ds.Tables["Alumno"].DefaultView;
            /*ahora indicamos que despliegue al usuario el campo Matricula de la tabla Alumno, debemos convertir el valor que obtiene en cadena*/
            cboxDirector.DisplayMemberPath = ds.Tables["Alumno"].Columns["NomDirJuridico"].ToString();
            /*indicamos el valor real, el cual será el ID_Alumno d ela misma tabla Alumno, también convertimos a cadena*/
            cboxDirector.SelectedValuePath = ds.Tables["Alumno"].Columns["NomDirJuridico"].ToString();
            
        }
        public void cargarFirmas()
        {
            try
            {
                ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();

                SqlConnection con = new SqlConnection();
                ClsConfiguracion.Cargar_Datos();
                con.ConnectionString = ClsConfiguracion.Cadena_conexion;
                SqlDataAdapter ad = new SqlDataAdapter();
                SqlCommand cmd = new SqlCommand();
                string str = "select  top(1)  DirectorJuridico, Gestor,Testigo1,Testigo2,PersonalidadJuridica ";               
                str = str + " FROM  version";
                cmd.CommandText = str;
                ad.SelectCommand = cmd;
                //  con.ConnectionString = connection;
                cmd.Connection = con;
                cmd.CommandTimeout = 0;

                DataSet ds = new DataSet();
                ad.Fill(ds);             
                             
                System.Data.DataRowView renglon;
                  
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        listviewEscrituras.ItemsSource = ds.Tables[0].DefaultView;
                        con.Close();
                        renglon = (System.Data.DataRowView)listviewEscrituras.Items[0];
                        txtDirectorJuridico.Text = renglon.Row.ItemArray[0].ToString();
                        txtGestor.Text = renglon.Row.ItemArray[1].ToString();
                        txtTestigo1.Text = renglon.Row.ItemArray[2].ToString();
                        txtTestigo2.Text = renglon.Row.ItemArray[3].ToString();
                        txtPersonalidadJuridico.Text = renglon.Row.ItemArray[4].ToString();
                        
                    }
                    else
                    {
                        txtDirectorJuridico .Text= "";
                        txtGestor.Text = "";
                        txtTestigo1.Text = "";
                        txtTestigo2.Text = "";
                       
                    }

            }
            catch (System.Exception ex)
            {

                MessageBox.Show(ex.ToString());

            }
           

        }
        


        void ActualizarFirmas()
        {
            SqlCommand cmd = new SqlCommand();

            string str;
            ClassConfiguracion ClsConfiguracion = new ClassConfiguracion();
            ClsConfiguracion.Cargar_Datos();

            //se intenta una conexion
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ClsConfiguracion.Cadena_conexion;
            cmd.Connection = con;
            con.Open();
            str = "update  Version set  DirectorJuridico='" + txtDirectorJuridico.Text + "', Gestor='" + txtGestor.Text + "', Testigo1='" + txtTestigo1.Text + "', Testigo2='" + txtTestigo2.Text + "', PersonalidadJuridica='" + txtPersonalidadJuridico.Text + "'";
           
            

           

            cmd.CommandText = str;


                if (cmd.ExecuteNonQuery() == 1)
                {
                    con.Close();
                    MessageBox.Show("Firmas actualizadas con exito!!","Aviso",MessageBoxButton.OK,MessageBoxImage.Information);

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
                        str = "Insert into  LogOperaciones(Enviar ,FechaCaptura  ,FechaEnvio ,idEmpleado ,Modulo_Pantalla ,Tabla ,Identificador, Accion ,Observaciones) values ( 1,'" + DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + "',NULL, " + clave_empleado + ",'wAutorizaciónEspecial','Varias','" + "-" + "','Modificación de firmas de escritura', '"+txtDirectorJuridico.Text+","+txtGestor.Text+","+txtTestigo1.Text+","+txtTestigo2.Text+","+txtPersonalidadJuridico.Text+"')";
                        cmd.CommandText = str;
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                    catch { }
                   // DesactivarControles();
                    revertir = false;
                    completar = false;
                    cmdRevertir.IsEnabled = true;
                    cmdCompletar.IsEnabled = true;
                    txtContrato.Text = "";
                    txtContrato.IsEnabled = false;
                    DesactivarControles();
                    txbAutorizacion.Text = "Autorizacion especial";
                    gridRevertirCompletar.Visibility = Visibility.Visible;
                    gridFirmasEscritura.Visibility = Visibility.Hidden;
                }

           // }
            else
            {
             MessageBox.Show(" No fue posible completar el proceso de escritura");
            }
        }

        private void cboxDirector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                idDirector = cboxDirector.SelectedValue.ToString();
                txtDirJuridicoReimpresion.Text = idDirector;
                  cargarTxt();
            }
            catch { }
           
           
        }
      public void cargarTxt()
      {
          string str;
         
          
          SqlConnection con = new SqlConnection();
          SqlCommand cmd = new SqlCommand();
          con.ConnectionString = cadenaConexion;
          cmd.Connection = con;
          //// se verifica la fecha de nacimiento del solicitante, si es correcto el dato

         // str = "select PersonalidadJuridica from CatalogoPersonalidadJuridica Where IdPersonalidadJuridica=" + Convert.ToInt32(idDirector);
          str = "select PersonalidadJuridica from CatalogoPersonalidadJuridica Where NomDirJuridico like'%" + idDirector + "%'";
          cmd.CommandText = str;

          con.Open();
          try
          {
              txtPerDirJuridicoReimpresion.Text = System.Convert.ToString(cmd.ExecuteScalar());
          }
          catch
          {
              txtPerDirJuridicoReimpresion.Text = "0";
          }
          con.Close();
            
            
         
            //cboxColonia.SelectedIndex = 0;
        
        }

      private void rbMarcarComoImpresa_Checked(object sender, RoutedEventArgs e)
      {
          opcion = 8;
      }

      private void Permisos()
      {
          

          int clave_permiso;

          //para determinar el grupo de privilegios que tiene el usuario

          SqlConnection con = new SqlConnection();

          SqlCommand cmd = new SqlCommand();

          SqlDataReader lectura;

          String str;
          str = "SELECT  idactividad from privilegios where idpersonal = " + clave_empleado + " and IdEstatus=0";

          cmd.CommandText = str;

          con.ConnectionString = cadenaConexion;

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




                  switch (clave_permiso)
                  {
                      case 66:
                          //cmd_Imprimir.IsEnabled = true;
                          permiso_imprimir = true;
                          break;
                 
                 
                      case 78:
                          //cmd_Imprimir.IsEnabled = true;
                          permiso_reimprimir = true;
                          break;

                    

                          break;
                      default:
                          break;

                  }

              }
              else
              {
                  continuar = false;
                  break;
              }
          }

          con.Close();






      }

      private void rbVoBoJuridico_Checked(object sender, RoutedEventArgs e)
      {
          opcion = 9;
      }

      

     
    }
}
