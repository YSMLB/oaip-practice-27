using System.Data;
using System.IO;
using System.Windows;
using WpfApp2.Models;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        string currentLogin = "";
        bool employeeLoggedIn;
        Book? selectedBook;

        public MainWindow()
        {
            InitializeComponent();
            LoadCatalog();
        }

        private bool LoadCatalog()
        {
            try
            {
                FileManager.LoadBooks();
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidDataException)
            {
                MessageBox.Show("Не удалось загрузить книги. " + error.Message);
                return false;
            }
        }

        private void LogIn_Btn_Click(object sender, RoutedEventArgs e)
        {
            Account? account;
            try
            {
                account = AccountFile.Login(LogBlock.Text.Trim(), PassBlock.Password);
            }
            catch (Exception error)
            {
                MessageBox.Show("Не удалось прочитать аккаунты. " + error.Message);
                return;
            }

            if (account == null)
            {
                MessageBox.Show("Неверный логин или пароль");
                return;
            }

            if (!LoadCatalog()) return;
            currentLogin = account.Login;
            employeeLoggedIn = account is Employee;
            PassBlock.Clear();
            LoginPanel.Visibility = Visibility.Collapsed;

            if (employeeLoggedIn)
            {
                EmployeePanel.Visibility = Visibility.Visible;
                ShowEmployeeBooks();
            }
            else
            {
                ClientPanel.Visibility = Visibility.Visible;
                ShowClientBooks();
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            AccountWindow window = new AccountWindow("");
            window.Owner = this;
            if (window.ShowDialog() == true)
            {
                LogBlock.Text = window.LoginBox.Text.Trim();
                PassBlock.Clear();
                PassBlock.Focus();
            }
        }

        private void Password_Click(object sender, RoutedEventArgs e)
        {
            AccountWindow window = new AccountWindow(currentLogin);
            window.Owner = this;
            window.ShowDialog();
        }

        private void ShowClientBooks()
        {
            ClientBooks.Items.Clear();
            foreach (Book book in BookStorage.Books)
            {
                ClientBooks.Items.Add($"{book.Title} - {book.Author}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (LoadCatalog()) ShowClientBooks();
        }

        private void ShowEmployeeBooks()
        {
            var bookTable = new DataTable();
            bookTable.Columns.Add("Название");
            bookTable.Columns.Add("Автор");

            foreach (Book book in BookStorage.Books)
            {
                bookTable.Rows.Add(book.Title, book.Author);
            }

            EmployeeBooks.ItemsSource = bookTable.DefaultView;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            selectedBook = null;
            BookTitle.Clear();
            BookAuthor.Clear();
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookPanel.Visibility = Visibility.Visible;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            if (EmployeeBooks.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Выбери книгу в таблице");
                return;
            }

            int index = row.Row.Table.Rows.IndexOf(row.Row);
            selectedBook = BookStorage.Books[index];
            BookTitle.Text = selectedBook.Title;
            BookAuthor.Text = selectedBook.Author;
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookPanel.Visibility = Visibility.Visible;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            string title = BookTitle.Text.Trim();
            string author = BookAuthor.Text.Trim();
            if (title == "" || author == "")
            {
                MessageBox.Show("Введи название и автора");
                return;
            }

            if (title.Contains(';') || author.Contains(';'))
            {
                MessageBox.Show("Убери точку с запятой. Она разделяет название и автора в файле.");
                return;
            }

            try
            {
                if (selectedBook == null)
                {
                    BookStorage.AddBook(title, author);
                }
                else
                {
                    BookStorage.EditBook(selectedBook, title, author);
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                MessageBox.Show("Не удалось сохранить книгу. " + error.Message);
                return;
            }

            ShowEmployeeBooks();
            CloseBookPanel();
        }

        private void CloseBookPanel()
        {
            selectedBook = null;
            BookPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Visible;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            CloseBookPanel();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            currentLogin = "";
            employeeLoggedIn = false;
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            LogBlock.Clear();
            PassBlock.Clear();
        }
    }
}
