using SatDeploy.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for Computer.xaml
    /// </summary>
    public partial class ComputerDisplay : UserControl
    {
        public event RoutedEventHandler DeleteClick;


        public static readonly DependencyProperty InputRowHeightProperty =
        DependencyProperty.Register(
        "InputRowHeight", typeof(int),
        typeof(ComputerDisplay)
        );
        public int InputRowHeight
        {
            get { return (int)GetValue(InputRowHeightProperty); }
            set
            {
                SetValue(InputRowHeightProperty, value);
            }
        }
        public static readonly DependencyProperty InfoRowHeightProperty =
        DependencyProperty.Register(
        "InfoRowHeight", typeof(int),
        typeof(ComputerDisplay)
        );
        public int InfoRowHeight
        {
            get { return (int)GetValue(InfoRowHeightProperty); }
            set
            {
                SetValue(InfoRowHeightProperty, value);
            }
        }

        public static readonly DependencyProperty ComputerProperty =
        DependencyProperty.Register(
        "Computer", typeof(Computer),
        typeof(ComputerDisplay)
        );
        public Computer Computer
        {
            get { return (Computer)GetValue(ComputerProperty); }
            set
            {
                SetValue(ComputerProperty, value);
            }
        }

        public static readonly DependencyProperty ApplicationListProperty =
        DependencyProperty.Register(
        "ApplicationList", typeof(ReadOnlyObservableCollection<Appl>),
        typeof(ComputerDisplay)
        );
        public ReadOnlyObservableCollection<Appl> ApplicationList
        {
            get { return (ReadOnlyObservableCollection<Appl>)GetValue(ApplicationListProperty); }
            set
            {
                SetValue(ApplicationListProperty, value);
            }
        }

        public ComputerDisplay()
        {
            InitializeComponent();

            LayoutRoot.DataContext = this;
        }

        private void ComboBox_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            ComboBox? s = sender as ComboBox;
            if (s is not null) s.SelectedValue = null;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DeleteClick != null)
            {
                DeleteClick(this, new RoutedEventArgs());
            }
        }

        private void lblId_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (infoRowDefinition.Height.Value == 0) infoRowDefinition.Height = new GridLength(InfoRowHeight);
            else infoRowDefinition.Height = new GridLength(0);
        }
    }
}
