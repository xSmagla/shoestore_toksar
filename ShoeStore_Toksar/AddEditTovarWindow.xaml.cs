using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace ShoeStore_Toksar
{
    public partial class AddEditTovarWindow : Window
    {
        public static bool IsOpen { get; private set; }

        private Products _currentProduct;
        private bool _isNewProduct;
        private string _photoPath; 
        private BitmapSource _pending; 

 
        public AddEditTovarWindow(Products selProduct)
        {
            InitializeComponent();

            IsOpen = true;
            this.Closed += (s, args) => { IsOpen = false; };

            _isNewProduct = (selProduct == null);

            if (_isNewProduct)
            {
                _currentProduct = new Products();
                Title = "Добавление товара";
            }
            else
            {
                _currentProduct = selProduct;
                SkuText.Text = "Артикул: " + selProduct.SKU;
                Title = "Редактирование товара";
            }
            using (var db = ShoeStore_ToxarEntities.GetContext())
            {
                CategoryComboBox.ItemsSource = db.Categories.ToList();
                ManufacturerComboBox.ItemsSource = db.Manufacturers.ToList();
                SupplierComboBox.ItemsSource = db.Suppliers.ToList();
            }
            DataContext = _currentProduct;
            _photoPath = selProduct?.Photo ?? Path.Combine(ProductPhotos.Folder, "picture.png");
            PhotoFileNameText.Text = Path.GetFileName(_photoPath);
            PhotoImage.Source = ProductPhotos.Load(_photoPath);
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Фото|*.jpg;*.jpeg;*.png;*.bmp" };
            if (dialog.ShowDialog() != true) return;
            try
            {
                var image = ProductPhotos.Read(dialog.FileName);
                double scale = Math.Min(1, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
                _pending = new TransformedBitmap(image, new System.Windows.Media.ScaleTransform(scale, scale));
                PhotoImage.Source = _pending;
                PhotoFileNameText.Text = dialog.SafeFileName;
            }
            catch (Exception ex) { MessageBox.Show("Не удалось открыть фото. " + ex.Message); }
        }

        private void PriceTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumericInput(e.Text, allowDecimal: true);
        }

        private void StockQtyTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumericInput(e.Text, allowDecimal: false);
        }

        private void DiscountTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumericInput(e.Text, allowDecimal: false);
        }

        private bool IsNumericInput(string text, bool allowDecimal)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                {
                    if (allowDecimal && (c == '.' || c == ',')) return true;
                    return false;
                }
            }
            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ProductNameTB.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию товара!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (ManufacturerComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!decimal.TryParse(PriceTB.Text.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out decimal price) || price < 0 || price > 99999999.99m || decimal.Round(price, 2) != price)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(StockQtyTB.Text, out int stockQty) || stockQty < 0)
            {
                MessageBox.Show("Количество на складе должно быть неотрицательным целым числом!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(DiscountTB.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Скидка должна быть числом от 0 до 100!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(UnitTB.Text))
            {
                MessageBox.Show("Введите единицу измерения.");
                return;
            }
            string uploaded = null;
            try
            {
                using (var db = ShoeStore_ToxarEntities.GetContext())
                {
                    var item = _isNewProduct ? new Products() : db.Products.Find(_currentProduct.SKU);
                    if (item == null) { MessageBox.Show("Товар уже удалён."); return; }
                    if (_isNewProduct)
                    {
                        int last = db.Products.Count();
                        foreach (var sku in db.Products.Where(p => p.SKU.StartsWith("NEW")).Select(p => p.SKU))
                            if (int.TryParse(sku.Substring(3), out int n)) last = Math.Max(last, n);
                        item.SKU = $"NEW{last + 1:D4}";
                        db.Products.Add(item);
                    }
                    item.ProductName = ProductNameTB.Text.Trim();
                    item.Unit = UnitTB.Text.Trim();
                    item.Description = DescriptionTB.Text;
                    item.Price = price;
                    item.StockQty = stockQty;
                    item.Discount = discount;
                    item.CategoryID = (int)CategoryComboBox.SelectedValue;
                    item.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
                    item.SupplierID = (int)SupplierComboBox.SelectedValue;
                    if (_pending != null) uploaded = ProductPhotos.Save(_pending);
                    item.Photo = uploaded ?? _photoPath;
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ProductPhotos.RemoveUnused(uploaded);
                MessageBox.Show("Ошибка сохранения. " + ex.GetBaseException().Message);
                return;
            }
            if (uploaded != null) ProductPhotos.RemoveUnused(_photoPath);
            DialogResult = true;
        }
    }
}