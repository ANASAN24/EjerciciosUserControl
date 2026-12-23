using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EjerciciosUserControl.Controls
{
    /// <summary>
    /// Lógica de interacción para ColorLabel.xaml
    /// </summary>
    public partial class ColorLabel : UserControl
    {
        public ColorLabel()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register("Texto", typeof(string), typeof(ColorLabel),
                new PropertyMetadata("Etiqueta"));

        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        public static readonly DependencyProperty ColorDeFondoProperty =
            DependencyProperty.Register("ColorDeFondo", typeof(SolidColorBrush), typeof(ColorLabel),
                new PropertyMetadata(Brushes.Gray));

        public SolidColorBrush ColorDeFondo
        {
            get { return (SolidColorBrush)GetValue(ColorDeFondoProperty); }
            set { SetValue(ColorDeFondoProperty, value); }
        }
    }
}
