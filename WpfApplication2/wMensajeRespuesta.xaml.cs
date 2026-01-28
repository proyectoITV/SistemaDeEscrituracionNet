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
using System.Windows.Shapes;

namespace WpfApplication2
{
    /// <summary>
    /// Lógica de interacción para wMensajeRespuesta.xaml
    /// </summary>
    public partial class wMensajeRespuesta : Window
    {
        // Propiedad para obtener el texto desde fuera
        public string Respuesta { get; private set; }

        public wMensajeRespuesta(string pregunta)
        {
            InitializeComponent();
            lblPregunta.Text = pregunta;
            txtRespuesta.Focus();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            Respuesta = txtRespuesta.Text;
            this.DialogResult = true; // Cierra la ventana y devuelve un resultado positivo
        }
    }
}
