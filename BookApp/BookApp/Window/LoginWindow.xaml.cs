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
using System.Windows.Shapes;
using BookApp.Data;
using BookApp.Helpers;
using BookApp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Window
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly PasswordHasher _passwordHasher;
        public LoginWindow()
        {
            InitializeComponent();
            _passwordHasher = new PasswordHasher();
        }
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordTxtBox.Password;
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            Cursor = Cursors.Wait; // зміна курсору на "зайнятий"

            try
            {
                using (var db = new AppDbContext())
                {
                    string hashedInputPassword = _passwordHasher.HashPassword(password);

                    User user = await db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower() && u.Password == hashedInputPassword);

                    if (user != null)
                    {
                        MessageBox.Show($"Успішний вхід! Вітаємо, {user.Name}.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close(); 
                    }
                    else
                    {
                        MessageBox.Show("Невірний email або пароль!", "Помилка входу", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при підключенні до бази даних: {ex.Message}", "Критична помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                Cursor = Cursors.Arrow;
            }
        }

        private void RegisterLink_MouseDown(object sender, MouseButtonEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

    }
}
