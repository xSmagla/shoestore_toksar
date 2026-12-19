using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace ShoeStore_Toksar 
{
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            using (var context = ShoeStore_ToxarEntities.GetContext())
            {
                var user = context.Users.Include(u => u.Roles).FirstOrDefault(u => u.Login == login && u.Password == password);

                if (user != null)
                {
                    MainMenuWindow mainMenu = new MainMenuWindow(user);
                    mainMenu.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            MainMenuWindow mainMenu = new MainMenuWindow(null);
            mainMenu.Show();
            this.Close();
        }
    }
}