using Recepty;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Recipeapp
{
    /// <summary>
    /// Логика взаимодействия для add_book.xaml
    /// </summary>
    public partial class add_book : Window
    {
        MyDbContext database = new MyDbContext();
        List<int> times = new List<int>()
        {
            1,5,10,15
        };
        public add_book()
        {
            InitializeComponent();
            timecook.ItemsSource = times;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var recipe = new Recipe(){ Title = titletext.Text, Description = desctext.Text, CategoruId = 1, Cooktimeminutes = timecook.SelectedIndex, difficulty = 0, Createdat = DateTime.UnixEpoch, Ingredients = null };
            database.recipes.Add(recipe);
            database.SaveChanges();
        }
    }
}
