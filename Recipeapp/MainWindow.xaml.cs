using Recepty;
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

namespace Recipeapp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MyDbContext database=new MyDbContext();
        public MainWindow()
        {
            InitializeComponent();
            Start();
        }
        public void Start()
        {
            Listandrecipes.ItemsSource=database.recipes.ToList();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_open(object sender, RoutedEventArgs e)
        {

        }

        private void Button_add(object sender, RoutedEventArgs e)
        {
            var window = new add_book();
            Application.Current.MainWindow.Close();
            Application.Current.MainWindow = window;
            Application.Current.MainWindow.Show();
        }

        private void Button_change(object sender, RoutedEventArgs e)
        {

        }

        private void Button_delete(object sender, RoutedEventArgs e)
        {
            Recipe selectedRecipe = (Recipe)Listandrecipes.SelectedItem ;

            if (selectedRecipe != null)
            {
                database.recipes.Remove(selectedRecipe);
                database.SaveChanges();
                Listandrecipes.ItemsSource = database.recipes.ToList();
            }
        }
    }
}