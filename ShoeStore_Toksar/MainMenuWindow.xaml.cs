using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore_Toksar
{
    public partial class MainMenuWindow : Window
    {
        private Users _currentUser;

        public MainMenuWindow(Users user)
        {
            InitializeComponent();
            _currentUser = user;

            UserInfoText.Text = _currentUser != null ? _currentUser.FullName : "Гость";

            string role = user?.Roles?.RoleName;
            bool isAdmin = role == "Администратор";
            bool canUseFilters = isAdmin || role == "Менеджер";

            OrdersButton.Visibility = canUseFilters ? Visibility.Visible : Visibility.Collapsed;
            if (canUseFilters)
            {
                FiltersPanel.Visibility = Visibility.Visible;
                LoadSuppliers();
            }
            else
            {
                FiltersPanel.Visibility = Visibility.Collapsed;
            }
            if (isAdmin)
            {
                AdminButtonsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                AdminButtonsPanel.Visibility = Visibility.Collapsed;
            }

            ApplyFilters();
        }

        private void OpenOrders(object sender, RoutedEventArgs e)
        {
            if (OrdersButton.IsVisible) new OrdersWindow(_currentUser) { Owner = this }.ShowDialog();
        }

        private void LoadSuppliers()
        {
            using (var context = ShoeStore_ToxarEntities.GetContext())
            {
                SupplierComboBox.Items.Clear();
                SupplierComboBox.Items.Add(new Suppliers { SupplierName = "Все поставщики" });
                SupplierComboBox.SelectedIndex = 0;
                foreach (var supplier in context.Suppliers.ToList())
                {
                    SupplierComboBox.Items.Add(supplier);
                }
            }
        }

        private void ApplyFilters()
        {
            using (var context = ShoeStore_ToxarEntities.GetContext())
            {
                var query = context.Products
                    .Include(p => p.Categories)
                    .Include(p => p.Manufacturers)
                    .Include(p => p.Suppliers)
                    .AsQueryable();

                foreach (string searchText in SearchTextBox.Text.ToLower().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Where(p =>
                        p.ProductName.ToLower().Contains(searchText) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                        p.Categories.CategoryName.ToLower().Contains(searchText) ||
                        p.Manufacturers.ManufacturerName.ToLower().Contains(searchText) ||
                        p.Suppliers.SupplierName.ToLower().Contains(searchText) ||
                        p.Unit.ToLower().Contains(searchText) ||
                        p.SKU.ToLower().Contains(searchText)
                    );
                }

                if (SupplierComboBox.SelectedIndex > 0 && SupplierComboBox.SelectedItem is Suppliers selectedSupplier)
                {
                    query = query.Where(p => p.SupplierID == selectedSupplier.SupplierID);
                }

                string sortOption = (SortComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (sortOption == "По возрастанию")
                {
                    query = query.OrderBy(p => p.StockQty);
                }
                else if (sortOption == "По убыванию")
                {
                    query = query.OrderByDescending(p => p.StockQty);
                }

                if (SortComboBox.SelectedIndex <= 0)
                    query = query.OrderBy(p => p.Photo == null || p.Photo.EndsWith("picture.png")).ThenBy(p => p.SKU);

                ProductsListView.ItemsSource = query.ToList();
            }
        }

        public void RefreshProducts()
        {
            ApplyFilters();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationWindow authWindow = new AuthorizationWindow();
            authWindow.Show();
            this.Close();
        }

        private void ProductsListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser == null || _currentUser.Roles?.RoleName != "Администратор")
            {
                MessageBox.Show("Редактировать товары может только администратор!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (AddEditTovarWindow.IsOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ProductsListView.SelectedItem is Products selectedProduct)
            {
                AddEditTovarWindow editWindow = new AddEditTovarWindow(selectedProduct);
                editWindow.Owner = this;
                editWindow.ShowDialog();
                RefreshProducts();
            }
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Roles?.RoleName != "Администратор")
            {
                MessageBox.Show("Добавлять товары может только администратор!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AddEditTovarWindow.IsOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddEditTovarWindow addWindow = new AddEditTovarWindow(null);
            addWindow.Owner = this;
            addWindow.ShowDialog();

            RefreshProducts();
        }
        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser == null || _currentUser.Roles?.RoleName != "Администратор")
            {
                MessageBox.Show("Удалять товары может только администратор!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ProductsListView.SelectedItem is Products selectedProduct)
            {
                using (var context = ShoeStore_ToxarEntities.GetContext())
                {
                    bool isInOrder = context.OrderDetails.Any(od => od.SKU == selectedProduct.SKU);
                    if (isInOrder)
                    {
                        MessageBox.Show("Нельзя удалить товар, который присутствует в заказе!", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    var result = MessageBox.Show(
                        $"Вы точно хотите удалить товар \"{selectedProduct.ProductName}\"?",
                        "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            var item = context.Products.Find(selectedProduct.SKU);
                            if (item == null) { RefreshProducts(); return; }
                            context.Products.Remove(item);
                            context.SaveChanges();
                            ProductPhotos.RemoveUnused(item.Photo);
                            MessageBox.Show("Товар удалён!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                            RefreshProducts();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для удаления!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

