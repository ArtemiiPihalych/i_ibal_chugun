using System;
using System.IO; // Нужно для работы с путями
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace i_ibal_chugun
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadGif();         }

        private void LoadGif()
        {
            try
            {
                // Получаем папку, где лежит exe файл
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                // Собираем полный путь к gif
                string gifPath = Path.Combine(baseDir, "explosion.gif");

                                if (File.Exists(gifPath))
                {
                    ExplosionPlayer.Source = new Uri(gifPath);
                }
                else
                {
                    MessageBox.Show($"Файл не найден: {gifPath}\nУбедитесь, что свойствах файла стоит 'Copy if newer'");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки GIF: " + ex.Message);
            }
        }

        private async void StartTest_Click(object sender, RoutedEventArgs e)
        {
            MainMenu.Visibility = Visibility.Collapsed;
            ExplosionLayer.Visibility = Visibility.Visible;

            ExplosionPlayer.Position = TimeSpan.Zero;
            ExplosionPlayer.Play();

            await Task.Delay(600);

            ExplosionPlayer.Stop();
            ExplosionLayer.Visibility = Visibility.Collapsed;
            ShowResult();
        }

        private void ShowResult()
        {
            ResultModal.Visibility = Visibility.Visible;
            Random rnd = new Random();

            if (rnd.NextDouble() < 0.5)
            {
                // ВИЧ +
                ResultPrefix.Text = "ПОЗДРАВЛЯЕМ";
                ResultDiagnosis.Text = "У ВАС ЕСТЬ ВИЧ [";
                ResultDiagnosis.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ff003c"));
                ResultDiagnosis.Effect = new DropShadowEffect { Color = (Color)ColorConverter.ConvertFromString("#ff003c"), BlurRadius = 20, ShadowDepth = 0 };
            }
            else
            {
                // ВИЧ -
                ResultPrefix.Text = "К СОЖАЛЕНИЮ";
                ResultDiagnosis.Text = "У ВАС НЕТ ВИЧ (";
                ResultDiagnosis.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#00f3ff"));
                ResultDiagnosis.Effect = new DropShadowEffect { Color = (Color)ColorConverter.ConvertFromString("#00f3ff"), BlurRadius = 20, ShadowDepth = 0 };
            }
        }

        private void Restart_Click(object sender, RoutedEventArgs e)
        {
            ResultModal.Visibility = Visibility.Collapsed;
            MainMenu.Visibility = Visibility.Visible;
        }
    }
}