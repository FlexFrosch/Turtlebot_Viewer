using System.Net.Http;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http;
using System.Net.Http.Json;

namespace MapViewer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static readonly HttpClient http = new HttpClient();
        private int ZoomValue = 100;
        private const int MaxZoom = 200;
        private const int MinZoom = 50;
        public MainWindow()
        {
            InitializeComponent();

            MapImage.Source = new BitmapImage(new Uri("pack://application:,,,/Data/Map.png"));
        }

        private void Zoom_in_click(object sender, RoutedEventArgs e)
        {
            int newValue = ZoomValue + 10;

            if (check_zoom_intervalls(newValue))
                setZoom(newValue);
        }

        private void Zoom_out_Click(object sender, RoutedEventArgs e)
        {
            int newValue = ZoomValue - 10;

            if (check_zoom_intervalls(newValue))
                setZoom(newValue);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ZoomValue = 100;

            setZoom(ZoomValue);
        }

        private bool check_zoom_intervalls(int value)
        {
            return value >= MinZoom && value <= MaxZoom;
        }

        private void setZoom(int value)
        {
            ZoomValue = value;

            MapScale.ScaleX = ZoomValue / 100.0;
            MapScale.ScaleY = ZoomValue / 100.0;

            ZoomLabel.Content = $"{ZoomValue}%";
        }

        private async void ConnectToBackend_Click(object sender, RoutedEventArgs e)
        {
            string uriName = BackendURL.Text.Trim();
            Uri uriResult;

            // 1. Zuerst prüfen ob die URL korrekt mit den Ports eingegeben wurde

            bool result = Uri.TryCreate(uriName, UriKind.Absolute, out uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

            try
            {

                if (!result)
                {
                    MessageBox.Show("Ungültige URL");
                    return; // Ohne gültige URL wäre uriResult hiermit null, also hier abbrechen
                }

                bool portEingetippt = uriResult.OriginalString.Contains(uriResult.Host + ":");

                if (!portEingetippt)
                    MessageBox.Show("Ports sind ungültig!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler bei der URL-Prüfung: {ex.Message}");
            }


            // 2. Jetzt wird eine Verbindung mit der FastAPI URL aufgebaut.
            try
            {
                HttpResponseMessage response = await http.GetAsync(new Uri(uriResult, "/health"));

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Backend antwortet mit Fehler {(int)response.StatusCode}");
                    return;
                }

                MessageBox.Show("Map Daten vom Backend geholt ");
            }

            catch (HttpRequestException ex)
            {
                MessageBox.Show("Backend nicht erreichbar: \n" + ex.Message);
            }

            catch (TaskCanceledException)
            {
                MessageBox.Show("Zeitüberschreitung - Läuft das Backend überhaupt? ");
            }
        }
    }
}