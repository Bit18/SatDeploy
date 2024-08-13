using SatDeploy.Data;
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

namespace SatDeploy
{
    /// <summary>
    /// Interaction logic for ApplicationDisplay.xaml
    /// </summary>
    public partial class ApplicationDisplay : UserControl
    {
        public event RoutedEventHandler DeleteClick;

        public static readonly DependencyProperty ApplicationProperty =
        DependencyProperty.Register(
        "Application", typeof(Appl),
        typeof(ApplicationDisplay)
        );
        public Appl Application
        {
            get { return (Appl)GetValue(ApplicationProperty); }
            set
            {
                SetValue(ApplicationProperty, value);
            }
        }

        public ApplicationDisplay()
        {
            InitializeComponent();

            LayoutRoot.DataContext = this;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DeleteClick != null)
            {
                DeleteClick(this, new RoutedEventArgs());
            }
        }
    }
}
