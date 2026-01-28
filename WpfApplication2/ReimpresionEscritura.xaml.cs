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
    /// Lógica de interacción para ReimpresionEscritura.xaml
    /// </summary>
    public partial class ReimpresionEscritura : Window
    {
        public ReimpresionEscritura()
        {
            InitializeComponent();
        }

        private void cmd_Imprimir_Click(object sender, RoutedEventArgs e)
        {
            string f = "";
            string c;
            int i;
            if (rbPaginas.IsChecked == true)
            {
                if (txtPaginas.Text == "")
                {
                    MessageBox.Show("Especifique las paginas a imprimir", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            if (txtPaginas.Text.Length == 1)
            {
                ((Impresion)this.Owner).from = txtPaginas.Text.ToString();
                ((Impresion)this.Owner).to = txtPaginas.Text.ToString();
            }
            else
            {
                for (i = 0; i < txtPaginas.Text.Length; i++)
                {
                    c = txtPaginas.Text.Substring(i, 1);
                    if (c == "-")
                    {
                        ((Impresion)this.Owner).from = txtPaginas.Text.Substring(0, i).ToString();
                        f = txtPaginas.Text.Substring(1, txtPaginas.Text.Length - 1).ToString();

                    }
                }
                ((Impresion)this.Owner).to = f.Trim('-');
            }
            
            ((Impresion)this.Owner).copies = txtCopias.Text;
            
            this.Owner.Visibility = Visibility.Visible;
            ((Impresion)this.Owner).Reimprimir();
            this.Close();
        }
      

        private void rbTodo_Checked(object sender, RoutedEventArgs e)
        {
            if (rbTodo.IsChecked == true)
            {
                txtPaginas.IsEnabled = false; 
                rbPaginas.IsChecked = false;
                ((Impresion)this.Owner).range = Microsoft.Office.Interop.Word.WdPrintOutRange.wdPrintAllDocument;
            }

        }

        private void rbPaginas_Checked(object sender, RoutedEventArgs e)
        {
            if (rbPaginas.IsChecked == true)
            { rbTodo.IsChecked = false;
            txtPaginas.IsEnabled = true;
            }

        }

        private void cmdCancelar_Click(object sender, RoutedEventArgs e)
        {
            
            this.Owner.Visibility = Visibility.Visible;
            this.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

       
    }
}
