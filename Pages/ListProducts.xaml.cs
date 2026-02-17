using dem_with_autho.Model;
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

namespace dem_with_autho.Pages
{
    /// <summary>
    /// Логика взаимодействия для ListProducts.xaml
    /// </summary>
    public partial class ListProducts : Page
    {
        users currentUser;

        public string[] SortingList { get; set; } =
        {
            "Без сортировки",
            "По возрастанию",
            "По убыванию"
        };

        public ListProducts(users user)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (user != null) // проверяем какой пользователь для отображения соответствующего функционала
            {
                currentUser = user;
                tblUser.Text = $"{currentUser.role.name_role}: {currentUser.last_name} {currentUser.first_name} {currentUser.middle_name}";

                if (currentUser.role_id == 1 || currentUser.role_id == 2)
                {
                    btnOrders.Visibility = Visibility.Visible;
                    tbSearch.Visibility = Visibility.Visible;
                    cbFilter.Visibility = Visibility.Visible;
                    cbSort.Visibility = Visibility.Visible;
                }
                if (currentUser.role_id == 1) { btnAddProduct.Visibility = Visibility.Visible; }
            }
            else { tblUser.Text = "Пользователь: Гость"; }

            LoadProduct();
        }

     
        private void LoadComboBoxes()
        {
            using (var context = new shoes_companyEntities())
            {
                var suppliers = context.providers.ToList();
                suppliers.Add(new providers { provider_id = 0, name_provider = "Все поставщики" });
                suppliers = suppliers.OrderBy(s => s.provider_id).ToList();
                cbFilter.ItemsSource = suppliers;

                cbSort.ItemsSource = SortingList;
            }
        }

        private void LoadProduct()
        {
            using (var context = new shoes_companyEntities())
            {
                var products = context.products.Include("category_products").Include("providers").Include("manufacturers").Include("unit").ToList();

                products = products.Where(p => p.name_product.ToLower().Contains(tbSearch.Text.ToLower())
                || p.description_product.ToLower().Contains(tbSearch.Text.ToLower())
                || p.providers.name_provider.ToLower().Contains(tbSearch.Text.ToLower())
                || p.manufacturers.name_manufacturer.ToLower().Contains(tbSearch.Text.ToLower())).ToList(); // поиск по названию, описанию, поставщику и производителю

                if (cbFilter.SelectedItem is providers selectedSupplier && selectedSupplier.provider_id != 0)
                {
                    products = products.Where(p => p.provider_id == selectedSupplier.provider_id).ToList();
                }

                if (cbSort.SelectedIndex == 1)
                {
                    products = products.OrderBy(p => p.quantity).ToList();
                }

                if (cbSort.SelectedIndex == 2)
                {
                    products = products.OrderByDescending(p => p.quantity).ToList();
                }

                LviewProducts.ItemsSource = products;
            }
        }

        private void tbSearch_SelectionChanged(object sender, RoutedEventArgs e)
        {
            LoadProduct();
        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProduct();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProduct();
        }

        private void LviewProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            /*
            if (currentUser.role_id == 1)
            {
                NavigationService.Navigate(new AddEditProduct(LviewProducts.SelectedItem as products));
            }
            */
        }

        private void btnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProduct(/*null*/));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                using (var context = new shoes_companyEntities())
                {
                    context.ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                    LviewProducts.ItemsSource = null;
                    LoadProduct();
                }
            }
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage(/*currentUser*/));
        }

        private void Page_IsVisibleChanged_1(object sender, DependencyPropertyChangedEventArgs e)
        {

        }
    }
}