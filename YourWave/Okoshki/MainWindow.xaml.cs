using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Win32;
using WPFSoundVisualizationLib;
using Un4seen.Bass;
using YourWave.Models;
using System.Drawing;
using YourWave.Okoshki;
using System.Data.Entity;

namespace YourWave
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Wave> waves;
        LibraryWindow libraryWindow;
        public string base64String;
        public static string URL;
        public int userId;
        public static float volume;
        public MainWindow(int Id)
        {
            userId = Id;
            InitializeComponent();
            Sound.BassEngine bassEngine = Sound.BassEngine.Instance;

            Sound.UIHelper.Bind(bassEngine, "CanStop", StopButton, Button.IsEnabledProperty);
            //Sound.UIHelper.Bind(bassEngine, "CanPause", PlayButton, Button.IsEnabledProperty);
            //Sound.UIHelper.Bind(bassEngine, "CanPlay", PlayButton, Button.IsEnabledProperty);
            //Sound.UIHelper.Bind(bassEngine, "CanPause", PlayButton, Button.IsEnabledProperty);

            Waveform.RegisterSoundPlayer(bassEngine);
            RefreshList();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "(*.mp3)|*.mp3";
            if (openFileDialog.ShowDialog() == true)
            {
                Sound.BassEngine.Instance.OpenFile(openFileDialog.FileName);
                if (Sound.BassEngine.Instance.CanPlay)
                    Sound.BassEngine.Instance.Play();
            }
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (Sound.BassEngine.Instance.CanPause)
            {
                Sound.BassEngine.Instance.Pause();
                PlayButton.Click -= PlayButton_Click;
                PlayButton.Content = "▶️▶️";
                PlayButton.Click += PlayButton_MouseDoubleClick;
            }
        }

        private void Slider_DragEnter(object sender, DragEventArgs e)
        {

        }

        private void LibButton_Click(object sender, RoutedEventArgs e)
        {

            if (libraryWindow == null)
            {
                libraryWindow = new LibraryWindow(userId);
                libraryWindow.Left = this.Left + 10 + this.Width;
                libraryWindow.Top = this.Top;
                libraryWindow.Show();
                libraryWindow = null;
            }

        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            volume = (float)VolumeSlider.Value / 10f;
            Sound.BassEngine.Instance.SetVolume();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            Sound.BassEngine.Instance.Stop();
            PlayButton.Content = "⏸️";
        }

        private void PlayButton_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (Sound.BassEngine.Instance.CanPlay)
            {
                Sound.BassEngine.Instance.Play();
                PlayButton.Click -= PlayButton_MouseDoubleClick;
                PlayButton.Content = "⏸️";
                PlayButton.Click += PlayButton_Click;
            }
        }

        private void AddRadioButton_Click(object sender, RoutedEventArgs e)
        {
            AddWavePanel.Visibility = Visibility.Visible;
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            AddWavePanel.Visibility = Visibility.Hidden;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "(*.jpg, *.png)|*.jpg; *.png";

            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                // Загрузить изображение
                Bitmap originalImage = new Bitmap(openFileDialog.FileName);

                // Конвертировать изображение в массив байтов
                MemoryStream ms = new MemoryStream();

                // преобразование Bitmap в MemoryStream
                MemoryStream stream = new MemoryStream();
                originalImage.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);

                // преобразование MemoryStream в массив байтов и строку base64
                byte[] bytes = stream.ToArray();
                base64String = Convert.ToBase64String(bytes);
            }
            ChosenPic.Content = openFileDialog.FileName;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            MessageWindow messageWindow = new MessageWindow();
            if (NameBox.Text != "" && URLbox.Text != "" && base64String != null)
            {
                Wave wave = new Wave();
                wave.Pic = base64String;
                wave.Link = URLbox.Text;
                wave.Wave_Name = NameBox.Text;
                wave.UserId = userId;

                URLbox.Clear();
                NameBox.Clear();
                ChosenPic.Content = "Выбрано:";

                App.model.Wave.Add(wave);
                App.model.SaveChanges();
                RefreshList();
            }
            else if(NameBox.Text == "" && URLbox.Text == "" && base64String == null)
            {

                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 0.\n Ничего не заполнено!";
            }
            else if (NameBox.Text == "")
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 1.\n Введите имя волны!";
                //URLbox.Clear();
                //NameBox.Clear();
                //ChosenPic.Content = "Выбрано:";
            }
            else if (URLbox.Text == "")
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 2.\n Введите ccылку на волну!";
                //URLbox.Clear();
               // NameBox.Clear();
               // ChosenPic.Content = "Выбрано:";
            }
            else if (base64String == null)
            {
                messageWindow.Show();
                messageWindow.AttentionBlock.Text = "Ошибка номер 3.\n Выберете изображение!";
               // URLbox.Clear();
                //NameBox.Clear();
                //base64String = "";
               // ChosenPic.Content = "Выбрано:";
            }
            
        }

        public async Task RefreshList()
        {
            waves = await App.model.Wave.Where(x => x.UserId == userId).AsNoTracking().ToListAsync();
            RadioItemsControl.ItemsSource = null;
            RadioItemsControl.ItemsSource = waves;
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            int Uid = int.Parse(((Button)sender).Uid);
            URL = App.model.Wave.FirstOrDefault(x => x.Id == Uid).Link;
            Sound.BassEngine.Instance.PlayRadio();
            Sound.BassEngine.Instance.Play();
            VolumeSlider.Value = 5;
        }

        private void Button_Loaded(object sender, RoutedEventArgs e)
        {
            BitmapFrame frame = null;
            Application.Current.Dispatcher.Invoke(() =>
            {
                int Uid = int.Parse(((Button)sender).Uid);
                string img = App.model.Wave.FirstOrDefault(x => x.Id == Uid).Pic;
                byte[] imageBytes = Convert.FromBase64String(img);
                BitmapImage bitmapImage = new BitmapImage();

                using (MemoryStream memoryStream = new MemoryStream(imageBytes))
                {
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = memoryStream;
                    bitmapImage.EndInit();
                }
                frame = BitmapFrame.Create(bitmapImage);
                ImageBrush bruh = new ImageBrush();
                bruh.ImageSource = frame;
                bruh.Stretch = Stretch.UniformToFill;
                ((Button)sender).Background = bruh;

            });

        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MessageWindow messageWindow = new MessageWindow();
            
            messageWindow.CancelButt.Visibility = Visibility.Visible;
            messageWindow.OkeyButton.Visibility = Visibility.Visible;
            messageWindow.AttentionBlock.Text = "Вы точно хотите выйти из приложения?";
            messageWindow.ShowDialog();
            if (messageWindow.DialogResult == true) 
            {
                if (libraryWindow != null) 
                {
                    libraryWindow.Close();
                }
                this.Close();
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
            }

        }

        private async void Button_Click_6(object sender, RoutedEventArgs e)
        {
            int Uid = int.Parse(((Button)sender).Uid);
            Wave deleteItem = App.model.Wave.FirstOrDefault(x => x.Id == Uid);
            App.model.Wave.Remove(deleteItem);
            App.model.SaveChanges();
            await RefreshList();
        }
    }
}
