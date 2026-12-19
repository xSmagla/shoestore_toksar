using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ShoeStore_Toksar
{
    public partial class OrdersWindow : Window
    {
        private readonly bool admin;
        private int? SelectedId => (Rows.SelectedItem as Orders)?.OrderID;

        public OrdersWindow(Users user)
        {
            string role = user?.Roles?.RoleName;
            admin = role == "Администратор";
            if (!admin && role != "Менеджер") throw new UnauthorizedAccessException();
            InitializeComponent();
            Actions.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            Reload();
        }

        private void Reload()
        {
            using (var db = ShoeStore_ToxarEntities.GetContext())
                Rows.ItemsSource = db.Orders.Include(o => o.OrderDetails).Include(o => o.PickupPoints)
                    .Include(o => o.OrderStatuses).OrderByDescending(o => o.OrderID).ToList();
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            if (admin) OpenEditor(null);
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            if (admin && SelectedId.HasValue) OpenEditor(SelectedId);
        }

        private void OpenEditor(int? id)
        {
            var form = new AddEditOrderWindow(id) { Owner = this };
            if (form.ShowDialog() == true) Reload();
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            if (!admin || !SelectedId.HasValue) return;
            if (MessageBox.Show($"Удалить заказ №{SelectedId}?", "Заказы", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
            try
            {
                using (var db = ShoeStore_ToxarEntities.GetContext())
                {
                    var order = db.Orders.Include(o => o.OrderDetails).Single(o => o.OrderID == SelectedId.Value);
                    db.OrderDetails.RemoveRange(order.OrderDetails.ToList());
                    db.Orders.Remove(order);
                    db.SaveChanges();
                }
                Reload();
            }
            catch (Exception ex) { MessageBox.Show(ex.GetBaseException().Message); }
        }
    }

    public partial class Orders
    {
        public string Items => string.Join(", ", OrderDetails.Select(d => $"{d.SKU} × {d.Quantity}"));
        public string Status => OrderStatuses.StatusName;
        public string Address => PickupPoints.Address;
        public string Start => OrderDate.ToShortDateString();
        public string End => DeliveryDate.ToShortDateString();
    }
}