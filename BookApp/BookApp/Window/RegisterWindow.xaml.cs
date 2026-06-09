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
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly PasswordHasher _passwordHasher;
        public RegisterWindow()
        {
            InitializeComponent();
            _passwordHasher = new PasswordHasher();
        }

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordTxtBox.Password;
            string confirmPassword = ConfirmPasswordTxtBox.Password;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            try
            {
                var mail = new System.Net.Mail.MailAddress(email);
            }
            catch (FormatException)
            {
                MessageBox.Show("Введіть коректну електронну пошту!", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password.Length < 4)
            {
                MessageBox.Show("Пароль має бути не коротшим за 4 символи!", "Валідація", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Паролі не збігаються!", "Помилка валідації", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Cursor = Cursors.Wait;

            try
            {
                using (var db = new AppDbContext())
                {
                    bool isEmailExists = await db.Users.AnyAsync(u => u.Email.ToLower() == email.ToLower());

                    if (isEmailExists)
                    {
                        MessageBox.Show("Користувач з такою електронною поштою вже зареєстрований!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    string hashedPassword = _passwordHasher.HashPassword(password);
                    User newUser = new User
                    {
                        Name = name,
                        Email = email,
                        Password = hashedPassword
                    };

                    db.Users.Add(newUser);
                    await db.SaveChangesAsync();

                    MessageBox.Show("Реєстрація успішна! Тепер ви можете увійти.", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні у базу даних: {ex.Message}", "Критична помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoginLink_MouseDown(object sender, MouseButtonEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

    }
}
