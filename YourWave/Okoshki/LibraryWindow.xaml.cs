using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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
using YourWave.Models;
using Wforms = System.Windows.Forms;
using Un4seen.Bass;
using Tag = TagLib;
using System.Drawing;
using YourWave.Okoshki;
using System.Data.Entity;

namespace YourWave
{
    /// <summary>
    /// Логика взаимодействия для LibraryWindow.xaml
    /// </summary>
    public partial class LibraryWindow : Window
    {
        private List<Song> Songs;
        private List<Playlists> Playlists;
        private List<TracksOnLists> TracksOnLists;

        public static string filePath = Path.GetTempPath() + @"\file.mp3";
        public string base64String;
        public int userId;
        List<int> trackId = new List<int>();
        int PlayListId;
        MainWindow mainWindow = new MainWindow(0);

        public LibraryWindow(int Id)
        {
            userId = Id;
            InitializeComponent();
            AsLoad();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (PlayListWiever.Visibility == Visibility.Visible)
            {
                AddListBorder.Visibility = Visibility.Visible;
                PlayListWiever.Visibility = Visibility.Hidden;
            }
            else
            {
                Wforms.OpenFileDialog openFileDialog = new Wforms.OpenFileDialog();
                openFileDialog.Filter = "(*.mp3)|*.mp3";
                if (openFileDialog.ShowDialog() == Wforms.DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName; // путь к файлу mp3
                    byte[] bytes = File.ReadAllBytes(filePath); // чтение файла в массив байтов
                    string base64String = Convert.ToBase64String(bytes); // преобразование в Base64 строку
                    Song song = new Song();
                    song.Files = base64String;
                    song.UserId = userId;
                    song.Name = openFileDialog.SafeFileName.Substring(0, openFileDialog.SafeFileName.Length - 4);
                    App.model.Song.Add(song);
                    await App.model.SaveChangesAsync();
                    await RefreshList();
                }
            }
        }

        public async void AsLoad()
        {
            AddButBorder.Visibility = Visibility.Hidden;
            PlayListButBorder.Visibility = Visibility.Hidden;
            loadingAnimation.Visibility = Visibility.Visible;
            await PlayListsLoad();
            await RefreshList();
            LoadTrack();

            loadingAnimation.Visibility = Visibility.Hidden;
            AddButBorder.Visibility = Visibility.Visible;
            PlayListButBorder.Visibility = Visibility.Visible;
        }

        public async Task PlayListsLoad()
        {
            Playlists = await App.model.Playlists.Where(x => x.UserID == userId).ToListAsync();
            PlaylistControl.ItemsSource = Playlists;

        }

        public async Task LoadTrackIn(int id)
        {
            TracksOnLists = await App.model.TracksOnLists.Where(x => x.Playlist_Id == id).ToListAsync();
            TrackInItemsControl.ItemsSource = TracksOnLists;
        }

        public async Task RefreshList()
        {
            Songs = await App.model.Song.Where(x => x.UserId == userId).ToListAsync();
            TrackItemsControl.ItemsSource = Songs;
        }

        public void LoadTrack()
        {
            //Songs = await App.model.Song.Where(x => x.UserId == userId).ToListAsync();
            ChoseTrack.ItemsSource = Songs;
            ChoseTrackInList.ItemsSource = Songs;
        }

        public async void LoadChosenTrack()
        {
            List<Song> allSongs = Songs.Where(x => x.UserId == userId).ToList();
            var rightSong = allSongs.ToList();
            var songsInPL = await App.model.TracksOnLists.Where(x => x.Playlist_Id == PlayListId).ToListAsync();
            List<Song> songList = new List<Song>();
            foreach (var item in songsInPL)
            {
                songList.Add(Songs.FirstOrDefault(x => x.Id == item.SongID));
            }
            foreach (Song item in allSongs)
            {
                if (songList.Contains(item))
                {
                    rightSong.Remove(item);
                }
            }
            ChoseTrackInList.ItemsSource = rightSong;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int Uid = int.Parse(((Button)sender).Uid);
            string base64String = App.model.Song.FirstOrDefault(x => x.Id == Uid).Files; // ваша Base64 строка
            byte[] bytes = Convert.FromBase64String(base64String); // декодирование Base64 строки в массив байтов
            MemoryStream stream = new MemoryStream(bytes); // создаем поток из массива байтов
            if (File.Exists(filePath))
            {
                Sound.BassEngine.Instance.Stop();
            }
            File.WriteAllBytes(filePath, bytes); // записываем массив байтов в файл
            Sound.BassEngine.Instance.OpenFile(filePath);
            Sound.BassEngine.Instance.Play();
            mainWindow.VolumeSlider.Value = 5;
        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            int Uid = int.Parse(((Button)sender).Uid);
            Song deletedItem = App.model.Song.FirstOrDefault(x => x.Id == Uid);
            var trackOnList = await App.model.TracksOnLists.Where(x => x.SongID == deletedItem.Id).ToListAsync();
            foreach (var item in trackOnList)
            {
                App.model.TracksOnLists.Remove(item);

            }
            App.model.SaveChanges();
            App.model.Song.Remove(deletedItem);
            App.model.SaveChanges();
            await RefreshList();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            TrackViewer.Visibility = Visibility.Hidden;
            PlayListWiever.Visibility = Visibility.Visible;
        }

