using System.IO;

namespace WpfApp2.Models
{
    internal static class AccountFile
    {
        static string path = Path.Combine(AppContext.BaseDirectory, "accounts.txt");

        static AccountFile()
        {
            if (!File.Exists(path))
            {
                string demo = Path.Combine(AppContext.BaseDirectory, "demo.txt");
                File.Copy(demo, path);
            }
        }

        // Логин;пароль;роль
        public static Account? Login(string login, string password)
        {
            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split(';');
                if (data.Length != 3) continue;

                Account account;
                if (data[2] == "employee")
                    account = new Employee(data[0], data[1]);
                else if (data[2] == "client")
                    account = new Client(data[0], data[1]);
                else
                    continue;

                if (account.Auth(login, password)) return account;
            }
            return null;
        }

        public static bool Register(string login, string password)
        {
            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split(';');
                if (data[0] == login) return false;
            }

            string account = login + ";" + password + ";client";
            File.AppendAllText(path, account + Environment.NewLine);
            return true;
        }

        public static bool ChangePassword(string login, string oldPassword, string newPassword)
        {
            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(';');
                if (data.Length != 3) continue;

                if (data[0] == login && data[1] == oldPassword)
                {
                    lines[i] = login + ";" + newPassword + ";" + data[2];
                    File.WriteAllLines(path, lines);
                    return true;
                }
            }
            return false;
        }
    }
}
