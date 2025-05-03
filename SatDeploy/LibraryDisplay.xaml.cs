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

        public static readonly DependencyProperty TopRowHeightProperty =
        DependencyProperty.Register(
        "TopRowHeight", typeof(int),
        typeof(LibraryDisplay)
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
        typeof(LibraryDisplay)
        );
        public int InfoRowHeight
        {
            get { return (int)GetValue(InfoRowHeightProperty); }
            set
            {
                SetValue(InfoRowHeightProperty, value);
            }
        }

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

        private static readonly DependencyProperty EditModeProperty =
        DependencyProperty.Register(
        "EditMode", typeof(bool),
        typeof(LibraryDisplay), new PropertyMetadata(false)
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
        typeof(LibraryDisplay)
        );
        public string EditedName
        {
            get { return (string)GetValue(EditedNameProperty); }
            set
            {
                SetValue(EditedNameProperty, value);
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

        private void Label_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.EditedName = Library.Name;
            this.EditMode = true;
            this.tbName.Focus();
            this.tbName.CaretIndex = this.tbName.Text.Length;
        }

        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox s = sender as TextBox;
            if (s != null)
            {
                if (e.Key == Key.Enter) {
                    this.Library.Name = s.Text;
                    this.EditMode = false;
                    e.Handled = true;
                }
                else if (e.Key == Key.Escape)
                {
                    this.EditMode=false;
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
    }
}
