using SatDeploy.Data;
using SatDeploy.Build;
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

namespace SatDeploy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DeployData _data;

        public MainWindow()
        {
            InitializeComponent();

            _data = DeployData.Instance;

            this.DataContext = _data;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            _data.Save();
        }

        private void ApplicationDisplay_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ApplicationDisplay? s = sender as ApplicationDisplay;
            if (s != null)
            {
                _data.SelectedApplication = s.Application;
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            _data.Configuration.Refresh();
        }

        private void ComputerDisplay_DeleteClick(object sender, RoutedEventArgs e)
        {
            var c = (sender as ComputerDisplay);
            if (c != null)
                _data.Configuration.removeComputer(c.Computer);
        }

        private void ApplicationDisplay_DeleteClick(object sender, RoutedEventArgs e)
        {
            var c = (sender as ApplicationDisplay);
            if (c != null)
                _data.Configuration.removeApplication(c.Application);
        }
        private void LibraryDisplay_DeleteClick(object sender, RoutedEventArgs e)
        {
            var c = (sender as LibraryDisplay);
            if (c != null)
                _data.Configuration.removeLibrary(c.Library);
        }

        private void Deploy_Click(object sender, RoutedEventArgs e)
        {
            List<Computer> deployList = new List<Computer>();
            foreach (Computer comp in _data.Configuration.Computers) {
                ContentPresenter contentPresenter = (ContentPresenter)(icComputerDisplays.ItemContainerGenerator.ContainerFromItem(comp));
                ComputerDisplay compD = (ComputerDisplay)contentPresenter.ContentTemplate.FindName("cd", contentPresenter);

                if (compD.Deploy) deployList.Add(comp);
            }

            _data.BuildAndDeploy(deployList);
        }
        private void Build_Click(object sender, RoutedEventArgs e)
        {
            Builder.Build(_data.Configuration);
        }
    }
}