using System.ComponentModel;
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

namespace tryout
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private Profile UserProfile {  get; set; }
        public MainWindow()
        {
            InitializeComponent();
            UserProfile = new Profile();
            DataContext = UserProfile;
        }
        private void Save(object sender, RoutedEventArgs e)
        {
            string country = "";

            if (UserProfile.Country is ComboBoxItem selectedCountry)
            {
                country = selectedCountry.Content.ToString();
            }

            MessageBox.Show(
                $"Name: {UserProfile.Name}\n" +
                $"Age: {UserProfile.Age}\n" +
                $"Country: {country}\n" +
                $"Student: {UserProfile.IsStudent}",
                "Profile data",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

        }
       
        private void Clear(object sender, RoutedEventArgs e)
        {
            UserProfile.Name = "";
            UserProfile.Age = "";
            UserProfile.Country = null;
            UserProfile.IsStudent = false;
            
        }
    }
}