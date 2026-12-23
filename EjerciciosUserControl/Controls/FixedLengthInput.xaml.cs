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
    /// Lógica de interacción para FixedLengthInput.xaml
    /// </summary>
    public partial class FixedLengthInput : UserControl
    {
        public FixedLengthInput()
        {
            InitializeComponent();
        }
        public static readonly DependencyProperty ValorProperty =
                    DependencyProperty.Register("Valor", typeof(string), typeof(FixedLengthInput),
                        new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string Valor
        {
            get { return (string)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        public static readonly DependencyProperty LongitudMáximaProperty =
            DependencyProperty.Register("LongitudMáxima", typeof(int), typeof(FixedLengthInput),
                new PropertyMetadata(0));

        public int LongitudMáxima
        {
            get { return (int)GetValue(LongitudMáximaProperty); }
            set { SetValue(LongitudMáximaProperty, value); }
        }

        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.Register("Placeholder", typeof(string), typeof(FixedLengthInput),
                new PropertyMetadata(""));

        public string Placeholder
        {
            get { return (string)GetValue(PlaceholderProperty); }
            set { SetValue(PlaceholderProperty, value); }
        }
    }
}
