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
    /// Interaction logic for LibraryDisplay.xaml
    /// </summary>
    public partial class LibraryDisplay : UserControl
    {
        public event RoutedEventHandler DeleteClick;

        public static readonly DependencyProperty LibraryProperty =
        DependencyProperty.Register(
        "Library", typeof(Library),
        typeof(LibraryDisplay)
        );
        public Library Library
        {
            get { return (Library)GetValue(LibraryProperty); }
            set
            {
                SetValue(LibraryProperty, value);
            }
        }
        public LibraryDisplay()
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
