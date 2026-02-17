using dem_with_autho.Model;
using Microsoft.Win32;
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
    /// Логика взаимодействия для AddEditProduct.xaml
    /// </summary>
    public partial class AddEditProduct : Page
    {
        products currentProduct = new products();

        public AddEditProduct(products product)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (product != null)
            {
                currentProduct = product;
                btnDelete.Visibility = Visibility.Visible;
                tbArticle.IsEnabled = false;
            }

            currentProduct.unit_id = 1;

            DataContext = currentProduct;
        }

        private void LoadComboBoxes()
        {
            using (var context = new shoes_companyEntities())
            {
                var providers = context.providers.ToList();
                cbProvider.ItemsSource = providers;
                var manufacturers = context.manufacturers.ToList();
                cbManufacturer.ItemsSource = manufacturers;
                var cotegories = context.category_products.ToList();
                cbCategory.ItemsSource = cotegories;
            }
        }

        private void btnEnterImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog getImageDialog = new OpenFileDialog();

            getImageDialog.Filter = "Файды изображений: (*.png, *.jpg, *.jpeg)| *.png; *.jpg; *.jpeg";
            getImageDialog.InitialDirectory = "C:\\NATK\\implementationandsupport\\Shoes\\Shoes\\Resources\\";
            if (getImageDialog.ShowDialog() == true)
            {
                currentProduct.photo = getImageDialog.SafeFileName;
                img.Source = new BitmapImage(new Uri(getImageDialog.FileName));
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show($"Вы действительно хотите удалить {currentProduct.name_product}?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var context = new shoes_companyEntities())
                    {
                        if (!context.items_order.Any(op => op.article == currentProduct.article))
                        {
                            var productInDb = context.products.FirstOrDefault(p => p.article == currentProduct.article);
                            context.products.Remove(productInDb);
                            context.SaveChanges();
                            MessageBox.Show("Запись удалена", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService.GoBack();
                        }
                        else
                        {
                            MessageBox.Show("Нельзя удалить продукт, который есть в заказах", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            using (var context = new shoes_companyEntities())
            {
                var errors = new List<string>();

                if (string.IsNullOrEmpty(currentProduct.name_product) || currentProduct.name_product.Length < 3 || currentProduct.name_product.Length > 60)
                    errors.Add("Название должно содержать от 3 до 60 символов");

                if (currentProduct.price <= 0 || currentProduct.price >= 1000000)
                    errors.Add("Цена должна быть от 0 до 100000");

                if (currentProduct.provider_id == 0)
                    errors.Add("Укажите поставщика");

                if (currentProduct.manufacturer_id == 0)
                    errors.Add("Укажите производителя");

                if (currentProduct.category_product_id == 0)
                    errors.Add("Укажите категорию");

                if (currentProduct.current_discount < 0 || currentProduct.current_discount > 100)
                    errors.Add("Скидка должна быть от 0 до 100");

                if (currentProduct.quantity < 0)
                    errors.Add("Количество на складе не может быть отрицательным");

                if (errors.Any())
                {
                    MessageBox.Show(string.Join("\n", errors), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!context.products.Any(p => p.article == currentProduct.article))
                {
                    try
                    {
                        context.products.Add(currentProduct);
                        context.SaveChanges();
                        MessageBox.Show("Информация сохранена", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService.GoBack();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    try
                    {
                        var productInDb = context.products.FirstOrDefault(p => p.article == currentProduct.article);
                        productInDb.name_product = currentProduct.name_product;
                        productInDb.price = currentProduct.price;
                        productInDb.provider_id = currentProduct.provider_id;
                        productInDb.manufacturer_id = currentProduct.manufacturer_id;
                        productInDb.category_product_id = currentProduct.category_product_id;
                        productInDb.current_discount = currentProduct.current_discount;
                        productInDb.quantity = currentProduct.quantity;
                        productInDb.description_product = currentProduct.description_product;
                        productInDb.photo = currentProduct.photo;
                        context.SaveChanges();
                        MessageBox.Show("Информация сохранена!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}