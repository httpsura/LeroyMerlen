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
using LuruaSh.Models;
using LuruaSh.Pages;

namespace LuruaSh.Pages
{
    public partial class FurniturePage : Page
    {
        LeroyMerlinKruchDBEntities db = new LeroyMerlinKruchDBEntities();

        public FurniturePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            db = new LeroyMerlinKruchDBEntities();
            DgFurniture.ItemsSource = db.Furnitures.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPage(null));
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var item = DgFurniture.SelectedItem as Furnitures;
            if (item != null)
            {
                NavigationService.Navigate(new AddEditPage(item));
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = DgFurniture.SelectedItem as Furnitures;
            if (item != null)
            {
                db.Furnitures.Remove(item);
                db.SaveChanges();
                DgFurniture.ItemsSource = db.Furnitures.ToList();
            }
        }
    }
}