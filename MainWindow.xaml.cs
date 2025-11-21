using System.Diagnostics.Metrics;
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

namespace Clicker_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int _countar = 0;
        public MainWindow()
        {
            InitializeComponent();
            UpdateCounterText();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            _countar++;
            UpdateCounterText();
        }
        private void Button_Reset(object sender , RoutedEventArgs e)
        {
            _countar = 0;
            UpdateCounterText();
        }
        private void UpdateCounterText()
        {
            ConterText.Text = $"счетчик  {_countar}";
        }
    }
}