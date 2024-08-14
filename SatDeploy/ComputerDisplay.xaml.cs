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

        public static readonly DependencyProperty DeployProperty =
        DependencyProperty.Register(
        "Deploy", typeof(bool),
        typeof(ComputerDisplay)
        );
        public bool Deploy
        {
            get { return (bool)GetValue(DeployProperty); }
            set
            {
                SetValue(DeployProperty, value);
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
    }
}
