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
using up1.data;
using up1.models;

namespace up1
{
    public partial class LoginWindow : Window
    {
        private AppDbContex db = new AppDbContex();

        public LoginWindow()
        {
            InitializeComponent();

            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    Login = "admin",
                    Password = "admin"
                });

                db.SaveChanges();
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var user = db.Users.FirstOrDefault(u => u.Login == LoginBox.Text && u.Password == PasswordBox.Text);

            if (user != null)
            {
                MainWindow mainWindow = new MainWindow(user); 
                mainWindow.Show();
                this.Close();
            }
            else
            {
                Error.Text = "Неверный логин или пароль!";
            }
        }
    }
}
