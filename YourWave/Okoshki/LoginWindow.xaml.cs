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
using YourWave.Models;

namespace YourWave.Okoshki
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            RegBorder.Visibility = Visibility.Visible;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MessageWindow messageWindow = new MessageWindow();
            
            if (LogInputBox.Text == "" && PassInputBox.Password == "" && SecPassInputBox.Password == "")
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 0.\n Ничего не заполнено!";
            }
            else if (LogInputBox.Text == "")
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 1.\n Введите логин!";
            }
            else if (PassInputBox.Password == "")
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 2.\n Введите пароль!";
            }
            else if (PassInputBox.Password != SecPassInputBox.Password)
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 3.\n Пароли не совпадают!";
            }
            else if (PassInputBox.Password.Length <= 3)
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 4.\n Пароль должен состоять минимум из 4 символов!";
            }
            else if (LogInputBox.Text.Length <= 3) 
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 5.\n Логин должен состоять минимум из 4 символов";
            }
            else if (LogInputBox.Text != "" && PassInputBox.Password != "" && SecPassInputBox.Password != "" && SecPassInputBox.Password == PassInputBox.Password)
            {
                Users users = new Users();
                users.Login = LogInputBox.Text;
                users.Password = PassInputBox.Password;
                App.model.Users.Add(users);
                App.model.SaveChanges();
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Вы успешно зарегистрировались.";
                RegBorder.Visibility = Visibility.Hidden;
            }
        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            EnterButton.Visibility = Visibility.Hidden;
            var user = new Users();
            string login = LoginBox.Text;
            string password = PassBox.Password;
            loadingAnimation.Visibility = Visibility.Visible;
            await Task.Factory.StartNew(() =>
            {
                user = App.model.Users.FirstOrDefault(x => x.Login == login && x.Password == password);
            }
            ).ContinueWith(task1 =>
                {
                    MessageWindow messageWindow = new MessageWindow();

                    if (user != null)
                    {
                        MainWindow mainWindow = new MainWindow(user.Id);

                        mainWindow.Show();
                        this.Close();
                    }
                    else if (user == null) 
                    {
                        messageWindow.Show();
                        messageWindow.OkButton.Visibility = Visibility.Visible;
                        messageWindow.AttentionBlock.Text = "Ошибка номер 3.\n Введены неверные данные!";
                    }
                    else if (login == "" && password == "")
                    {
                        messageWindow.Show();
                        messageWindow.OkButton.Visibility = Visibility.Visible;
                        messageWindow.AttentionBlock.Text = "Ошибка номер 0.\n Ничего не заполнено!";
                    }
                    else if (login == "")
                    {
                        messageWindow.Show();
                        messageWindow.OkButton.Visibility = Visibility.Visible;
                        messageWindow.AttentionBlock.Text = "Ошибка номер 1.\n Введите логин!";
                    }
                    else if (password == "")
                    {
                        messageWindow.Show();
                        messageWindow.OkButton.Visibility = Visibility.Visible;
                        messageWindow.AttentionBlock.Text = "Ошибка номер 2.\n Введите пароль!";
                    }
                }, TaskScheduler.FromCurrentSynchronizationContext());

            loadingAnimation.Visibility = Visibility.Hidden;
            EnterButton.Visibility = Visibility.Visible;

        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
