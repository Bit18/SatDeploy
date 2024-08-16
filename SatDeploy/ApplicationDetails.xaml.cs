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
using System.Windows.Threading;

namespace SatDeploy
{
    /// <summary>
    /// Interaction logic for ApplicationDetails.xaml
    /// </summary>
    public partial class ApplicationDetails : UserControl
    {

        public static readonly DependencyProperty LibrariesListProperty =
        DependencyProperty.Register(
        "LibrariesList", typeof(ReadOnlyObservableCollection<Library>),
        typeof(ApplicationDetails)
        );
        public ReadOnlyObservableCollection<Library> LibrariesList
        {
            get { return (ReadOnlyObservableCollection<Library>)GetValue(LibrariesListProperty); }
            set
            {
                SetValue(LibrariesListProperty, value);
            }        
        }


        public static readonly DependencyProperty ApplicationItemProperty =
        DependencyProperty.Register(
        "Application", typeof(Appl),
        typeof(ApplicationDetails), new PropertyMetadata(Application_PropertyChanged)
        );
        public Appl Application
        {
            get { return (Appl)GetValue(ApplicationItemProperty); }
            set
            {
                SetValue(ApplicationItemProperty, value);
            }
        }
        public ApplicationDetails()
        {
            InitializeComponent();

            LayoutRoot.DataContext = this;
        }

        private bool _loadingApp = false;
        static void Application_PropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            var uc = (ApplicationDetails)o;
            var app = (Appl)(e.NewValue);
            if (app != null)
            {
                uc.lbLibraries.Visibility = Visibility.Visible;
                uc._loadingApp = true;

                foreach (var item in uc.lbLibraries.Items)
                {
                    ListBoxItem a = (ListBoxItem)(uc.lbLibraries.ItemContainerGenerator.ContainerFromItem(item));
                    ContentPresenter contentPresenter = uc.FindVisualChild<ContentPresenter>(a);
                    CheckBox cb = (CheckBox)contentPresenter.ContentTemplate.FindName("checkBox", contentPresenter);

                    if (app.Libraries.Count(x => x == item) == 0)
                        cb.IsChecked = false;
                    else
                        cb.IsChecked = true;
                }
                uc._loadingApp = false;
            }
            else
            {
                uc.lbLibraries.Visibility = Visibility.Hidden;
            }
        }
        private childItem FindVisualChild<childItem>(DependencyObject obj) where childItem : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is childItem)
                {
                    return (childItem)child;
                }
                else
                {
                    childItem childOfChild = FindVisualChild<childItem>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            var c = sender as CheckBox;
            if (c != null && _loadingApp == false)
            {
                var con = c.DataContext as Library;
                if (con != null) Application.addLibrary(con);
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            var c = sender as CheckBox;
            if (c != null && _loadingApp == false)
            {
                var con = c.DataContext as Library;
                if (con != null) Application.removeLibrary(con);
            }
        }
    }
}
