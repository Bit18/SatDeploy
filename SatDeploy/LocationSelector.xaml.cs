using Microsoft.Win32;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
    /// Interaction logic for LocationSelector.xaml
    /// </summary>
    public partial class LocationSelector : UserControl
    {
        public static readonly DependencyProperty LabelTextProperty =
        DependencyProperty.Register(
        "LabelText", typeof(string),
        typeof(LocationSelector)
        );
        public string LabelText
        {
            get { return (string)GetValue(LabelTextProperty); }
            set
            {
                SetValue(LabelTextProperty, value);
            }
        }

        public static readonly DependencyProperty LabelWidthProperty =
        DependencyProperty.Register(
        "LabelWidth", typeof(int),
        typeof(LocationSelector)
        );
        public int LabelWidth
        {
            get { return (int)GetValue(LabelWidthProperty); }
            set
            {
                SetValue(LabelWidthProperty, value);
            }
        }

        public static readonly DependencyProperty TargetPathProperty =
        DependencyProperty.Register(
        "TargetPath", typeof(string),
        typeof(LocationSelector)
        );
        public string TargetPath
        {
            get { return (string)GetValue(TargetPathProperty); }
            set
            {
                SetValue(TargetPathProperty, value);
            }
        }

        public LocationSelector()
        {
            InitializeComponent();

            LayoutRoot.DataContext = this;
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog folderDialog = new OpenFolderDialog()
            {
                Multiselect = false,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\FactoryGame\\Saved\\SaveGames",
                Title = "Select " + LabelText.TrimEnd(':')
            };
            if (folderDialog.ShowDialog() == true)
            {
                TargetPath = folderDialog.FolderName;
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            if (TargetPath != null) Process.Start("explorer.exe", TargetPath);
        }
    }
}
