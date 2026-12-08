using LuruaSh.Models;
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
    public partial class TypesPage : Page
    {
        LeroyMerlinKruchDBEntities db = new LeroyMerlinKruchDBEntities();

        public TypesPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            DgTypes.ItemsSource = db.FurnitureTypes.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (TbType.Text != "")
            {
                db.FurnitureTypes.Add(new FurnitureTypes { TypeName = TbType.Text });
                db.SaveChanges();
                TbType.Text = "";
                DgTypes.ItemsSource = db.FurnitureTypes.ToList();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var item = DgTypes.SelectedItem as FurnitureTypes;
            if (item != null)
            {
                db.FurnitureTypes.Remove(item);
                db.SaveChanges();
                DgTypes.ItemsSource = db.FurnitureTypes.ToList();
            }
        }
    }
}
