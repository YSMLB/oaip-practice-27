using System.Windows;
using WpfApp2.Models;

namespace WpfApp2
{
    public partial class AccountWindow : Window
    {
        string currentLogin;

        public AccountWindow(string login)
        {
            InitializeComponent();
            currentLogin = login;

            if (login != "")
            {
                Title = "Смена пароля";
                LoginBox.Text = login;
                LoginBox.IsReadOnly = true;
                OldPanel.Visibility = Visibility.Visible;
                SaveButton.Content = "Сохранить";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = NewBox.Password;

            if (login == "" || login.Contains(';') || password.Contains(';') || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введи логин и пароль без точки с запятой");
                return;
            }

            if (password != RepeatBox.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            try
            {
                if (currentLogin == "")
                {
                    if (!AccountFile.Register(login, password))
                    {
                        MessageBox.Show("Логин уже занят");
                        return;
                    }
                    MessageBox.Show("Аккаунт создан. Теперь можно войти");
                }
                else
                {
                    if (!AccountFile.ChangePassword(currentLogin, OldBox.Password, password))
                    {
                        MessageBox.Show("Неверный текущий пароль");
                        return;
                    }
                    MessageBox.Show("Пароль изменён");
                }
                DialogResult = true;
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось сохранить данные. " + error.Message);
            }
        }
    }
}