        private void Button_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AddListBorder.Visibility == Visibility.Visible)
            {
                AddListBorder.Visibility = Visibility.Hidden;
                PlayListWiever.Visibility = Visibility.Hidden;
                TrackViewer.Visibility = Visibility.Visible;
            }
            else if (PlayListWiever.Visibility == Visibility.Visible)
            {
                AddListBorder.Visibility = Visibility.Hidden;
                PlayListWiever.Visibility = Visibility.Hidden;
                TrackViewer.Visibility = Visibility.Visible;
            }
        }

        private void AddPicButton_Click(object sender, RoutedEventArgs e)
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
            Uri uri = new Uri(openFileDialog.FileName, UriKind.Absolute);
            ImageSource imgSource = new BitmapImage(uri);
            ChosenPic.Source = imgSource;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            AddListBorder.Visibility = Visibility.Hidden;
            PlayListWiever.Visibility = Visibility.Visible;
        }

        private async void AddPlayListButton_Click(object sender, RoutedEventArgs e)
        {
            MessageWindow messageWindow = new MessageWindow();

            Playlists playlists = new Playlists();
            playlists.PlayList_Name = PlayListNameBox.Text;
            playlists.UserID = userId;
            playlists.Image = base64String;

            App.model.Playlists.Add(playlists);
            await App.model.SaveChangesAsync();


            foreach (var item in trackId)
            {
                TracksOnLists tracksOnLists = new TracksOnLists();
                tracksOnLists.Playlist_Id = App.model.Playlists.OrderByDescending(x => x.UserID == userId).FirstOrDefault().Id;
                tracksOnLists.SongID = item;
                App.model.TracksOnLists.Add(tracksOnLists);
            }
            App.model.SaveChanges();

            PlayListNameBox.Text = "";
            ChosenPic.Source = null;
            await PlayListsLoad();

        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            trackId.Add(int.Parse(((CheckBox)sender).Uid));

        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            trackId.Remove(int.Parse(((CheckBox)sender).Uid));
        }

        private void Image_Loaded(object sender, RoutedEventArgs e)
        {
            BitmapFrame frame = null;
            Application.Current.Dispatcher.Invoke(async () =>
           {
               int Uid = int.Parse(((System.Windows.Controls.Border)sender).Uid);
               string img = App.model.Playlists.FirstOrDefault(x => x.Id == Uid).Image;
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
               ((System.Windows.Controls.Border)sender).Background = bruh;

           });
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {


        }

        private void TextBlock_Loaded(object sender, RoutedEventArgs e)
        {
            int Uid = int.Parse(((System.Windows.Controls.TextBlock)sender).Uid);
            ((TextBlock)sender).Text = Songs.FirstOrDefault(x => x.Id == Uid).Name;

        }

        private void ClosePlayListButton_Click(object sender, RoutedEventArgs e)
        {
            PlayListWiever.Visibility = Visibility.Visible;
            PlaylistBorder.Visibility = Visibility.Hidden;
        }

        private async void Button_Click_5(object sender, RoutedEventArgs e)
        {
            MessageWindow messageWindow = new MessageWindow();
            messageWindow.CancelButt.Visibility = Visibility.Visible;
            messageWindow.AttentionBlock.Text = "Вы хотите удалить плейлист?";
            messageWindow.OkeyButton.Visibility = Visibility.Visible;
            messageWindow.ShowDialog();
            if (messageWindow.DialogResult == true)
            {
                int Uid = int.Parse(((Button)sender).Uid);
                Playlists deleteItem = Playlists.FirstOrDefault(x => x.Id == Uid);
                var trackOnList = await App.model.TracksOnLists.Where(x => x.Playlist_Id == deleteItem.Id).ToListAsync();
                foreach (var item in trackOnList)
                {
                    App.model.TracksOnLists.Remove(item);
                    await App.model.SaveChangesAsync();
                }
                App.model.Playlists.Remove(deleteItem);
                await App.model.SaveChangesAsync();
                await PlayListsLoad();
            }

        }

        private async void Button_Click_6(object sender, RoutedEventArgs e)
        {

            int Uid = int.Parse(((Button)sender).Uid);
            var delTrack = App.model.TracksOnLists.FirstOrDefault(x => x.SongID == Uid);
            App.model.TracksOnLists.Remove(delTrack);
            await App.model.SaveChangesAsync();
            await LoadTrackIn(PlayListId);
            LoadChosenTrack();
        }

        private async void Button_Click_7(object sender, RoutedEventArgs e)
        {

        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            PlayListWiever.Visibility = Visibility.Hidden;
            PlaylistBorder.Visibility = Visibility.Visible;
            PlayListId = int.Parse(((System.Windows.Controls.Border)sender).Uid);
            BitmapFrame frame = null;
            Application.Current.Dispatcher.Invoke(() =>
            {
                string img = Playlists.FirstOrDefault(x => x.Id == PlayListId).Image;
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
                PLPicBorder.Background = bruh;

            });

            string listName = Playlists.FirstOrDefault(x => x.Id == PlayListId).PlayList_Name;
            PLNameBox.Text = listName;


            TrackInItemsControl.ItemsSource = App.model.TracksOnLists.Where(x => x.Playlist_Id == PlayListId).ToList();

            LoadChosenTrack();
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            AddToBorder.Visibility = Visibility.Visible;
            trackId.Clear();
        }

        private void CancelInButton_Click(object sender, RoutedEventArgs e)
        {
            AddToBorder.Visibility = Visibility.Hidden;
        }

        private async void PlusInButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in trackId)
            {
                TracksOnLists tracksOnLists = new TracksOnLists();
                tracksOnLists.Playlist_Id = PlayListId;
                tracksOnLists.SongID = item;
                App.model.TracksOnLists.Add(tracksOnLists);
            }
            App.model.SaveChanges();
            await LoadTrackIn(PlayListId);
            AddToBorder.Visibility = Visibility.Hidden;
        }
    }
}
