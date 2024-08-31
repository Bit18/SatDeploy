using SatDeploy.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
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


        public static readonly DependencyProperty LibrariesListProperty =
        DependencyProperty.Register(
        "LibrariesList", typeof(ReadOnlyObservableCollection<Library>),
        typeof(ApplicationDisplay)
        );
        public ReadOnlyObservableCollection<Library> LibrariesList
        {
            get { return (ReadOnlyObservableCollection<Library>)GetValue(LibrariesListProperty); }
            set
            {
                SetValue(LibrariesListProperty, value);
            }
        }

        public static readonly DependencyProperty TopRowHeightProperty =
        DependencyProperty.Register(
        "TopRowHeight", typeof(int),
        typeof(ApplicationDisplay)
        );
        public int TopRowHeight
        {
            get { return (int)GetValue(TopRowHeightProperty); }
            set
            {
                SetValue(TopRowHeightProperty, value);
            }
        }
        public static readonly DependencyProperty InfoRowHeightProperty =
        DependencyProperty.Register(
        "InfoRowHeight", typeof(int),
        typeof(ApplicationDisplay)
        );
        public int InfoRowHeight
        {
            get { return (int)GetValue(InfoRowHeightProperty); }
            set
            {
                SetValue(InfoRowHeightProperty, value);
            }
        }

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

        private static readonly DependencyProperty EditModeProperty =
        DependencyProperty.Register(
        "EditMode", typeof(bool),
        typeof(ApplicationDisplay), new PropertyMetadata(false)
        );
        public bool EditMode
        {
            get { return (bool)GetValue(EditModeProperty); }
            set
            {
                SetValue(EditModeProperty, value);
            }
        }

        private static readonly DependencyProperty EditedNameProperty =
        DependencyProperty.Register(
        "EditedName", typeof(string),
        typeof(ApplicationDisplay)
        );
        public string EditedName
        {
            get { return (string)GetValue(EditedNameProperty); }
            set
            {
                SetValue(EditedNameProperty, value);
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
        private void Label_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.EditedName = Application.Name;
            this.EditMode = true;
            this.tbName.Focus();
            this.tbName.CaretIndex = this.tbName.Text.Length;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox s = sender as TextBox;
            if (s != null)
            {
                if (e.Key == Key.Enter)
                {
                    this.Application.Name = s.Text;
                    this.EditMode = false;
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    this.EditMode = false;
                    e.Handled = true;
                }
            }
        }

        private void tbName_LostFocus(object sender, RoutedEventArgs e)
        {
            this.EditMode = false;
        }

        private void LayoutRoot_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (infoRowDefinition.Height.Value == 0) infoRowDefinition.Height = new GridLength(InfoRowHeight);
            else infoRowDefinition.Height = new GridLength(0);
        }




        //private bool _loadingApp = false;
        //static void Application_PropertyChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
        //{
        //    var uc = (ApplicationDisplay)o;
        //    var app = (Appl)(e.NewValue);
        //    if (app != null)
        //    {
        //        uc.lbLibraries.Visibility = Visibility.Visible;
        //        uc._loadingApp = true;

        //        foreach (var item in uc.lbLibraries.Items)
        //        {
        //            ListBoxItem a = (ListBoxItem)(uc.lbLibraries.ItemContainerGenerator.ContainerFromItem(item));
        //            ContentPresenter contentPresenter = uc.FindVisualChild<ContentPresenter>(a);
        //            CheckBox cb = (CheckBox)contentPresenter.ContentTemplate.FindName("checkBox", contentPresenter);

        //            if (app.Libraries.Count(x => x == item) == 0)
        //                cb.IsChecked = false;
        //            else
        //                cb.IsChecked = true;
        //        }
        //        uc._loadingApp = false;
        //    }
        //    else
        //    {
        //        uc.lbLibraries.Visibility = Visibility.Hidden;
        //    }
        //}
        //private childItem FindVisualChild<childItem>(DependencyObject obj) where childItem : DependencyObject
        //{
        //    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
        //    {
        //        DependencyObject child = VisualTreeHelper.GetChild(obj, i);
        //        if (child != null && child is childItem)
        //        {
        //            return (childItem)child;
        //        }
        //        else
        //        {
        //            childItem childOfChild = FindVisualChild<childItem>(child);
        //            if (childOfChild != null)
        //                return childOfChild;
        //        }
        //    }
        //    return null;
        //}

        //private void CheckBox_Checked(object sender, RoutedEventArgs e)
        //{
        //    var c = sender as CheckBox;
        //    if (c != null && _loadingApp == false)
        //    {
        //        var con = c.DataContext as Library;
        //        if (con != null) Application.addLibrary(con);
        //    }
        //}

        //private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        //{
        //    var c = sender as CheckBox;
        //    if (c != null && _loadingApp == false)
        //    {
        //        var con = c.DataContext as Library;
        //        if (con != null) Application.removeLibrary(con);
        //    }
        //}
    }
    public class CheckedProxy
    {
        public Appl app { get; set; }
        public Library lib { get; set; }

        public bool IsChecked
        {
            get { return app.Libraries.Contains(lib); }
            set { 
                if (value == true) app.addLibrary(lib); 
                else  app.removeLibrary(lib);
            }
        }
        public string Name
        {
            get { return lib.Name; }
        }
    }
    public class CBtoAppLibrariesConverter : IMultiValueConverter
    {
        public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        {
            Appl a = value[0] as Appl;
            Library l = value[1] as Library;

            return new CheckedProxy { app = a, lib = l };
        }

        public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
        {
            return new object[] { Binding.DoNothing, Binding.DoNothing };
        }
    }
}
