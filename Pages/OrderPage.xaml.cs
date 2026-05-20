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
using dem_with_autho.Model;

namespace dem_with_autho.Pages
{
    public partial class OrderPage : Page
    {
        users currentUser;

        public OrderPage(users user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void LviewOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            using (var context = new shoes_companyEntities())
            {
                var orders = context.orders.Include("users").Include("status_order").Include("address").ToList();

                if (currentUser != null && currentUser.role_id != 1)
                {
                    orders = orders.Where(o => o.user_id == currentUser.user_id).ToList();
                }

                LviewOrders.ItemsSource = orders;
            }
        }
    }
}