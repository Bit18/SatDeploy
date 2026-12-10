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
using System.Diagnostics;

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
            Process[] pname = Process.GetProcessesByName("FactoryGameSteam");
            bool deploy = true;
            if (pname.Length == 0)
            {
                var result = MessageBox.Show("Satisfactory is not running! Deploy anyway?", "Deploy anyway?", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.No)
                {
                    deploy = false;
                }
            }

            if (deploy)
            {
                Cursor c = this.Cursor;
                this.Cursor = Cursors.Wait;
                this.IsEnabled = false;

                List<Computer> deployList = _data.Configuration.Computers.Where(x => x.Selected == true).ToList();

                int hiddenDeploy = 0;
                foreach (Computer computer in deployList)
                {
                    if (_data.Configuration.ComputerView .Contains(computer))
                    {
                        hiddenDeploy++;
                    }
                }

                _data.BuildAndDeploy(deployList);

                this.IsEnabled = true;
                this.Cursor = c;
            }
        }
        private void Build_Click(object sender, RoutedEventArgs e)
        {
            Builder.Build(_data.Configuration);
        }

        private void clearFilterBtn_Click(object sender, RoutedEventArgs e)
        {
            applicationFilterCb.SelectedItem = null;
            descriptionFilterTb.Text = string.Empty;
        }

        private void applicationFilterCb_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            applicationFilterCb.SelectedItem = null;
        }

        private void descriptionFilterTb_GotFocus(object sender, RoutedEventArgs e)
        {
            (sender as TextBox).SelectAll();
        }

        private void toggleAllBtn_Click(object sender, RoutedEventArgs e)
        {
            List<Computer> selected = _data.Configuration.Computers.Where(x => x.Selected).ToList();
            bool select = selected.Count == 0;
            List<Computer> targets = select
                ? _data.Configuration.ComputerView.Cast<Computer>().ToList()
                : selected;
            foreach (Computer c in targets)
            {
                c.Selected = select;
            }
        }
    }
}