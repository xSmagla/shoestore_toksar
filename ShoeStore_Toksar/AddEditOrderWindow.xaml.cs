using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ShoeStore_Toksar
{
    public partial class AddEditOrderWindow : Window
    {
        private readonly int? orderId;

        public AddEditOrderWindow(int? id)
        {
            InitializeComponent();
            orderId = id;
            using (var db = ShoeStore_ToxarEntities.GetContext())
            {
                Client.ItemsSource = db.Users.Select(u => new { u.UserID, u.FullName }).ToList();
                Status.ItemsSource = db.OrderStatuses.ToList();
                Point.ItemsSource = db.PickupPoints.ToList();
                Product.ItemsSource = db.Products.OrderBy(p => p.SKU)
                    .Select(p => new { p.SKU, Label = p.SKU + " — " + p.ProductName }).ToList();
                Start.SelectedDate = DateTime.Today;
                if (!id.HasValue) return;
                Title = $"Редактирование заказа №{id}";
                var order = db.Orders.Include(o => o.OrderDetails).Single(o => o.OrderID == id.Value);
                Client.SelectedValue = order.ClientID;
                Status.SelectedValue = order.StatusID;
                Point.SelectedValue = order.PointID;
                Start.SelectedDate = order.OrderDate;
                End.SelectedDate = order.DeliveryDate;
                Code.Text = order.PickupCode.ToString();
                Lines.Text = string.Join(Environment.NewLine, order.OrderDetails.Select(d => $"{d.SKU}, {d.Quantity}"));
            }
        }

        private void Insert(object sender, RoutedEventArgs e)
        {
            if (Product.SelectedValue != null)
                Lines.Text = (Lines.Text.Trim() + Environment.NewLine + Product.SelectedValue + ", 1").Trim();
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (Client.SelectedValue == null || Point.SelectedValue == null || Status.SelectedValue == null ||
                !Start.SelectedDate.HasValue || !End.SelectedDate.HasValue || string.IsNullOrWhiteSpace(Lines.Text))
            { MessageBox.Show("Заполните все поля и состав заказа."); return; }
            if (End.SelectedDate < Start.SelectedDate)
            { MessageBox.Show("Дата выдачи раньше даты заказа."); return; }
            if (!int.TryParse(Code.Text, out int code) || code <= 0)
            { MessageBox.Show("Код получения должен быть положительным целым числом."); return; }
            try
            {
                using (var db = ShoeStore_ToxarEntities.GetContext())
                {
                    var products = db.Products.Select(p => p.SKU).ToList();
                    var quantities = new Dictionary<string, int>();
                    foreach (var line in Lines.Text.Trim().Split('\n'))
                    {
                        var parts = line.Split(',');
                        string sku = products.FirstOrDefault(p => string.Equals(p, parts[0].Trim(), StringComparison.OrdinalIgnoreCase));
                        if (sku == null || parts.Length != 2 || !int.TryParse(parts[1], out int qty) ||
                            qty < 1 || quantities.ContainsKey(sku))
                        { MessageBox.Show("Проверьте артикул, количество и повторы в строке " + line); return; }
                        quantities.Add(sku, qty);
                    }

                    Orders order;
                    if (orderId.HasValue)
                        order = db.Orders.Include(o => o.OrderDetails).Single(o => o.OrderID == orderId.Value);
                    else
                    {
                        order = new Orders { OrderID = (db.Orders.Max(o => (int?)o.OrderID) ?? 0) + 1 };
                        db.Orders.Add(order);
                    }
                    order.ClientID = (int)Client.SelectedValue;
                    order.PointID = (int)Point.SelectedValue;
                    order.StatusID = (int)Status.SelectedValue;
                    order.OrderDate = Start.SelectedDate.Value;
                    order.DeliveryDate = End.SelectedDate.Value;
                    order.PickupCode = code;
                    foreach (var detail in order.OrderDetails.ToList())
                    {
                        if (quantities.TryGetValue(detail.SKU, out int qty))
                        {
                            detail.Quantity = qty;
                            quantities.Remove(detail.SKU);
                        }
                        else db.OrderDetails.Remove(detail);
                    }
                    foreach (var pair in quantities)
                        order.OrderDetails.Add(new OrderDetails { OrderID = order.OrderID, SKU = pair.Key, Quantity = pair.Value });
                    db.SaveChanges();
                }
                DialogResult = true;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка сохранения. " + ex.GetBaseException().Message); }
        }
    }
}